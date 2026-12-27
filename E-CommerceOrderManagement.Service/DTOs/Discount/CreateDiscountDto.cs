using E_CommerceOrderManagement.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace E_CommerceOrderManagement.Service.DTOs.Discount
{
    public class CreateDiscountDto
    {
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        public DiscountTypeEnum DiscountType { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal DiscountValue { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int MaximumUsage { get; set; }
    }
}