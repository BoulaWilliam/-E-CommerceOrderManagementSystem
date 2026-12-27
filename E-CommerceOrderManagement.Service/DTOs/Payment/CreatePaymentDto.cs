
using E_CommerceOrderManagement.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace E_CommerceOrderManagement.Service.DTOs.Payment
{
    public class CreatePaymentDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int OrderId { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Amount { get; set; }

        [Required]
        [EnumDataType(typeof(PaymentMethodEnum))]
        public PaymentMethodEnum PaymentMethod { get; set; }

        // Simulation only: true means the payment attempt fails.
        public bool SimulateFailure { get; set; } = false;
    }
}
