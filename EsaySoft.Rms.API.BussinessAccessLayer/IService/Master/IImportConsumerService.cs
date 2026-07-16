namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IImportConsumerService
    {
        Task<(bool Success, string Message)> ImportConsumerMasterDataAsync();
    }
}
