using Unimart.ViewModels.Admin.Categories;

namespace Unimart.Services.Admin.Categories;

public interface IAdminCategoryService
{
    Task<CategoryIndexViewModel> GetIndexAsync();
    CategoryFormViewModel BuildFormModel(CategoryFormViewModel? model = null);
    Task<CategoryFormViewModel?> GetEditModelAsync(int id);
    Task<AdminServiceResult> CreateAsync(CategoryFormViewModel model);
    Task<AdminServiceResult> UpdateAsync(CategoryFormViewModel model);
    Task<AdminServiceResult> DeleteAsync(int id);
    Task<AdminServiceResult> DeleteManyAsync(IEnumerable<int> ids);
}
