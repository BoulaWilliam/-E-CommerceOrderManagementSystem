using E_CommerceOrderManagement.Service.DTOs.Category;

namespace E_CommerceOrderManagement.Service.Interfaces
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryResponseDto>> GetAllAsync();

        Task<CategoryResponseDto?> GetByIdAsync(int id);

        Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto);

        Task<bool> UpdateAsync(int id, UpdateCategoryDto dto);

        Task<bool> DeleteAsync(int id);

        Task<bool> ActivateAsync(int id);
        Task<bool> DeactivateAsync(int id);

    }
}