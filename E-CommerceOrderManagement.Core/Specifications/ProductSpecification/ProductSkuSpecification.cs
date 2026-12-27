using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications
{
    public class ProductSkuSpecification : BaseSpecification<Product>
    {
        public ProductSkuSpecification(string sku, int? excludedId = null)
            : base(p =>
                p.SKU.ToLower() == sku.ToLower() &&
                (!excludedId.HasValue || p.Id != excludedId.Value))
        {
        }
    }
}