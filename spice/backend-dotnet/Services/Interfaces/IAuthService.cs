using Spice.Api.DTOs;

namespace Spice.Api.Services.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<MessageResponseDto>> RegisterAsync(RegisterRequestDto dto);
    Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto dto);
    Task<ServiceResult<string>> MagicResetAdminAsync();
}