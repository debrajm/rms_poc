using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;
using System.Linq.Expressions;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IDumpMeterRepository : IRepository<Meterimportdump>
    {
        IList<DumpMeterMasterViewModel> GetAllDumpMeterData();
        Task<List<Meterimportdump>> GetMeterDataFromDump(string utilityType);
        Task<List<Meterimportdump>> GetValidateMeterDataFromDump(string utilityType);
        Task<List<Meterimportdump>> GetAprovedMeterDataFromDump(string utilityType);
        Task<ValidationCount> GetMeterValidationCount();
        Task<(List<MeterImportDumpDisplayViewModel> ImportDumpDataViewModel, int Total)> GetMeterDataFromDumpAfterUpload(Expression<Func<Meterimportdump, bool>> ImportDumpPredicate, 
                                                                                                                        BaseSearchShortParams paramsObj);
        Task<int> CheckMeterNumberAlreadyValidated(string msnNo);
        Task BulkUpdateAsync(List<Meterimportdump> lstMeterDump);
        Task<List<MeterValidationInfoViewModel>> GetMeterValidationInfo();
        Task<List<Meterimportdump>> GetMeterimportdumps();
        Task BulkInsertOrUpdateAsync(List<Meterimportdump> meters, BulkConfig bulkConfig);
        Task BulkUpdateAsync(List<Meterimportdump> meters, BulkConfig bulkConfig);
    }
}
