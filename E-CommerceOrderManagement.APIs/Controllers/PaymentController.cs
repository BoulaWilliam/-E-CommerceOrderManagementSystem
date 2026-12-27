
using System.Security.Claims;
using E_CommerceOrderManagement.APIs.Errors;
using E_CommerceOrderManagement.Core.Enums;
using E_CommerceOrderManagement.Service.DTOs.Payment;
using E_CommerceOrderManagement.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceOrderManagement.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;

        public PaymentsController(
            IPaymentService paymentService,
            IOrderService orderService,
            ICustomerService customerService)
        {
            _paymentService = paymentService;
            _orderService = orderService;
            _customerService = customerService;
        }

        // Get the authenticated AppUser ID from the JWT.
        private int? GetCurrentAppUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(userId, out var id) && id > 0
                ? id
                : null;
        }

        // Check whether the authenticated user is an Admin.
        private bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }

        // Process Payment - Admin or Customer (own orders only).
        [HttpPost]
        [Authorize(Roles = "Admin,Customer")]
        [ProducesResponseType(typeof(PaymentResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<PaymentResponseDto>> ProcessPayment(
            [FromBody] CreatePaymentDto dto)
        {
            if (!Enum.IsDefined(typeof(PaymentMethodEnum), dto.PaymentMethod))
            {
                return BadRequest(new ApiErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Invalid payment method."));
            }

            var order = await _orderService.GetByIdAsync(dto.OrderId);

            if (order == null)
            {
                return NotFound(new ApiErrorResponse(
                    StatusCodes.Status404NotFound,
                    "Order not found."));
            }

            // Customers can only pay for their own orders.
            if (!IsAdmin())
            {
                var appUserId = GetCurrentAppUserId();

                if (appUserId == null)
                    return Forbid();

                var isOwner = await _customerService.IsOwnedByUserAsync(
                    order.CustomerId,
                    appUserId.Value);

                if (!isOwner)
                    return Forbid();
            }

            var payment = await _paymentService.ProcessPaymentAsync(dto);

            return CreatedAtAction(
                nameof(GetPaymentById),
                new { id = payment.Id },
                payment);
        }

        // Get Payment By ID - Admin or owning Customer.
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Customer")]
        [ProducesResponseType(typeof(PaymentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<PaymentResponseDto>> GetPaymentById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Invalid payment ID."));
            }

            var payment = await _paymentService.GetByIdAsync(id);

            if (payment == null)
            {
                return NotFound(new ApiErrorResponse(
                    StatusCodes.Status404NotFound,
                    "Payment not found."));
            }

            var order = await _orderService.GetByIdAsync(payment.OrderId);

            if (order == null)
            {
                return NotFound(new ApiErrorResponse(
                    StatusCodes.Status404NotFound,
                    "Order not found."));
            }

            // Customers can only view payments for their own orders.
            if (!IsAdmin())
            {
                var appUserId = GetCurrentAppUserId();

                if (appUserId == null)
                    return Forbid();

                var isOwner = await _customerService.IsOwnedByUserAsync(
                    order.CustomerId,
                    appUserId.Value);

                if (!isOwner)
                    return Forbid();
            }

            return Ok(payment);
        }

        // Get Order Payment History - Admin or owning Customer.
        [HttpGet("order/{orderId:int}")]
        [Authorize(Roles = "Admin,Customer")]
        [ProducesResponseType(typeof(IReadOnlyList<PaymentResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IReadOnlyList<PaymentResponseDto>>> GetOrderPayments(
            int orderId)
        {
            if (orderId <= 0)
            {
                return BadRequest(new ApiErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Invalid order ID."));
            }

            var order = await _orderService.GetByIdAsync(orderId);

            if (order == null)
            {
                return NotFound(new ApiErrorResponse(
                    StatusCodes.Status404NotFound,
                    "Order not found."));
            }

            // Customers can only view payment history for their own orders.
            if (!IsAdmin())
            {
                var appUserId = GetCurrentAppUserId();

                if (appUserId == null)
                    return Forbid();

                var isOwner = await _customerService.IsOwnedByUserAsync(
                    order.CustomerId,
                    appUserId.Value);

                if (!isOwner)
                    return Forbid();
            }

            var payments = await _paymentService.GetOrderPaymentsAsync(orderId);

            return Ok(payments);
        }
    }
}
