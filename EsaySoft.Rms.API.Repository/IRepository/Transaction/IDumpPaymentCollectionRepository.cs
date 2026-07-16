using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;
using System.Linq.Expressions;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IDumpPaymentCollectionRepository : IRepository<PaymentCollectionImportDump>
    {
        Task<List<PaymentCollectionImportDump>> GetValidatePaymentCollectionDataFromDump(string utilityType);
         Task BulkUpdateAsync(List<PaymentCollectionImportDump> lstPaymentDump);
        Task<List<PaymentCollectionImportDump>> GetPaymentCollectionDataFromDump(string utilityType);
        Task BulkInsertValidationAsync(List<PaymentCollectionImportValidationInfo> lstPaymentDump);
        Task<List<PaymentCollectionValidationInfoViewModel>> GetPaymentCollectionValidationInfo();
        Task<ValidationCount> GetPaymentCollectionValidationCount();
        Task<(List<PaymentCollectionImportDumpViewModel> ImportDumpDataViewModels, int Total)> GetImportDataByValidationStatus(Expression<Func<PaymentCollectionImportDump, bool>> ImportDumpPredicate, BaseSearchShortParams paramsObj);
        Task BulkInsertOrUpdateAsync(List<PaymentCollectionImportDump> payments, BulkConfig bulkConfig);

    }
}
