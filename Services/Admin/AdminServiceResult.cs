namespace Unimart.Services.Admin;

public class AdminServiceResult
{
    public bool Succeeded => Errors.Count == 0;

    public List<AdminServiceError> Errors { get; } = [];

    public static AdminServiceResult Success()
    {
        return new AdminServiceResult();
    }

    public static AdminServiceResult Failed(params AdminServiceError[] errors)
    {
        var result = new AdminServiceResult();
        result.Errors.AddRange(errors);
        return result;
    }

    public void AddError(string message, string? key = null)
    {
        Errors.Add(new AdminServiceError(key, message));
    }
}

public sealed record AdminServiceError(string? Key, string Message);
