using Microsoft.AspNetCore.Http;

namespace Unimart.Services.Admin.Uploads;

public class AdminFileUploadRequest
{
    public IFormFile? File { get; init; }

    public string Folder { get; init; } = "media";

    public string? ErrorKey { get; init; }

    public IReadOnlySet<string>? AllowedExtensions { get; init; }

    public long? MaxBytes { get; init; }
}

public class AdminMultipleFileUploadRequest
{
    public IEnumerable<IFormFile>? Files { get; init; }

    public string Folder { get; init; } = "media";

    public string? ErrorKey { get; init; }

    public IReadOnlySet<string>? AllowedExtensions { get; init; }

    public int MaxFiles { get; init; } = 10;

    public long? MaxBytes { get; init; }
}
