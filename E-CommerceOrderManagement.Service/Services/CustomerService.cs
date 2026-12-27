using AutoMapper;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Core.Specifications.CustomerSpecification;
using E_CommerceOrderManagement.Repository.Interfaces;
using E_CommerceOrderManagement.Service.DTOs.Customer;
using E_CommerceOrderManagement.Service.Interfaces;

namespace E_CommerceOrderManagement.Service.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CustomerService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Get All Customers
        public async Task<IReadOnlyList<CustomerResponseDto>> GetAllAsync()
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();

            var mappedCustomers =
                _mapper.Map<IReadOnlyList<CustomerResponseDto>>(customers);

            return mappedCustomers;
        }

        // Get Customer By ID
        public async Task<CustomerResponseDto?> GetByIdAsync(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer is null)
                return null;

            var mappedCustomer =
                _mapper.Map<CustomerResponseDto>(customer);

            return mappedCustomer;
        }

        // Create Customer
        public async Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto)
        {
            // Check if email already exists
            var existingCustomer = await _unitOfWork.Customers
                .GetByIdWithSpecAsync(
                    new CustomerEmailSpecification(dto.Email));

            if (existingCustomer is not null)
                throw new InvalidOperationException(
                    "Email is already registered.");

            // Map DTO to Entity
            var customer = _mapper.Map<Customer>(dto);

            // Add Customer
            await _unitOfWork.Customers.AddAsync(customer);

            // Save Changes
            await _unitOfWork.CompleteAsync();

            // Map Entity to Response DTO
            var mappedCustomer =
                _mapper.Map<CustomerResponseDto>(customer);

            return mappedCustomer;
        }

        // Update Customer
        public async Task<bool> UpdateAsync(int id, UpdateCustomerDto dto)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer is null)
                return false;

            customer.Update(
                dto.FullName,
                dto.PhoneNumber
            );

            await _unitOfWork.CompleteAsync();

            return true;
        }
        // Delete Customer
        public async Task<bool> DeleteAsync(int id)
        {
            // Get Customer
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer is null)
                return false;

            // Delete Customer
            _unitOfWork.Customers.Delete(customer);

            // Save Changes
            await _unitOfWork.CompleteAsync();

            return true;
        }


        public async Task<bool> IsOwnedByUserAsync(
    int customerId,
    int appUserId)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);

            return customer != null &&
                   customer.AppUserId == appUserId;
        }
    }
}