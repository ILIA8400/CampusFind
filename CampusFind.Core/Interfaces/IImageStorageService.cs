using Microsoft.AspNetCore.Http;

namespace CampusFind.Core.Interfaces;

/// <summary>Stores and removes uploaded item images in wwwroot/uploads/items.</summary>
public interface IImageStorageService
{
    /// <summary>Validates and stores an uploaded image. Returns the web-relative path, or null when no file was provided.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the file fails validation (type or size).</exception>
    Task<string?> SaveItemImageAsync(IFormFile? file);

    /// <summary>Deletes the physical file for a stored web-relative path, if it exists.</summary>
    void DeleteImage(string? relativePath);
}
