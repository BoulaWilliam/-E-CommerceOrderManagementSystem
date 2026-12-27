
using E_CommerceOrderManagement.APIs.Errors;
using E_CommerceOrderManagement.Service.DTOs.Discount;
using E_CommerceOrderManagement.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceOrderManagement.APIs.Controllers
{
    [Authorize]
    public class DiscountsController : BaseController
    {
        private readonly IDiscountService _discountService;

        public DiscountsController(IDiscountService discountService)
        {
            _discountService = discountService;
        }

        // GET: api/Discounts - Admin and Customer
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<DiscountResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllDiscounts()
        {
            var discounts = await _discountService.GetAllAsync();

            return Ok(discounts);
        }

        // GET: api/Discounts/5 - Admin and Customer
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(DiscountResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDiscountById(int id)
        {
            var discount = await _discountService.GetByIdAsync(id);

            if (discount == null)
                return NotFound();

            return Ok(discount);
        }

        // GET: api/Discounts/code/SAVE10 - Admin and Customer
        [HttpGet("code/{code}")]
        [ProducesResponseType(typeof(DiscountResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDiscountByCode(string code)
        {
            var discount = await _discountService.GetByCodeAsync(code);

            if (discount == null)
                return NotFound();

            return Ok(discount);
        }

        // POST: api/Discounts - Admin Only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(DiscountResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateDiscount(CreateDiscountDto dto)
        {
            var discount = await _discountService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetDiscountById),
                new { id = discount.Id },
                discount);
        }

        // PUT: api/Discounts/5 - Admin Only
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(DiscountResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDiscount(
            int id,
            UpdateDiscountDto dto)
        {
            var discount = await _discountService.UpdateAsync(id, dto);

            return Ok(discount);
        }

        // DELETE: api/Discounts/5 - Admin Only
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteDiscount(int id)
        {
            await _discountService.DeleteAsync(id);

            return NoContent();
        }

        // PATCH: api/Discounts/5/activate - Admin Only
        [HttpPatch("{id:int}/activate")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ActivateDiscount(int id)
        {
            await _discountService.ActivateAsync(id);

            return NoContent();
        }

        // PATCH: api/Discounts/5/deactivate - Admin Only
        [HttpPatch("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeactivateDiscount(int id)
        {
            await _discountService.DeactivateAsync(id);

            return NoContent();
        }
    }
}
