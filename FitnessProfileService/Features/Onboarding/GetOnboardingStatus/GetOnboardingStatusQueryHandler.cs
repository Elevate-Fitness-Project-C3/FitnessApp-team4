using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Onboarding.GetOnboardingStatus
{
    public sealed class GetOnboardingStatusQueryHandler : IRequestHandler<GetOnboardingStatusQuery, OnboardingStatusDto>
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

            var onboardingStatus = await _fitnessProfileRepository.GetQueryable()
                .AsNoTracking()
                .Where(fp => fp.UserId == userId)
                .Select(fp => new OnboardingStatusDto(fp.IsOnboardingComplete))
                .FirstOrDefaultAsync(cancellationToken);
            

            return onboardingStatus ?? new OnboardingStatusDto(false);
        }
    }
}
