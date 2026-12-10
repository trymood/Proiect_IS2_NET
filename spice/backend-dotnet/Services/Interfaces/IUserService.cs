using Spice.Api.DTOs;

namespace Spice.Api.Services.Interfaces;

public interface IUserService
{
    Task<ServiceResult<MessageResponseDto>> UpdateProfileAsync(int currentUserId, UpdateProfileRequestDto dto);
    Task<ServiceResult<CurrentUserProfileDto>> GetCurrentUserProfileAsync(int currentUserId);
    Task<ServiceResult<List<UserSummaryDto>>> SearchUsersAsync(string? query);
    Task<ServiceResult<PublicUserProfileDto>> GetPublicProfileAsync(int currentUserId, int targetUserId);
    Task<ServiceResult<MessageResponseDto>> FollowUserAsync(int currentUserId, int targetUserId);
    Task<ServiceResult<MessageResponseDto>> UnfollowUserAsync(int currentUserId, int targetUserId);
}