using FitnessProfileService.Features.Recommendations.GetRecommendationInputs;
using MediatR;

namespace FitnessProfileService.Features.Recommendations;

public static class RecommendationEndpoints
{
    public static IEndpointRouteBuilder MapRecommendationEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/fitness-profile")
            .RequireAuthorization();

        group.MapGet("/recommendation-inputs", async (
            ISender sender,
            CancellationToken cancellationToken) =>
        {

            var query = new GetRecommendationInputsQuery();

            var result = await sender.Send(query, cancellationToken);

            return Results.Ok(result);
        })
            .Produces<RecommendationInputsDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        return group;
    }
}
