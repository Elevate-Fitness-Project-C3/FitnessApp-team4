using FluentValidation;

namespace FitnessProfileService.Features.BodyMeasurements.AddBodyMeasurement;

public sealed class AddBodyMeasurementCommandValidator : AbstractValidator<AddBodyMeasurementCommand>
{

    public AddBodyMeasurementCommandValidator()
    {
        RuleFor(x => x.HeightCm)
            .InclusiveBetween(50m, 250m)
            .WithMessage("Height must be between 50 and 250 cm.");

        RuleFor(x => x.WeightKg)
            .InclusiveBetween(20m, 300m)
            .WithMessage("Weight must be between 20 and 300 kg.");

    }

}
