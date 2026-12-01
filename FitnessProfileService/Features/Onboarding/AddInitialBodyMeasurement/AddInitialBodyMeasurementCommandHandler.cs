using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;

namespace FitnessProfileService.Features.Onboarding.AddInitialBodyMeasurement
{
    public sealed class AddInitialBodyMeasurementCommandHandler
        : IRequestHandler<AddInitialBodyMeasurementCommand, Guid>
    {

        private readonly IGenericRepository<BodyMeasurement> _bodyMeasurementRepository;

        public AddInitialBodyMeasurementCommandHandler(IGenericRepository<BodyMeasurement> bodyMeasurementRepository)
        {
            _bodyMeasurementRepository = bodyMeasurementRepository;
        }

        public Task<Guid> Handle(AddInitialBodyMeasurementCommand request, CancellationToken cancellationToken)
        {

            var measurement = new BodyMeasurement
            {
                FitnessProfileId = request.FitnessProfileId,
                HeightCm = request.HeightCm,
                WeightKg = request.WeightKg,
                RecordedAt = DateTimeOffset.UtcNow
            };

            _bodyMeasurementRepository.Add(measurement);

            return Task.FromResult(measurement.Id);

        }
    }
}
