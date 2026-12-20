using System.Net;
using System.Text.Json;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TrainingService.Application.Common.Dtos;
using TrainingService.Application.Common.Exceptions;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.Programs;
using TrainingService.Domain.Programs.Enums;

namespace TrainingService.Application.Programs.Queries.GetRecommendedPrograms;

public sealed class GetRecommendedProgramsQueryHandler
    : IRequestHandler<GetRecommendedProgramsQuery, Result<ProgramRecommendationsResponse>>
{
    private readonly ICurrentUser _currentUser;
    private readonly IFitnessProfileClient _fitnessProfileClient;
    private readonly IGenericRepository<Program> _programRepository;
    private readonly IProgramCompatibilityEvaluator _compatibilityEvaluator;
    private readonly ILogger<GetRecommendedProgramsQueryHandler> _logger;

    public GetRecommendedProgramsQueryHandler(
        ICurrentUser currentUser,
        IFitnessProfileClient fitnessProfileClient,
        IGenericRepository<Program> programRepository,
        IProgramCompatibilityEvaluator compatibilityEvaluator,
        ILogger<GetRecommendedProgramsQueryHandler> logger)
    {
        _currentUser = currentUser;
        _fitnessProfileClient = fitnessProfileClient;
        _programRepository = programRepository;
        _compatibilityEvaluator = compatibilityEvaluator;
        _logger = logger;
    }

    public async Task<Result<ProgramRecommendationsResponse>> Handle(
        GetRecommendedProgramsQuery request,
        CancellationToken cancellationToken)
    {
        Guid userId;
        try
        {
            userId = _currentUser.UserId;
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized attempt to retrieve program recommendations.");
            return Result<ProgramRecommendationsResponse>.Unauthorized("Authentication is required.");
        }

        FitnessProfileDto? profile;
        try
        {
            profile = await _fitnessProfileClient.GetMyFitnessProfileAsync(cancellationToken);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            _logger.LogWarning(
                "Fitness Profile Service returned 401 Unauthorized for UserId={UserId}.",
                userId);

            return Result<ProgramRecommendationsResponse>.Unauthorized();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
        {
            _logger.LogWarning(
                "Fitness Profile Service returned 403 Forbidden for UserId={UserId}.",
                userId);

            return Result<ProgramRecommendationsResponse>.Forbidden();
        }
        catch (ExternalServiceTimeoutException ex)
        {
            _logger.LogWarning(
                ex,
                "Fitness Profile Service timed out while fetching recommendation inputs for UserId={UserId}.",
                userId);

            return Result<ProgramRecommendationsResponse>.Unavailable("Fitness Profile Service timed out.");
        }
        catch (ExternalServiceUnavailableException ex)
        {
            _logger.LogWarning(
                ex,
                "Fitness Profile Service is temporarily unavailable for UserId={UserId}.",
                userId);

            return Result<ProgramRecommendationsResponse>.Unavailable(
                "Fitness Profile Service is temporarily unavailable.");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(
                ex,
                "HTTP error fetching recommendation inputs from Fitness Profile Service for UserId={UserId}. StatusCode={StatusCode}",
                userId,
                ex.StatusCode);

            return Result<ProgramRecommendationsResponse>.Unavailable(
                "Fitness Profile Service is currently unavailable.");
        }
        catch (JsonException ex)
        {
            _logger.LogError(
                ex,
                "Fitness Profile Service returned an invalid JSON payload for UserId={UserId}.",
                userId);

            return Result<ProgramRecommendationsResponse>.Unavailable(
                "Fitness Profile Service returned an invalid response.");
        }

        if (TryBuildIncompleteProfileResponse(profile, out var incompleteResponse))
        {
            _logger.LogInformation(
                "UserId={UserId} has incomplete fitness profile. ProfileStatus={ProfileStatus}, MissingFields={MissingFields}",
                userId,
                profile?.Status.ToString() ?? "NotFound",
                incompleteResponse.MissingFields);

            return Result<ProgramRecommendationsResponse>.Success(
                incompleteResponse,
                incompleteResponse.Message!);
        }

        var publishedPrograms = await _programRepository
            .Get(program => !program.IsDeleted && program.Status == ProgramStatus.Published)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (publishedPrograms.Count == 0)
        {
            _logger.LogInformation(
                "No published programs found while generating recommendations for UserId={UserId}.",
                userId);

            return Result<ProgramRecommendationsResponse>.Success(
                ProgramRecommendationsResponse.Ready([], []));
        }

        var (compatiblePrograms, alternativePrograms) = _compatibilityEvaluator.EvaluateAndRank(
            publishedPrograms,
            profile!.PrimaryGoal!.Value,
            profile.TrainingExperienceLevel!.Value,
            profile.AvailableDaysPerWeek!.Value);

        _logger.LogInformation(
            "Generated program recommendations for UserId={UserId}. CompatibleCount={CompatibleCount}, AlternativeCount={AlternativeCount}",
            userId,
            compatiblePrograms.Count,
            alternativePrograms.Count);

        return Result<ProgramRecommendationsResponse>.Success(
            ProgramRecommendationsResponse.Ready(compatiblePrograms, alternativePrograms));
    }

    private static bool TryBuildIncompleteProfileResponse(
        FitnessProfileDto? profile,
        out ProgramRecommendationsResponse response)
    {
        if (profile is null)
        {
            response = ProgramRecommendationsResponse.ProfileIncomplete(
                [
                    nameof(FitnessProfileDto.PrimaryGoal),
                    nameof(FitnessProfileDto.TrainingExperienceLevel),
                    nameof(FitnessProfileDto.AvailableDaysPerWeek)
                ],
                "Complete your onboarding to see personalized training programs.");
            return true;
        }

        var missingFields = new List<string>();

        if (profile.PrimaryGoal is null || !Enum.IsDefined(profile.PrimaryGoal.Value))
        {
            missingFields.Add(nameof(FitnessProfileDto.PrimaryGoal));
        }

        if (profile.TrainingExperienceLevel is null || !Enum.IsDefined(profile.TrainingExperienceLevel.Value))
        {
            missingFields.Add(nameof(FitnessProfileDto.TrainingExperienceLevel));
        }

        if (profile.AvailableDaysPerWeek is not (>= 1 and <= 7))
        {
            missingFields.Add(nameof(FitnessProfileDto.AvailableDaysPerWeek));
        }

        if (profile.Status == RecommendationProfileStatus.OnboardingIncomplete)
        {
            response = ProgramRecommendationsResponse.ProfileIncomplete(
                missingFields,
                "Complete your onboarding to see personalized training programs.");
            return true;
        }

        if (profile.Status != RecommendationProfileStatus.Ready || missingFields.Count > 0)
        {
            response = ProgramRecommendationsResponse.ProfileIncomplete(
                missingFields,
                "Complete your training profile to see personalized programs.");
            return true;
        }

        response = null!;
        return false;
    }
}
