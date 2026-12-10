using Microsoft.EntityFrameworkCore;
using Spice.Api.Data;
using Spice.Api.DTOs;
using Spice.Api.Models;
using Spice.Api.Services.Interfaces;

namespace Spice.Api.Services;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _context;

    public AdminService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<List<RoleUpgradeRequestDto>>> GetPendingUpgradeRequestsAsync()
    {
        var requests = await _context.RoleUpgradeRequests
            .AsNoTracking()
            .Where(r => r.Status == RequestStatus.PENDING)
            .Select(r => new RoleUpgradeRequestDto
            {
                Id = r.Id,
                UserId = r.UserId,
                Status = r.Status.ToString(),
                RequestedAt = r.RequestedAt,
                ReviewedAt = r.ReviewedAt
            })
            .ToListAsync();

        return ServiceResult<List<RoleUpgradeRequestDto>>.Ok(requests);
    }

    public async Task<ServiceResult<MessageResponseDto>> ReviewUpgradeRequestAsync(int requestId, ReviewUpgradeRequestDto dto)
    {
        if (!Enum.TryParse<RequestStatus>(dto.Status, ignoreCase: true, out var newStatus)
            || (newStatus != RequestStatus.APPROVED && newStatus != RequestStatus.REJECTED))
        {
            return ServiceResult<MessageResponseDto>.Fail("Status invalid. Folosește APPROVED sau REJECTED.", 400);
        }

        var request = await _context.RoleUpgradeRequests
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request is null)
            return ServiceResult<MessageResponseDto>.Fail("Cererea nu a fost găsită.", 404);

        request.Status = newStatus;
        request.ReviewedAt = DateTime.UtcNow;

        if (newStatus == RequestStatus.APPROVED)
            request.User.Role = UserRole.EXPERT;

        await _context.SaveChangesAsync();

        return ServiceResult<MessageResponseDto>.Ok(
            new MessageResponseDto { Message = $"Cererea a fost marcată ca {newStatus}." });
    }

    public async Task<ServiceResult<List<AdminUserDto>>> GetAllUsersAsync()
    {
        var users = await _context.Users
            .AsNoTracking()
            .Where(u => u.DeletedAt == null)
            .Select(u => new AdminUserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Age = u.Age,
                Role = u.Role.ToString(),
                IsVerified = u.IsVerified,
                IsBlocked = u.IsBlocked,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return ServiceResult<List<AdminUserDto>>.Ok(users);
    }

    public async Task<ServiceResult<AdminUserDto>> GetUserByIdAsync(int userId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId && u.DeletedAt == null)
            .Select(u => new AdminUserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Age = u.Age,
                Role = u.Role.ToString(),
                IsVerified = u.IsVerified,
                IsBlocked = u.IsBlocked,
                CreatedAt = u.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (user is null)
            return ServiceResult<AdminUserDto>.Fail("Utilizator nu gasit.", 404);

        return ServiceResult<AdminUserDto>.Ok(user);
    }

    public async Task<ServiceResult<MessageResponseDto>> ToggleBlockUserAsync(int userId, ToggleBlockUserDto dto)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user is null)
            return ServiceResult<MessageResponseDto>.Fail("Utilizator nu gasit.", 404);

        if (user.Role == UserRole.ADMINISTRATOR)
            return ServiceResult<MessageResponseDto>.Fail("Nu poti bloca un administrator.", 403);

        user.IsBlocked = dto.IsBlocked;
        await _context.SaveChangesAsync();

        var action = dto.IsBlocked ? "blocat" : "deblocat";
        return ServiceResult<MessageResponseDto>.Ok(
            new MessageResponseDto { Message = $"Utilizatorul a fost {action} cu succes." });
    }

    public async Task<ServiceResult<MessageResponseDto>> ChangeUserPasswordAsync(int userId, AdminChangePasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 6)
            return ServiceResult<MessageResponseDto>.Fail("Parola trebuie sa aiba cel putin 6 caractere.", 400);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.DeletedAt == null);
        if (user is null)
            return ServiceResult<MessageResponseDto>.Fail("Utilizator nu gasit.", 404);

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword, workFactor: 10);
        user.FailedAttempts = 0;
        await _context.SaveChangesAsync();

        return ServiceResult<MessageResponseDto>.Ok(
            new MessageResponseDto { Message = "Parola a fost schimbata cu succes." });
    }

    public async Task<ServiceResult<MessageResponseDto>> UpdateUserAsync(int userId, AdminUpdateUserDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.DeletedAt == null);
        if (user is null)
            return ServiceResult<MessageResponseDto>.Fail("Utilizator nu gasit.", 404);

        var hasUpdates = false;

        if (dto.Username is not null)
        {
            var usernameTaken = await _context.Users.AnyAsync(u => u.Username == dto.Username && u.Id != userId);
            if (usernameTaken)
                return ServiceResult<MessageResponseDto>.Fail("Email sau username deja folosit.", 400);

            user.Username = dto.Username;
            hasUpdates = true;
        }

        if (dto.Email is not null)
        {
            var emailTaken = await _context.Users.AnyAsync(u => u.Email == dto.Email && u.Id != userId);
            if (emailTaken)
                return ServiceResult<MessageResponseDto>.Fail("Email sau username deja folosit.", 400);

            user.Email = dto.Email;
            hasUpdates = true;
        }

        if (dto.Age.HasValue)
        {
            user.Age = dto.Age.Value;
            hasUpdates = true;
        }

        if (dto.Role is not null)
        {
            if (!Enum.TryParse<UserRole>(dto.Role, ignoreCase: false, out var parsedRole))
                return ServiceResult<MessageResponseDto>.Fail("Rol invalid.", 400);

            user.Role = parsedRole;
            hasUpdates = true;
        }

        if (!hasUpdates)
            return ServiceResult<MessageResponseDto>.Fail("Niciun camp pentru actualizare.", 400);

        await _context.SaveChangesAsync();
        return ServiceResult<MessageResponseDto>.Ok(
            new MessageResponseDto { Message = "Datele utilizatorului au fost actualizate." });
    }
}