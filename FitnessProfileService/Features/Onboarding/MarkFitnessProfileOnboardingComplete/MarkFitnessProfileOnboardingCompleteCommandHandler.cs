using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Common.Exceptions;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Onboarding.MarkFitnessProfileOnboardingComplete;

public sealed class MarkFitnessProfileOnboardingCompleteCommandHandler
    : IRequestHandler<MarkFitnessProfileOnboardingCompleteCommand>
{
    private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

    private readonly ICurrentUserService _currentUserService;

    public MarkFitnessProfileOnboardingCompleteCommandHandler(
        IGenericRepository<FitnessProfile> fitnessProfileRepository,
        ICurrentUserService currentUserService)
    {

        _fitnessProfileRepository = fitnessProfileRepository;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        MarkFitnessProfileOnboardingCompleteCommand request, CancellationToken cancellationToken)
    {

        var userId = _currentUserService.UserId;

        var fitnessProfile = await _fitnessProfileRepository
            .GetQueryable()
            .FirstOrDefaultAsync(fp => fp.Id == request.FitnessProfileId && fp.UserId == userId,
            cancellationToken);

        if (fitnessProfile is null)
        {
            throw new NotFoundException(
                "The fitness profile could not be found for the current user.");
        }

        var hasBodyMeasurement = await _fitnessProfileRepository
            .GetQueryable()
            .Where(fp => fp.Id == request.FitnessProfileId &&
            fp.UserId == userId)
            .SelectMany(fp => fp.BodyMeasurements)
            .AnyAsync(cancellationToken);

        if (!hasBodyMeasurement)
        {
            throw new ConflictException(
                "The fitness profile cannot be marked complete without an initial body measurement.");
        }

        fitnessProfile.IsOnboardingComplete = true;
    }
}
