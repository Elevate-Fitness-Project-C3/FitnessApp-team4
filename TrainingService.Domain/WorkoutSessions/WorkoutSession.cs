using TrainingService.Domain.Common;
using TrainingService.Domain.Programs;
using TrainingService.Domain.UserTrainingPrograms;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Domain.WorkoutSessions;

public class WorkoutSession : BaseEntity
{
    public Guid UserTrainingProgramId { get; set; }

    public UserTrainingProgram UserTrainingProgram { get; set; } = null!;

    public Guid ProgramWorkoutId { get; set; }

    public ProgramWorkout ProgramWorkout { get; set; } = null!;

    public DateTime StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public WorkoutSessionStatus Status { get; set; }

    public ICollection<WorkoutExercisePerformance> ExercisePerformances
    { get; set; } = new List<WorkoutExercisePerformance>();

}