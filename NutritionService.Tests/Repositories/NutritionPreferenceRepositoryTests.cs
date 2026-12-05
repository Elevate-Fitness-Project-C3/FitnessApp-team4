using Microsoft.EntityFrameworkCore;
using NutritionService.Data;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Repositories;
using Xunit;

namespace NutritionService.Tests.Repositories;

public sealed class NutritionPreferenceRepositoryTests
{
    private static NutritionDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<NutritionDbContext>()
            .UseSqlServer("Server=localhost;Database=NutritionUnitTests;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        return new NutritionDbContext(options);
    }

    [Fact]
    public void Add_ValidPreference_AssignsIdAndTimestampsAndTracksAdded()
    {
        using var context = CreateContext();
        var repository = new NutritionPreferenceRepository(context);

        var preference = new NutritionPreference
        {
            Id = Guid.Empty,
            UserId = "user-42",
            Goal = NutritionGoal.GradualGain
        };

        repository.Add(preference);

        Assert.NotEqual(Guid.Empty, preference.Id);
        Assert.NotEqual(default, preference.CreatedAtUtc);
        Assert.Equal(preference.CreatedAtUtc, preference.UpdatedAtUtc);
        Assert.Equal(EntityState.Added, context.Entry(preference).State);
    }

    [Fact]
    public void Update_ValidPreference_UpdatesTimestampAndTracksModified()
    {
        using var context = CreateContext();
        var repository = new NutritionPreferenceRepository(context);
        var createdAt = new DateTime(2026, 12, 4, 8, 0, 0, DateTimeKind.Utc);

        var preference = new NutritionPreference
        {
            Id = Guid.NewGuid(),
            UserId = "user-42",
            Goal = NutritionGoal.Maintain,
            CreatedAtUtc = createdAt,
            UpdatedAtUtc = createdAt
        };

        repository.Update(preference);

        Assert.Equal(createdAt, preference.CreatedAtUtc);
        Assert.True(preference.UpdatedAtUtc > createdAt);
        Assert.Equal(EntityState.Modified, context.Entry(preference).State);
    }

    [Fact]
    public void WriteMethods_NullEntity_ThrowsArgumentNullException()
    {
        using var context = CreateContext();
        var repository = new NutritionPreferenceRepository(context);

        Assert.Throws<ArgumentNullException>(() => repository.Add(null!));
        Assert.Throws<ArgumentNullException>(() => repository.Update(null!));
    }
}
