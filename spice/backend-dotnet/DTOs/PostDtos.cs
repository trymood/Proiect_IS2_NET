using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace Spice.Api.DTOs;

public class CreatePostRequestDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    // În posts.js câmpul trimis de frontend este "description"
    [Required]
    public string Description { get; set; } = string.Empty;

    // Suportă atât fișier uploadat (multipart/form-data), cât și URL text
    public IFormFile? Image { get; set; }
    public string? ImageUrl { get; set; }
}

public class CreatePostResponseDto
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class PostViewDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("user_id")]
    public int UserId { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    [JsonPropertyName("post_type")]
    public string? PostType { get; set; }

    [JsonPropertyName("image_url")]
    public string? ImageUrl { get; set; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("profile_pic")]
    public string? ProfilePic { get; set; }

    [JsonPropertyName("likes_count")]
    public int LikesCount { get; set; }

    [JsonPropertyName("is_liked")]
    public bool IsLiked { get; set; }

    [JsonPropertyName("is_saved")]
    public bool IsSaved { get; set; }
}

public class CommentViewDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("profile_pic")]
    public string? ProfilePic { get; set; }
}

public class CreateCommentRequestDto
{
    [Required]
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}