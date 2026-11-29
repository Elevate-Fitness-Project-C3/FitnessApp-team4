using FitnessProfileService.Domain.Entities;

namespace FitnessProfileService.Domain.Repositories
{
    public interface IGenericRepository<T> where T : BaseEntity
    {

        IQueryable<T> GetQueryable();

        void Add(T entity);

    }
}
