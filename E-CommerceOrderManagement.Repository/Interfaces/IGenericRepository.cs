
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Core.Specifications;

namespace E_CommerceOrderManagement.Repository.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);

        Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec);
        Task<T?> GetByIdWithSpecAsync(ISpecification<T> spec);

        Task<int> GetCountWithSpecAsync(ISpecification<T> spec);

        // Order Methods
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
