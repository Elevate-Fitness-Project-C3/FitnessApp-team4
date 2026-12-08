using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Domain.Services;

public static class FitnessEnergyCalculator
{
    public static decimal CalculateBmr(
        Gender gender,
        decimal weightKg,
        decimal heightCm,
        int age)
    {

        if (!Enum.IsDefined(gender))
            throw new ArgumentOutOfRangeException(nameof(gender));

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightKg);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(heightCm);


        if (age < 18 || age > 100)
            throw new ArgumentOutOfRangeException(nameof(age));

        var bmr = 10m * weightKg + 6.25m * heightCm - 5m * age;


        return gender switch
        {
            Gender.Male => bmr + 5m,
            Gender.Female => bmr - 161m,
            _ => throw new ArgumentOutOfRangeException(nameof(gender), gender, "Unsupported gender for BMR calculation.")
        };
    }

    public static decimal GetActivityFactor(
        PhysicalActivityLevel activityLevel)
    {
        return activityLevel switch
        {
            PhysicalActivityLevel.Sedentary => 1.20m,
            PhysicalActivityLevel.LightlyActive => 1.375m,
            PhysicalActivityLevel.ModeratelyActive => 1.55m,
            PhysicalActivityLevel.VeryActive => 1.725m,
            PhysicalActivityLevel.ExtraActive => 1.90m,
            _ => throw new ArgumentOutOfRangeException(nameof(activityLevel), activityLevel, "Unsupported activity level for activity factor")
        };
    }

    public static decimal CalculateTdee(
        decimal bmr,
        PhysicalActivityLevel activityLevel)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bmr);

        return bmr * GetActivityFactor(activityLevel);
    }
}
