using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.BodyMeasurements.GetLatestMeasurement;

public sealed class GetLatestMeasurementQueryHandler : IRequestHandler<GetLatestMeasurementQuery, BodyMeasurementDto?>
{
    private readonly IGenericRepository<BodyMeasurement> _bodyMeasurementRepository;

    private readonly ICurrentUserService _currentUserService;

    public GetLatestMeasurementQueryHandler(IGenericRepository<BodyMeasurement> bodyMeasurementRepository,
        ICurrentUserService currentUserService)
    {
        _bodyMeasurementRepository = bodyMeasurementRepository;
        _currentUserService = currentUserService;
    }

    public async Task<BodyMeasurementDto?> Handle(GetLatestMeasurementQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        return await _bodyMeasurementRepository.GetQueryable()
            .Where(bm => bm.FitnessProfile.UserId == userId)
            .OrderByDescending(bm => bm.RecordedAt)
            .ThenByDescending(bm => bm.Id)
            .Select(bm => new BodyMeasurementDto(
                bm.Id,
                bm.HeightCm,
                bm.WeightKg,
                bm.RecordedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
