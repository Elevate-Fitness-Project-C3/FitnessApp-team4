using Ardalis.Result;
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

        var profile = await _fitnessProfileClient.GetMyFitnessProfileAsync(
            cancellationToken);

        if (profile is null)
        {
            return Result<SelectProgramResponse>.Conflict(
                "Fitness profile was not found. Complete your onboarding first.");
        }

        if (!profile.IsOnboardingComplete ||
            profile.TrainingExperienceLevel is null ||
            profile.AvailableDaysPerWeek is null)
        {
            return Result<SelectProgramResponse>.Conflict(
                "Complete your onboarding before selecting a program.");
        }

        var warnings = new List<string>();

        var expectedGoal = profile.FitnessGoal switch
        {
            FitnessProfileGoal.LoseWeight => ProgramGoal.WeightLoss,
            FitnessProfileGoal.GainWeight => ProgramGoal.WeightGain,
            FitnessProfileGoal.GetFitter => ProgramGoal.Fitness,
            _ => (ProgramGoal?)null
        };

        if (expectedGoal is null)
        {
            return Result<SelectProgramResponse>.Conflict(
                "Your fitness goal is not supported by the available programs.");
        }

        if (expectedGoal.Value != program.Goal)
        {
            warnings.Add(
                $"This program goal ({program.Goal}) does not match your fitness goal ({profile.FitnessGoal}).");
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
            return Result<SelectProgramResponse>.Conflict(
                startResult.Errors.FirstOrDefault() ??
                "Unable to start the selected program.");
        }

        return Result<SelectProgramResponse>.Success(
            new SelectProgramResponse(
                RequiresConfirmation: false,
                Warnings: warnings,
                UserTrainingProgramId: startResult.Value));
    }
}