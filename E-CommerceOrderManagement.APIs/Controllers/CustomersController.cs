
using E_CommerceOrderManagement.APIs.Errors;
using E_CommerceOrderManagement.Service.DTOs.Customer;
using E_CommerceOrderManagement.Service.DTOs.Order;
using E_CommerceOrderManagement.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_CommerceOrderManagement.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IOrderService _orderService;

        public CustomersController(
            ICustomerService customerService,
            IOrderService orderService)
        {
            _customerService = customerService;
            _orderService = orderService;
        }

        // Get All Customers - Admin Only
        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(IReadOnlyList<CustomerResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<CustomerResponseDto>>> GetAll()
        {
            var customers = await _customerService.GetAllAsync();
            return Ok(customers);
        }

        // Get Customer By ID - Admin: Any Customer
        // Customer: Own Profile Only
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Customer")]
        [ProducesResponseType(typeof(CustomerResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerResponseDto>> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Customer ID must be greater than zero."
                ));
            }

            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound(new ApiErrorResponse(
                    StatusCodes.Status404NotFound,
                    $"Customer with ID {id} was not found."
                ));
            }

            if (!User.IsInRole("Admin") && !await IsCustomerOwner(id))
            {
                return Forbid();
            }

            return Ok(customer);
        }

        // Create Customer - Admin Only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(CustomerResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CustomerResponseDto>> Create(
            CreateCustomerDto dto)
        {
            var customer = await _customerService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = customer.Id },
                customer
            );
        }

        // Update Customer - Admin: Any Customer
        // Customer: Own Profile Only
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Customer")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            int id,
            UpdateCustomerDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Customer ID must be greater than zero."
                ));
            }

            var existingCustomer = await _customerService.GetByIdAsync(id);

            if (existingCustomer == null)
            {
                return NotFound(new ApiErrorResponse(
                    StatusCodes.Status404NotFound,
                    $"Customer with ID {id} was not found."
                ));
            }

            if (!User.IsInRole("Admin") && !await IsCustomerOwner(id))
            {
                return Forbid();
            }

            await _customerService.UpdateAsync(id, dto);

            return NoContent();
        }

        // Delete Customer - Admin Only
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Customer ID must be greater than zero."
                ));
            }

            var existingCustomer = await _customerService.GetByIdAsync(id);

            if (existingCustomer == null)
            {
                return NotFound(new ApiErrorResponse(
                    StatusCodes.Status404NotFound,
                    $"Customer with ID {id} was not found."
                ));
            }

            await _customerService.DeleteAsync(id);

            return NoContent();
        }

        // Get Customer Order History
        // Admin: Any Customer
        // Customer: Own Orders Only
        [HttpGet("{id:int}/orders")]
        [Authorize(Roles = "Admin,Customer")]
        [ProducesResponseType(typeof(IReadOnlyList<OrderResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IReadOnlyList<OrderResponseDto>>> GetCustomerOrders(
            int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Customer ID must be greater than zero."
                ));
            }

            var existingCustomer = await _customerService.GetByIdAsync(id);

            if (existingCustomer == null)
            {
                return NotFound(new ApiErrorResponse(
                    StatusCodes.Status404NotFound,
                    $"Customer with ID {id} was not found."
                ));
            }

            if (!User.IsInRole("Admin") && !await IsCustomerOwner(id))
            {
                return Forbid();
            }

            var orders = await _orderService.GetCustomerOrdersAsync(id);

            return Ok(orders);
        }

        // Check whether the authenticated user owns this customer record.
        private async Task<bool> IsCustomerOwner(int customerId)
        {
            var userIdClaim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out var appUserId))
            {
                return false;
            }

            return await _customerService.IsOwnedByUserAsync(
                customerId,
                appUserId);
        }
    }
}
