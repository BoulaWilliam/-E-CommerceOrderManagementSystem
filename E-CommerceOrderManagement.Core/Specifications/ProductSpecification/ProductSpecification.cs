using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications.ProductSpecification
{
    public class ProductSpecification : BaseSpecification<Product>
    {
        public ProductSpecification(
            string? search,
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            string? sort,
            int pageIndex,
            int pageSize)
            : base(p =>
                (string.IsNullOrEmpty(search) ||
                    p.Name.ToLower().Contains(search.ToLower())) &&

                (!categoryId.HasValue ||
                    p.CategoryId == categoryId.Value) &&

                (!minPrice.HasValue ||
                    p.Price >= minPrice.Value) &&

                (!maxPrice.HasValue ||
                    p.Price <= maxPrice.Value))
        {
            // Include Category
            AddInclude(p => p.Category);

            // Apply Sorting
            switch (sort?.ToLower())
            {
                case "priceasc":
                    AddOrderBy(p => p.Price);
                    break;

                case "pricedesc":
                    AddOrderByDescending(p => p.Price);
                    break;

                case "namedesc":
                    AddOrderByDescending(p => p.Name);
                    break;

                case "nameasc":
                default:
                    AddOrderBy(p => p.Name);
                    break;
            }

            // Apply Pagination
            ApplyPaging((pageIndex - 1) * pageSize, pageSize);
        }
    }
}
