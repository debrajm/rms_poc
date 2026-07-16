using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IFinancialYearService
    {
        Task<BaseViewModel> SaveFinancialYear(FinancialYearViewModel financialYearviewmodel);
        Task<FinancialYearViewModel> GetFinancialYearById(int financialYearid);
        Task<IList<FinancialYearViewModel>> GetAllFinancialYear(BaseSearchShortParams paramsObj);
        Task<BaseViewModel> DeleteFinancialYear(int finyearId, int loggedInUser);
        Task<IList<FinancialYearViewModel>> GetAllFinancialYearByBillingGroup(long billinggroupid);
        Task<FinancialYearDetailViewModel?> GetFinancialYearDetailById(int financialYearDetailId);
        Task<List<FinancialYearDetailViewModel>> GetPendngFinyearMonthsByConsumerNo(int yearId, string consumerNo);
        Task<List<FinancialYearDetailViewModel>> GetPendngFinyearMonthsByMeterNo(int yearId, string meterNo);
        Task<FinancialYear> GetFinyearInfoByDate(DateTime date);

        Task<bool> UpdateFinyearMonthStatus(bool isProcessed, List<int>? finyearMonthIds, DateTime? processDate);
    }
}
