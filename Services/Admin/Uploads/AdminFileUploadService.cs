using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Unimart.Services.Admin.Uploads;

public class AdminFileUploadService : IAdminFileUploadService
{
    private const long DefaultMaxBytes = 5 * 1024 * 1024;

    private static readonly HashSet<string> DefaultAllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp",
        ".gif"
    };

    private readonly IWebHostEnvironment _environment;

    public AdminFileUploadService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<AdminFileUploadResult> UploadAsync(AdminFileUploadRequest request, CancellationToken cancellationToken = default)
    {
        if (request.File is null || request.File.Length == 0)
        {
            return AdminFileUploadResult.Success();
        }

        var validationError = Validate(request.File, request.AllowedExtensions, request.MaxBytes, request.ErrorKey);
        if (validationError is not null)
        {
            return validationError;
        }

        var url = await SaveFileAsync(request.File, request.Folder, cancellationToken);
        return AdminFileUploadResult.Success(url);
    }

    public async Task<AdminFileUploadResult> UploadManyAsync(AdminMultipleFileUploadRequest request, CancellationToken cancellationToken = default)
    {
        var files = request.Files?
            .Where(file => file is not null && file.Length > 0)
            .ToList() ?? [];

        if (files.Count == 0)
        {
            return AdminFileUploadResult.Success([]);
        }

        if (files.Count > request.MaxFiles)
        {
            return AdminFileUploadResult.Failed($"You can upload up to {request.MaxFiles} files.", request.ErrorKey);
        }

        var urls = new List<string>();
        foreach (var file in files)
        {
            var validationError = Validate(file, request.AllowedExtensions, request.MaxBytes, request.ErrorKey);
            if (validationError is not null)
            {
                return validationError;
            }

            urls.Add(await SaveFileAsync(file, request.Folder, cancellationToken));
        }

        return AdminFileUploadResult.Success(urls);
    }

    private static AdminFileUploadResult? Validate(
        IFormFile file,
        IReadOnlySet<string>? allowedExtensions,
        long? maxBytes,
        string? errorKey)
    {
        var extension = Path.GetExtension(file.FileName);
        var allowed = allowedExtensions ?? DefaultAllowedExtensions;
        if (string.IsNullOrWhiteSpace(extension) || !allowed.Contains(extension))
        {
            return AdminFileUploadResult.Failed("This file type is not allowed.", errorKey);
        }

        var limit = maxBytes ?? DefaultMaxBytes;
        if (file.Length > limit)
        {
            var mb = limit / 1024 / 1024;
            return AdminFileUploadResult.Failed($"File size must be {mb}MB or less.", errorKey);
        }

        return null;
    }

    private async Task<string> SaveFileAsync(IFormFile file, string folder, CancellationToken cancellationToken)
    {
        var safeFolder = ToSafeFolder(folder);
        var year = DateTime.UtcNow.ToString("yyyy");
        var month = DateTime.UtcNow.ToString("MM");
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
            ? Path.Combine(_environment.ContentRootPath, "wwwroot")
            : _environment.WebRootPath;
        var targetDirectory = Path.Combine(webRoot, "uploads", "admin", safeFolder, year, month);

        Directory.CreateDirectory(targetDirectory);

        var fullPath = Path.Combine(targetDirectory, fileName);
        await using var stream = File.Create(fullPath);
        await file.CopyToAsync(stream, cancellationToken);

        return $"/uploads/admin/{safeFolder}/{year}/{month}/{fileName}";
    }

    private static string ToSafeFolder(string folder)
    {
        var segments = folder
            .Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(SanitizeSegment)
            .Where(segment => !string.IsNullOrWhiteSpace(segment));

        var safeFolder = string.Join("/", segments);
        return string.IsNullOrWhiteSpace(safeFolder) ? "media" : safeFolder;
    }

    private static string SanitizeSegment(string segment)
    {
        var chars = segment
            .Where(character => char.IsLetterOrDigit(character) || character is '-' or '_')
            .ToArray();

        return new string(chars).ToLowerInvariant();
    }
}
