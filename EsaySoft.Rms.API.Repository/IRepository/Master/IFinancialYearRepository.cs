using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IFinancialYearRepository : IRepository<FinancialYear>
    {
        FinancialYearViewModel GetFinancialYearById(long financialYearid);
        IList<FinancialYearViewModel> GetAllFinancialYear(BaseSearchShortParams paramsObj);
        Task<FinancialYear> GetById(int finyearId);
        Task<FinancialYear> GetFinyearInfoByDate(DateTime date);
        Task<FinancialYearDetail> GetFinyearDetailByDate(DateTime date);

        IList<FinancialYearViewModel> GetAllFinancialYearByBillingGroup(long billinggroupid);
        Task<FinancialYearDetailViewModel?> GetFinancialYearDetailById(int financialYearDetailId);
        Task<IList<FinancialYearDetail>> GetFinancialYearDetails();
        Task<bool> UpdateFinyearMonthStatus(List<int> finyearMonthId, bool isProcessed);
        Task<bool> UpdateFinyearStatus(DateTime serviceDate, bool isProcessed);
        Task<List<FinancialYearDetail>> GetLastMonthDetails(int finyeardetailId, int lastMonthCount);
        Task<FinancialYearDetailViewModel?> GetFinancialYearinfo(int yearId, int monthId, CancellationToken cancellationToken);
    }
}
