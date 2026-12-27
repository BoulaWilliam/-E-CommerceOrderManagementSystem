
using AutoMapper;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Core.Specifications;
using E_CommerceOrderManagement.Core.Specifications.ProductSpecification;
using E_CommerceOrderManagement.Repository.Interfaces;
using E_CommerceOrderManagement.Service.DTOs.Product;
using E_CommerceOrderManagement.Service.Interfaces;

namespace E_CommerceOrderManagement.Service.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        #region Get All Products

        public async Task<IReadOnlyList<ProductResponseDto>> GetAllAsync(
            ProductParamsDto parameters)
        {
            // Validate Pagination
            if (parameters.PageIndex <= 0)
            {
                throw new ArgumentException(
                    "PageIndex must be greater than zero.");
            }

            if (parameters.PageSize <= 0 || parameters.PageSize > 50)
            {
                throw new ArgumentException(
                    "PageSize must be between 1 and 50.");
            }

            // Validate Price Range
            if (parameters.MinPrice.HasValue &&
                parameters.MinPrice < 0)
            {
                throw new ArgumentException(
                    "MinPrice cannot be negative.");
            }

            if (parameters.MaxPrice.HasValue &&
                parameters.MaxPrice < 0)
            {
                throw new ArgumentException(
                    "MaxPrice cannot be negative.");
            }

            if (parameters.MinPrice.HasValue &&
                parameters.MaxPrice.HasValue &&
                parameters.MinPrice > parameters.MaxPrice)
            {
                throw new ArgumentException(
                    "MinPrice cannot be greater than MaxPrice.");
            }

            // Create Specification
            var spec = new ProductSpecification(
                parameters.Search,
                parameters.CategoryId,
                parameters.MinPrice,
                parameters.MaxPrice,
                parameters.Sort,
                parameters.PageIndex,
                parameters.PageSize
            );

            // Get Products With Specification
            var products = await _unitOfWork.Products
                .GetAllWithSpecAsync(spec);

            // Map Products to DTOs
            var productDtos =
                _mapper.Map<IReadOnlyList<ProductResponseDto>>(
                    products);

            return productDtos;
        }

        #endregion

        #region Get Product By ID

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var spec = new ProductByIdSpecification(id);

            var product = await _unitOfWork.Products
                .GetByIdWithSpecAsync(spec);

            if (product == null)
            {
                return null;
            }

            var productDto =
                _mapper.Map<ProductResponseDto>(product);

            return productDto;
        }

        #endregion

        #region Create Product

        public async Task<ProductResponseDto> CreateAsync(
            CreateProductDto dto)
        {
            // Check if Category exists
            var category = await _unitOfWork.Categories
                .GetByIdAsync(dto.CategoryId);

            if (category == null)
            {
                throw new KeyNotFoundException(
                    "Category not found.");
            }

            // Check if Category is active
            if (!category.IsActive)
            {
                throw new InvalidOperationException(
                    "Cannot create a product under an inactive category.");
            }

            // Check if SKU already exists
            var skuSpec = new ProductSkuSpecification(dto.SKU);

            var existingProduct = await _unitOfWork.Products
                .GetByIdWithSpecAsync(skuSpec);

            if (existingProduct != null)
            {
                throw new InvalidOperationException(
                    "A product with this SKU already exists.");
            }

            // Validate Price
            if (dto.Price <= 0)
            {
                throw new ArgumentException(
                    "Product price must be greater than zero.");
            }

            // Validate Stock Quantity
            if (dto.StockQuantity < 0)
            {
                throw new ArgumentException(
                    "Stock quantity cannot be negative.");
            }

            // Map DTO to Product Entity
            var product = _mapper.Map<Product>(dto);

            // Add Product
            await _unitOfWork.Products.AddAsync(product);

            // Save Changes
            await _unitOfWork.CompleteAsync();

            // Reload Product with Category
            var productSpec =
                new ProductByIdSpecification(product.Id);

            var createdProduct = await _unitOfWork.Products
                .GetByIdWithSpecAsync(productSpec);

            if (createdProduct == null)
            {
                throw new InvalidOperationException(
                    "Failed to retrieve the created product.");
            }

            // Map to Response DTO
            return _mapper.Map<ProductResponseDto>(
                createdProduct);
        }

        #endregion

        #region Update Product

        public async Task<bool> UpdateAsync(
            int id,
            UpdateProductDto dto)
        {
            // Get Existing Product
            var product = await _unitOfWork.Products
                .GetByIdAsync(id);

            if (product == null)
            {
                return false;
            }

            // Check Category only if it has changed
            if (dto.CategoryId != product.CategoryId)
            {
                var category = await _unitOfWork.Categories
                    .GetByIdAsync(dto.CategoryId);

                if (category == null)
                {
                    throw new KeyNotFoundException(
                        "Category not found.");
                }

                if (!category.IsActive)
                {
                    throw new InvalidOperationException(
                        "Cannot assign a product to an inactive category.");
                }
            }

            // Check if SKU is already used by another product
            var skuSpec = new ProductSkuSpecification(
                dto.SKU,
                id);

            var existingProduct = await _unitOfWork.Products
                .GetByIdWithSpecAsync(skuSpec);

            if (existingProduct != null)
            {
                throw new InvalidOperationException(
                    "A product with this SKU already exists.");
            }

            // Validate Price
            if (dto.Price <= 0)
            {
                throw new ArgumentException(
                    "Product price must be greater than zero.");
            }

            // Validate Stock Quantity
            if (dto.StockQuantity < 0)
            {
                throw new ArgumentException(
                    "Stock quantity cannot be negative.");
            }

            // Update Product
            product.Update(
                dto.Name,
                dto.Description,
                dto.SKU,
                dto.Price,
                dto.StockQuantity,
                dto.CategoryId
            );

            // Save Changes
            await _unitOfWork.CompleteAsync();

            return true;
        }

        #endregion

        #region Delete Product

        public async Task<bool> DeleteAsync(int id)
        {
            // Get Product
            var product = await _unitOfWork.Products
                .GetByIdAsync(id);

            if (product == null)
            {
                return false;
            }

            // Delete Product
            _unitOfWork.Products.Delete(product);

            // Save Changes
            await _unitOfWork.CompleteAsync();

            return true;
        }

        #endregion

        #region Active Status

        public async Task<bool> ActivateAsync(int id)
        {
            // Get Product
            var product = await _unitOfWork.Products
                .GetByIdAsync(id);

            if (product == null)
            {
                return false;
            }

            // Check if Category is active
            var category = await _unitOfWork.Categories
                .GetByIdAsync(product.CategoryId);

            if (category == null || !category.IsActive)
            {
                throw new InvalidOperationException(
                    "Cannot activate a product under an inactive category.");
            }

            // Activate Product
            product.Activate();

            // Save Changes
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            // Get Product
            var product = await _unitOfWork.Products
                .GetByIdAsync(id);

            if (product == null)
            {
                return false;
            }

            // Deactivate Product
            product.Deactivate();

            // Save Changes
            await _unitOfWork.CompleteAsync();

            return true;
        }

        #endregion
    }
}
