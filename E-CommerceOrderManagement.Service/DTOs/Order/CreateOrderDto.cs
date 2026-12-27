
using System.ComponentModel.DataAnnotations;

namespace E_CommerceOrderManagement.Service.DTOs.Order
{
    public class CreateOrderDto
    {
        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;

        public string? DiscountCode { get; set; }

        [Required]
        [MinLength(1)]
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}
