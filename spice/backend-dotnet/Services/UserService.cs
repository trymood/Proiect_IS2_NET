using Microsoft.EntityFrameworkCore;
using Spice.Api.Data;
using Spice.Api.DTOs;
using Spice.Api.Models;
using Spice.Api.Services.Interfaces;

namespace Spice.Api.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<MessageResponseDto>> UpdateProfileAsync(int currentUserId, UpdateProfileRequestDto dto)
    {
        var user = await _context.Users.FindAsync(currentUserId);
        if (user is null)
            return ServiceResult<MessageResponseDto>.Fail("Utilizator negăsit", 404);

        user.Username = dto.Username;
        user.Age = dto.Age;
        user.ProfilePic = dto.ProfilePic;

        if (!string.IsNullOrWhiteSpace(dto.Password))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 10);

        await _context.SaveChangesAsync();

        return ServiceResult<MessageResponseDto>.Ok(
            new MessageResponseDto { Message = "Profil actualizat cu succes!" });
    }

    public async Task<ServiceResult<CurrentUserProfileDto>> GetCurrentUserProfileAsync(int currentUserId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUserId);

        if (user is null)
            return ServiceResult<CurrentUserProfileDto>.Fail("Utilizator negăsit", 404);

        var followersCount = await _context.Followers.CountAsync(f => f.FollowingId == currentUserId);
        var followingCount = await _context.Followers.CountAsync(f => f.FollowerId == currentUserId);

        return ServiceResult<CurrentUserProfileDto>.Ok(new CurrentUserProfileDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Age = user.Age,
            Role = user.Role.ToString(),
            ProfilePic = user.ProfilePic,
            Followers = followersCount,
            Following = followingCount
        });
    }

    public async Task<ServiceResult<List<UserSummaryDto>>> SearchUsersAsync(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return ServiceResult<List<UserSummaryDto>>.Ok(new List<UserSummaryDto>());

        var users = await _context.Users
            .AsNoTracking()
            .Where(u => u.DeletedAt == null && u.Username.Contains(query))
            .Take(20)
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                Username = u.Username,
                ProfilePic = u.ProfilePic,
                Role = u.Role.ToString()
            })
            .ToListAsync();

        return ServiceResult<List<UserSummaryDto>>.Ok(users);
    }

    public async Task<ServiceResult<PublicUserProfileDto>> GetPublicProfileAsync(int currentUserId, int targetUserId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == targetUserId && u.DeletedAt == null);

        if (user is null)
            return ServiceResult<PublicUserProfileDto>.Fail("Utilizator negăsit", 404);

        var isFollowing = await _context.Followers
            .AnyAsync(f => f.FollowerId == currentUserId && f.FollowingId == targetUserId);

        var followersCount = await _context.Followers.CountAsync(f => f.FollowingId == targetUserId);
        var followingCount = await _context.Followers.CountAsync(f => f.FollowerId == targetUserId);

        return ServiceResult<PublicUserProfileDto>.Ok(new PublicUserProfileDto
        {
            Id = user.Id,
            Username = user.Username,
            Age = user.Age,
            Role = user.Role.ToString(),
            ProfilePic = user.ProfilePic,
            IsFollowing = isFollowing,
            Followers = followersCount,
            Following = followingCount
        });
    }

    public async Task<ServiceResult<MessageResponseDto>> FollowUserAsync(int currentUserId, int targetUserId)
    {
        if (currentUserId == targetUserId)
            return ServiceResult<MessageResponseDto>.Fail("Nu te poți urmări pe tine însuți!", 400);

        var alreadyFollowing = await _context.Followers
            .AnyAsync(f => f.FollowerId == currentUserId && f.FollowingId == targetUserId);

        if (!alreadyFollowing)
        {
            _context.Followers.Add(new Follower
            {
                FollowerId = currentUserId,
                FollowingId = targetUserId,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }

        return ServiceResult<MessageResponseDto>.Ok(
            new MessageResponseDto { Message = "Urmărești acest utilizator." });
    }

    public async Task<ServiceResult<MessageResponseDto>> UnfollowUserAsync(int currentUserId, int targetUserId)
    {
        var follow = await _context.Followers
            .FirstOrDefaultAsync(f => f.FollowerId == currentUserId && f.FollowingId == targetUserId);

        if (follow is not null)
        {
            _context.Followers.Remove(follow);
            await _context.SaveChangesAsync();
        }

        return ServiceResult<MessageResponseDto>.Ok(
            new MessageResponseDto { Message = "Nu mai urmărești acest utilizator." });
    }
}