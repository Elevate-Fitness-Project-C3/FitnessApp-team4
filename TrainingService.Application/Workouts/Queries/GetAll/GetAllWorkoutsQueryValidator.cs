using FluentValidation;

namespace TrainingService.Application.Workouts.Queries.GetAll;

public sealed class GetAllWorkoutsQueryValidator
    : AbstractValidator<GetAllWorkoutsQuery>
{
    public GetAllWorkoutsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page must be greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100.");
    }
}