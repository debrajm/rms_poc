using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class CRMSPaymentInfoRepository : Repository<CRMSPaymentInfo>, ICRMSPaymentInfoRepository
    {
        private readonly EsaysoftRmsContext _dbContext;

        public CRMSPaymentInfoRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Get Demand Note By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<CRMSPaymentInfo> GeDemandNotetById(int id)
        {
            var demandNote = await _dbContext.CRMSPaymentInfos
                .Where(x => x.Id == id && !x.IsDeleted)
                .FirstOrDefaultAsync();
            return demandNote;
        }

        /// <summary>
        /// Get CRMS Payments By Ids
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<CRMSPaymentInfo>> GetCRMSPaymentsByIds(List<long> ids)
        {
            return await _dbContext.CRMSPaymentInfos
                .Where(x => ids.Contains(x.Id) && !x.IsDeleted)
                .ToListAsync();
        }

        /// <summary>
        /// get Demand Note Detail By Application No
        /// </summary>
        /// <param name="applicationNo"></param>
        /// <returns></returns>
        public async Task<CRMSPaymentInfo> GetDemandNoteDetailByApplicationNo(string applicationNo)
        {
            return await _dbContext.CRMSPaymentInfos
                .Where(demandNote => demandNote.ConsumerApplicationNo == applicationNo && !demandNote.IsCanceled)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Mehod to get New Connection Demand Payment Info
        /// </summary>
        /// <param name="crmPaymentInfoId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<CRMSPaymentInfoViewModel> GetNewConnectioNDemandPaymentInfo(long crmPaymentInfoId, string userName)
        {
            var _data = await (from pi in _dbContext.CRMSPaymentInfos
                               join pd in _dbContext.CRMSPaymentDetails on pi.Id equals pd.CRMSPaymentInfoId
                               where pi.Id == crmPaymentInfoId && !pi.IsDeleted
                               select new CRMSPaymentInfoViewModel
                               {
                                   CRMServiceRequestId = pi.CRMServiceRequestId,
                                   ConsumerApplicationNo = pi.ConsumerApplicationNo!,
                                   ReferenceNo = pi.ReferenceNo!,
                                   ApplicantName = pi.ApplicantName!,
                                   TariffCategory = pi.TariffCategory!,
                                   IssueDate = pd.PaymentCollectionDate == null ? DateTime.UtcNow : (DateTime)pd.PaymentCollectionDate,
                                   ConnectionType = pi.ConnectionType!,
                                   Office = pi.Office!,
                                   SupplyType = pi.SupplyType!,
                                   LoadType = pi.LoadType!,
                                   Phase = pi.Phase!
                               }).OrderByDescending(s => s.IssueDate).FirstOrDefaultAsync();
            return _data;
        }

        /// <summary>
        /// Get Pending Demand Note Payment Info
        /// </summary>
        /// <returns></returns>
        public async Task<List<CRMSPaymentInfo>> GetPendingDemandNotePaymentInfo()
        {
            return await _dbContext.CRMSPaymentInfos
                .Where(demandNote => demandNote.IsPaymentDone && !demandNote.IsSyncedWithCRMS)
                .ToListAsync();
        }

        /// <summary>
        /// Method to get service request demand data
        /// </summary>
        /// <param name="crmPaymentInfoId"></param>
        /// <returns></returns>
        public async Task<ServiceRequestDemandStatusUpdateModel> GetServiceRequestDemandData(long crmPaymentInfoId, string userName)
        {
            var _data = await (from pi in _dbContext.CRMSPaymentInfos
                               join pd in _dbContext.CRMSPaymentDetails on pi.Id equals pd.CRMSPaymentInfoId
                               where pi.Id == crmPaymentInfoId && !pi.IsDeleted
                               select new ServiceRequestDemandStatusUpdateModel
                               {
                                   ServiceRequestPaymentId = pi.CRMServiceRequestId,
                                   ServiceRequestNo = pi.ConsumerApplicationNo!,
                                   ReferenceNo = pi.ReferenceNo!,
                                   PaymentDate = pd.PaymentCollectionDate == null ? DateTime.UtcNow : (DateTime)pd.PaymentCollectionDate,
                                   PaymentMode = pd.PaymentMode,
                                   ReceiptNo = pd.PaymentReceiptNo,
                                   PaymentReceiptBy = userName,
                                   PaymentReceiptId = pd.Id
                               }).OrderByDescending(s => s.PaymentDate).FirstOrDefaultAsync();
            return _data;
        }

        /// <summary>
        /// Method to check Demand Note is exist or not
        /// </summary>
        /// <param name="applicationNo"></param>
        /// <param name="serviceRequestNo"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> IsDemandNoteExist(string applicationNo, int serviceRequestNo)
        {
            return await _dbContext.CRMSPaymentInfos.AnyAsync(x => x.ConsumerApplicationNo == applicationNo && x.CRMServiceRequestId == serviceRequestNo && !x.IsDeleted);
        }
    }
}