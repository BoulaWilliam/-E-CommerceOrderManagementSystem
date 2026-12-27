using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Core.Enums;

namespace E_CommerceOrderManagement.Core.Specifications.OrderSpecification
{
    public class OrdersByStatusSpecification : BaseSpecification<Order>
    {
        public OrdersByStatusSpecification(OrderStatusEnum status)
            : base(o => o.Status == status)
        {
            AddInclude(o => o.Items);
            AddInclude("Items.Product");
            AddInclude(o => o.Payments);
            AddInclude(o => o.Discount);

            AddOrderByDescending(o => o.OrderDate);
        }
    }
}