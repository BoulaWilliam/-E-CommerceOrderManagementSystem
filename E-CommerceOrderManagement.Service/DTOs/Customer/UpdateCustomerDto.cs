using System.ComponentModel.DataAnnotations;

namespace E_CommerceOrderManagement.Service.DTOs.Customer
{
    public class UpdateCustomerDto
    {
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}