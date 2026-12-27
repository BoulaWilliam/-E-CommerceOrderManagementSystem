using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications.OrderSpecification
{
    public class OrderByIdWithDetailsSpecification : BaseSpecification<Order>
    {
        public OrderByIdWithDetailsSpecification(int orderId)
            : base(o => o.Id == orderId)
        {
            AddInclude(o => o.Items);
            AddInclude("Items.Product");

            AddInclude(o => o.Payments);
            AddInclude(o => o.Discount);
        }
    }
}