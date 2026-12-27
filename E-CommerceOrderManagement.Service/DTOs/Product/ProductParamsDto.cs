using System.ComponentModel.DataAnnotations;

namespace E_CommerceOrderManagement.Service.DTOs.Product
{
    // We can use this DTO to get the parameters for filtering
    // and sorting products in the API.
    public class ProductParamsDto
    {
        public string? Search { get; set; }

        [Range(1, int.MaxValue)]
        public int? CategoryId { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MinPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxPrice { get; set; }

        [Range(1, int.MaxValue)]
        public int PageIndex { get; set; } = 1;

        [Range(1, 50)]
        public int PageSize { get; set; } = 10;

        public string? Sort { get; set; }
    }
}