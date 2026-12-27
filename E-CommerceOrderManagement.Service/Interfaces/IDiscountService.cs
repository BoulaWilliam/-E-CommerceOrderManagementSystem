using E_CommerceOrderManagement.Service.DTOs.Discount;

namespace E_CommerceOrderManagement.Service.Interfaces
{
    public interface IDiscountService
    {
        Task<DiscountResponseDto> CreateAsync(CreateDiscountDto dto);

        Task<DiscountResponseDto?> GetByIdAsync(int id);

        Task<DiscountResponseDto?> GetByCodeAsync(string code);

        Task<IReadOnlyList<DiscountResponseDto>> GetAllAsync();

        Task<DiscountResponseDto> UpdateAsync(int id, UpdateDiscountDto dto);

        Task<bool> DeleteAsync(int id);

        Task<bool> ActivateAsync(int id);

        Task<bool> DeactivateAsync(int id);
    }
}