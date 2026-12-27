using E_CommerceOrderManagement.Core.Enums;

public class PaymentResponseDto
{
    public int Id { get; set; }

    public int OrderId { get; set; } // Add this

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public PaymentMethodEnum PaymentMethod { get; set; }

    public PaymentStatusEnum PaymentStatus { get; set; }

    public string? TransactionReference { get; set; }
}