using TrainingService.Domain.Common;
using TrainingService.Domain.Workouts;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Domain.WorkoutSessions;

public class WorkoutExercisePerformance : BaseEntity
{
    public Guid WorkoutSessionId { get; set; }

    public WorkoutSession WorkoutSession { get; set; } = null!;

    public Guid WorkoutExerciseId { get; set; }

    public WorkoutExercise WorkoutExercise { get; set; } = null!;

    public WorkoutExercisePerformanceStatus Status { get; set; }

    public int? CompletedSets { get; set; }

    public int? Reps { get; set; }

    public int? DurationSeconds { get; set; }

    public decimal? WeightKg { get; set; }
    
    public decimal? DistanceMeters { get; set; }
}