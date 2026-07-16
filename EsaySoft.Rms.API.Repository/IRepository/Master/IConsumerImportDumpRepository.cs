using System.Linq.Expressions;
using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConsumerImportDumpRepository : IRepository<ConsumerImportDump>
    {
        Task<List<ConsumerImportDump>> GetConsumerDataFromDump();
        Task<List<ConsumerImportDumpViewModel>> GetInvalidRecordLists(BaseSearchShortParams searchParam);
        Task<List<ConsumerImportDump>> GetValidateConsumerDataFromDump(string utilityType);
        Task<(List<ConsumerImportDumpDisplayViewModel> ImportDumpDataViewModel, int Total)> GetConsumerDataFromDumpAfterUpload(Expression<Func<ConsumerImportDump, bool>> ImportDumpPredicate, BaseSearchShortParams paramsObj);
        Task<ValidationCount> GetConsumerValidationCount();
        Task<ConsumerImportDumpDisplayViewModel> GetConsumerDataByConsumerId(string ConsumerId);
        Task BulkUpdateAsync(List<ConsumerImportDump> lstMeterDump);
        Task BulkInsertOrUpdateAsync(List<ConsumerImportDump> consumers, BulkConfig bulkConfig);
        Task BulkUpdateAsync(List<ConsumerImportDump> consumers, BulkConfig bulkConfig);
        Task<List<ConsumerImportDump>> GetConsumerImportDumps();
    }
}
