using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class PaymentCollectionDetailRepository : Repository<PaymentcollectionDetail>, IPaymentCollectionDetailRepository
    {
        private readonly EsaysoftRmsContext _context;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public PaymentCollectionDetailRepository(EsaysoftRmsContext context, IGeneticDataProcessService genericMethodUtility) : base(context)
        {
            _context = context;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method to get the list of ChequeClearDataViewModel based on the search parameters provided in CheueClearSearchParam. 
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<ChequeClearDataViewModel>, int totalRecords)> GetChequeClearDataViewsAsync(CheueClearSearchParam searchParams)
        {
            var _data = await (from pcd in _context.PaymentcollectionDetails
                               join pc in _context.Paymentcollections on pcd.Paymentcollectionid equals pc.Paymentcollectionid
                               join c in _context.Consumers on pcd.Consumerid equals c.Consumerid
                               join bh in _context.BillingHeaders on pc.BillingHeaderId equals bh.BillingHeaderId
                               join fy in _context.FinancialYears on bh.FinyearId equals fy.Id
                               join fyd in _context.FinancialYearDetails on bh.FinyearDetailId equals fyd.Id
                               where (searchParams.AdminHierarchyIds == null || searchParams.AdminHierarchyIds.Count == 0 || searchParams.AdminHierarchyIds.Contains(pc.AdminHierarchyId))
                               && (searchParams.FromDate == null || pcd.Paymentcollectiondate >= DateTime.SpecifyKind(Convert.ToDateTime(searchParams.FromDate), DateTimeKind.Utc))
                               && (searchParams.ToDate == null || pcd.Paymentcollectiondate <= DateTime.SpecifyKind(Convert.ToDateTime(searchParams.ToDate), DateTimeKind.Utc))
                               && (string.IsNullOrEmpty(searchParams.ChequeNo) || pcd.Chequeno.Contains(searchParams.ChequeNo))
                               && (string.IsNullOrEmpty(searchParams.IFSCCode) || pcd.IFSCCode.Contains(searchParams.IFSCCode))
                               && pcd.Paymentmode.ToLower() == "cheque"
                               && pcd.IsCleared == false
                               && pcd.Paymentcollectionstatus.ToLower() != "cancelled"
                               select new ChequeClearDataViewModel()
                               {
                                   PaymentCollectionDetailid = pcd.Paymentcollectiondetailid,
                                   ConsumerId = pc.Consumerid,
                                   ConsumerNo = c.ConsumerNo,
                                   ConsumerName = c.Fullname,
                                   BillNo = bh.BillNo.ToString(),
                                   BillAmount = bh.TotalBillAmount,
                                   BillMonth = fyd.Monthname + "-" + fy.Finyearname,
                                   ReceiptNo = pcd.PaymentReceiptNo,
                                   PaymentDate = pcd.Paymentcollectiondate,
                                   ChequeNo = pcd.Chequeno,
                                   ChequeDate = pcd.Chequedate,
                                   PaidAmount = pcd.Paidamount,
                                   IFSCCode = pcd.IFSCCode,
                                   BankName = pcd.Draweebank
                               }).ToListAsync();

            if (_data.Count > 0)
            {
                if (!string.IsNullOrEmpty(searchParams.SearchColumn))
                {
                    _data = _genericMethodUtility.FilterListData(_data, searchParams.SearchColumn, searchParams.SearchText.ToLower(), searchParams.SearchDataType);
                }
            }
            int total = _data.Count();

            _data = _genericMethodUtility.UsePagingSortingInData(_data, searchParams.PageNo, searchParams.PageSize, searchParams.OrderByColumn, searchParams.OrderBy);
            var result = _data.ToList();

            return (result, total);
        }

        /// <summary>
        /// Method to get the list of PaymentcollectionDetail based on the list of Paymentcollectiondetailid provided.
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<PaymentcollectionDetail>> GetPaymentCollectionDetailData(List<long> ids)
        {
            return await _context.PaymentcollectionDetails.Where(x => ids.Contains(x.Paymentcollectiondetailid)).ToListAsync();
        }
    }
}