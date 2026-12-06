using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionService.Entities;

namespace NutritionService.Data.Configurations;

public sealed class NutritionPreferenceConfiguration : IEntityTypeConfiguration<NutritionPreference>
{
    public void Configure(EntityTypeBuilder<NutritionPreference> builder)
    {
        builder.ToTable("NutritionPreferences");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.HasIndex(p => p.UserId)
            .IsUnique()
            .HasDatabaseName("IX_NutritionPreferences_UserId");

        builder.Property(p => p.Goal)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(p => p.CreatedAtUtc)
            .IsRequired();

        builder.Property(p => p.UpdatedAtUtc)
            .IsRequired();
    }
}
