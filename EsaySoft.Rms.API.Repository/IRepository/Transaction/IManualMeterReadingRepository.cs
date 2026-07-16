using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IManualMeterReadingRepository : IRepository<Meterreading>
    {
        Task<Meterreading> GetMeterreadingAsync(int year, int month, string meterId);

        Task<List<Meterreading>> GetMeterreadingForPastAsync(int year, int month, string meterId);

        Task<Meterreading> GetMeterreadingById(long id);

        Task<List<Meterreading>> GetPendingMeterReadingData();
    }
}
