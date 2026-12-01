using MediatR;
using TrainingService.Api.Common;
using TrainingService.Api.Common.Mapping;
using TrainingService.Application.UserTrainingProgram.Orchestrators.GetActiveProgramSchedule;

namespace TrainingService.Api.Endpoints;

public static class UserTrainingProgramEndpoints
{
    public static IEndpointRouteBuilder MapUserTrainingProgramEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/user-training-programs")
            .WithTags("UserTrainingPrograms")
            .RequireAuthorization();

        group.MapGet("/active/schedule", async (
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetActiveProgramScheduleOrchestrator(), cancellationToken);
            return result.ToApiResponse();
        })
        .WithName("GetActiveProgramSchedule")
        .Produces<ApiResponse<ActiveProgramScheduleDto>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<ActiveProgramScheduleDto>>(StatusCodes.Status401Unauthorized)
        .Produces<ApiResponse<ActiveProgramScheduleDto>>(StatusCodes.Status404NotFound);

        return app;
    }
}
