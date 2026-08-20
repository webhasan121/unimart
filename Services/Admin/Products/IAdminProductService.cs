using Unimart.ViewModels.Admin.Products;

namespace Unimart.Services.Admin.Products;

public interface IAdminProductService
{
    Task<ProductIndexViewModel> GetIndexAsync();

    Task<ProductFormViewModel> BuildFormModelAsync(ProductFormViewModel? model = null);

    Task<ProductFormViewModel?> GetEditModelAsync(int id);

    Task<AdminServiceResult> CreateAsync(ProductFormViewModel model);

    Task<AdminServiceResult> UpdateAsync(ProductFormViewModel model);

    Task<AdminServiceResult> DeleteAsync(int id);

    Task<AdminServiceResult> DeleteManyAsync(IEnumerable<int> ids);
}

