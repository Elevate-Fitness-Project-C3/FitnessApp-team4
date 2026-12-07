using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Common.Exceptions;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.BodyMeasurements;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Profile.GetMyProfile;

public sealed class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, FitnessProfileDto>
{
    private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

    private readonly ICurrentUserService _currentUserService;

    public GetMyProfileQueryHandler(
        IGenericRepository<FitnessProfile> fitnessProfileRepository,
        ICurrentUserService currentUserService)
    {
        _fitnessProfileRepository = fitnessProfileRepository;
        _currentUserService = currentUserService;
    }

    public async Task<FitnessProfileDto> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {

        var userId = _currentUserService.UserId;


        var profile = await _fitnessProfileRepository
            .GetQueryable()
            .AsNoTracking()
            .Where(fp => fp.UserId == userId)
            .Select(fp => new FitnessProfileDto(
                fp.Gender,
                fp.DateOfBirth,
                fp.FitnessGoal,
                fp.PhysicalActivityLevel,
                fp.TrainingExperienceLevel,
                fp.AvailableDaysPerWeek,
                fp.IsOnboardingComplete,
                fp.BodyMeasurements
                    .OrderByDescending(bm => bm.RecordedAt)
                    .ThenByDescending(bm => bm.Id)
                    .Select(bm => new BodyMeasurementDto(
                        bm.Id,
                        bm.HeightCm,
                        bm.WeightKg,
                        bm.RecordedAt
                    )).FirstOrDefault()
            ))
            .FirstOrDefaultAsync(cancellationToken);


        if (profile is null)
        {
            throw new NotFoundException("Fitness profile was not found.");
        }

        return profile;
    }
}
