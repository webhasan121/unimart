using Unimart.ViewModels.Admin.Brands;

namespace Unimart.Services.Admin.Brands;

public interface IAdminBrandService
{
    Task<BrandIndexViewModel> GetIndexAsync();
    Task<BrandFormViewModel> BuildFormModelAsync(BrandFormViewModel? model = null);
    Task<BrandFormViewModel?> GetEditModelAsync(int id);
    Task<AdminServiceResult> CreateAsync(BrandFormViewModel model);
    Task<AdminServiceResult> UpdateAsync(BrandFormViewModel model);
    Task<AdminServiceResult> DeleteAsync(int id);
    Task<AdminServiceResult> DeleteManyAsync(IEnumerable<int> ids);
}
