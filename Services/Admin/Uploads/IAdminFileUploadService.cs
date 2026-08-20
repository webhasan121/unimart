namespace Unimart.Services.Admin.Uploads;

public interface IAdminFileUploadService
{
    Task<AdminFileUploadResult> UploadAsync(AdminFileUploadRequest request, CancellationToken cancellationToken = default);

    Task<AdminFileUploadResult> UploadManyAsync(AdminMultipleFileUploadRequest request, CancellationToken cancellationToken = default);
}
