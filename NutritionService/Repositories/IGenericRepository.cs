using System.Linq.Expressions;
using NutritionService.Entities;

namespace NutritionService.Repositories;

public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    Task<TDto?> GetByIdProjectedAsync<TDto>(
        Guid id,
        Expression<Func<TEntity, TDto>> selector,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TDto>> ListProjectedAsync<TDto>(
        Expression<Func<TEntity, bool>>? predicate,
        Expression<Func<TEntity, TDto>> selector,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetTrackedByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    void Add(TEntity entity);

    void Update(TEntity entity);

    void Detach(TEntity entity);
}
