using System.Text.Json.Serialization;

namespace Spice.Api.DTOs;

public class MessageResponseDto
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

public class ErrorResponseDto
{
    [JsonPropertyName("error")]
    public string Error { get; set; } = string.Empty;
}