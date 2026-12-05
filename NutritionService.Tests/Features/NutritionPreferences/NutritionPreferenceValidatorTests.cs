using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.NutritionPreferences.Validation;
using Xunit;

namespace NutritionService.Tests.Features.NutritionPreferences;

public sealed class NutritionPreferenceValidatorTests
{
    private readonly NutritionPreferenceValidator _validator = new();

    [Fact]
    public void Validate_ValidPreference_Passes()
    {
        var preference = new NutritionPreference
        {
            UserId = "user-123",
            Goal = NutritionGoal.Maintain
        };

        var result = _validator.Validate(preference);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_BlankUserId_Fails(string invalidUserId)
    {
        var preference = new NutritionPreference
        {
            UserId = invalidUserId,
            Goal = NutritionGoal.GradualLoss
        };

        var result = _validator.Validate(preference);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(NutritionPreference.UserId));
    }

    [Fact]
    public void Validate_UserIdExceedingMaxLength_Fails()
    {
        var preference = new NutritionPreference
        {
            UserId = new string('u', NutritionPreferenceValidator.MaxUserIdLength + 1),
            Goal = NutritionGoal.GradualGain
        };

        var result = _validator.Validate(preference);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(NutritionPreference.UserId));
    }

    [Theory]
    [InlineData((NutritionGoal)0)]
    [InlineData((NutritionGoal)99)]
    public void Validate_UnsupportedGoal_Fails(NutritionGoal invalidGoal)
    {
        var preference = new NutritionPreference
        {
            UserId = "user-123",
            Goal = invalidGoal
        };

        var result = _validator.Validate(preference);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(NutritionPreference.Goal));
    }
}
