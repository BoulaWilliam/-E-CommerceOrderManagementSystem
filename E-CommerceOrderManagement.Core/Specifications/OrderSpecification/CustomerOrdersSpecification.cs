using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications.OrderSpecification
{
    public class CustomerOrdersSpecification : BaseSpecification<Order>
    {
        public CustomerOrdersSpecification(int customerId)
            : base(o => o.CustomerId == customerId)
        {
            AddInclude(o => o.Items);
            AddInclude(o => o.Payments);
            AddInclude(o => o.Discount);

            AddOrderByDescending(o => o.OrderDate);
        }
    }
}