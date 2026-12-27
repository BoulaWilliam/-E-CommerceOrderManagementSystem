using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications.OrderSpecification
{
    public class OrdersWithDetailsSpecification : BaseSpecification<Order>
    {
        public OrdersWithDetailsSpecification()
        {
            AddInclude(o => o.Items);
            AddInclude("Items.Product");

            AddInclude(o => o.Payments);
            AddInclude(o => o.Discount);
        }
    }
}