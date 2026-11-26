using CampusFind.Core.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CampusFind.Infrastructure.Services;

/// <summary>Stores item images under wwwroot/uploads/items with strict validation.</summary>
public class ImageStorageService : IImageStorageService
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private const string UploadFolder = "uploads/items";

    private static readonly Dictionary<string, string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp"
    };

    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ImageStorageService> _logger;

    public ImageStorageService(IWebHostEnvironment environment, ILogger<ImageStorageService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string?> SaveItemImageAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            return null;
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new InvalidOperationException("حجم تصویر نباید از ۵ مگابایت بیشتر باشد.");
        }

        // Never trust the client file name: use only its extension, validated against a whitelist.
        var extension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.TryGetValue(extension, out var expectedMimeType))
        {
            throw new InvalidOperationException("فقط تصاویر JPG، JPEG، PNG و WEBP قابل قبول هستند.");
        }

        if (!string.Equals(file.ContentType, expectedMimeType, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("نوع محتوای فایل با فرمت‌های تصویری مجاز مطابقت ندارد.");
        }

        // Verify the file signature (magic bytes) so a renamed non-image file is rejected.
        await using var stream = file.OpenReadStream();
        if (!HasValidImageSignature(stream, extension))
        {
            throw new InvalidOperationException("فایل بارگذاری‌شده یک تصویر معتبر نیست.");
        }

        var uploadsRoot = Path.Combine(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"), UploadFolder);
        Directory.CreateDirectory(uploadsRoot);

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadsRoot, fileName);

        stream.Position = 0;
        await using var target = new FileStream(fullPath, FileMode.CreateNew);
        await stream.CopyToAsync(target);

        return $"/{UploadFolder}/{fileName}";
    }

    public void DeleteImage(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        // Only allow deleting files inside the uploads folder, guarding against path traversal.
        if (!relativePath.StartsWith($"/{UploadFolder}/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fileName = Path.GetFileName(relativePath);
        var fullPath = Path.Combine(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"), UploadFolder, fileName);

        try
        {
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
        catch (IOException ex)
        {
            // A failed cleanup must never break the main workflow.
            _logger.LogWarning(ex, "Could not delete image file {Path}", fullPath);
        }
    }

    private static bool HasValidImageSignature(Stream stream, string extension)
    {
        Span<byte> buffer = stackalloc byte[12];
        var read = stream.Read(buffer);
        if (read < 12)
        {
            return false;
        }

        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => buffer[0] == 0xFF && buffer[1] == 0xD8 && buffer[2] == 0xFF,
            ".png" => buffer[0] == 0x89 && buffer[1] == 0x50 && buffer[2] == 0x4E && buffer[3] == 0x47,
            ".webp" => buffer[0] == 0x52 && buffer[1] == 0x49 && buffer[2] == 0x46 && buffer[3] == 0x46
                       && buffer[8] == 0x57 && buffer[9] == 0x45 && buffer[10] == 0x42 && buffer[11] == 0x50,
            _ => false
        };
    }
}
