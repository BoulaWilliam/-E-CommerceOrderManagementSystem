using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications.ProductSpecification
{
    public class ProductByIdSpecification : BaseSpecification<Product>
    {
        public ProductByIdSpecification(int id)
            : base(p => p.Id == id)
        {
            AddInclude(p => p.Category);
        }
    }
}
