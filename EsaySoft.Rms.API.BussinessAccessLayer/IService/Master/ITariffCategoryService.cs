using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ITariffCategoryService
    {
        Task<BaseViewModel> SaveTariff(TariffCategoryViewModel tariffcategoryviewmodel);
        Task<IList<TariffCategoryViewModel>> GetAllTariffCategory(BaseSearchShortParams paramsObj);
        Task<TariffCategoryViewModel> GetTariffCategoryById(int tariffCategoryId);
        Task<BaseViewModel> DeleteTariff(int tariffCategoryId, int loggedInUser);
        Task<FileResponse> TariffCategoryExport(string exportType, BaseSearchShortParams paramsObj);
        Task<IList<TariffCategoryViewModel>> GetAllTariffCategories();
    }
}
