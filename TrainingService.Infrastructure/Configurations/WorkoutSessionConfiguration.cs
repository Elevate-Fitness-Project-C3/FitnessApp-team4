using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Domain.WorkoutSessions;

namespace TrainingService.Infrastructure.Configurations;

public class WorkoutSessionConfiguration
    : IEntityTypeConfiguration<WorkoutSession>
{
    public void Configure(EntityTypeBuilder<WorkoutSession> builder)
    {
        builder.ToTable("WorkoutSessions");

        builder.HasKey(ws => ws.Id);

        builder.Property(ws => ws.UserTrainingProgramId)
            .IsRequired();

        builder.Property(ws => ws.ProgramWorkoutId)
            .IsRequired();

        builder.Property(ws => ws.StartedAt)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(ws => ws.FinishedAt)
            .HasColumnType("datetime2");

        builder.Property(ws => ws.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(ws => ws.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(ws => ws.UpdatedAt)
            .HasColumnType("datetime2");

        builder.Property(ws => ws.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(ws => ws.DeletedAt)
            .HasColumnType("datetime2");

        builder.HasOne(ws => ws.UserTrainingProgram)
            .WithMany()
            .HasForeignKey(ws => ws.UserTrainingProgramId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ws => ws.ProgramWorkout)
            .WithMany()
            .HasForeignKey(ws => ws.ProgramWorkoutId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ws => new
        {
            ws.UserTrainingProgramId,
            ws.ProgramWorkoutId
        });

        builder.HasIndex(ws => ws.UserTrainingProgramId)
            .IsUnique()
            .HasFilter("[Status] = 0 AND [IsDeleted] = 0")
            .HasDatabaseName("UX_WorkoutSessions_Active_UserTrainingProgram");
    }
}