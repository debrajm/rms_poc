using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class DumpPaymentCollectionRepository : Repository<PaymentCollectionImportDump>, IDumpPaymentCollectionRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly ILogger _logger;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public DumpPaymentCollectionRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<List<PaymentCollectionImportDump>> GetValidatePaymentCollectionDataFromDump(string utilityType)
        {
            return await _dbContext.PaymentCollectionImportDumps.Where(x => x.Isvalidate == true && x.Isapprove == false && x.UtilityType == utilityType && x.Isprocess != (int)ProcessFlowType.Error).AsNoTracking().ToListAsync();
        }
       
        public async Task BulkUpdateAsync(List<PaymentCollectionImportDump> payments)
        {
            await _dbContext.BulkUpdateAsync(payments);
        }
        public async Task<List<PaymentCollectionImportDump>> GetPaymentCollectionDataFromDump(string utilityType)
        {
            return await _dbContext.PaymentCollectionImportDumps.Where(a => a.Isvalidate == false && a.UtilityType == utilityType).ToListAsync();
        }
        public async Task BulkInsertValidationAsync(List<PaymentCollectionImportValidationInfo> payments)
        {
            await _dbContext.BulkInsertAsync(payments);
        }
        public async Task<List<PaymentCollectionValidationInfoViewModel>> GetPaymentCollectionValidationInfo()
        {
            var obj = await (from p in _dbContext.PaymentCollectionImportValidationInfos
                             join pd in _dbContext.PaymentCollectionImportDumps
                             on p.PaymentCollectionImportDumpId equals pd.Id
                             where p.IsActive == true
                             orderby p.CreatedOn descending
                             select new PaymentCollectionValidationInfoViewModel
                             {
                                 PaymentCollectionImportDumpId = p.PaymentCollectionImportDumpId,
                                 BillNo = pd.BillNo ?? 0,
                                 ValidationType = p.ValidationType,
                                 PropertyName = p.PropertyName,
                                 Message = p.Message,
                                 CreatedOn = p.CreatedOn
                             }).AsNoTracking().ToListAsync();
            return obj;
        }

        public async Task<ValidationCount> GetPaymentCollectionValidationCount()
        {

            ValidationCount objCount = new ValidationCount();

            objCount.PendingValidation = _dbContext.PaymentCollectionImportDumps.Where(a => a.Isvalidate == false && a.Isapprove == false && a.Isprocess == (int)ProcessFlowType.Upload).Count();
            objCount.Valid = _dbContext.PaymentCollectionImportDumps.Where(a => a.Isvalidate == true && a.Isapprove == false && a.Isprocess != (int)ProcessFlowType.Processed).Count();
            objCount.Invalid = _dbContext.PaymentCollectionImportDumps.Where(a => a.Isvalidate == false && a.Isapprove == false && a.Isprocess == (int)ProcessFlowType.Error).Count();
            objCount.Approve = _dbContext.PaymentCollectionImportDumps.Where(a => a.Isvalidate == true && a.Isapprove == true && a.Isprocess != (int)ProcessFlowType.Processed).Count();
            objCount.All = _dbContext.PaymentCollectionImportDumps.Where(a => a.Isprocess != (int)ProcessFlowType.Processed).Count();
            return objCount;

        }

        public async Task<(List<PaymentCollectionImportDumpViewModel> ImportDumpDataViewModels, int Total)> GetImportDataByValidationStatus(Expression<Func<PaymentCollectionImportDump, bool>> ImportDumpPredicate, BaseSearchShortParams paramsObj)
        {
            int iPageNo = paramsObj.PageNo;
            int iPagesize = paramsObj.PageSize;
            int totalnoRowCnt = 0;

            var query = await (from pci in _dbContext.PaymentCollectionImportDumps.Where(ImportDumpPredicate)
                               join c in _dbContext.Consumers on  pci.ConsumerId equals c.Consumerid.ToString() 
                               orderby pci.Id descending
                               select new PaymentCollectionImportDumpViewModel
                               {
                                   Id = pci.Id,
                                   ConsumerId = pci.ConsumerId,
                                   ConsumerNo = c.ConsumerNo,
                                   BillNo = pci.BillNo,
                                   BillDate = pci.BillDate,
                                   PaymentCollectionDate = pci.PaymentCollectionDate,
                                   PaymentMode = pci.PaymentMode,
                                   ReceiptNo = pci.ReceiptNo,
                                   PayableAmount = pci.PayableAmount,
                                   PaidAmount = pci.PaidAmount,
                                   TransactionRefNo = pci.TransactionRefNo,
                                   TransactionDate = pci.TransactionDate,
                                   ChequeNo = pci.ChequeNo,
                                   ChequeDate = pci.ChequeDate,
                                   IFSCCode = pci.IFSCCode,
                                   Gateway = pci.Gateway,
                                   DivisionCode = pci.DivisionCode,
                                   SubDivisionCode = pci.SubDivisionCode,
                                   BillingGroup = pci.BillingGroup,
                                   UtilityType = pci.UtilityType,
                                   Isvalidate = pci.Isvalidate,
                                   Isapprove = pci.Isapprove,
                                   Isprocess = pci.Isprocess,
                                   ValidationMessage = pci.ValidationMessage
                               }).ToListAsync();


            var PaymentCollectionImportDump = query;

            if (PaymentCollectionImportDump != null)
            {
                if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                {
                    PaymentCollectionImportDump = _genericMethodUtility.FilterListData(PaymentCollectionImportDump, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                }

                totalnoRowCnt = PaymentCollectionImportDump.Count();

                PaymentCollectionImportDump = _genericMethodUtility.UsePagingSortingInData(PaymentCollectionImportDump, paramsObj.PageNo, paramsObj.PageSize, paramsObj.OrderByColumn, paramsObj.OrderBy);

            }

            int total = totalnoRowCnt;
            return (PaymentCollectionImportDump, total);
        }

        public async Task BulkInsertOrUpdateAsync(List<PaymentCollectionImportDump> payments, BulkConfig bulkConfig)
        {
            await _dbContext.BulkInsertOrUpdateAsync(payments, bulkConfig);
        }
    }
}
