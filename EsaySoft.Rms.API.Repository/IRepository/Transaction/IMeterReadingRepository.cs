using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IMeterReadingRepository : IRepository<Meterreading>
    {
        Task<List<Consumer>> GetConsumersByMeterIdsAsync(List<string> meterIds);
        Task<List<FinancialYear>> GetAllFinancialYearsAsync();
        Task<List<FinancialYearDetail>> GetAllFinancialYearDetailsAsync();
        Task<(List<Consumer360MeterDetailViewModel>, int)> GetConsumer360MeterDetailData(Consumer360SearchParam searchParam);

        Task<Meterreading> GetById(long id);
        Task<MeterReadingDTO> GetManualMeterReding(bool isConsumer, string searchNumber, int finyearid, int finyeardetailid, string serviceType);
        Task<Meterreading> GetLatestMeterReadingByMeterId(string meterId);
        Task<Dictionary<string, List<Meterreading>>> GetMeterWiseReadingsAsync(IDictionary<string, List<DateTime>> meterReadingDates);
    }
}
