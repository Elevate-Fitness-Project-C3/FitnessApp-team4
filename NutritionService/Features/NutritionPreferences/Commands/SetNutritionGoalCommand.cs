using FluentValidation;
using MediatR;
using NutritionService.Common.CurrentUser;
using NutritionService.Common.Responses;
using NutritionService.Data.UnitOfWork;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.NutritionPreferences.Dtos;
using NutritionService.Repositories;

namespace NutritionService.Features.NutritionPreferences.Commands;

public sealed record SetNutritionGoalCommand(NutritionGoal Goal)
    : IRequest<RequestResponse<SetNutritionGoalResultDto>>;

public sealed class SetNutritionGoalCommandHandler(
    INutritionPreferenceRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IValidator<NutritionPreference> entityValidator)
    : IRequestHandler<SetNutritionGoalCommand, RequestResponse<SetNutritionGoalResultDto>>
{
    public async Task<RequestResponse<SetNutritionGoalResultDto>> Handle(
        SetNutritionGoalCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId.Trim();
        var utcNow = DateTime.UtcNow;

        var result = await unitOfWork.ExecuteAsync(async ct =>
        {
            var existing = await repository.GetTrackedByUserIdAsync(userId, ct);

            if (existing is null)
            {
                var created = new NutritionPreference
                {
                    UserId = userId,
                    Goal = request.Goal,
                    CreatedAtUtc = utcNow,
                    UpdatedAtUtc = utcNow
                };

                await entityValidator.ValidateAndThrowAsync(created, ct);
                repository.Add(created);

                return new SetNutritionGoalResultDto(created.Goal, created.UpdatedAtUtc, IsCreated: true);
            }

            existing.Goal = request.Goal;
            await entityValidator.ValidateAndThrowAsync(existing, ct);
            repository.Update(existing);

            return new SetNutritionGoalResultDto(existing.Goal, existing.UpdatedAtUtc, IsCreated: false);
        }, cancellationToken);

        var message = result.IsCreated
            ? "Nutrition goal created successfully."
            : "Nutrition goal updated successfully.";

        return RequestResponse<SetNutritionGoalResultDto>.Ok(result, message);
    }
}
