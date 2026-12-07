using FluentValidation;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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
    private const string UserIdUniqueIndexName = "IX_NutritionPreferences_UserId";

    public async Task<RequestResponse<SetNutritionGoalResultDto>> Handle(
        SetNutritionGoalCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId.Trim();
        var utcNow = DateTime.UtcNow;
        NutritionPreference? pendingInsert = null;

        SetNutritionGoalResultDto result;

        try
        {
            result = await unitOfWork.ExecuteAsync(async ct =>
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
                    pendingInsert = created;
                    repository.Add(created);

                    return new SetNutritionGoalResultDto(created.Goal, created.UpdatedAtUtc, IsCreated: true);
                }

                existing.Goal = request.Goal;
                await entityValidator.ValidateAndThrowAsync(existing, ct);
                repository.Update(existing);

                return new SetNutritionGoalResultDto(existing.Goal, existing.UpdatedAtUtc, IsCreated: false);
            }, cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUserPreferenceUniqueViolation(ex))
        {
            // Another concurrent first-time PUT inserted the row first. Detach the failed
            // insert entity after UnitOfWork rollback and complete the intended upsert via update.
            if (pendingInsert is not null)
            {
                repository.Detach(pendingInsert);
            }

            result = await unitOfWork.ExecuteAsync(async ct =>
            {
                var existing = await repository.GetTrackedByUserIdAsync(userId, ct)
                    ?? throw ex;

                existing.Goal = request.Goal;
                await entityValidator.ValidateAndThrowAsync(existing, ct);
                repository.Update(existing);

                return new SetNutritionGoalResultDto(existing.Goal, existing.UpdatedAtUtc, IsCreated: false);
            }, cancellationToken);
        }

        var message = result.IsCreated
            ? "Nutrition goal created successfully."
            : "Nutrition goal updated successfully.";

        return RequestResponse<SetNutritionGoalResultDto>.Ok(result, message);
    }

    private static bool IsUserPreferenceUniqueViolation(DbUpdateException exception) =>
        exception.GetBaseException() is SqlException { Number: 2601 or 2627 } sqlException &&
        sqlException.Message.Contains(UserIdUniqueIndexName, StringComparison.OrdinalIgnoreCase);
}
