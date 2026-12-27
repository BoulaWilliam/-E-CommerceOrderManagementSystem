
using E_CommerceOrderManagement.Core.Entities;

namespace E_CommerceOrderManagement.Core.Specifications.PaymentSpecification
{
    public class OrderPaymentsSpecification : BaseSpecification<Payment>
    {
        public OrderPaymentsSpecification(int orderId)
            : base(p => p.OrderId == orderId)
        {
            AddOrderByDescending(p => p.PaymentDate);
        }
    }
}
