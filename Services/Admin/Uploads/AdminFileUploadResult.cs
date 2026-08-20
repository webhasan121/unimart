namespace Unimart.Services.Admin.Uploads;

public class AdminFileUploadResult
{
    public bool Succeeded => Errors.Count == 0;

    public string? Url { get; set; }

    public List<string> Urls { get; } = [];

    public List<AdminFileUploadError> Errors { get; } = [];

    public static AdminFileUploadResult Success(string? url = null)
    {
        return new AdminFileUploadResult { Url = url };
    }

    public static AdminFileUploadResult Success(IEnumerable<string> urls)
    {
        var result = new AdminFileUploadResult();
        result.Urls.AddRange(urls);

        return result;
    }

    public static AdminFileUploadResult Failed(string message, string? key = null)
    {
        var result = new AdminFileUploadResult();
        result.Errors.Add(new AdminFileUploadError(key, message));

        return result;
    }
}

public sealed record AdminFileUploadError(string? Key, string Message);
