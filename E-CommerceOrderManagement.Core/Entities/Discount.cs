
using E_CommerceOrderManagement.Core.Enums;

namespace E_CommerceOrderManagement.Core.Entities
{
    public class Discount : BaseEntity
    {
        public string Code { get; private set; } = string.Empty;
        public DiscountTypeEnum DiscountType { get; private set; }
        public decimal DiscountValue { get; private set; }

        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        public int MaximumUsage { get; private set; }
        public int UsageCount { get; private set; }
        public bool IsActive { get; private set; }

        public ICollection<Order> Orders { get; private set; }
            = new HashSet<Order>();

        private Discount() { }

        public Discount(
            string code,
            DiscountTypeEnum discountType,
            decimal discountValue,
            DateTime startDate,
            DateTime endDate,
            int maximumUsage)
        {
            ValidateDiscount(
                code, discountType, discountValue,
                startDate, endDate, maximumUsage);

            Code = code.Trim().ToUpperInvariant();
            DiscountType = discountType;
            DiscountValue = discountValue;
            StartDate = startDate;
            EndDate = endDate;
            MaximumUsage = maximumUsage;
            UsageCount = 0;
            IsActive = true;
        }

        public void Update(
            string code,
            DiscountTypeEnum discountType,
            decimal discountValue,
            DateTime startDate,
            DateTime endDate,
            int maximumUsage)
        {
            ValidateDiscount(
                code, discountType, discountValue,
                startDate, endDate, maximumUsage);

            if (maximumUsage < UsageCount)
                throw new ArgumentException(
                    "Maximum usage cannot be less than current usage count.");

            Code = code.Trim().ToUpperInvariant();
            DiscountType = discountType;
            DiscountValue = discountValue;
            StartDate = startDate;
            EndDate = endDate;
            MaximumUsage = maximumUsage;
        }

        private void ValidateDiscount(
            string code,
            DiscountTypeEnum discountType,
            decimal discountValue,
            DateTime startDate,
            DateTime endDate,
            int maximumUsage)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Discount code is required.");

            if (code.Trim().Length > 50)
                throw new ArgumentException(
                    "Discount code cannot exceed 50 characters.");

            if (!Enum.IsDefined(discountType))
                throw new ArgumentException("Invalid discount type.");

            if (discountValue <= 0)
                throw new ArgumentException(
                    "Discount value must be greater than zero.");

            if (maximumUsage <= 0)
                throw new ArgumentException(
                    "Maximum usage must be greater than zero.");

            if (endDate <= startDate)
                throw new ArgumentException(
                    "End date must be after start date.");

            if (discountType == DiscountTypeEnum.Percentage &&
                discountValue > 100)
                throw new ArgumentException(
                    "Percentage discount cannot exceed 100.");
        }

        public bool IsValid()
        {
            var now = DateTime.UtcNow;

            return IsActive
                && now >= StartDate
                && now <= EndDate
                && UsageCount < MaximumUsage;
        }

        public decimal CalculateDiscount(decimal orderTotal)
        {
            if (orderTotal <= 0)
                throw new ArgumentException(
                    "Order total must be greater than zero.");

            decimal discountAmount = DiscountType switch
            {
                DiscountTypeEnum.Percentage =>
                    orderTotal * (DiscountValue / 100),

                DiscountTypeEnum.FixedAmount =>
                    DiscountValue,

                _ => throw new InvalidOperationException(
                    "Invalid discount type.")
            };

            return Math.Min(discountAmount, orderTotal);
        }

        public void IncrementUsageCount()
        {
            if (UsageCount >= MaximumUsage)
                throw new InvalidOperationException(
                    "Discount usage limit has been reached.");

            UsageCount++;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
