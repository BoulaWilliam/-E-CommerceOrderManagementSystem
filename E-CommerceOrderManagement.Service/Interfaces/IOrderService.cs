
using E_CommerceOrderManagement.Core.Enums;
using E_CommerceOrderManagement.Service.DTOs.Order;

namespace E_CommerceOrderManagement.Service.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateAsync(CreateOrderDto dto);

        Task<OrderResponseDto?> GetByIdAsync(int id);

        Task<IReadOnlyList<OrderResponseDto>> GetCustomerOrdersAsync(int customerId);

        Task<IReadOnlyList<OrderResponseDto>> GetAllAsync();

        Task<IReadOnlyList<OrderResponseDto>> GetByStatusAsync(OrderStatusEnum status);

        Task<bool> CancelAsync(int id);

        Task<bool> UpdateStatusAsync(int id, OrderStatusEnum status);
    }
}
