using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Common.Exceptions;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.BodyMeasurements.AddBodyMeasurement;

public sealed class AddBodyMeasurementCommandHandler : IRequestHandler<AddBodyMeasurementCommand, Guid>
{
    private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

    private readonly ICurrentUserService _currentUserService;

    private readonly IUnitOfWork _unitOfWork;

    public AddBodyMeasurementCommandHandler(
        IGenericRepository<FitnessProfile> fitnessProfileRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _fitnessProfileRepository = fitnessProfileRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(AddBodyMeasurementCommand request, CancellationToken cancellationToken)
    {

        var userId = _currentUserService.UserId;

        var fitnessProfile = await _fitnessProfileRepository.GetQueryable()
            .FirstOrDefaultAsync(fp => fp.UserId == userId,
            cancellationToken);

        if (fitnessProfile is null)
        {
            throw new NotFoundException($"Fitness profile not found for user with ID {userId}.");
        }

        if (!fitnessProfile.IsOnboardingComplete)
        {
            throw new ConflictException("Body measurements cannot be recorded before completing fitness onboarding.");
        }

        var measurement = new BodyMeasurement
        {
            Id = Guid.Empty,
            HeightCm = request.HeightCm,
            WeightKg = request.WeightKg,
            RecordedAt = DateTimeOffset.UtcNow
        };

        fitnessProfile.BodyMeasurements.Add(measurement);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return measurement.Id;
    }
}
