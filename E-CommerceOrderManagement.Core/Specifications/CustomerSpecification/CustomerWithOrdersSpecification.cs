using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications.CustomerSpecification
{
    public class CustomerWithOrdersSpecification : BaseSpecification<Customer>
    {
        public CustomerWithOrdersSpecification(int customerId)
            : base(c => c.Id == customerId)
        {
            AddInclude(c => c.Orders);
        }
    }
}