using FitnessProfileService.Features.BodyMeasurements.AddBodyMeasurement;
using FitnessProfileService.Features.BodyMeasurements.GetBodyMetricsAssessment;
using FitnessProfileService.Features.BodyMeasurements.GetLatestMeasurement;
using FitnessProfileService.Features.BodyMeasurements.GetMyMeasurements;
using MediatR;

namespace FitnessProfileService.Features.BodyMeasurements;

public static class BodyMeasurementsEndpoints
{
    public static IEndpointRouteBuilder MapBodyMeasurementsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/fitness-profile")
             .RequireAuthorization();

        group.MapPost("/body-measurements", async (
            AddBodyMeasurementRequestModel request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var command = new AddBodyMeasurementCommand(
                request.HeightCm,
                request.WeightKg);

            var measurementId = await sender.Send(command, cancellationToken);

            return Results.Created(
                "/api/fitness-profile/body-measurements",
                measurementId);
        })
            .Produces<Guid>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);


        group.MapGet("/body-measurements", async (
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var measurements = await sender.Send(
                new GetMyMeasurementsQuery(),
                cancellationToken);

            return Results.Ok(measurements);
        })
            .Produces<IReadOnlyList<BodyMeasurementDto>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);


        group.MapGet("/body-measurements/latest", async (
            ISender sender,
            CancellationToken cancellationToken
            ) =>
        {
            var measurement = await sender.Send(
                new GetLatestMeasurementQuery(),
                cancellationToken);

            return measurement is null
            ? Results.NotFound()
            : Results.Ok(measurement);
        })
            .Produces<BodyMeasurementDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);


        group.MapGet("/body-measurements/assessment", async (
            ISender sender,
            CancellationToken cancellationToken) =>
        {

            var assessment = await sender.Send(
                new GetBodyMetricsAssessmentQuery(),
                cancellationToken);


            return Results.Ok(assessment);
        })
            .Produces<BodyMetricsAssessmentDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);


        return group;
    }
}
