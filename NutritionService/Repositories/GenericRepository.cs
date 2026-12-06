using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NutritionService.Data;
using NutritionService.Entities;

namespace NutritionService.Repositories;

public class GenericRepository<TEntity>(NutritionDbContext context)
    : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly NutritionDbContext Context = context ?? throw new ArgumentNullException(nameof(context));
    protected readonly DbSet<TEntity> DbSet = context.Set<TEntity>();

    public async Task<TDto?> GetByIdProjectedAsync<TDto>(
        Guid id,
        Expression<Func<TEntity, TDto>> selector,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(selector);

        return await DbSet
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(selector)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TDto>> ListProjectedAsync<TDto>(
        Expression<Func<TEntity, bool>>? predicate,
        Expression<Func<TEntity, TDto>> selector,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(selector);

        var query = DbSet.AsNoTracking();

        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return await query
            .Select(selector)
            .ToListAsync(cancellationToken);
    }

    public Task<TEntity?> GetTrackedByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public Task<bool> ExistsAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return DbSet.AsNoTracking().AnyAsync(predicate, cancellationToken);
    }

    public virtual void Add(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (entity.Id == Guid.Empty)
        {
            entity.Id = Guid.NewGuid();
        }

        var utcNow = DateTime.UtcNow;

        if (entity.CreatedAtUtc == default)
        {
            entity.CreatedAtUtc = utcNow;
        }

        if (entity.UpdatedAtUtc == default)
        {
            entity.UpdatedAtUtc = entity.CreatedAtUtc;
        }

        DbSet.Add(entity);
    }

    public virtual void Update(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        entity.UpdatedAtUtc = DateTime.UtcNow;
        DbSet.Update(entity);
    }

    public virtual void Detach(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Context.Entry(entity).State = EntityState.Detached;
    }
}
