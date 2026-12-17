using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.Common;
using TrainingService.Domain.Programs;
using TrainingService.Domain.Programs.Enums;

namespace TrainingService.Tests.Helpers;

internal static class TestProgramFactory
{
    public static Program Create(
        ProgramGoal goal = ProgramGoal.WeightLoss,
        ProgramLevel level = ProgramLevel.Intermediate,
        int durationWeeks = 8,
        int daysPerWeek = 4,
        AccessTier accessTier = AccessTier.Free,
        string description = "Test Program",
        ProgramStatus status = ProgramStatus.Published,
        bool isDeleted = false,
        DateTime? createdAt = null,
        Guid? id = null)
    {
        var program = new Program(
            goal,
            level,
            durationWeeks,
            daysPerWeek,
            accessTier,
            description)
        {
            Id = id ?? Guid.NewGuid(),
            CreatedAt = createdAt ?? DateTime.UtcNow,
            IsDeleted = isDeleted
        };

        if (status == ProgramStatus.Published)
        {
            program.Publish();
        }
        else if (status == ProgramStatus.Archived)
        {
            program.Archive();
        }

        return program;
    }
}

internal sealed class FakeCurrentUser(Guid? userId) : ICurrentUser
{
    public Guid UserId => userId ?? throw new UnauthorizedAccessException("Missing user id.");
}

internal sealed class FakeGenericRepository<T>(IEnumerable<T> items)
    : IGenericRepository<T> where T : BaseEntity
{
    private readonly List<T> _items = items.ToList();

    public bool WriteAttempted { get; private set; }

    public IQueryable<T> Get(Expression<Func<T, bool>> predicate)
    {
        var compiled = predicate.Compile();
        var filtered = _items.Where(compiled).ToList();
        return new AsyncEnumerableQueryable<T>(filtered);
    }

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(x => x.Id == id));

    public Task<IReadOnlyList<T>> GetAllAsync() =>
        Task.FromResult<IReadOnlyList<T>>(_items.ToList());

    public Task AddAsync(T entity)
    {
        WriteAttempted = true;
        _items.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(T entity) => WriteAttempted = true;

    public void Delete(T entity) => WriteAttempted = true;
}

internal sealed class AsyncEnumerableQueryable<T>
    : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
{
    public AsyncEnumerableQueryable(IEnumerable<T> enumerable) : base(enumerable) { }
    public AsyncEnumerableQueryable(Expression expression) : base(expression) { }

    IQueryProvider IQueryable.Provider => new AsyncQueryProvider<T>(this);

    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
        new AsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
}

internal sealed class AsyncQueryProvider<TEntity>(IQueryProvider inner) : IAsyncQueryProvider
{
    public IQueryable CreateQuery(Expression expression) =>
        new AsyncEnumerableQueryable<TEntity>(expression);

    public IQueryable<TElement> CreateQuery<TElement>(Expression expression) =>
        new AsyncEnumerableQueryable<TElement>(expression);

    public object? Execute(Expression expression) => inner.Execute(expression);

    public TResult Execute<TResult>(Expression expression) => inner.Execute<TResult>(expression);

    public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
    {
        var resultType = typeof(TResult).GetGenericArguments()[0];
        var executeMethod = typeof(IQueryProvider)
            .GetMethod(nameof(IQueryProvider.Execute), 1, [typeof(Expression)])!
            .MakeGenericMethod(resultType);

        var executionResult = executeMethod.Invoke(inner, [expression]);

        return (TResult)typeof(Task)
            .GetMethod(nameof(Task.FromResult))!
            .MakeGenericMethod(resultType)
            .Invoke(null, [executionResult])!;
    }
}

internal sealed class AsyncEnumerator<T>(IEnumerator<T> inner) : IAsyncEnumerator<T>
{
    public T Current => inner.Current;

    public ValueTask<bool> MoveNextAsync() => new(inner.MoveNext());

    public ValueTask DisposeAsync()
    {
        inner.Dispose();
        return ValueTask.CompletedTask;
    }
}
