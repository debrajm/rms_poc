using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IMeterRepository : IRepository<Meter>
    {
        MeterMasterViewModel GetMeterById(string meterId, string utilityType);
        IList<MeterMasterViewModel> GetAllMeterData(BaseSearchShortParams paramsObj);
        IList<MeterDumpViewModel> GetAllMeterDumpData(BaseSearchShortParams paramsObj, string utilityType);
        MeterDumpViewModel GetDumpMeterById(string meterId);
        Task<IList<MeterMasterViewModel>> GetAllMeterDataForChecking();
        Task<List<MeterMasterViewModel>> GetUnassignedMeterByMSN(string msn);
        Task<Meter?> GetMeterByMSN(string msn);
        Task<List<Meter?>> GetMetersByIdsAsync(List<string> list, string utilityType);
        Task<Meter?> GetMeterByIdAsync(string meter, string utilitytype);
        Task<List<string>> GetAllAssignedMsns();
        Task<List<Meter>> GetAllMSN();

        Task<Meter> GetById(int id);
    }
}
