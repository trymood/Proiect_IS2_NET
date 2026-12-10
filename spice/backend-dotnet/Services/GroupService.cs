using Microsoft.EntityFrameworkCore;
using Spice.Api.Data;
using Spice.Api.DTOs;
using Spice.Api.Models;
using Spice.Api.Services.Interfaces;

namespace Spice.Api.Services;

public class GroupService : IGroupService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileService _fileService;

    public GroupService(ApplicationDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    public async Task<ServiceResult<List<GroupListItemDto>>> GetAllGroupsAsync(int currentUserId)
    {
        var groups = await _context.CookingGroups
            .AsNoTracking()
            .OrderByDescending(g => g.CreatedAt)
            .Select(g => new GroupListItemDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                CoverPic = g.CoverPic,
                CreatedAt = g.CreatedAt,
                CreatorName = g.Creator.Username,
                IsMember = g.Members.Any(m => m.UserId == currentUserId) ? 1 : 0
            })
            .ToListAsync();

        return ServiceResult<List<GroupListItemDto>>.Ok(groups);
    }

    public async Task<ServiceResult<CreateGroupResponseDto>> CreateGroupAsync(int currentUserId, CreateGroupRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return ServiceResult<CreateGroupResponseDto>.Fail("Numele grupului este obligatoriu!", 400);

        var now = DateTime.UtcNow;
        var group = new CookingGroup
        {
            Name = dto.Name,
            Description = dto.Description,
            CoverPic = dto.CoverPic,
            CreatedBy = currentUserId,
            CreatedAt = now
        };

        _context.CookingGroups.Add(group);
        await _context.SaveChangesAsync();

        _context.GroupMembers.Add(new GroupMember
        {
            GroupId = group.Id,
            UserId = currentUserId,
            Role = GroupRole.ADMIN,
            JoinedAt = now
        });
        await _context.SaveChangesAsync();

        return ServiceResult<CreateGroupResponseDto>.Ok(new CreateGroupResponseDto
        {
            Message = "Grup creat cu succes",
            Id = group.Id.ToString()
        }, 201);
    }

    public async Task<ServiceResult<GroupDetailsDto>> GetGroupDetailsAsync(int currentUserId, int groupId)
    {
        var group = await _context.CookingGroups
            .AsNoTracking()
            .Where(g => g.Id == groupId)
            .Select(g => new GroupDetailsDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                CreatedBy = g.CreatedBy,
                CoverPic = g.CoverPic,
                CreatedAt = g.CreatedAt,
                CreatorName = g.Creator.Username,
                IsMember = g.Members.Any(m => m.UserId == currentUserId),
                MemberRole = g.Members
                    .Where(m => m.UserId == currentUserId)
                    .Select(m => m.Role.ToString())
                    .FirstOrDefault(),
                MemberCount = g.Members.Count
            })
            .FirstOrDefaultAsync();

        if (group is null)
            return ServiceResult<GroupDetailsDto>.Fail("Grupul nu a fost găsit.", 404);

        return ServiceResult<GroupDetailsDto>.Ok(group);
    }

    public async Task<ServiceResult<MessageResponseDto>> JoinGroupAsync(int currentUserId, int groupId)
    {
        var groupExists = await _context.CookingGroups.AnyAsync(g => g.Id == groupId);
        if (!groupExists)
            return ServiceResult<MessageResponseDto>.Fail("Grupul nu există.", 404);

        var alreadyMember = await _context.GroupMembers
            .AnyAsync(gm => gm.GroupId == groupId && gm.UserId == currentUserId);

        if (alreadyMember)
            return ServiceResult<MessageResponseDto>.Fail("Ești deja membru al acestui grup.", 400);

        _context.GroupMembers.Add(new GroupMember
        {
            GroupId = groupId,
            UserId = currentUserId,
            Role = GroupRole.MEMBER,
            JoinedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Te-ai alăturat grupului cu succes!" });
    }

    public async Task<ServiceResult<List<PostViewDto>>> GetGroupPostsAsync(int currentUserId, int groupId)
    {
        var posts = await _context.Posts
            .AsNoTracking()
            .Where(p => p.GroupId == groupId)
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

    public async Task<ServiceResult<MessageResponseDto>> CreateGroupPostAsync(int currentUserId, int groupId, CreateGroupPostRequestDto dto, string baseUrl)
    {
        var imageUrl = await _fileService.SaveImageAsync(dto.Image, baseUrl);

        var postType = Enum.TryParse<PostType>(dto.PostType, ignoreCase: true, out var parsed)
            ? parsed
            : PostType.GENERAL;

        var now = DateTime.UtcNow;
        _context.Posts.Add(new Post
        {
            GroupId = groupId,
            UserId = currentUserId,
            Title = dto.Title,
            Content = dto.Content,
            PostType = postType,
            ImageUrl = imageUrl,
            CreatedAt = now,
            UpdatedAt = now
        });

        await _context.SaveChangesAsync();
        return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Postare adăugată cu succes" }, 201);
    }

    public async Task<ServiceResult<List<EligibleSuccessorDto>>> GetEligibleSuccessorsAsync(int currentUserId, int groupId)
    {
        var successors = await _context.GroupMembers
            .AsNoTracking()
            .Where(gm => gm.GroupId == groupId
                      && gm.UserId != currentUserId
                      && (gm.User.Role == UserRole.EXPERT || gm.User.Role == UserRole.ADMINISTRATOR))
            .Select(gm => new EligibleSuccessorDto
            {
                Id = gm.User.Id,
                Username = gm.User.Username
            })
            .ToListAsync();

        return ServiceResult<List<EligibleSuccessorDto>>.Ok(successors);
    }

    public async Task<ServiceResult<MessageResponseDto>> LeaveGroupAsync(int currentUserId, int groupId, int? successorId)
    {
        var membership = await _context.GroupMembers
            .FirstOrDefaultAsync(gm => gm.GroupId == groupId && gm.UserId == currentUserId);

        if (membership is null)
            return ServiceResult<MessageResponseDto>.Fail("Nu ești membru al acestui grup.", 400);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            if (successorId.HasValue)
            {
                var successor = await _context.GroupMembers
                    .FirstOrDefaultAsync(gm => gm.GroupId == groupId && gm.UserId == successorId.Value);

                if (successor is not null)
                    successor.Role = GroupRole.ADMIN;
            }

            _context.GroupMembers.Remove(membership);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Ai părăsit grupul." });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}