
using E_CommerceOrderManagement.Core.Enums;
using E_CommerceOrderManagement.Service.DTOs.Payment;

namespace E_CommerceOrderManagement.Service.DTOs.Order
{
    public class OrderResponseDto
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatusEnum Status { get; set; }

        public string ShippingAddress { get; set; } = string.Empty;

        // Discount Information
        public int? DiscountId { get; set; }

        public string? DiscountCode { get; set; }

        public decimal? DiscountValue { get; set; }

        public decimal DiscountAmount { get; set; }

        // Order Items
        public List<OrderItemResponseDto> Items { get; set; }
            = new List<OrderItemResponseDto>();

        // Payments
        public List<PaymentResponseDto> Payments { get; set; }
            = new List<PaymentResponseDto>();
    }
}
