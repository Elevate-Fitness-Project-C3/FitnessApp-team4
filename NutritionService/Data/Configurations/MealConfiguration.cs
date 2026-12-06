using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionService.Entities;

namespace NutritionService.Data.Configurations;

public sealed class MealConfiguration : IEntityTypeConfiguration<Meal>
{
    public void Configure(EntityTypeBuilder<Meal> builder)
    {
        builder.ToTable("Meals", table =>
        {
            table.HasCheckConstraint("CK_Meals_Calories_NonNegative", "[Calories] >= 0");
            table.HasCheckConstraint("CK_Meals_ProteinGrams_NonNegative", "[ProteinGrams] >= 0");
        });

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedNever();

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(m => m.Name)
            .IsUnique()
            .HasDatabaseName("IX_Meals_Name");

        builder.Property(m => m.MealType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(m => m.Calories)
            .IsRequired();

        builder.Property(m => m.ProteinGrams)
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(m => m.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(m => new { m.IsActive, m.MealType })
            .HasDatabaseName("IX_Meals_IsActive_MealType");

        builder.Property(m => m.CreatedAtUtc)
            .IsRequired();

        builder.Property(m => m.UpdatedAtUtc)
            .IsRequired();

        builder.HasData(MealSeedData.Meals);
    }
}
