using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications
{
    public class CategorySpecification : BaseSpecification<Category>
    {
        public CategorySpecification(string name, int? excludedId = null)
           : base(c =>
               c.Name.ToLower() == name.ToLower() &&
               (!excludedId.HasValue || c.Id != excludedId.Value))
        {
        }
    }
}
