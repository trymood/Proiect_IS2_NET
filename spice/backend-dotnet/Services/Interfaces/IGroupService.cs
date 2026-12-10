using Spice.Api.DTOs;

namespace Spice.Api.Services.Interfaces;

public interface IGroupService
{
    Task<ServiceResult<List<GroupListItemDto>>> GetAllGroupsAsync(int currentUserId);
    Task<ServiceResult<CreateGroupResponseDto>> CreateGroupAsync(int currentUserId, CreateGroupRequestDto dto);
    Task<ServiceResult<GroupDetailsDto>> GetGroupDetailsAsync(int currentUserId, int groupId);
    Task<ServiceResult<MessageResponseDto>> JoinGroupAsync(int currentUserId, int groupId);
    Task<ServiceResult<List<PostViewDto>>> GetGroupPostsAsync(int currentUserId, int groupId);
    Task<ServiceResult<MessageResponseDto>> CreateGroupPostAsync(int currentUserId, int groupId, CreateGroupPostRequestDto dto, string baseUrl);
    Task<ServiceResult<List<EligibleSuccessorDto>>> GetEligibleSuccessorsAsync(int currentUserId, int groupId);
    Task<ServiceResult<MessageResponseDto>> LeaveGroupAsync(int currentUserId, int groupId, int? successorId);
}