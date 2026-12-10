using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace Spice.Api.DTOs;

public class GroupListItemDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("cover_pic")]
    public string? CoverPic { get; set; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("creator_name")]
    public string CreatorName { get; set; } = string.Empty;

    [JsonPropertyName("is_member")]
    public int IsMember { get; set; } // 1 sau 0, conform groups.js
}

public class GroupDetailsDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("created_by")]
    public int CreatedBy { get; set; }

    [JsonPropertyName("cover_pic")]
    public string? CoverPic { get; set; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("creator_name")]
    public string CreatorName { get; set; } = string.Empty;

    [JsonPropertyName("isMember")]
    public bool IsMember { get; set; }

    [JsonPropertyName("memberRole")]
    public string? MemberRole { get; set; }

    [JsonPropertyName("member_count")]
    public int MemberCount { get; set; }
}

public class CreateGroupRequestDto
{
    [Required]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("cover_pic")]
    public string? CoverPic { get; set; }
}

public class CreateGroupResponseDto
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class CreateGroupPostRequestDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    // Numele câmpului din form-data în groups.js este "post_type"
    public string? PostType { get; set; }

    public IFormFile? Image { get; set; }
}

public class EligibleSuccessorDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
}

public class LeaveGroupRequestDto
{
    [JsonPropertyName("successorId")]
    public int? SuccessorId { get; set; }
}