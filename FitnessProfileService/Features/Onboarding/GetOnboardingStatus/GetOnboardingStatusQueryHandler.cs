using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Onboarding.GetOnboardingStatus
{
    public class GetOnboardingStatusQueryHandler : IRequestHandler<GetOnboardingStatusQuery, OnboardingStatusDto>
    {
        private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

        private readonly ICurrentUserService _currentUserService;

        public GetOnboardingStatusQueryHandler(IGenericRepository<FitnessProfile> fitnessProfileRepository, ICurrentUserService currentUserService)
        {
            _fitnessProfileRepository = fitnessProfileRepository;

            _currentUserService = currentUserService;
        }

        public async Task<OnboardingStatusDto> Handle(GetOnboardingStatusQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            var fitnessProfile = await _fitnessProfileRepository.GetQueryable()
                .FirstOrDefaultAsync(fp => fp.UserId == userId, cancellationToken);

            if(fitnessProfile is null)
            {
                return new OnboardingStatusDto(false);
            }

            return new OnboardingStatusDto(fitnessProfile.IsOnboardingComplete);
        }
    }
}
