using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ITariffCategoryRepository : IRepository<Tariffcategory>
    {
        Task<IList<TariffCategoryViewModel>> GetAllTariffCategory(BaseSearchShortParams paramsObj);
        TariffCategoryViewModel GetTariffCategoryById(int tariffCategoryId);
        Task<int> CheckTariffCategoryCodeExistance(int tariffCategoryId, string tariffCategoryCode);
        Task<IList<TariffCategoryTariffComponentViewModel>> GetRecordsByTariffCategoryId(int id);
        Task<IList<TariffComponentCategoryRateslabViewModel>> GetRatesLabByCategoryID(int id);
        Task<IList<TariffCategoryViewModel>> GetAllTariffCategories();
        Task<Tariffcategory?> GetByIdAsync(int id);
        Task<int?> GetTariffCategoryIdByDescription(string tariffCategoryCode);
    }
}
