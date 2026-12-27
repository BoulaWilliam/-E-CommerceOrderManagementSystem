
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Core.Specifications;
using E_CommerceOrderManagement.Repository.Data;
using E_CommerceOrderManagement.Repository.Interfaces;
using E_CommerceOrderManagement.Repository.Specifications;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceOrderManagement.Repository.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T>
        where T : BaseEntity
    {
        private readonly StoreContext _context;

        public GenericRepository(StoreContext context)
        {
            _context = context;
        }

        // Get All
        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync();
        }

        // Get By Id
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        // Get All With Specification
        public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).AsNoTracking().ToListAsync();
        }

        // Get By Id With Specification
        public async Task<T?> GetByIdWithSpecAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).FirstOrDefaultAsync();
        }

        // Get Count With Specification
        public async Task<int> GetCountWithSpecAsync(ISpecification<T> spec)
        {
            return await SpecificationEvaluator<T>
                .GetCountQuery(_context.Set<T>(), spec)
                .CountAsync();
        }

        // Add
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        // Update
        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        // Delete
        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        // Apply Specification
        private IQueryable<T> ApplySpecification(ISpecification<T> spec)
        {
            return SpecificationEvaluator<T>.GetQuery(_context.Set<T>(), spec);
        }
    }
}
