namespace EsaySoft.Rms.API.Service.IService.PaymentProcessing
{
    public interface IPaymentProcessEngine
    {
        //void MonthlyPaymentProcessing(int billyr, int billmonth, int billGrId);
        Task<(bool Success, string Message)> DailyPaymentProcessing(DateTime currentDate, CancellationToken cancellationToken = default);
    }
}
