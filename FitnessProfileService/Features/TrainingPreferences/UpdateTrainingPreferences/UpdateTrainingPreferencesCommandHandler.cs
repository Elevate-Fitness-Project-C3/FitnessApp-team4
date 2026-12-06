using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Common.Exceptions;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.TrainingPreferences.UpdateTrainingPreferences;

public sealed class UpdateTrainingPreferencesCommandHandler : IRequestHandler<UpdateTrainingPreferencesCommand>
{
    private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

    private readonly ICurrentUserService _currentUserService;

    private readonly IUnitOfWork _unitOfWork;

    public UpdateTrainingPreferencesCommandHandler(
        IGenericRepository<FitnessProfile> fitnessProfileRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _fitnessProfileRepository = fitnessProfileRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateTrainingPreferencesCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var fitnessProfile = await _fitnessProfileRepository
            .GetQueryable()
            .FirstOrDefaultAsync(fp => fp.UserId == userId, cancellationToken);

        if (fitnessProfile is null)
        {
            throw new NotFoundException($"Fitness profile not found for user with ID {userId}.");
        }

        if (!fitnessProfile.IsOnboardingComplete)
        {
            throw new ConflictException("Training preferences cannot be updated before completing fitness onboarding.");
        }

        fitnessProfile.TrainingExperienceLevel = request.TrainingExperienceLevel;

        fitnessProfile.AvailableDaysPerWeek = request.AvailableDaysPerWeek;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
