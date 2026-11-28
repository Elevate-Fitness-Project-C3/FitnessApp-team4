using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Onboarding.CompleteFitnessOnboarding
{
    public sealed class CompleteFitnessOnboardingCommandHandler : IRequestHandler<CompleteFitnessOnboardingCommand>
    {

        private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

        private readonly IGenericRepository<BodyMeasurement> _bodyMeasurementRepository;

        private readonly IUnitOfWork _unitOfWork;

        private readonly ICurrentUserService _currentUserService;

        public CompleteFitnessOnboardingCommandHandler(
            IGenericRepository<FitnessProfile> fitnessProfileRepository,
            IGenericRepository<BodyMeasurement> bodyMeasurementRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _fitnessProfileRepository = fitnessProfileRepository;
            _bodyMeasurementRepository = bodyMeasurementRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task Handle(CompleteFitnessOnboardingCommand request, CancellationToken cancellationToken)
        {

            var userId = _currentUserService.UserId;

            var now = DateTimeOffset.UtcNow;

            await _unitOfWork.ExecuteAsync(async () =>
            {

                var fitnessProfile = await _fitnessProfileRepository.GetQueryable()
                    .FirstOrDefaultAsync(fp => fp.UserId == userId, cancellationToken);


                if (fitnessProfile is null)
                {
                    fitnessProfile = new FitnessProfile
                    {
                        UserId = userId,
                        Gender = request.Gender,
                        DateOfBirth = request.DateOfBirth,
                        FitnessGoal = request.FitnessGoal,
                        PhysicalActivityLevel = request.PhysicalActivityLevel,
                    };

                    _fitnessProfileRepository.Add(fitnessProfile);
                }

                else
                {
                    fitnessProfile.Gender = request.Gender;
                    fitnessProfile.DateOfBirth = request.DateOfBirth;
                    fitnessProfile.FitnessGoal = request.FitnessGoal;
                    fitnessProfile.PhysicalActivityLevel = request.PhysicalActivityLevel;

                }

                var hasMeasurement = await _bodyMeasurementRepository.GetQueryable()
                .AnyAsync(bm => bm.FitnessProfileId == fitnessProfile.Id, cancellationToken);

                if (!hasMeasurement)
                {

                    var bodyMeasurement = new BodyMeasurement
                    {
                        FitnessProfileId = fitnessProfile.Id,
                        HeightCm = request.HeightCm,
                        WeightKg = request.WeightKg,
                        RecordedAt = now,
                    };

                    _bodyMeasurementRepository.Add(bodyMeasurement);
                }


                fitnessProfile.IsOnboardingComplete = true;
            }, cancellationToken);
        }
    }
}
