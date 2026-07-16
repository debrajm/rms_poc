using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ILookupService
    {
        Task<List<LookupViewModel>> GetByLookupCategory(string lookupCategory);

        Task<IList<LookupViewModelV2>> GetLookupbyLookupCategory(string lookupCategory);

        Task<List<Lookup>> GetLookupCategoryList(string lookupCategory);

    }
}
