using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Persistence;

namespace FitnessProfileService.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly FitnessProfileDbContext _context;

        public GenericRepository(FitnessProfileDbContext fitnessProfileDbContext)
        {
            _context = fitnessProfileDbContext;
        }

        public IQueryable<T> GetQueryable()
        {
            return _context.Set<T>();
        }

        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
        }
    }
}
