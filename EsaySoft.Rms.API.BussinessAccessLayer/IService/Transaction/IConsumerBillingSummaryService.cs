namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface IConsumerBillingSummaryService
    {
        Task ExecuteConsumerBillingSummaryInfo();

        Task UpdateConsumerStatus();
    }
}
