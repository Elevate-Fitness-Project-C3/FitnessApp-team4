using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Common.Exceptions;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Onboarding.CreateFitnessProfile
{
    public sealed class CreateFitnessProfileCommandHandler
        : IRequestHandler<CreateFitnessProfileCommand, Guid>
    {
        private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

        private readonly ICurrentUserService _currentUserService;

        public CreateFitnessProfileCommandHandler(
            IGenericRepository<FitnessProfile> fitnessProfileRepository,
            ICurrentUserService currentUserService)
        {
            _fitnessProfileRepository = fitnessProfileRepository;
            _currentUserService = currentUserService;
        }

        public async Task<Guid> Handle(CreateFitnessProfileCommand request, CancellationToken cancellationToken)
        {

            var userId = _currentUserService.UserId;

            var existingProfile = await _fitnessProfileRepository
                .GetQueryable()
                .IgnoreQueryFilters()
                .AnyAsync(fp => fp.UserId == userId, cancellationToken);

            if (existingProfile)
            {
                throw new ConflictException(
                    "A fitness profile already exists for the current user.");
            }

            var fitnessProfile = new FitnessProfile
            {
                UserId = userId,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                FitnessGoal = request.FitnessGoal,
                PhysicalActivityLevel = request.PhysicalActivityLevel,
                IsOnboardingComplete = false
            };

            _fitnessProfileRepository.Add(fitnessProfile);

            return fitnessProfile.Id;
        }
    }
}
