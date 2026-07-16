using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Service.IService.Billing
{
    public interface IBillingEngine
    {
        void BillGeneration(int yearId, int monthId, int divisionId, int subDivisionId, int billGroupId, CancellationToken cancellationToken = default);
        Task ConsumerBillValidation(int yearId, int monthId, int adminHierarchyId, int billGroupId, string? filePath);
        void BillGenerationForSingleConsumer(int yearId, int monthId, int consumerId);
        Task<(bool Success, string Message)> GasBillGenerationForSingleConsumer(int yearId, int monthId, int consumerId, int adminHierarchyId, int billingGroupId, CancellationToken cancellationToken = default);
        Task<BillingHeaderViewModel> BillGenerationSimulator(int tariffCategoryId, int noDays, decimal unitConsume, decimal totalReading);
        Task<(bool Success, string Message)> BillGenerationAsync(int yearId, int monthId, int adminHierarchyId, int billGroupId, CancellationToken cancellationToken = default);
    }
}
