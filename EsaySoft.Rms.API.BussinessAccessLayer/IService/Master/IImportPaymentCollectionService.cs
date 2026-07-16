namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IImportPaymentCollectionService
    {
        Task<(bool Success, string Message)> ImportPaymentCollectionDataAsync();
    }
}
