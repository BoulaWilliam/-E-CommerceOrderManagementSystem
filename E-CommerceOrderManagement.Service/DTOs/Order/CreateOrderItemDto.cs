
using System.ComponentModel.DataAnnotations;

namespace E_CommerceOrderManagement.Service.DTOs.Order
{
    public class CreateOrderItemDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
