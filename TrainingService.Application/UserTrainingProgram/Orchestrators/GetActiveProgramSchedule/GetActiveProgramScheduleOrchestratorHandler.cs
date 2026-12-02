using Ardalis.Result;
using MediatR;
using TrainingService.Application.Programs.Dtos;
using TrainingService.Application.ProgramWorkouts.Queries.GetProgramWorkoutsByProgramId;
using TrainingService.Application.UserTrainingProgram.Queries.GetActiveUserTrainingProgram;
using TrainingService.Application.WorkoutSessions.Queries.GetByUserTrainingProgramId;
using TrainingService.Domain.WorkoutSessions.Enums;
using GetProgramEntityByIdQuery = TrainingService.Application.UserTrainingProgram.Queries.GetProgramById.GetProgramByIdQuery;

namespace TrainingService.Application.UserTrainingProgram.Orchestrators.GetActiveProgramSchedule;

public sealed class GetActiveProgramScheduleOrchestratorHandler
    : IRequestHandler<GetActiveProgramScheduleOrchestrator, Result<ActiveProgramScheduleDto>>
{
    private readonly IMediator _mediator;

    public GetActiveProgramScheduleOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<Result<ActiveProgramScheduleDto>> Handle(
        GetActiveProgramScheduleOrchestrator request,
        CancellationToken cancellationToken)
    {
        var activeProgram = await _mediator.Send(
            new GetActiveUserTrainingProgramQuery(),
            cancellationToken);

        if (activeProgram is null)
        {
            return Result<ActiveProgramScheduleDto>.NotFound("No active training program found.");
        }

        var program = await _mediator.Send(
            new GetProgramEntityByIdQuery(activeProgram.ProgramId),
            cancellationToken);

        if (program is null || program.IsDeleted)
        {
            return Result<ActiveProgramScheduleDto>.NotFound("Active training program details were not found.");
        }

        var scheduledSlots = await _mediator.Send(
            new GetProgramWorkoutsByProgramIdQuery(activeProgram.ProgramId),
            cancellationToken);

        var sessions = await _mediator.Send(
            new GetWorkoutSessionsByUserTrainingProgramIdQuery(activeProgram.Id),
            cancellationToken);

        var schedule = BuildSchedule(
            activeProgram.Id,
            activeProgram.ProgramId,
            program.Description,
            program.DurationWeeks,
            program.DaysPerWeek,
            scheduledSlots,
            sessions);

        return Result<ActiveProgramScheduleDto>.Success(schedule);
    }

    public static ActiveProgramScheduleDto BuildSchedule(
        Guid userTrainingProgramId,
        Guid programId,
        string programDescription,
        int durationWeeks,
        int daysPerWeek,
        IReadOnlyList<ProgramWorkoutDto> scheduledSlots,
        IReadOnlyList<WorkoutSessionSlotSummaryDto> sessions)
    {
        var orderedSlots = scheduledSlots
            .OrderBy(slot => slot.WeekNumber)
            .ThenBy(slot => slot.DayNumber)
            .ToList();

        var sessionsBySlot = sessions
            .GroupBy(session => session.ProgramWorkoutId)
            .ToDictionary(group => group.Key, group => group.ToList());


        var completedSlotIds = orderedSlots
            .Where(slot =>
                sessionsBySlot.TryGetValue(slot.Id, out var slotSessions) &&
                slotSessions.Any(session => session.Status == WorkoutSessionStatus.Completed))
            .Select(slot => slot.Id)
            .ToHashSet();

        var firstIncompleteSlot = orderedSlots
            .FirstOrDefault(slot => !completedSlotIds.Contains(slot.Id));

        var suggestedNextWorkout = firstIncompleteSlot is null
            ? null
            : new SuggestedWorkoutSlotDto(
                firstIncompleteSlot.Id,
                firstIncompleteSlot.WorkoutId,
                firstIncompleteSlot.Title,
                firstIncompleteSlot.Difficulty,
                firstIncompleteSlot.EstimatedDuration,
                firstIncompleteSlot.WeekNumber,
                firstIncompleteSlot.DayNumber);

        var daySlots = orderedSlots
            .Select(slot =>
            {
                sessionsBySlot.TryGetValue(slot.Id, out var slotSessions);

                var completedSessions = slotSessions?
                    .Where(session => session.Status == WorkoutSessionStatus.Completed)
                    .ToList() ?? [];

                var inProgressSession = slotSessions?
                    .FirstOrDefault(session => session.Status == WorkoutSessionStatus.InProgress);

                var lastCompletedAt = completedSessions.Count == 0
                    ? (DateTime?)null
                    : completedSessions.Max(session => session.FinishedAt ?? session.StartedAt);

                var isCompleted = completedSlotIds.Contains(slot.Id);

                return new ProgramDaySlotDto(
                    ProgramWorkoutId: slot.Id,
                    WorkoutId: slot.WorkoutId,
                    WorkoutTitle: slot.Title,
                    Difficulty: slot.Difficulty,
                    EstimatedDuration: slot.EstimatedDuration,
                    WeekNumber: slot.WeekNumber,
                    DayNumber: slot.DayNumber,
                    IsCompleted: isCompleted,
                    IsInProgress: inProgressSession is not null,
                    ActiveWorkoutSessionId: inProgressSession?.Id,
                    CompletedSessionsCount: completedSessions.Count,
                    LastCompletedAt: lastCompletedAt,
                    IsSuggestedNext: firstIncompleteSlot is not null && slot.Id == firstIncompleteSlot.Id,
                    IsUnlocked: true);
            })
            .ToList();

        var weeks = daySlots
            .GroupBy(slot => slot.WeekNumber)
            .OrderBy(group => group.Key)
            .Select(group =>
            {
                var orderedDays = group
                    .OrderBy(day => day.DayNumber)
                    .ToList();

                return new ProgramWeekScheduleDto(
                    WeekNumber: group.Key,
                    TotalSlots: orderedDays.Count,
                    CompletedSlots: orderedDays.Count(day => day.IsCompleted),
                    Days: orderedDays);
            })
            .ToList();

        var totalSlots = orderedSlots.Count;
        var completedSlots = completedSlotIds.Count;
        var completionPercentage = totalSlots == 0
            ? 0m
            : Math.Round((decimal)completedSlots / totalSlots * 100m, 2, MidpointRounding.AwayFromZero);

        return new ActiveProgramScheduleDto(
            UserTrainingProgramId: userTrainingProgramId,
            ProgramId: programId,
            ProgramDescription: programDescription,
            DurationWeeks: durationWeeks,
            DaysPerWeek: daysPerWeek,
            TotalSlots: totalSlots,
            CompletedSlots: completedSlots,
            CompletionPercentage: completionPercentage,
            SuggestedNextWorkout: suggestedNextWorkout,
            Weeks: weeks);
    }
}
