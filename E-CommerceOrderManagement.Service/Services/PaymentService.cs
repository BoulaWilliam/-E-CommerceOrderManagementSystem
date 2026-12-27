
using AutoMapper;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Core.Enums;
using E_CommerceOrderManagement.Core.Specifications.PaymentSpecification;
using E_CommerceOrderManagement.Repository.Interfaces;
using E_CommerceOrderManagement.Service.DTOs.Payment;
using E_CommerceOrderManagement.Service.Interfaces;

namespace E_CommerceOrderManagement.Service.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PaymentService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Process Payment
        public async Task<PaymentResponseDto> ProcessPaymentAsync(
            CreatePaymentDto dto)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(dto.OrderId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            if (order.Status == OrderStatusEnum.Cancelled)
                throw new InvalidOperationException(
                    "Cannot process payment for a cancelled order.");

            if (!Enum.IsDefined(typeof(PaymentMethodEnum), dto.PaymentMethod))
                throw new InvalidOperationException(
                    "Invalid payment method.");

            if (dto.Amount <= 0)
                throw new InvalidOperationException(
                    "Payment amount must be greater than zero.");

            // Get all previous payment attempts for this order.
            var existingPayments =
                await _unitOfWork.Payments.GetAllWithSpecAsync(
                    new OrderPaymentsSpecification(dto.OrderId));

            // Only successful payments count toward the paid amount.
            var successfulPayments = existingPayments
                .Where(p => p.PaymentStatus == PaymentStatusEnum.Successful)
                .Sum(p => p.Amount);

            var remainingAmount = order.TotalAmount - successfulPayments;

            if (remainingAmount <= 0)
                throw new InvalidOperationException(
                    "This order has already been fully paid.");

            if (dto.Amount > remainingAmount)
                throw new InvalidOperationException(
                    $"Payment amount cannot exceed the remaining amount: {remainingAmount}.");

            // Create a new payment attempt.
            var payment = new Payment(
                dto.OrderId,
                dto.Amount,
                dto.PaymentMethod);

            // Simulate the payment result.
            if (dto.SimulateFailure)
            {
                payment.MarkAsFailed();
            }
            else
            {
                payment.MarkAsSuccessful(
                    $"SIM-{Guid.NewGuid():N}");
            }

            // Save both successful and failed attempts.
            await _unitOfWork.Payments.AddAsync(payment);

            await _unitOfWork.CompleteAsync();

            return _mapper.Map<PaymentResponseDto>(payment);
        }

        // Get Payment By ID
        public async Task<PaymentResponseDto?> GetByIdAsync(int id)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(id);

            if (payment == null)
                return null;

            return _mapper.Map<PaymentResponseDto>(payment);
        }

        // Get All Payments For An Order
        public async Task<IReadOnlyList<PaymentResponseDto>>
            GetOrderPaymentsAsync(int orderId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            var payments =
                await _unitOfWork.Payments.GetAllWithSpecAsync(
                    new OrderPaymentsSpecification(orderId));

            return _mapper.Map<IReadOnlyList<PaymentResponseDto>>(payments);
        }
    }
}
