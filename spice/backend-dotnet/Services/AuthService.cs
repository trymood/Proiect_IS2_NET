using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Spice.Api.Data;
using Spice.Api.DTOs;
using Spice.Api.Models;
using Spice.Api.Services.Interfaces;

namespace Spice.Api.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(ApplicationDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<ServiceResult<MessageResponseDto>> RegisterAsync(RegisterRequestDto dto)
    {
        var exists = await _context.Users
            .AnyAsync(u => u.Email == dto.Email || u.Username == dto.Username);

        if (exists)
            return ServiceResult<MessageResponseDto>.Fail(
                "Acest email sau nume de utilizator există deja în sistem!", 400);

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 10),
            Age = dto.Age,
            Role = UserRole.AMATOR,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return ServiceResult<MessageResponseDto>.Ok(
            new MessageResponseDto { Message = "Cont creat cu succes! Te poți autentifica." }, 201);
    }

    public async Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email && u.DeletedAt == null);

        if (user is null)
            return ServiceResult<LoginResponseDto>.Fail("Utilizator inexistent.", 400);

        if (user.IsBlocked)
            return ServiceResult<LoginResponseDto>.Fail("Cont blocat temporar (Soft Block).", 403);

        var validPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        if (!validPassword)
        {
            user.FailedAttempts += 1;
            if (user.FailedAttempts >= 5)
                user.IsBlocked = true;

            await _context.SaveChangesAsync();
            return ServiceResult<LoginResponseDto>.Fail("Parolă incorectă.", 400);
        }

        user.FailedAttempts = 0;
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);

        return ServiceResult<LoginResponseDto>.Ok(new LoginResponseDto
        {
            Token = token,
            User = new AuthUserDto
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role.ToString()
            }
        });
    }

    public async Task<ServiceResult<string>> MagicResetAdminAsync()
    {
        var admin = await _context.Users.FirstOrDefaultAsync(u => u.Email == "admin@spice.ro");
        if (admin is null)
            return ServiceResult<string>.Fail("Contul de admin nu a fost găsit.", 404);

        admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123", workFactor: 10);
        admin.FailedAttempts = 0;
        admin.IsBlocked = false;

        await _context.SaveChangesAsync();

        return ServiceResult<string>.Ok(
            "<h1>GATA! Parola adminului a fost resetată la: <b>admin123</b></h1><p>Te poți întoarce pe platformă să te loghezi.</p>");
    }

    private string GenerateJwtToken(User user)
    {
        var secret = _config["Jwt:Secret"] ?? Environment.GetEnvironmentVariable("JWT_SECRET") ?? "spice_super_secret_key_min_32_chars!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("id", user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("role", user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}