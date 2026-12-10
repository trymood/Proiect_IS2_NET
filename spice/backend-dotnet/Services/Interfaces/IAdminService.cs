using Spice.Api.DTOs;

namespace Spice.Api.Services.Interfaces;

public interface IAdminService
{
    Task<ServiceResult<List<RoleUpgradeRequestDto>>> GetPendingUpgradeRequestsAsync();
    Task<ServiceResult<MessageResponseDto>> ReviewUpgradeRequestAsync(int requestId, ReviewUpgradeRequestDto dto);
    Task<ServiceResult<List<AdminUserDto>>> GetAllUsersAsync();
    Task<ServiceResult<AdminUserDto>> GetUserByIdAsync(int userId);
    Task<ServiceResult<MessageResponseDto>> ToggleBlockUserAsync(int userId, ToggleBlockUserDto dto);
    Task<ServiceResult<MessageResponseDto>> ChangeUserPasswordAsync(int userId, AdminChangePasswordDto dto);
    Task<ServiceResult<MessageResponseDto>> UpdateUserAsync(int userId, AdminUpdateUserDto dto);
}