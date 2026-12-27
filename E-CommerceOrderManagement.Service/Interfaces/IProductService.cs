using E_CommerceOrderManagement.Service.DTOs.Product;

namespace E_CommerceOrderManagement.Service.Interfaces
{
    public interface IProductService
    {
        // Get all products with search, filtering, pagination, and sorting.
        Task<IReadOnlyList<ProductResponseDto>> GetAllAsync(ProductParamsDto parameters);

        Task<ProductResponseDto?> GetByIdAsync(int id);

        Task<ProductResponseDto> CreateAsync(CreateProductDto dto);

        Task<bool> UpdateAsync(int id, UpdateProductDto dto);

        Task<bool> DeleteAsync(int id);

        Task<bool> ActivateAsync(int id);

        Task<bool> DeactivateAsync(int id);
    }
}