using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Core.Specifications;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceOrderManagement.Repository.Specifications
{
    public static class SpecificationEvaluator<T> where T : BaseEntity
    {
        public static IQueryable<T> GetQuery(
            IQueryable<T> inputQuery,
            ISpecification<T> specification)
        {
            var query = inputQuery;

            // Apply Criteria
            if (specification.Criteria is not null)
            {
                query = query.Where(specification.Criteria);
            }

            // Apply Expression Includes
            query = specification.Includes
                .Aggregate(query, (current, include) =>
                    current.Include(include));

            // Apply String Includes
            query = specification.IncludeStrings
                .Aggregate(query, (current, include) =>
                    current.Include(include));

            // Apply Ordering
            if (specification.OrderBy is not null)
            {
                query = query.OrderBy(specification.OrderBy);
            }
            else if (specification.OrderByDescending is not null)
            {
                query = query.OrderByDescending(
                    specification.OrderByDescending);
            }

            // Apply Pagination
            if (specification.Skip.HasValue)
            {
                query = query.Skip(specification.Skip.Value);
            }

            if (specification.Take.HasValue)
            {
                query = query.Take(specification.Take.Value);
            }

            return query;
        }

        public static IQueryable<T> GetCountQuery(
            IQueryable<T> inputQuery,
            ISpecification<T> specification)
        {
            var query = inputQuery;

            if (specification.Criteria is not null)
            {
                query = query.Where(specification.Criteria);
            }

            return query;
        }
    }
}