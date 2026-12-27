using E_CommerceOrderManagement.Service.DTOs.Customer;

namespace E_CommerceOrderManagement.Service.Interfaces
{
    public interface ICustomerService
    {
        Task<IReadOnlyList<CustomerResponseDto>> GetAllAsync();

        Task<CustomerResponseDto?> GetByIdAsync(int id);

        Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto);

        Task<bool> UpdateAsync(int id, UpdateCustomerDto dto);

        Task<bool> DeleteAsync(int id);

        Task<bool> IsOwnedByUserAsync(int customerId, int appUserId);
    }
}