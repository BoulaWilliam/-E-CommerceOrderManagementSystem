
using AutoMapper;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Service.DTOs.Discount;
using E_CommerceOrderManagement.Service.Interfaces;

namespace E_CommerceOrderManagement.Service.Services
{
    public class DiscountService : IDiscountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DiscountService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<DiscountResponseDto> CreateAsync(CreateDiscountDto dto)
        {
            // Validate discount code
            var existingDiscounts = await _unitOfWork.Discounts.GetAllAsync();

            if (existingDiscounts.Any(d =>
                d.Code.Equals(dto.Code.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Discount code already exists.");
            }

            // Validate discount dates
            if (dto.EndDate <= dto.StartDate)
                throw new InvalidOperationException("End date must be after start date.");

            // Validate discount value
            if (dto.DiscountValue <= 0)
                throw new InvalidOperationException("Discount value must be greater than zero.");

            if (dto.MaximumUsage <= 0)
                throw new InvalidOperationException("Maximum usage must be greater than zero.");

            var discount = new Discount(
                dto.Code.Trim(),
                dto.DiscountType,
                dto.DiscountValue,
                dto.StartDate,
                dto.EndDate,
                dto.MaximumUsage
            );

            await _unitOfWork.Discounts.AddAsync(discount);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<DiscountResponseDto>(discount);
        }

        public async Task<DiscountResponseDto?> GetByIdAsync(int id)
        {
            var discount = await _unitOfWork.Discounts.GetByIdAsync(id);

            if (discount == null)
                return null;

            return _mapper.Map<DiscountResponseDto>(discount);
        }

        public async Task<DiscountResponseDto?> GetByCodeAsync(string code)
        {
            var discounts = await _unitOfWork.Discounts.GetAllAsync();

            var discount = discounts.FirstOrDefault(d =>
                d.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));

            if (discount == null)
                return null;

            return _mapper.Map<DiscountResponseDto>(discount);
        }

        public async Task<IReadOnlyList<DiscountResponseDto>> GetAllAsync()
        {
            var discounts = await _unitOfWork.Discounts.GetAllAsync();

            return _mapper.Map<IReadOnlyList<DiscountResponseDto>>(discounts);
        }

        public async Task<DiscountResponseDto> UpdateAsync(
            int id,
            UpdateDiscountDto dto)
        {
            var discount = await _unitOfWork.Discounts.GetByIdAsync(id);

            if (discount == null)
                throw new KeyNotFoundException("Discount not found.");

            var existingDiscounts = await _unitOfWork.Discounts.GetAllAsync();

            if (existingDiscounts.Any(d =>
                d.Id != id &&
                d.Code.Equals(dto.Code.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Discount code already exists.");
            }

            if (dto.EndDate <= dto.StartDate)
                throw new InvalidOperationException("End date must be after start date.");

            if (dto.DiscountValue <= 0)
                throw new InvalidOperationException("Discount value must be greater than zero.");

            if (dto.MaximumUsage < discount.UsageCount || dto.MaximumUsage <= 0)
                throw new InvalidOperationException(
                    "Maximum usage cannot be less than the current usage count.");

            discount.Update(
                dto.Code.Trim(),
                dto.DiscountType,
                dto.DiscountValue,
                dto.StartDate,
                dto.EndDate,
                dto.MaximumUsage
            );

            _unitOfWork.Discounts.Update(discount);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<DiscountResponseDto>(discount);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var discount = await _unitOfWork.Discounts.GetByIdAsync(id);

            if (discount == null)
                throw new KeyNotFoundException("Discount not found.");

            _unitOfWork.Discounts.Delete(discount);

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var discount = await _unitOfWork.Discounts.GetByIdAsync(id);

            if (discount == null)
                throw new KeyNotFoundException("Discount not found.");

            discount.Activate();

            _unitOfWork.Discounts.Update(discount);

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var discount = await _unitOfWork.Discounts.GetByIdAsync(id);

            if (discount == null)
                throw new KeyNotFoundException("Discount not found.");

            discount.Deactivate();

            _unitOfWork.Discounts.Update(discount);

            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}
