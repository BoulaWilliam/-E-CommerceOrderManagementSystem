using E_CommerceOrderManagement.Service.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_CommerceOrderManagement.Service.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> ProcessPaymentAsync(CreatePaymentDto dto);

        Task<PaymentResponseDto> GetByIdAsync(int id);

        Task<IReadOnlyList<PaymentResponseDto>> GetOrderPaymentsAsync(int orderId);
    }
}
