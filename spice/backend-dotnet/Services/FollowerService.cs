using Microsoft.EntityFrameworkCore;
using Spice.Api.Data;
using Spice.Api.DTOs;
using Spice.Api.Models;
using Spice.Api.Services.Interfaces;

namespace Spice.Api.Services;

public class FollowerService : IFollowerService
{
    private readonly ApplicationDbContext _context;

    public FollowerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<MessageResponseDto>> FollowAsync(int followerId, int followedId)
    {
        if (followerId == followedId)
            return ServiceResult<MessageResponseDto>.Fail("Nu te poți urmări pe tine însuți.", 400);

        var userExists = await _context.Users.AnyAsync(u => u.Id == followedId && u.DeletedAt == null);
        if (!userExists)
            return ServiceResult<MessageResponseDto>.Fail("Utilizatorul pe care încerci să-l urmărești nu există.", 404);

        var alreadyFollowing = await _context.Followers
            .AnyAsync(f => f.FollowerId == followerId && f.FollowingId == followedId);

        if (alreadyFollowing)
            return ServiceResult<MessageResponseDto>.Fail("Urmărești deja acest utilizator.", 400);

        _context.Followers.Add(new Follower
        {
            FollowerId = followerId,
            FollowingId = followedId,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Acum urmărești acest utilizator!" });
    }

    public async Task<ServiceResult<MessageResponseDto>> UnfollowAsync(int followerId, int followedId)
    {
        var relation = await _context.Followers
            .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followedId);

        if (relation is null)
            return ServiceResult<MessageResponseDto>.Fail("Nu urmărești acest utilizator.", 400);

        _context.Followers.Remove(relation);
        await _context.SaveChangesAsync();

        return ServiceResult<MessageResponseDto>.Ok(new MessageResponseDto { Message = "Nu mai urmărești acest utilizator." });
    }

    public async Task<ServiceResult<List<UserSummaryDto>>> GetFollowersAsync(int userId)
    {
        var followers = await _context.Followers
            .AsNoTracking()
            .Where(f => f.FollowingId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new UserSummaryDto
            {
                Id = f.FollowerUser.Id,
                Username = f.FollowerUser.Username,
                ProfilePic = f.FollowerUser.ProfilePic,
                Role = f.FollowerUser.Role.ToString()
            })
            .ToListAsync();

        return ServiceResult<List<UserSummaryDto>>.Ok(followers);
    }

    public async Task<ServiceResult<List<UserSummaryDto>>> GetFollowingAsync(int userId)
    {
        var following = await _context.Followers
            .AsNoTracking()
            .Where(f => f.FollowerId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new UserSummaryDto
            {
                Id = f.FollowingUser.Id,
                Username = f.FollowingUser.Username,
                ProfilePic = f.FollowingUser.ProfilePic,
                Role = f.FollowingUser.Role.ToString()
            })
            .ToListAsync();

        return ServiceResult<List<UserSummaryDto>>.Ok(following);
    }
}