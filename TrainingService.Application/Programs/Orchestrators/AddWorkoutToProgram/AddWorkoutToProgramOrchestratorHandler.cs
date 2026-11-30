using Ardalis.Result;
using MediatR;
using TrainingService.Application.Programs.Commands.AddWorkoutToProgram;
using TrainingService.Application.Workouts.Queries.GetById;
using GetProgramEntityByIdQuery = TrainingService.Application.UserTrainingProgram.Queries.GetProgramById.GetProgramByIdQuery;

namespace TrainingService.Application.Programs.Orchestrators.AddWorkoutToProgram;

public sealed class AddWorkoutToProgramOrchestratorHandler
    : IRequestHandler<AddWorkoutToProgramOrchestrator, Result<Guid>>
{
    private readonly IMediator _mediator;

    public AddWorkoutToProgramOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<Result<Guid>> Handle(
        AddWorkoutToProgramOrchestrator request,
        CancellationToken cancellationToken)
    {
        var program = await _mediator.Send(
            new GetProgramEntityByIdQuery(request.ProgramId),
            cancellationToken);

        if (program is null || program.IsDeleted)
        {
            return Result<Guid>.NotFound($"Program with id '{request.ProgramId}' was not found.");
        }

        var workoutResult = await _mediator.Send(
            new GetWorkoutByIdQuery(request.WorkoutId),
            cancellationToken);

        if (!workoutResult.IsSuccess)
        {
            return Result<Guid>.NotFound($"Workout with id '{request.WorkoutId}' was not found.");
        }

        var validationErrors = new List<ValidationError>();

        if (request.WeekNumber < 1 || request.WeekNumber > program.DurationWeeks)
        {
            validationErrors.Add(new ValidationError(
                nameof(request.WeekNumber),
                $"Week number must be between 1 and {program.DurationWeeks}."));
        }

        if (request.DayNumber < 1 || request.DayNumber > program.DaysPerWeek)
        {
            validationErrors.Add(new ValidationError(
                nameof(request.DayNumber),
                $"Day number must be between 1 and {program.DaysPerWeek}."));
        }

        if (validationErrors.Count > 0)
        {
            return Result<Guid>.Invalid(validationErrors);
        }

        var command = new AddWorkoutToProgramCommand(
            request.ProgramId,
            request.WorkoutId,
            request.WeekNumber,
            request.DayNumber);

        return await _mediator.Send(command, cancellationToken);
    }
}
