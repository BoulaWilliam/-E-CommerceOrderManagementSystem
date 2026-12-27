using E_CommerceOrderManagement.Core.Auth;

namespace E_CommerceOrderManagement.Service.DTOs.Auth
{
    public class AuthResponseDto
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public UserRoleEnum Role { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}