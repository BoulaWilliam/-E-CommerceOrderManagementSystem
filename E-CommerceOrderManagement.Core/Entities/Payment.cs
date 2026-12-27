
using E_CommerceOrderManagement.Core.Enums;

namespace E_CommerceOrderManagement.Core.Entities
{
    public class Payment : BaseEntity
    {
        public decimal Amount { get; private set; }

        public DateTime PaymentDate { get; private set; }

        public PaymentMethodEnum PaymentMethod { get; private set; }

        public PaymentStatusEnum PaymentStatus { get; private set; }

        public string? TransactionReference { get; private set; }

        // Relationship
        // One Order can have multiple Payment records.
        public int OrderId { get; private set; }

        public Order Order { get; private set; } = null!;

        private Payment() { }

        public Payment(
            int orderId,
            decimal amount,
            PaymentMethodEnum paymentMethod)
        {
            if (orderId <= 0)
                throw new ArgumentException(
                    "Order ID must be greater than zero.");

            if (amount <= 0)
                throw new ArgumentException(
                    "Payment amount must be greater than zero.");

            OrderId = orderId;
            Amount = amount;
            PaymentMethod = paymentMethod;
            PaymentDate = DateTime.UtcNow;
            PaymentStatus = PaymentStatusEnum.Pending;
        }

        public void MarkAsSuccessful(string transactionReference)
        {
            if (string.IsNullOrWhiteSpace(transactionReference))
                throw new ArgumentException(
                    "Transaction reference is required.");

            if (PaymentStatus != PaymentStatusEnum.Pending)
                throw new InvalidOperationException(
                    "Only pending payments can be marked as successful.");

            TransactionReference = transactionReference;
            PaymentStatus = PaymentStatusEnum.Successful;
        }

        public void MarkAsFailed()
        {
            if (PaymentStatus != PaymentStatusEnum.Pending)
                throw new InvalidOperationException(
                    "Only pending payments can be marked as failed.");

            PaymentStatus = PaymentStatusEnum.Failed;
        }
    }
}
