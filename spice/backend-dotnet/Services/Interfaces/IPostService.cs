using Spice.Api.DTOs;

namespace Spice.Api.Services.Interfaces;

public interface IPostService
{
    Task<ServiceResult<List<PostViewDto>>> GetFeedAsync(int currentUserId);
    Task<ServiceResult<List<PostViewDto>>> SearchPostsAsync(int currentUserId, string? query);
    Task<ServiceResult<CreatePostResponseDto>> CreatePostAsync(int currentUserId, CreatePostRequestDto dto, string baseUrl);
    Task<ServiceResult<MessageResponseDto>> ToggleLikeAsync(int currentUserId, int postId);
    Task<ServiceResult<MessageResponseDto>> ToggleSaveAsync(int currentUserId, int postId);
    Task<ServiceResult<List<PostViewDto>>> GetUserPostsAsync(int currentUserId, int? targetUserId);
    Task<ServiceResult<List<CommentViewDto>>> GetCommentsAsync(int postId);
    Task<ServiceResult<MessageResponseDto>> AddCommentAsync(int currentUserId, int postId, CreateCommentRequestDto dto);
    Task<ServiceResult<PostViewDto>> GetSinglePostAsync(int currentUserId, int postId);
}