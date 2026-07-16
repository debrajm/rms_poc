namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IImportMeterService
    {
        Task<(bool Success, string Message)> ImportMeterMasterDataAsync();
    }
}
