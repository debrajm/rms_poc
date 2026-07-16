using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ILocationService
    {
        Task<(bool Success, string Message)> UploadLocationFromCsv(IFormFile addressFile);
        Task<(List<LocationViewModel> list, int total)> GetLocations(BaseSearchShortParams searchParam);
        Task<BaseViewModel> UpdateLocation(LocationViewModel requestBody);
    }
}
