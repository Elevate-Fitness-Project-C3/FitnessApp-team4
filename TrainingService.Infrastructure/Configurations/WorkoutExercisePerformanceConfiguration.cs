using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Domain.WorkoutSessions;

namespace TrainingService.Infrastructure.Configurations;

public class WorkoutExercisePerformanceConfiguration
    : IEntityTypeConfiguration<WorkoutExercisePerformance>
{
    public void Configure(EntityTypeBuilder<WorkoutExercisePerformance> builder)
    {
        builder.ToTable("WorkoutExercisePerformances");

        builder.HasKey(wep => wep.Id);

        builder.Property(wep => wep.WorkoutSessionId)
            .IsRequired();

        builder.Property(wep => wep.WorkoutExerciseId)
            .IsRequired();

        builder.Property(wep => wep.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(wep => wep.CompletedSets);

        builder.Property(wep => wep.Reps);

        builder.Property(wep => wep.DurationSeconds);

        builder.Property(wep => wep.WeightKg)
            .HasPrecision(8, 2);
        
        builder.Property(wep => wep.DistanceMeters)
            .HasPrecision(10, 2);

        builder.Property(wep => wep.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(wep => wep.UpdatedAt)
            .HasColumnType("datetime2");

        builder.Property(wep => wep.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(wep => wep.DeletedAt)
            .HasColumnType("datetime2");

        builder.HasOne(wep => wep.WorkoutSession)
            .WithMany(ws => ws.ExercisePerformances)
            .HasForeignKey(wep => wep.WorkoutSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(wep => wep.WorkoutExercise)
            .WithMany()
            .HasForeignKey(wep => wep.WorkoutExerciseId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(wep => wep.WorkoutExercise)
            .WithMany(we => we.Performances)
            .HasForeignKey(wep => wep.WorkoutExerciseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(wep => new
            {
                wep.WorkoutSessionId,
                wep.WorkoutExerciseId
            })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}