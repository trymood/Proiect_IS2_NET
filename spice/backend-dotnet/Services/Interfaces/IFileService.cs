using Microsoft.AspNetCore.Http;

namespace Spice.Api.Services.Interfaces;

public interface IFileService
{
    Task<string?> SaveImageAsync(IFormFile? file, string baseUrl);
}