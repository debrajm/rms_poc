using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IMeterDataValidationRepository : IRepository<Meterreading>
    {
        Task<MeterDataValidationViewModel> GetMeterDataForValidation(int adminHierarchyId, int billingGroupId, int billingCycleId, int month, int year);

        Task<List<MeterValidateDataViewMode>> GetMeterDataValidationList(int adminHierarchyId, int billingGroupId, int billingCycleId, int month, int year, int validationStatusId);
        Task<List<MeterValidateDataViewMode>> GetMeterDataValidationList(MeterValidationSearchParam searchParam);
        Task<IList<Consumer>> GetConsumerList(int adminHierarchyId, int billingGroupId, int billingCycleId, int yearId, int monthId);
    }
}
