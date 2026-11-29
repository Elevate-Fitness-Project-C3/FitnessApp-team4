using FitnessProfileService.Features.Onboarding.CompleteFitnessOnboarding;
using FitnessProfileService.Features.Onboarding.GetOnboardingStatus;
using MediatR;

namespace FitnessProfileService.Features.Onboarding
{
    public static class OnboardingEndpoints
    {
        public static IEndpointRouteBuilder MapOnboardingEndpoints(
            this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/fitness-profile")
                .RequireAuthorization();


            group.MapPost("/onboarding", async (
                CompleteFitnessOnboardingRequestModel request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {

                var command = new CompleteFitnessOnboardingCommand(
                    request.DateOfBirth,
                    request.Gender,
                    request.HeightCm,
                    request.WeightKg,
                    request.FitnessGoal,
                    request.PhysicalActivityLevel
                    );

                await sender.Send(command, cancellationToken);

                return Results.NoContent();
            })
                .Produces(StatusCodes.Status204NoContent);



            group.MapGet("/onboarding-status", async (
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var query = new GetOnboardingStatusQuery();

                var result = await sender.Send(query, cancellationToken);

                return Results.Ok(result);

            })
                .Produces<OnboardingStatusDto>(StatusCodes.Status200OK);

            return group;
        }
    }
}
