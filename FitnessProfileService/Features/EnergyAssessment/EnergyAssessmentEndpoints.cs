using FitnessProfileService.Features.EnergyAssessment.GetMyEnergyAssessment;
using MediatR;

namespace FitnessProfileService.Features.EnergyAssessment;

public static class EnergyAssessmentEndpoints
{
    public static IEndpointRouteBuilder MapEnergyAssessmentEndpoints(
        this IEndpointRouteBuilder app)
    {

        var group = app.MapGroup("/api/fitness-profile")
            .RequireAuthorization();


        group.MapGet("/assessment/energy", async (
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var assessment = await sender.Send(
                new GetMyEnergyAssessmentQuery(),
                cancellationToken);

            return Results.Ok(assessment);
        })
            .WithName("GetMyEnergyAssessment")
            .Produces<EnergyAssessmentDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);


        group.MapGet("/assessment/tdee", async (
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var assessment = await sender.Send(
                new GetMyEnergyAssessmentQuery(),
                cancellationToken);

            var tdee = assessment.Tdee;

            var isAvailable = string.Equals(
                tdee.Status,
                "Available",
                StringComparison.Ordinal)
            && tdee.Value is > 0;

            var response = new FitnessProfileTdeeResponseDto(
                IsAvailable: isAvailable,
                IsOutdated: false,
                Tdee: isAvailable ? tdee.Value : null,
                CalculatedAtUtc: DateTime.UtcNow,
                UnavailableReason: tdee.UnavailableReason);

            return Results.Ok(response);
        })
            .WithName("GetFitnessProfileTdee")
            .Produces<FitnessProfileTdeeResponseDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
