using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Common.Exceptions;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Profile.UpdateMyProfile;

public sealed class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand>
{
    private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

    private readonly ICurrentUserService _currentUserService;

    private readonly IUnitOfWork _unitOfWork;

    public UpdateMyProfileCommandHandler(
        IGenericRepository<FitnessProfile> fitnessProfileRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _fitnessProfileRepository = fitnessProfileRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var profile = await _fitnessProfileRepository
            .GetQueryable()
            .FirstOrDefaultAsync(
                fp => fp.UserId == userId,
                cancellationToken);


        if (profile is null)
        {
            throw new NotFoundException("Fitness profile was not found.");
        }

        if (!profile.IsOnboardingComplete)
        {
            throw new ConflictException(
                    "Fitness onboarding must be completed before updating the profile.");
        }

        profile.Gender = request.Gender;
        profile.DateOfBirth = request.DateOfBirth;
        profile.FitnessGoal = request.FitnessGoal;
        profile.PhysicalActivityLevel = request.PhysicalActivityLevel;


        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
