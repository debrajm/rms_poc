using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class PaymentCollectionArchivalService : IPaymentCollectionArchivalService
    {
        private readonly ILogger<PaymentCollectionArchivalService> _logger;
        private readonly IPaymentCollectionRepository _paymentCollectionRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly EsaysoftRmsContext _context;

        public PaymentCollectionArchivalService(IPaymentCollectionRepository paymentCollectionRepository, ILogger<PaymentCollectionArchivalService> logger, ISignedInUserService signedInUserService, 
                                                    EsaysoftRmsContext context)
        {
            _logger = logger;
            _paymentCollectionRepository = paymentCollectionRepository;
            _signedInUserService = signedInUserService;
            _context = context;
        }
        public async Task<BaseViewModel> SavePaymentCollectionArchival(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            try
            {
                Paymentcollection paymentcollection = new();
                PaymentcollectionArchival paymentcollectionArchival = new PaymentcollectionArchival();

                var billDetail = await _paymentCollectionRepository.GetById(billId, cancelReasonId, cancelReason, cancelOtherReason);


                if (billDetail != null)
                {
                    var billCancelStatus = billDetail.Paymentcollectionstatus;

                    if (billCancelStatus == PaymentCollectionStatus.Completed.ToString() || billCancelStatus == PaymentCollectionStatus.PartPayment.ToString())
                    {
                        //*****************************************************************
                        // insert payment collection archival table
                        paymentcollectionArchival.Paymentcollectionid = billDetail.Paymentcollectionid;
                        paymentcollectionArchival.Paymentcollectionmonth = billDetail.Paymentcollectionmonth;
                        paymentcollectionArchival.Paymentcollectionyear = billDetail.Paymentcollectionyear;
                        paymentcollectionArchival.Consumerid = billDetail.Consumerid;
                        paymentcollectionArchival.AdminHierarchyId = billDetail.AdminHierarchyId;
                        paymentcollectionArchival.Billinggroupid = billDetail.Billinggroupid;;
                        paymentcollectionArchival.Payableamount = billDetail.Payableamount;
                        paymentcollectionArchival.Paidamount = billDetail.Paidamount;
                        paymentcollectionArchival.Dueamount = billDetail.Dueamount;
                        paymentcollectionArchival.Paymentcollectionstatus = billDetail.Paymentcollectionstatus;
                        paymentcollectionArchival.Billrefid = billDetail.Billrefid;
                        paymentcollectionArchival.ReceiptRefNo = billDetail.Receiptrefno;
                        paymentcollectionArchival.Prvconsumerid = billDetail.Prvconsumerid;
                        paymentcollectionArchival.Finyearid = billDetail.Finyearid;
                        paymentcollectionArchival.Finyeardetailid = billDetail.Finyeardetailid;
                        paymentcollectionArchival.Paymentcollectionstatus = billDetail.Paymentcollectionstatus;
                        paymentcollectionArchival.IsActive = true;
                        paymentcollectionArchival.IsDeleted = false;
                        paymentcollectionArchival.CreatedOn = DateTime.SpecifyKind((DateTime)paymentcollection.CreatedOn, DateTimeKind.Utc);
                        paymentcollectionArchival.CancelReasonId = cancelReasonId;
                        paymentcollectionArchival.CancelReason = cancelReason;
                        paymentcollectionArchival.CancelOtherReason = cancelOtherReason != null ? cancelOtherReason.ToString() : "";

                        _context.Add(paymentcollectionArchival);
                        await _context.SaveChangesAsync();

                        //************ Payment collection detail archival section ***********
                        var payCollectionDetail = (from pcd in _context.PaymentcollectionDetails
                                                   where pcd.Paymentcollectionid == billDetail.Paymentcollectionid &&
                                                   pcd.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString()
                                                   select new PaymentCollectionDetailsViewModel
                                                   {
                                                       Paymentcollectiondetailid = pcd.Paymentcollectiondetailid,
                                                       Paymentcollectionid = pcd.Paymentcollectionid,
                                                       Paymentcollectionmonth = pcd.Paymentcollectionmonth,
                                                       Paymentcollectionyear = pcd.Paymentcollectionyear,
                                                       Billrefid = pcd.Billrefid,
                                                       Consumerid = pcd.Consumerid,
                                                       Paymentmode = pcd.Paymentmode,
                                                       Paymentcollectiondate = pcd.Paymentcollectiondate,
                                                       Payableamount = pcd.Payableamount,
                                                       Paidamount = pcd.Paidamount,
                                                       Dueamount = pcd.Dueamount,
                                                       Paymentcollectionstatus = pcd.Paymentcollectionstatus,
                                                       Chequeno = pcd.Chequeno,
                                                       Chequedate = pcd.Chequedate,
                                                       Draweebank = pcd.Draweebank,
                                                       Trasactionno = pcd.Trasactionno,
                                                       Trasactiondate = pcd.Trasactiondate,
                                                       Finyearid = pcd.Finyearid,
                                                       Finyeardetailid = pcd.Finyeardetailid,
                                                       PaymentReceiptNo = pcd.PaymentReceiptNo,
                                                       Createdby = pcd.Createdby,
                                                       CreatedOn = pcd.CreatedOn,
                                                   }).ToList();
                        if (payCollectionDetail != null && payCollectionDetail.Count() > 0)
                        {
                            // insert payment collection detail archival table
                            foreach (var detail in payCollectionDetail)
                            {
                                PaymentcollectionDetailArchival paymentCollectionDtlArchival = new PaymentcollectionDetailArchival();

                                paymentCollectionDtlArchival.Paymentcollectionstatus = detail.Paymentcollectionstatus;
                                paymentCollectionDtlArchival.IsActive = false;
                                paymentCollectionDtlArchival.IsDeleted = true;
                                paymentCollectionDtlArchival.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                paymentCollectionDtlArchival.CreatedOn = DateTime.SpecifyKind((DateTime)detail.CreatedOn, DateTimeKind.Utc);
                                paymentCollectionDtlArchival.Updatedby = _signedInUserService.CurrentUserName();
                                paymentCollectionDtlArchival.Createdby = detail.Createdby;
                                paymentCollectionDtlArchival.CancelReasonId = cancelReasonId;
                                paymentCollectionDtlArchival.CancelReason = cancelReason;
                                paymentCollectionDtlArchival.CancelOtherReason = cancelOtherReason != null ? cancelOtherReason.ToString() : "";
                                paymentCollectionDtlArchival.Paymentcollectionid = detail.Paymentcollectionid;
                                paymentCollectionDtlArchival.Paymentcollectionmonth = detail.Paymentcollectionmonth;
                                paymentCollectionDtlArchival.Paymentcollectionyear = detail.Paymentcollectionyear;
                                paymentCollectionDtlArchival.Consumerid = detail.Consumerid;
                                paymentCollectionDtlArchival.Paymentcollectiondetailid = detail.Paymentcollectiondetailid;
                                paymentCollectionDtlArchival.Billrefid = detail.Billrefid;
                                paymentCollectionDtlArchival.Paymentmode = detail.Paymentmode;
                                paymentCollectionDtlArchival.Paymentcollectiondate = detail.Paymentcollectiondate;
                                paymentCollectionDtlArchival.Payableamount = detail.Payableamount;
                                paymentCollectionDtlArchival.Paidamount = detail.Paidamount;
                                paymentCollectionDtlArchival.Dueamount = detail.Dueamount;
                                paymentCollectionDtlArchival.Chequeno = detail.Chequeno;
                                paymentCollectionDtlArchival.Chequedate = detail.Chequedate;
                                paymentCollectionDtlArchival.Draweebank = detail.Draweebank;
                                paymentCollectionDtlArchival.Trasactionno = detail.Trasactionno;
                                paymentCollectionDtlArchival.Trasactiondate = detail.Trasactiondate;
                                paymentCollectionDtlArchival.Finyearid = detail.Finyearid;
                                paymentCollectionDtlArchival.Finyeardetailid = detail.Finyeardetailid;
                                paymentCollectionDtlArchival.PaymentReceiptNo = detail.PaymentReceiptNo;

                                _context.Add(paymentCollectionDtlArchival);
                                await _context.SaveChangesAsync();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return baseViewModel;
        }
    }
}
