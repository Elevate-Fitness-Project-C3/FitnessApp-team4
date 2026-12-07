using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.BodyMeasurements.GetMyMeasurements;

public sealed class GetMyMeasurementsQueryHandler : IRequestHandler<GetMyMeasurementsQuery, IReadOnlyList<BodyMeasurementDto>>
{
    private readonly IGenericRepository<BodyMeasurement> _bodyMeasurementRepository;

    private readonly ICurrentUserService _currentUserService;

    public GetMyMeasurementsQueryHandler(
        IGenericRepository<BodyMeasurement> bodyMeasurementRepository,
        ICurrentUserService currentUserService)
    {
        _bodyMeasurementRepository = bodyMeasurementRepository;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<BodyMeasurementDto>> Handle(GetMyMeasurementsQuery request, CancellationToken cancellationToken)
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
            .ToListAsync(cancellationToken);
    }
}
