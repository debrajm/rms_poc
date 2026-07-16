using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface IMeterDataValidationService
    {
        Task<MeterDataValidationViewModel> GetMeterDataForValidation(int adminHierarchyId, int billingGroupId, int billingCycleId, int month, int year);

        Task<MeterDataValidationViewModel> RunMeterDataValidationProcess(MeterDataValidationRunViewModel validationRunViewModel,string utilityNameClaim);

        Task<List<MeterValidateDataViewMode>> GetMeterDataValidationList(int adminHierarchyId, int billingGroupId, int billingCycleId, int month, int year, int validationStatusId);

        Task<List<MeterValidateDataViewMode>> GetMeterDataValidationList(MeterValidationSearchParam searchParam);

        Task<BaseViewModel> SaveMeterValidationData(List<MeterValidateDataViewMode> meterValidateDatas);

        Task<BaseViewModel> ProcessPendingMeterReadingValidation();
    }
}
