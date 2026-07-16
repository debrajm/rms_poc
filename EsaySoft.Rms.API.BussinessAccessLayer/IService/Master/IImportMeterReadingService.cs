using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IImportMeterReadingService
    {
        Task<(bool Success, string Message)> UploadMeterReadingFileAsync(IFormFile file);
    }
}
