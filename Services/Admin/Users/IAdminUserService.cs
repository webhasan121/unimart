using Unimart.ViewModels.Admin.Users;

namespace Unimart.Services.Admin.Users;

public interface IAdminUserService
{
    Task<UserIndexViewModel> GetIndexAsync();

    Task<UserCreateViewModel> BuildCreateModelAsync(UserCreateViewModel? model = null);

    Task<UserCreateViewModel?> GetEditModelAsync(string id);

    Task<AdminServiceResult> CreateAsync(UserCreateViewModel model);

    Task<AdminServiceResult> UpdateAsync(UserCreateViewModel model);
    Task<AdminServiceResult> DeleteManyAsync(IEnumerable<string> ids);
}
