using FluentValidation;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutExercisePerformance;

public class CreateWorkoutExercisePerformanceCommandValidator
    : AbstractValidator<CreateWorkoutExercisePerformanceCommand>
{
    public CreateWorkoutExercisePerformanceCommandValidator()
    {
        RuleFor(x => x.SessionId)
            .NotEmpty()
            .WithMessage("SessionId is required.");

        RuleFor(x => x.WorkoutExerciseId)
            .NotEmpty()
            .WithMessage("WorkoutExerciseId is required.");

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid performance status.");

        RuleFor(x => x.CompletedSets)
            .GreaterThan(0)
            .When(x => x.CompletedSets.HasValue);

        RuleFor(x => x.Reps)
            .GreaterThan(0)
            .When(x => x.Reps.HasValue);

        RuleFor(x => x.DurationSeconds)
            .GreaterThan(0)
            .When(x => x.DurationSeconds.HasValue);

        RuleFor(x => x.WeightKg)
            .GreaterThan(0)
            .When(x => x.WeightKg.HasValue);

        RuleFor(x => x.DistanceMeters)
            .GreaterThan(0)
            .When(x => x.DistanceMeters.HasValue);

        When(x => x.Status == WorkoutExercisePerformanceStatus.Skipped, () =>
        {
            RuleFor(x => x)
                .Must(x =>
                    x.CompletedSets is null &&
                    x.Reps is null &&
                    x.DurationSeconds is null &&
                    x.WeightKg is null &&
                    x.DistanceMeters is null)
                .WithMessage("Skipped exercises cannot have performance metrics.");
        });
    }
}