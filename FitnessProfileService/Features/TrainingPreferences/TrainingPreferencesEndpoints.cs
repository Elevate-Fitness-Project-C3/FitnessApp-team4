using FitnessProfileService.Features.TrainingPreferences.UpdateTrainingPreferences;
using MediatR;

namespace FitnessProfileService.Features.TrainingPreferences;

public static class TrainingPreferencesEndpoints
{
    public static IEndpointRouteBuilder MapTrainingPreferencesEndpoints(
        this IEndpointRouteBuilder app)
    {

        var group = app.MapGroup("/api/fitness-profile")
            .RequireAuthorization();



        group.MapPut("/training-preferences", async (
            UpdateTrainingPreferencesRequestModel request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {

            var command = new UpdateTrainingPreferencesCommand(
                request.TrainingExperienceLevel,
                request.AvailableDaysPerWeek);


            await sender.Send(command, cancellationToken);


            return Results.NoContent();

        })
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);


        return group;
    }
}

