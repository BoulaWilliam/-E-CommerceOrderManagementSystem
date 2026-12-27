
using AutoMapper;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Core.Specifications;
using E_CommerceOrderManagement.Repository.Interfaces;
using E_CommerceOrderManagement.Service.DTOs.Category;
using E_CommerceOrderManagement.Service.Interfaces;

namespace E_CommerceOrderManagement.Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<CategoryResponseDto>> GetAllAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();

            return _mapper.Map<IReadOnlyList<CategoryResponseDto>>(categories);
        }

        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category is null)
                return null;

            return _mapper.Map<CategoryResponseDto>(category);
        }

        public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
        {
            var spec = new CategorySpecification(dto.Name);

            var existingCategory = await _unitOfWork.Categories.GetAllWithSpecAsync(spec);

            if (existingCategory.Any())
                throw new InvalidOperationException("A category with the same name already exists.");

            var category = _mapper.Map<Category>(dto);

            await _unitOfWork.Categories.AddAsync(category);

            await _unitOfWork.CompleteAsync();

            return _mapper.Map<CategoryResponseDto>(category);
        }

        public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category is null)
                return false;

            var spec = new CategorySpecification(dto.Name, id);

            var existingCategory = await _unitOfWork.Categories.GetAllWithSpecAsync(spec);

            if (existingCategory.Any())
                throw new InvalidOperationException("A category with the same name already exists.");


            category.Update(dto.Name, dto.Description);

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category is null)
                return false;

            _unitOfWork.Categories.Delete(category);

            await _unitOfWork.CompleteAsync();

            return true;
        }



        #region Active Status
        public async Task<bool> ActivateAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category is null)
                return false;

            category.Activate();

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category is null)
                return false;

            category.Deactivate();

            await _unitOfWork.CompleteAsync();

            return true;
        }
        #endregion
    }
}
