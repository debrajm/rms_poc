using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class PaymentProcessArchivalService : IPaymentProcessArchivalService
    {
        private readonly ILogger<PaymentProcessArchivalService> _logger;
        private readonly IPaymentCollectionRepository _paymentCollectionRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly EsaysoftRmsContext _context;

        public PaymentProcessArchivalService(IPaymentCollectionRepository paymentCollectionRepository, ILogger<PaymentProcessArchivalService> logger, ISignedInUserService signedInUserService, 
                                            EsaysoftRmsContext context)
        {
            _logger = logger;
            _paymentCollectionRepository = paymentCollectionRepository;
            _signedInUserService = signedInUserService;
            _context = context;
        }
        public async Task<BaseViewModel> InsertPaymentProcessArchivalAndDetail(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            try
            {
                MonthlypaymentprocessArchival ObjMonthlypaymentprocssArchval = new MonthlypaymentprocessArchival();
               // List<MonthlypaymentprocessdetailArchival> ObjMonthlypaymentprocessdetailArchval = new List<MonthlypaymentprocessdetailArchival>();

                var billDetail = await _paymentCollectionRepository.GetMonthlyPaymentProcessById(billId, cancelReasonId, cancelReason, cancelOtherReason);

                // update temp trans bill
                if (billDetail != null)
                {
                    var billCancelStatus = billDetail.Paymentprocessstatus;
                    if (billCancelStatus == null)
                    {

                        // get payment process details Archival
                        var paymentProcessDetails = (from pp in _context.Monthlypaymentprocesses
                                                     join ppd in _context.Monthlypaymentprocessdetails
                                                     on pp.Monthlypaymentprocessid equals ppd.Monthlypaymentprocessid
                                                     where pp.Monthlypaymentprocessid == billDetail.Monthlypaymentprocessid
                                                     select new MonthlypaymentprocessdetailArchival
                                                     {
                                                         Monthlypaymentprocessid = pp.Monthlypaymentprocessid,
                                                         Paymentcollectionid = pp.Paymentcollectionid,
                                                         Tariffcategoryid = pp.Tariffcategoryid,
                                                         Tariffcomponentid = ppd.Tariffcomponentid,
                                                         Componentamount = ppd.Componentamount,
                                                         Componentpaidamount = ppd.Componentpaidamount,
                                                         Componentdueamount = ppd.Componentdueamount,
                                                         Totaladjustmentamount = ppd.Totaladjustmentamount,
                                                         Paymentadjustmentdate = ppd.Paymentadjustmentdate,
                                                         IsDeleted = ppd.IsDeleted,

                                                         //CancelReason = ppd.CancelReason,                                                         

                                                     }).ToList();

                        if (paymentProcessDetails.Count > 0)
                        {
                            ObjMonthlypaymentprocssArchval.Monthlypaymentprocessid = billDetail.Monthlypaymentprocessid;
                            ObjMonthlypaymentprocssArchval.Paymentcollectionid = billDetail.Paymentcollectionid;
                            ObjMonthlypaymentprocssArchval.Monthlypaymentprocessmonth = billDetail.Monthlypaymentprocessmonth;
                            ObjMonthlypaymentprocssArchval.Monthlypaymentprocessyear = billDetail.Monthlypaymentprocessyear;
                            ObjMonthlypaymentprocssArchval.Consumerid = billDetail.Consumerid;
                            ObjMonthlypaymentprocssArchval.Divisionid = billDetail.Divisionid;
                            ObjMonthlypaymentprocssArchval.Subdivisionid = billDetail.Subdivisionid;
                            ObjMonthlypaymentprocssArchval.Billinggroupid = billDetail.Billinggroupid;
                            ObjMonthlypaymentprocssArchval.Tariffcategoryid = billDetail.Tariffcategoryid;
                            ObjMonthlypaymentprocssArchval.Payableamount = billDetail.Payableamount;
                            ObjMonthlypaymentprocssArchval.Paidamount = billDetail.Paidamount;
                            ObjMonthlypaymentprocssArchval.Dueamount = billDetail.Dueamount;
                            ObjMonthlypaymentprocssArchval.Paymentprocessstatus = billDetail.Paymentprocessstatus;
                            ObjMonthlypaymentprocssArchval.Totaladjustmentamount = billDetail.Totaladjustmentamount;
                            ObjMonthlypaymentprocssArchval.Paymentprocessdate = billDetail.Paymentprocessdate;
                            ObjMonthlypaymentprocssArchval.Finyearid = billDetail.Finyearid;
                            ObjMonthlypaymentprocssArchval.Finyeardetailid = billDetail.Finyeardetailid;
                            ObjMonthlypaymentprocssArchval.CancelReason = billDetail.CancelReason;
                            ObjMonthlypaymentprocssArchval.IsDeleted = billDetail.IsDeleted;
                            ObjMonthlypaymentprocssArchval.CreatedOn = DateTime.SpecifyKind((DateTime)ObjMonthlypaymentprocssArchval.CreatedOn, DateTimeKind.Utc);
                            ObjMonthlypaymentprocssArchval.Updatedby = _signedInUserService.CurrentUserName();
                            ObjMonthlypaymentprocssArchval.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                            _context.MonthlypaymentprocessArchivals.Add(ObjMonthlypaymentprocssArchval);
                            await _context.SaveChangesAsync();

                            foreach (var ppdtls in paymentProcessDetails)
                            {
                                //List<MonthlypaymentprocessdetailArchival> ObjMonthlypaymentprocessdetailArchval = new List<MonthlypaymentprocessdetailArchival>();

                                MonthlypaymentprocessdetailArchival paymentprocessdtl = new MonthlypaymentprocessdetailArchival();
                                paymentprocessdtl.Monthlypaymentprocessdetailid = ppdtls.Monthlypaymentprocessdetailid;
                                paymentprocessdtl.Monthlypaymentprocessid = ppdtls.Monthlypaymentprocessid;
                                paymentprocessdtl.Paymentcollectionid = ppdtls.Paymentcollectionid;
                                paymentprocessdtl.Tariffcategoryid = ppdtls.Tariffcategoryid;
                                paymentprocessdtl.Tariffcomponentid = ppdtls.Tariffcomponentid;
                                paymentprocessdtl.Componentamount = ppdtls.Componentamount;
                                paymentprocessdtl.Componentpaidamount = ppdtls.Componentpaidamount;
                                paymentprocessdtl.Componentdueamount = ppdtls.Componentdueamount;
                                paymentprocessdtl.Totaladjustmentamount = ppdtls.Totaladjustmentamount;
                                paymentprocessdtl.Paymentadjustmentdate = ppdtls.Paymentadjustmentdate;
                                paymentprocessdtl.IsActive = false;
                                paymentprocessdtl.IsDeleted = true;
                                paymentprocessdtl.CreatedOn = DateTime.SpecifyKind((DateTime)ObjMonthlypaymentprocssArchval.CreatedOn, DateTimeKind.Utc);
                                paymentprocessdtl.Updatedby = _signedInUserService.CurrentUserName();
                                paymentprocessdtl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                                _context.MonthlypaymentprocessdetailArchivals.Add(paymentprocessdtl);

                            }
                            
                            await _context.SaveChangesAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            //baseViewModel.Data = billId;
            //baseViewModel.StatusMessage = "Cancellation Successfull";
            return baseViewModel;
        }
    }
}
