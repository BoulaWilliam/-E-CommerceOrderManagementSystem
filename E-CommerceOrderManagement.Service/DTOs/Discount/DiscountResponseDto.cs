using E_CommerceOrderManagement.Core.Enums;

namespace E_CommerceOrderManagement.Service.DTOs.Discount
{
    public class DiscountResponseDto
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public DiscountTypeEnum DiscountType { get; set; }

        public decimal DiscountValue { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int MaximumUsage { get; set; }

        public int UsageCount { get; set; }

        public bool IsActive { get; set; }
    }
}