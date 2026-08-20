using Unimart.ViewModels.Admin.Attributes;

namespace Unimart.Services.Admin.Attributes;

public interface IAdminAttributeService
{
    Task<AttributeIndexViewModel> GetIndexAsync();
    AttributeFormViewModel BuildFormModel(AttributeFormViewModel? model = null);
    Task<AttributeFormViewModel?> GetEditModelAsync(int id);
    Task<AdminServiceResult> CreateAsync(AttributeFormViewModel model);
    Task<AdminServiceResult> UpdateAsync(AttributeFormViewModel model);
    Task<AdminServiceResult> DeleteManyAsync(IEnumerable<int> ids);
}
