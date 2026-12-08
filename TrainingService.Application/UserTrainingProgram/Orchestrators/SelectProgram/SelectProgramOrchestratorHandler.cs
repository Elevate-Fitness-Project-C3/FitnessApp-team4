using Ardalis.Result;
using System.Net;
using System.Text.Json;
using TrainingService.Application.Common.Dtos;
using TrainingService.Application.UserTrainingProgram.Queries.GetActiveUserTrainingProgram;
using MediatR;
using TrainingService.Application.Common.Enums;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.Programs.Queries.GetById;
using TrainingService.Application.UserTrainingProgram.Orchestrators.StartUserTrainingProgram;
using TrainingService.Domain.Programs.Enums;

namespace TrainingService.Application.UserTrainingProgram.Orchestrators.SelectProgram;

public class SelectProgramOrchestratorHandler
    : IRequestHandler<SelectProgramOrchestrator, Result<SelectProgramResponse>>
{
    private readonly IMediator _mediator;
    private readonly IFitnessProfileClient _fitnessProfileClient;

    public SelectProgramOrchestratorHandler(
        IMediator mediator,
        IFitnessProfileClient fitnessProfileClient)
    {
        _mediator = mediator;
        _fitnessProfileClient = fitnessProfileClient;
    }

    public async Task<Result<SelectProgramResponse>> Handle(
        SelectProgramOrchestrator request,
        CancellationToken cancellationToken)
    {
        var active = await _mediator.Send(new GetActiveUserTrainingProgramQuery(), cancellationToken);
        if (active is not null && active.ProgramId == request.ProgramId)
            return Result<SelectProgramResponse>.Success(new SelectProgramResponse(false, [], active.Id));

        var programResult = await _mediator.Send(
            new GetProgramByIdQuery(request.ProgramId),
            cancellationToken);

        if (!programResult.IsSuccess)
        {
            return Result<SelectProgramResponse>.NotFound(
                "Published program not found.");
        }

        var program = programResult.Value;
        
        if (program.AccessTier == AccessTier.Premium)
        {
            return Result<SelectProgramResponse>.Forbidden(
                "Premium programs are not available in the current version.");
        }

        FitnessProfileDto? profile;
        try
        {
            profile = await _fitnessProfileClient.GetMyFitnessProfileAsync(cancellationToken);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            return Result<SelectProgramResponse>.Unauthorized();
        }
        catch (HttpRequestException)
        {
            return Result<SelectProgramResponse>.Unavailable("Fitness Profile Service is unavailable.");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Result<SelectProgramResponse>.Unavailable("Fitness Profile Service timed out.");
        }
        catch (JsonException)
        {
            return Result<SelectProgramResponse>.Unavailable("Fitness Profile Service returned an invalid response.");
        }

        if (profile is null)
        {
            return Result<SelectProgramResponse>.Conflict(
                "Fitness profile was not found. Complete your onboarding first.");
        }

        if (profile.Status != RecommendationProfileStatus.Ready ||
            profile.PrimaryGoal is null || !Enum.IsDefined(profile.PrimaryGoal.Value) ||
            profile.TrainingExperienceLevel is null || !Enum.IsDefined(profile.TrainingExperienceLevel.Value) ||
            profile.AvailableDaysPerWeek is not (>= 1 and <= 7))
        {
            return Result<SelectProgramResponse>.Conflict(
                "Complete your onboarding before selecting a program.");
        }

        var warnings = new List<string>();

        var expectedGoal = profile.PrimaryGoal switch
        {
            FitnessProfileGoal.LoseWeight => ProgramGoal.WeightLoss,
            FitnessProfileGoal.GainWeight => ProgramGoal.WeightGain,
            FitnessProfileGoal.GetFitter => ProgramGoal.Fitness,
            _ => (ProgramGoal?)null
        };

        if (expectedGoal is null || expectedGoal.Value != program.Goal)
        {
            warnings.Add(
                $"This program goal ({program.Goal}) does not match your fitness goal ({profile.PrimaryGoal}).");
        }

        var expectedLevel = profile.TrainingExperienceLevel switch
        {
            FitnessProfileExperienceLevel.Beginner => ProgramLevel.Beginner,
            FitnessProfileExperienceLevel.Intermediate => ProgramLevel.Intermediate,
            FitnessProfileExperienceLevel.Advanced => ProgramLevel.Advanced,
            _ => (ProgramLevel?)null
        };

        if (expectedLevel is null)
        {
            return Result<SelectProgramResponse>.Conflict(
                "Your training experience level is not supported.");
        }

        if (expectedLevel.Value != program.Level)
        {
            warnings.Add(
                $"This program level ({program.Level}) does not match your experience level ({profile.TrainingExperienceLevel}).");
        }

        if (profile.AvailableDaysPerWeek.Value < program.DaysPerWeek)
        {
            warnings.Add(
                $"This program requires {program.DaysPerWeek} days per week, but you have {profile.AvailableDaysPerWeek.Value} available.");
        }

        if (warnings.Count > 0 && !request.ConfirmWarnings)
        {
            return Result<SelectProgramResponse>.Success(
                new SelectProgramResponse(
                    RequiresConfirmation: true,
                    Warnings: warnings,
                    UserTrainingProgramId: null));
        }

        var startResult = await _mediator.Send(
            new StartUserTrainingProgramOrchestrator(request.ProgramId),
            cancellationToken);

        if (!startResult.IsSuccess)
        {
            var message = startResult.Errors.FirstOrDefault() ?? "Unable to start the selected program.";
            return startResult.Status switch
            {
                ResultStatus.NotFound => Result<SelectProgramResponse>.NotFound(message),
                ResultStatus.Forbidden => Result<SelectProgramResponse>.Forbidden(message),
                ResultStatus.Unauthorized => Result<SelectProgramResponse>.Unauthorized(),
                _ => Result<SelectProgramResponse>.Conflict(message)
            };
        }

        return Result<SelectProgramResponse>.Success(
            new SelectProgramResponse(
                RequiresConfirmation: false,
                Warnings: warnings,
                UserTrainingProgramId: startResult.Value));
    }
}