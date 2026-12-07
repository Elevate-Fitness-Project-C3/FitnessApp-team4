using FitnessProfileService.Features.Profile.GetMyProfile;
using FitnessProfileService.Features.Profile.UpdateMyProfile;
using MediatR;

namespace FitnessProfileService.Features.Profile;

public static class ProfileEndpoints
{
    public static IEndpointRouteBuilder MapProfileEndpoints(
        this IEndpointRouteBuilder app)
    {

        var group = app.MapGroup("/api/fitness-profile")
            .RequireAuthorization();


        group.MapGet("/me", async (
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var profile = await sender.Send(
                new GetMyProfileQuery(),
                cancellationToken);

            return Results.Ok(profile);
        })
            .Produces<FitnessProfileDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);


        group.MapPut("/me", async (
            UpdateMyProfileRequestModel requestModel,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateMyProfileCommand(
                requestModel.Gender,
                requestModel.DateOfBirth,
                requestModel.FitnessGoal,
                requestModel.PhysicalActivityLevel);


            await sender.Send(command, cancellationToken);

            return Results.NoContent();
        })
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return group;
    }
}
