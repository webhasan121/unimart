using Unimart.ViewModels.Admin.Roles;

namespace Unimart.Services.Admin.Roles;

public interface IAdminRoleService
{
    Task<RoleIndexViewModel> GetIndexAsync();

    RoleFormViewModel BuildCreateModel(RoleFormViewModel? model = null);

    Task<RoleFormViewModel?> GetEditModelAsync(string id);

    Task<AdminServiceResult> CreateAsync(RoleFormViewModel model);

    Task<AdminServiceResult> UpdateAsync(RoleFormViewModel model);
}
