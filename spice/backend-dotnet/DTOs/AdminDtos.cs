using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Spice.Api.DTOs;

public class RoleUpgradeRequestDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("user_id")]
    public int UserId { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("requested_at")]
    public DateTime RequestedAt { get; set; }

    [JsonPropertyName("reviewed_at")]
    public DateTime? ReviewedAt { get; set; }
}

public class ReviewUpgradeRequestDto
{
    [Required]
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty; // "APPROVED" sau "REJECTED"
}

public class AdminUserDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("age")]
    public int? Age { get; set; }

    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    [JsonPropertyName("is_verified")]
    public bool IsVerified { get; set; }

    [JsonPropertyName("is_blocked")]
    public bool IsBlocked { get; set; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
}

public class ToggleBlockUserDto
{
    [JsonPropertyName("is_blocked")]
    public bool IsBlocked { get; set; }
}

public class AdminChangePasswordDto
{
    [Required, MinLength(6)]
    [JsonPropertyName("newPassword")]
    public string NewPassword { get; set; } = string.Empty;
}

public class AdminUpdateUserDto
{
    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [EmailAddress]
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("age")]
    public int? Age { get; set; }

    [JsonPropertyName("role")]
    public string? Role { get; set; }
}