using Microsoft.EntityFrameworkCore;
using Spice.Api.Data;
using Spice.Api.DTOs;
using Spice.Api.Models;
using Spice.Api.Services.Interfaces;

namespace Spice.Api.Services;

public class PostService : IPostService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileService _fileService;

    public PostService(ApplicationDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    public async Task<ServiceResult<List<PostViewDto>>> GetFeedAsync(int currentUserId)
    {
        var followedIds = _context.Followers
            .Where(f => f.FollowerId == currentUserId)
            .Select(f => f.FollowingId);

        var posts = await _context.Posts
            .AsNoTracking()
            .Where(p => followedIds.Contains(p.UserId) || p.UserId == currentUserId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PostViewDto
            {
                Id = p.Id,
                UserId = p.UserId,
                Title = p.Title,
                Content = p.Content,
                PostType = p.PostType.ToString(),
                ImageUrl = p.ImageUrl,
                CreatedAt = p.CreatedAt,
                Username = p.User.Username,
                ProfilePic = p.User.ProfilePic,
                LikesCount = p.Likes.Count,
                IsLiked = p.Likes.Any(l => l.UserId == currentUserId),
                IsSaved = p.SavedBy.Any(s => s.UserId == currentUserId)
            })
            .ToListAsync();

        return ServiceResult<List<PostViewDto>>.Ok(posts);
    }

    public async Task<ServiceResult<List<PostViewDto>>> SearchPostsAsync(int currentUserId, string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return ServiceResult<List<PostViewDto>>.Ok(new List<PostViewDto>());

        var posts = await _context.Posts
            .AsNoTracking()
            .Where(p => p.Title.Contains(query) || p.Content.Contains(query))
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PostViewDto
            {
                Id = p.Id,
                UserId = p.UserId,
                Title = p.Title,
                Content = p.Content,
                PostType = p.PostType.ToString(),
                ImageUrl = p.ImageUrl,
                CreatedAt = p.CreatedAt,
                Username = p.User.Username,
                ProfilePic = p.User.ProfilePic,
                LikesCount = p.Likes.Count,
                IsLiked = p.Likes.Any(l => l.UserId == currentUserId),
                IsSaved = p.SavedBy.Any(s => s.UserId == currentUserId)
            })
            .ToListAsync();

        return ServiceResult<List<PostViewDto>>.Ok(posts);
    }

    public async Task<ServiceResult<CreatePostResponseDto>> CreatePostAsync(int currentUserId, CreatePostRequestDto dto, string baseUrl)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Description))
            return ServiceResult<CreatePostResponseDto>.Fail("Titlul și descrierea sunt obligatorii.", 400);

        var uploadedUrl = await _fileService.SaveImageAsync(dto.Image, baseUrl);
        var imageUrl = uploadedUrl ?? dto.ImageUrl;

        var now = DateTime.UtcNow;
        var post = new Post
        {
            UserId = currentUserId,
            Title = dto.Title,
            Content = dto.Description,
            ImageUrl = imageUrl,
            PostType = PostType.GENERAL,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        return ServiceResult<CreatePostResponseDto>.Ok(new CreatePostResponseDto
        {
            Message = "Postare adăugată!",
            Id = post.Id.ToString()
        }, 201);
    }

    public async Task<ServiceResult<MessageResponseDto>> ToggleLikeAsync(int currentUserId, int postId)
    {
        var existing = await _context.PostLikes
            .FirstOrDefaultAsync(l => l.UserId == currentUserId && l.PostId == postId);

        if (existing is not null)
        {
            _context.PostLikes.Remove(existing);
            await _context.SaveChangesAsync();
            return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Unliked" });
        }

        _context.PostLikes.Add(new PostLike
        {
            UserId = currentUserId,
            PostId = postId,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Liked" });
    }

    public async Task<ServiceResult<MessageResponseDto>> ToggleSaveAsync(int currentUserId, int postId)
    {
        var existing = await _context.SavedPosts
            .FirstOrDefaultAsync(s => s.UserId == currentUserId && s.PostId == postId);

        if (existing is not null)
        {
            _context.SavedPosts.Remove(existing);
            await _context.SaveChangesAsync();
            return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Unsaved" });
        }

        _context.SavedPosts.Add(new SavedPost
        {
            UserId = currentUserId,
            PostId = postId,
            SavedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Saved" });
    }

    public async Task<ServiceResult<List<PostViewDto>>> GetUserPostsAsync(int currentUserId, int? targetUserId)
    {
        var userId = targetUserId ?? currentUserId;

        var posts = await _context.Posts
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PostViewDto
            {
                Id = p.Id,
                UserId = p.UserId,
                Title = p.Title,
                Content = p.Content,
                PostType = p.PostType.ToString(),
                ImageUrl = p.ImageUrl,
                CreatedAt = p.CreatedAt,
                LikesCount = p.Likes.Count,
                IsLiked = p.Likes.Any(l => l.UserId == currentUserId),
                IsSaved = p.SavedBy.Any(s => s.UserId == currentUserId)
            })
            .ToListAsync();

        return ServiceResult<List<PostViewDto>>.Ok(posts);
    }

    public async Task<ServiceResult<List<CommentViewDto>>> GetCommentsAsync(int postId)
    {
        var comments = await _context.Comments
            .AsNoTracking()
            .Where(c => c.PostId == postId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CommentViewDto
            {
                Id = c.Id,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                Username = c.User.Username,
                ProfilePic = c.User.ProfilePic
            })
            .ToListAsync();

        return ServiceResult<List<CommentViewDto>>.Ok(comments);
    }

    public async Task<ServiceResult<MessageResponseDto>> AddCommentAsync(int currentUserId, int postId, CreateCommentRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Content))
            return ServiceResult<MessageResponseDto>.Fail("Comentariul nu poate fi gol.", 400);

        _context.Comments.Add(new Comment
        {
            PostId = postId,
            UserId = currentUserId,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Comentariu adăugat!" }, 201);
    }

    public async Task<ServiceResult<PostViewDto>> GetSinglePostAsync(int currentUserId, int postId)
    {
        var post = await _context.Posts
            .AsNoTracking()
            .Where(p => p.Id == postId)
            .Select(p => new PostViewDto
            {
                Id = p.Id,
                UserId = p.UserId,
                Title = p.Title,
                Content = p.Content,
                PostType = p.PostType.ToString(),
                ImageUrl = p.ImageUrl,
                CreatedAt = p.CreatedAt,
                Username = p.User.Username,
                ProfilePic = p.User.ProfilePic,
                LikesCount = p.Likes.Count,
                IsLiked = p.Likes.Any(l => l.UserId == currentUserId),
                IsSaved = p.SavedBy.Any(s => s.UserId == currentUserId)
            })
            .FirstOrDefaultAsync();

        if (post is null)
            return ServiceResult<PostViewDto>.Fail("Rețeta nu a fost găsită.", 404);

        return ServiceResult<PostViewDto>.Ok(post);
    }
}