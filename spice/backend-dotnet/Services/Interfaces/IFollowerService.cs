using Spice.Api.DTOs;

namespace Spice.Api.Services.Interfaces;

public interface IFollowerService
{
    Task<ServiceResult<MessageResponseDto>> FollowAsync(int followerId, int followedId);
    Task<ServiceResult<MessageResponseDto>> UnfollowAsync(int followerId, int followedId);
    Task<ServiceResult<List<UserSummaryDto>>> GetFollowersAsync(int userId);
    Task<ServiceResult<List<UserSummaryDto>>> GetFollowingAsync(int userId);
}