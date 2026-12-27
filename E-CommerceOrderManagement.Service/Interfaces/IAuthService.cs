using E_CommerceOrderManagement.Service.DTOs.Auth;

namespace E_CommerceOrderManagement.Service.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}