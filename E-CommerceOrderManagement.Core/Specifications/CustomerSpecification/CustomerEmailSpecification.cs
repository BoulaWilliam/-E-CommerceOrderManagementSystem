using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications.CustomerSpecification
{
    public class CustomerEmailSpecification : BaseSpecification<Customer>
    {
        public CustomerEmailSpecification(string email, int? excludedId = null)
            : base(c =>
                c.Email.ToLower() == email.ToLower() &&
                (!excludedId.HasValue || c.Id != excludedId.Value))
        {
        }
    }
}