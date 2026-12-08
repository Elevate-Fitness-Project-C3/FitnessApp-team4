using Ardalis.Result;
using MediatR;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.UserTrainingProgram.Queries.GetProgramById;
using TrainingService.Application.UserTrainingProgram.Queries.GetActiveUserTrainingProgram;
using TrainingService.Application.UserTrainingProgram.Commands.CreateUserTrainingProgram;
using TrainingService.Application.UserTrainingProgram.Commands.StopUserTrainingProgram;
using TrainingService.Domain.Programs.Enums;

namespace TrainingService.Application.UserTrainingProgram.Orchestrators.StartUserTrainingProgram;

public class StartUserTrainingProgramOrchestratorHandler(
    IMediator mediator, IUnitOfWork unitOfWork, ICurrentUser currentUser, IProgramLifecycleLock lifecycleLock)
    : IRequestHandler<StartUserTrainingProgramOrchestrator, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(StartUserTrainingProgramOrchestrator request, CancellationToken cancellationToken)
    {
        Result<Guid> result = Result<Guid>.Conflict("Another training lifecycle operation is in progress.");
        await unitOfWork.ExecuteAsync(async ct =>
        {
            if (!await lifecycleLock.TryAcquireAsync(currentUser.UserId, ct))
                return;

            var active = await mediator.Send(new GetActiveUserTrainingProgramQuery(), ct);
            if (active is not null && active.ProgramId == request.ProgramId)
            {
                result = Result<Guid>.Success(active.Id);
                return;
            }

            var program = await mediator.Send(new GetProgramByIdQuery(request.ProgramId), ct);
            if (program is null || program.IsDeleted)
            {
                result = Result<Guid>.NotFound("Program not found.");
                return;
            }

            if (program.Status != ProgramStatus.Published)
            {
                result = Result<Guid>.Conflict("Only published programs can be started.");
                return;
            }

            if (program.AccessTier == AccessTier.Premium)
            {
                result = Result<Guid>.Forbidden("Premium programs are not available in the current version.");
                return;
            }

            if (active is not null)
            {
                var stopped = await mediator.Send(new StopUserTrainingProgramCommand(), ct);
                if (!stopped.IsSuccess)
                {
                    result = Result<Guid>.Conflict(stopped.Errors.FirstOrDefault() ?? "The active program could not be stopped.");
                    return;
                }
            }

            result = await mediator.Send(new CreateUserTrainingProgramCommand(request.ProgramId), ct);
            if (!result.IsSuccess)
                throw new InvalidOperationException("Unable to create a new training program attempt.");
        }, cancellationToken);

        return result;
    }
}
