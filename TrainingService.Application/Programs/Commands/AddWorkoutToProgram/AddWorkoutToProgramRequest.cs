namespace TrainingService.Application.Programs.Commands.AddWorkoutToProgram;

public sealed record AddWorkoutToProgramRequest(
    Guid WorkoutId,
    int WeekNumber,
    int DayNumber
);
