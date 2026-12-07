using FluentValidation;

namespace FitnessProfileService.Features.Profile.UpdateMyProfile;

public sealed class UpdateMyProfileCommandValidator : AbstractValidator<UpdateMyProfileCommand>
{
    public UpdateMyProfileCommandValidator()
    {
        RuleFor(x => x.Gender)
            .IsInEnum()
            .WithMessage("Invalid gender.");

        RuleFor(x => x.DateOfBirth)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(dateOfBirth =>
            {
                var today = DateOnly.FromDateTime(DateTime.UtcNow);

                if (dateOfBirth >= today)
                    return false;

                var age = CalculateAge(dateOfBirth, today);

                return age >= 13 && age <= 100;
            })
            .WithMessage(
                "Date of birth must be in the past and age must be between 13 and 100 years.");

        RuleFor(x => x.FitnessGoal)
            .IsInEnum()
            .WithMessage("Invalid fitness goal.");

        RuleFor(x => x.PhysicalActivityLevel)
            .IsInEnum()
            .WithMessage("Invalid physical activity level.");
    }

    private static int CalculateAge(DateOnly dateOfBirth, DateOnly today)
    {
        var age = today.Year - dateOfBirth.Year;

        if (dateOfBirth > today.AddYears(-age))
            age--;

        return age;
    }
}
