using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ILookupRepository : IRepository<Lookup>
    {
        Task<List<LookupViewModel>> GetByLookupCategory(string lookupCategory, string? utilityType);
        Task<List<Lookup>> GetLookupCategoryList(string lookupCategory, string? utilityType);
        Task<IList<LookupViewModelV2>> GetLookupbyLookupCategory(string category, string? utilityType);
        Task<Lookup> GetLookupBySyscode(string syscode);
    }
}
