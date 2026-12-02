using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Recommendations.GetRecommendationInputs;

public sealed class GetRecommendationInputsQueryHandler : IRequestHandler<GetRecommendationInputsQuery, RecommendationInputsDto>
{
    private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

    private readonly ICurrentUserService _currentUserService;

    public GetRecommendationInputsQueryHandler(IGenericRepository<FitnessProfile> fitnessProfileRepository, ICurrentUserService currentUserService)
    {
        _fitnessProfileRepository = fitnessProfileRepository;
        _currentUserService = currentUserService;
    }

    public async Task<RecommendationInputsDto> Handle(GetRecommendationInputsQuery request, CancellationToken cancellationToken)
    {

        var userId = _currentUserService.UserId;

        var profile = await _fitnessProfileRepository.GetQueryable()
            .Where(fp => fp.UserId == userId)
            .AsNoTracking()
            .Select(fp => new
            {
                fp.IsOnboardingComplete,
                fp.FitnessGoal,
                fp.TrainingExperienceLevel,
                fp.AvailableDaysPerWeek
            })
            .FirstOrDefaultAsync(cancellationToken);


        if (profile is null || !profile.IsOnboardingComplete)
        {
            return new RecommendationInputsDto(
                RecommendationProfileStatus.OnboardingIncomplete,
                null,
                null,
                null);

        }

        var preferencesComplete = profile.TrainingExperienceLevel is { } level &&
            Enum.IsDefined(level) &&
            profile.AvailableDaysPerWeek is >= 1 and <= 7;


        var status = preferencesComplete ? RecommendationProfileStatus.Ready :
            RecommendationProfileStatus.PreferencesIncomplete;

        return new RecommendationInputsDto(
            status,
            profile.FitnessGoal,
            profile.TrainingExperienceLevel,
            profile.AvailableDaysPerWeek
            );

    }
}
