using TrainingService.Domain.Workouts.Enums;

namespace TrainingService.Application.UserTrainingProgram.Orchestrators.GetActiveProgramSchedule;

public sealed record SuggestedWorkoutSlotDto(
    Guid ProgramWorkoutId,
    Guid WorkoutId,
    string WorkoutTitle,
    WorkoutDifficulty Difficulty,
    int EstimatedDuration,
    int WeekNumber,
    int DayNumber
);

public sealed record ProgramDaySlotDto(
    Guid ProgramWorkoutId,
    Guid WorkoutId,
    string WorkoutTitle,
    WorkoutDifficulty Difficulty,
    int EstimatedDuration,
    int WeekNumber,
    int DayNumber,
    bool IsCompleted,
    bool IsInProgress,
    Guid? ActiveWorkoutSessionId,
    int CompletedSessionsCount,
    DateTime? LastCompletedAt,
    bool IsSuggestedNext,
    bool IsUnlocked
);

public sealed record ProgramWeekScheduleDto(
    int WeekNumber,
    int TotalSlots,
    int CompletedSlots,
    IReadOnlyList<ProgramDaySlotDto> Days
);

public sealed record ActiveProgramScheduleDto(
    Guid UserTrainingProgramId,
    Guid ProgramId,
    string ProgramDescription,
    int DurationWeeks,
    int DaysPerWeek,
    int TotalSlots,
    int CompletedSlots,
    decimal CompletionPercentage,
    SuggestedWorkoutSlotDto? SuggestedNextWorkout,
    IReadOnlyList<ProgramWeekScheduleDto> Weeks
);
