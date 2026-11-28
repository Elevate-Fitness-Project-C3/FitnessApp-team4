using FluentValidation;

namespace FitnessProfileService.Features.Onboarding.CompleteFitnessOnboarding
{
    public sealed class CompleteFitnessOnboardingCommandValidator : AbstractValidator<CompleteFitnessOnboardingCommand>
    {

        public CompleteFitnessOnboardingCommandValidator()
        {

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
                .WithMessage("Date of birth must be in the past and age must be between 13 and 100 years.");
                
            RuleFor(x => x.Gender)
                .IsInEnum();

            RuleFor(x => x.HeightCm)
                .InclusiveBetween(50m, 250m)
                .WithMessage("Height must be between 50 and 250 cm.");

            RuleFor(x => x.WeightKg)
                .InclusiveBetween(20m, 300m)
                .WithMessage("Weight must be between 20 and 300 kg.");

            RuleFor(x => x.FitnessGoal)
                .IsInEnum();

            RuleFor(x => x.PhysicalActivityLevel)
                .IsInEnum();
        }

        private static int CalculateAge(DateOnly dateOfBirth, DateOnly today)
        {
            var age = today.Year - dateOfBirth.Year;

            if (dateOfBirth > today.AddYears(-age))
                age--;

            return age;
        }

    }
}
