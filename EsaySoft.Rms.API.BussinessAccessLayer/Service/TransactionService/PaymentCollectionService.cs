using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.PaymentProcessing;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using EsaySoft.Rms.API.Utilities.Validation;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Net;
using System.Text.Json;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class PaymentCollectionService : IPaymentCollectionService
    {
        private readonly IPaymentCollectionRepository _paymentCollectionRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IPaymentProcessEngine _paymentProcessEngine;
        private readonly EsaysoftRmsContext _context;
        private readonly IPaymentCollectionArchivalService _paymentCollectionArchivalService;
        private readonly IPaymentProcessArchivalService _paymentProcessArchivalService;
        private readonly IFileDetailRepository _fileDetailRepository;
        private readonly string _fileStoragePath;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IDumpPaymentCollectionRepository _dumpPaymentCollectionRepository;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;
        private readonly IBillingGroupRepository _billingGroupRepository;
        private readonly IErrorLogInfoRepository _errorLogInfoRepository;
        private readonly ILogger<PaymentCollectionService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IFinancialYearRepository _financialYearRepository;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IBillingEngineRepository _billingEngineRepository;
        private readonly IServiceProvider _serviceProvider;

        public PaymentCollectionService(IStringLocalizer<SharedResource> localizer, IPaymentCollectionRepository paymentCollectionRepository, IDumpPaymentCollectionRepository dumpPaymentCollectionRepository,
                                        ISignedInUserService signedInUserService, EsaysoftRmsContext context, IPaymentCollectionArchivalService paymentCollectionArchivalService,
                                        IAdminHierarchyRepository adminHierarchyRepository, IBillingGroupRepository billingGroupRepository,
                                        IPaymentProcessArchivalService paymentProcessArchivalService, IFileDetailRepository fileDetailRepository,
                                        IConfiguration configuration, IErrorLogInfoRepository errorLogInfoRepository, ILogger<PaymentCollectionService> logger, IFinancialYearRepository financialYearRepository,
                                        IGeneticDataProcessService genericMethodUtility, IBillingEngineRepository billingEngineRepository, IServiceProvider serviceProvider)
        {
            _paymentCollectionRepository = paymentCollectionRepository;
            _signedInUserService = signedInUserService;
            _context = context;
            _paymentCollectionArchivalService = paymentCollectionArchivalService;
            _paymentProcessArchivalService = paymentProcessArchivalService;
            _fileDetailRepository = fileDetailRepository;
            _localizer = localizer;
            _fileStoragePath = configuration["FileStorage:Path"];
            _dumpPaymentCollectionRepository = dumpPaymentCollectionRepository;
            _adminHierarchyRepository = adminHierarchyRepository;
            _billingGroupRepository = billingGroupRepository;
            _errorLogInfoRepository = errorLogInfoRepository;
            _logger = logger;
            _configuration = configuration;
            _financialYearRepository = financialYearRepository;
            _genericMethodUtility = genericMethodUtility;
            _billingEngineRepository = billingEngineRepository;
            _serviceProvider = serviceProvider;
        }

        public async Task<ConsumerBillInfoViewModel> GetConsumerBillDetailsByBillId(int refId, string pageName)
        {
            return _paymentCollectionRepository.GetConsumerBillDetailsByBillId(refId, pageName);
        }

        public async Task<ConsumerBillInfoViewModel> GetConsumerBillDetailsByReceiptNumber(string receiptnumber)
        {
            return _paymentCollectionRepository.GetConsumerBillDetailsByReceiptNumber(receiptnumber);
        }

        public async Task<ConsumerBillInfoViewModel> GetConsumerBillDetailsByConsumerId(string consumerNo, string pageName, int? yearId, int? monthId)
        {
            return await _paymentCollectionRepository.GetConsumerBillDetailsByConsumerId(consumerNo, pageName, yearId, monthId);
        }

        public async Task<BaseViewModel> SavePaymentCollection(PaymentCollectionViewModel paymentCollectionViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            try
            {
                Paymentcollection paymentcollection = new Paymentcollection();

                var paymentColletion = (from pc in _context.Paymentcollections
                                        where pc.Billrefid == paymentCollectionViewModel.Billrefid
                                        && pc.Consumerid == paymentCollectionViewModel.Consumerid
                                        && pc.Paymentcollectionstatus != PaymentCollectionStatus.PaymentProcessed.ToString()
                                        && pc.Paymentcollectionstatus != PaymentCollectionStatus.Cancelled.ToString()
                                        && pc.Finyearid == paymentCollectionViewModel.Finyearid
                                        && pc.Finyeardetailid == paymentCollectionViewModel.Finyeardetailid
                                        select new
                                        {
                                            PaymentcollectionId = pc.Paymentcollectionid,
                                            PaymentcollectionStatus = pc.Paymentcollectionstatus
                                        }).Distinct().ToList();

                var paymentColletionDtl = (from pc in _context.PaymentcollectionDetails
                                           where pc.Billrefid == paymentCollectionViewModel.Billrefid
                                           && pc.Consumerid == paymentCollectionViewModel.Consumerid
                                           && (pc.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString()
                                           || pc.Paymentcollectionstatus == PaymentCollectionStatus.PaymentProcessed.ToString())
                                           && pc.Finyearid == paymentCollectionViewModel.Finyearid
                                           && pc.Finyeardetailid == paymentCollectionViewModel.Finyeardetailid
                                           select new
                                           {
                                               PaymentcollectionDtlId = pc.Paymentcollectionid,
                                               PaymentcollectionId = pc.Paymentcollectionid,
                                               BillId = pc.Billrefid,
                                               PayableAmt = pc.Payableamount,
                                               PaidAmt = pc.Paidamount,
                                               DueAmt = pc.Dueamount,
                                               Collectionstatus = pc.Paymentcollectionstatus,
                                           }).Distinct().ToList();

                var CheckPaymentCollectionStatus = paymentColletion.FirstOrDefault()?.PaymentcollectionStatus;

                if (CheckPaymentCollectionStatus == PaymentCollectionStatus.PaymentProcessed.ToString())
                {
                    baseViewModel.Data = 0;
                    baseViewModel.StatusMessage = _localizer["PaymentAlreadyProcessed"]; ;
                    baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                    return baseViewModel;
                }
                else
                {
                    //************First time Payment collection Check ***************************
                    if (paymentColletion.Count() == 0 && paymentColletionDtl.Count() == 0)
                    {
                        //************First time Payment collection ***************************
                        // save payment collection table
                        paymentcollection.Paymentcollectionmonth = paymentCollectionViewModel.Paymentcollectionmonth;
                        paymentcollection.Paymentcollectionyear = paymentCollectionViewModel.Paymentcollectionyear;
                        paymentcollection.Consumerid = (int)paymentCollectionViewModel.Consumerid;
                        paymentcollection.AdminHierarchyId = (int)paymentCollectionViewModel.AdminHierarchyId;
                        paymentcollection.Divisionid = (int)paymentCollectionViewModel.AdminHierarchyId;
                        paymentcollection.Subdivisionid = (int)paymentCollectionViewModel.AdminHierarchyId;
                        paymentcollection.Billinggroupid = (int)paymentCollectionViewModel.Billinggroupid;
                        paymentcollection.Payableamount = paymentCollectionViewModel.Payableamount;
                        paymentcollection.Paidamount = paymentCollectionViewModel.Paidamount;
                        paymentcollection.Dueamount = paymentCollectionViewModel.Dueamount;
                        paymentcollection.Paymentcollectionstatus = PaymentCollectionStatus.PartPayment.ToString();
                        paymentcollection.Billrefid = paymentCollectionViewModel.Billrefid;
                        paymentcollection.Prvconsumerid = paymentCollectionViewModel.Prvconsumerid;
                        paymentcollection.Finyeardetailid = (int)paymentCollectionViewModel.Finyeardetailid;
                        paymentcollection.Finyearid = (int)paymentCollectionViewModel.Finyearid;
                        paymentcollection.Createdby = _signedInUserService.CurrentUserName();
                        paymentcollection.IsActive = true;
                        paymentcollection.IsDeleted = false;
                        paymentcollection.BillingHeaderId = (long)paymentCollectionViewModel.BillingHeaderId;

                        // save payment collection details table
                        PaymentcollectionDetail paymentcollectionDetail = new PaymentcollectionDetail();
                        var detailsViewModel = paymentCollectionViewModel.PaymentCollectionDetailsVM.FirstOrDefault();
                        List<PaymentcollectionDetail> paymentcollectionDetails = new List<PaymentcollectionDetail>();

                        paymentcollectionDetail.Paymentcollectionid = paymentcollection.Paymentcollectionid;
                        paymentcollectionDetail.Paymentcollectionmonth = paymentcollection.Paymentcollectionmonth;
                        paymentcollectionDetail.Paymentcollectionyear = detailsViewModel.Paymentcollectionyear;
                        paymentcollectionDetail.Billrefid = detailsViewModel.Billrefid;
                        paymentcollectionDetail.Consumerid = detailsViewModel.Consumerid;
                        paymentcollectionDetail.Paymentmode = detailsViewModel.Paymentmode;
                        paymentcollectionDetail.Paymentcollectiondate = DateTime.SpecifyKind(Convert.ToDateTime(detailsViewModel.Paymentcollectiondate), DateTimeKind.Utc);
                        paymentcollectionDetail.Payableamount = detailsViewModel.Payableamount;
                        paymentcollectionDetail.Paidamount = detailsViewModel.Paidamount;
                        paymentcollectionDetail.Dueamount = detailsViewModel.Dueamount;
                        paymentcollectionDetail.Paymentcollectionstatus = detailsViewModel.Paymentcollectionstatus;
                        paymentcollectionDetail.Chequeno = Convert.ToString(detailsViewModel.Chequeno) == "" ? null : detailsViewModel.Chequeno;
                        paymentcollectionDetail.Chequedate = detailsViewModel.Chequedate;
                        paymentcollectionDetail.Draweebank = Convert.ToString(detailsViewModel.Draweebank) == "" ? null : detailsViewModel.Draweebank;
                        paymentcollectionDetail.Trasactionno = Convert.ToString(detailsViewModel.Trasactionno) == "" ? null : detailsViewModel.Trasactionno;
                        paymentcollectionDetail.Trasactiondate = detailsViewModel.Trasactiondate == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(detailsViewModel.Trasactiondate), DateTimeKind.Utc);
                        paymentcollectionDetail.Finyearid = detailsViewModel.Finyearid;
                        paymentcollectionDetail.Finyeardetailid = detailsViewModel.Finyeardetailid;
                        paymentcollectionDetail.PaymentReceiptNo = Guid.NewGuid().ToString();
                        paymentcollectionDetail.BillingHeaderId = paymentCollectionViewModel.BillingHeaderId;

                        paymentcollectionDetail.Createdby = _signedInUserService.CurrentUserName();
                        paymentcollectionDetail.IsActive = true;
                        paymentcollectionDetail.IsDeleted = false;
                        paymentcollectionDetail.IsCleared = detailsViewModel.Paymentmode == PaymentMode.CHEQUE.ToString() ? true : false;
                        paymentcollectionDetail.ClearedOn = detailsViewModel.Paymentmode == PaymentMode.CHEQUE.ToString() ? DateTime.UtcNow : null;
    
                        paymentcollection.PaymentcollectionDetails.Add(paymentcollectionDetail);
                        _paymentCollectionRepository.Add(paymentcollection);
                        await _paymentCollectionRepository.Save();
                        baseViewModel.Data = paymentcollectionDetail.Paymentcollectiondetailid;

                        //====update consumer credit balance ====
                        var cousumerbal = _context.Consumers.Where(c => c.Consumerid == paymentcollection.Consumerid).FirstOrDefault();
                        cousumerbal.CreditBalence = paymentcollection.Dueamount;
                        _context.Consumers.Update(cousumerbal);
                        await _context.SaveChangesAsync();
                    }

                    else
                    {   //************** Multiple Time Payment collection *************************
                        // save payment collection details table
                        PaymentcollectionDetail paymentcollectionDetail = new PaymentcollectionDetail();
                        var detailsViewModel = paymentCollectionViewModel.PaymentCollectionDetailsVM.FirstOrDefault();
                        detailsViewModel.Paymentcollectionid = paymentColletion.FirstOrDefault().PaymentcollectionId;

                        paymentcollectionDetail.Paymentcollectionid = paymentColletion.FirstOrDefault().PaymentcollectionId;
                        paymentcollectionDetail.Paymentcollectionmonth = detailsViewModel.Paymentcollectionmonth;
                        paymentcollectionDetail.Paymentcollectionyear = detailsViewModel.Paymentcollectionyear;
                        paymentcollectionDetail.Billrefid = detailsViewModel.Billrefid;
                        paymentcollectionDetail.Consumerid = detailsViewModel.Consumerid;
                        paymentcollectionDetail.Paymentmode = detailsViewModel.Paymentmode;
                        paymentcollectionDetail.Paymentcollectiondate = DateTime.SpecifyKind(Convert.ToDateTime(detailsViewModel.Paymentcollectiondate), DateTimeKind.Utc);
                        paymentcollectionDetail.Payableamount = detailsViewModel.Payableamount;
                        paymentcollectionDetail.Paidamount = detailsViewModel.Paidamount;
                        paymentcollectionDetail.Dueamount = detailsViewModel.Dueamount;
                        paymentcollectionDetail.Paymentcollectionstatus = detailsViewModel.Paymentcollectionstatus;
                        paymentcollectionDetail.Chequeno = Convert.ToString(detailsViewModel.Chequeno) == "" ? null : detailsViewModel.Chequeno;
                        paymentcollectionDetail.Chequedate = detailsViewModel.Chequedate;
                        paymentcollectionDetail.Draweebank = Convert.ToString(detailsViewModel.Draweebank) == "" ? null : detailsViewModel.Draweebank;
                        paymentcollectionDetail.Trasactionno = Convert.ToString(detailsViewModel.Trasactionno) == "" ? null : detailsViewModel.Trasactionno;
                        paymentcollectionDetail.Trasactiondate = detailsViewModel.Trasactiondate == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(detailsViewModel.Trasactiondate), DateTimeKind.Utc);
                        paymentcollectionDetail.Finyearid = detailsViewModel.Finyearid;
                        paymentcollectionDetail.Finyeardetailid = detailsViewModel.Finyeardetailid;
                        paymentcollectionDetail.PaymentReceiptNo = Guid.NewGuid().ToString();
                        paymentcollectionDetail.BillingHeaderId = paymentCollectionViewModel.BillingHeaderId;

                        paymentcollectionDetail.Createdby = _signedInUserService.CurrentUserName();
                        paymentcollectionDetail.IsActive = true;
                        paymentcollectionDetail.IsDeleted = false;
                        paymentcollectionDetail.IsCleared = detailsViewModel.Paymentmode == PaymentMode.CHEQUE.ToString() ? true : false;
                        paymentcollectionDetail.ClearedOn = detailsViewModel.Paymentmode == PaymentMode.CHEQUE.ToString() ? DateTime.UtcNow : (DateTime?)null;

                        _context.PaymentcollectionDetails.Add(paymentcollectionDetail);

                        //_paymentCollectionRepository.Add(paymentcollectionDetail);
                        await _paymentCollectionRepository.Save();
                        _context.SaveChanges();

                        var payCollection = (from pc in _context.Paymentcollections
                                             where pc.BillingHeaderId == detailsViewModel.BillingHeaderId
                                             && pc.Paymentcollectionid == detailsViewModel.Paymentcollectionid
                                             select new
                                             {
                                                 PaymentcollectionId = pc.Paymentcollectionid,
                                                 Paymentcollectionmonth = pc.Paymentcollectionmonth,
                                                 Paymentcollectionyear = pc.Paymentcollectionyear,
                                                 Consumerid = pc.Consumerid,
                                                 Divisionid = pc.Divisionid,
                                                 Subdivisionid = pc.Subdivisionid,
                                                 Billinggroupid = pc.Billinggroupid,
                                                 Payableamount = pc.Payableamount,
                                                 Paidamount = pc.Paidamount,
                                                 Dueamount = pc.Dueamount,
                                                 Paymentcollectionstatus = pc.Paymentcollectionstatus,
                                                 Billrefid = pc.Billrefid,
                                                 Prvconsumerid = pc.Prvconsumerid,
                                                 Finyeardetailid = pc.Finyeardetailid,
                                                 Finyearid = pc.Finyearid,
                                                 AdminHierarchyid = pc.AdminHierarchyId,
                                                 BillingHeaderId = pc.BillingHeaderId
                                             }).FirstOrDefault();

                        var paidAmt = _context.PaymentcollectionDetails.Where(t => t.Paymentcollectionid
                                    == payCollection.PaymentcollectionId
                                      && (t.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString()
                                      || t.Paymentcollectionstatus == PaymentCollectionStatus.PaymentProcessed.ToString()))
                            .Select(x => x.Paidamount).Sum();

                        // update payment collection table
                        paymentcollection.Paymentcollectionmonth = payCollection.Paymentcollectionmonth;
                        paymentcollection.Paymentcollectionyear = payCollection.Paymentcollectionyear;
                        paymentcollection.Consumerid = payCollection.Consumerid;
                        paymentcollection.Divisionid = payCollection.Divisionid;
                        paymentcollection.Subdivisionid = payCollection.Subdivisionid;
                        paymentcollection.Billinggroupid = payCollection.Billinggroupid;
                        paymentcollection.Payableamount = payCollection.Payableamount;
                        paymentcollection.Paymentcollectionid = payCollection.PaymentcollectionId;
                        paymentcollection.AdminHierarchyId = payCollection.AdminHierarchyid;
                        paymentcollection.BillingHeaderId = payCollection.BillingHeaderId;
                        paymentcollection.Paidamount = paidAmt;
                        paymentcollection.Dueamount = payCollection.Payableamount - paidAmt;
                        paymentcollection.Paymentcollectionstatus = PaymentCollectionStatus.PartPayment.ToString();
                        paymentcollection.Billrefid = payCollection.Billrefid;
                        paymentcollection.Prvconsumerid = payCollection.Prvconsumerid;
                        paymentcollection.Finyeardetailid = payCollection.Finyeardetailid;
                        paymentcollection.Finyearid = payCollection.Finyearid;
                        paymentcollection.IsActive = true;
                        paymentcollection.IsDeleted = false;

                        _paymentCollectionRepository.Update(paymentcollection);
                        await _paymentCollectionRepository.Save();
                        baseViewModel.Data = paymentcollectionDetail.Paymentcollectiondetailid;

                        //====update consumer credit balance ====
                        var cousumerbal = _context.Consumers.Where(c => c.Consumerid == payCollection.Consumerid).FirstOrDefault();
                        cousumerbal.CreditBalence = payCollection.Payableamount - paidAmt;
                        _context.Consumers.Update(cousumerbal);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<string> GetConsumerWiseReceiptHtml(long refId, int consumerId, long receiptId = 0, bool isAdvanceReceipt = false)
        {
            return await _paymentCollectionRepository.GetConsumerWiseReceiptHtml(refId, consumerId, receiptId, isAdvanceReceipt);
        }

        public async Task<PaymentCollectionStatusViewModel> GetPaymentCollectionList(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            return await _paymentCollectionRepository.GetPaymentCollectionList(billGenerationScheduleParam);
        }

        public async Task<IList<PaymentCollectionDumpViewModel>> GetPaymentCollectionDumpData(BaseSearchShortParams paramsObj)
        {
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            return _paymentCollectionRepository.GetPaymentCollectionDumpData(paramsObj, utilityType);
        }

        public async Task<BaseViewModel> CancellationPaymentByBillId(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason, FileDetail? fileDetail)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            Paymentcollection paymentcollection = new();
            List<PaymentcollectionDetail> paymentcollectionDetail = new List<PaymentcollectionDetail>();

            var billDetail = await _paymentCollectionRepository.GetById(billId, cancelReasonId, cancelReason, cancelOtherReason);

            if (billDetail != null)
            {
                if (fileDetail != null && fileDetail.FileSize > 0)
                {
                    _fileDetailRepository.Add(fileDetail);
                    await _fileDetailRepository.Save();
                }


                // cancel payment collection detail and payment collection
                var billCancelStatus = billDetail.Paymentcollectionstatus;
                if (billCancelStatus == PaymentCollectionStatus.Completed.ToString() || billCancelStatus == PaymentCollectionStatus.PartPayment.ToString())
                {
                    //********* Payment Collection Section ****************
                    var payCollectionDetail = (from pcd in _context.PaymentcollectionDetails
                                               where pcd.Paymentcollectionid == billDetail.Paymentcollectionid &&
                                               pcd.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString()  //"Completed"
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
                                                   IsCleared = pcd.IsCleared,
                                                   ClearedOn = pcd.ClearedOn
                                               }).ToList();
                    if (payCollectionDetail != null && payCollectionDetail.Count() > 0)
                    {
                        // insert payment collection archival table
                        await _paymentCollectionArchivalService.SavePaymentCollectionArchival(billId, cancelReasonId, cancelReason, cancelOtherReason);

                        // update payment collection detail table
                        foreach (var detail in payCollectionDetail)
                        {
                            PaymentcollectionDetail paymentCollectionDtl = new PaymentcollectionDetail();

                            paymentCollectionDtl.Paymentcollectionstatus = PaymentCollectionStatus.Cancelled.ToString();   // "Cancelled";
                            paymentCollectionDtl.IsActive = false;
                            paymentCollectionDtl.IsDeleted = true;
                            paymentCollectionDtl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            paymentCollectionDtl.CreatedOn = DateTime.SpecifyKind((DateTime)detail.CreatedOn, DateTimeKind.Utc);
                            paymentCollectionDtl.Updatedby = _signedInUserService.CurrentUserName();
                            paymentCollectionDtl.Createdby = detail.Createdby;
                            paymentCollectionDtl.CancelReasonId = cancelReasonId;
                            paymentCollectionDtl.CancelReason = cancelReason;
                            paymentCollectionDtl.CancelOtherReason = cancelOtherReason != null ? cancelOtherReason.ToString() : "";
                            paymentCollectionDtl.Paymentcollectionid = detail.Paymentcollectionid > 0 ? (long)detail.Paymentcollectionid : 0;
                            paymentCollectionDtl.Paymentcollectionmonth = detail.Paymentcollectionmonth;
                            paymentCollectionDtl.Paymentcollectionyear = detail.Paymentcollectionyear;
                            paymentCollectionDtl.Consumerid = detail.Consumerid;
                            paymentCollectionDtl.Paymentcollectiondetailid = detail.Paymentcollectiondetailid;
                            paymentCollectionDtl.Billrefid = detail.Billrefid;
                            paymentCollectionDtl.Paymentmode = detail.Paymentmode;
                            paymentCollectionDtl.Paymentcollectiondate = detail.Paymentcollectiondate;
                            paymentCollectionDtl.Payableamount = detail.Payableamount;
                            paymentCollectionDtl.Paidamount = detail.Paidamount;
                            paymentCollectionDtl.Dueamount = detail.Dueamount;
                            paymentCollectionDtl.Chequeno = detail.Chequeno;
                            paymentCollectionDtl.Chequedate = detail.Chequedate;
                            paymentCollectionDtl.Draweebank = detail.Draweebank;
                            paymentCollectionDtl.Trasactionno = detail.Trasactionno;
                            paymentCollectionDtl.Trasactiondate = detail.Trasactiondate;
                            paymentCollectionDtl.Finyearid = detail.Finyearid;
                            paymentCollectionDtl.Finyeardetailid = detail.Finyeardetailid;
                            paymentCollectionDtl.PaymentReceiptNo = detail.PaymentReceiptNo;
                            paymentCollectionDtl.IsCleared = detail.IsCleared;
                            paymentCollectionDtl.ClearedOn = detail.ClearedOn;

                            paymentcollectionDetail.Add(paymentCollectionDtl);
                        }

                        // update payment collection table
                        paymentcollection.Paymentcollectionstatus = PaymentCollectionStatus.Cancelled.ToString();  // "Cancelled";
                        paymentcollection.IsActive = false;
                        paymentcollection.IsDeleted = true;
                        paymentcollection.CreatedOn = DateTime.SpecifyKind((DateTime)paymentcollection.CreatedOn, DateTimeKind.Utc);
                        paymentcollection.Updatedby = _signedInUserService.CurrentUserName();
                        paymentcollection.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        paymentcollection.CancelReasonId = cancelReasonId;
                        paymentcollection.CancelReason = cancelReason;
                        paymentcollection.CancelOtherReason = cancelOtherReason != null ? cancelOtherReason.ToString() : "";
                        paymentcollection.Paymentcollectionid = billDetail.Paymentcollectionid;
                        paymentcollection.Paymentcollectionmonth = billDetail.Paymentcollectionmonth;
                        paymentcollection.Paymentcollectionyear = billDetail.Paymentcollectionyear;
                        paymentcollection.Consumerid = (int)billDetail.Consumerid;
                        paymentcollection.AdminHierarchyId = (int)billDetail.AdminHierarchyId;
                        paymentcollection.Billinggroupid = (int)billDetail.Billinggroupid;
                        paymentcollection.Payableamount = billDetail.Payableamount;
                        paymentcollection.Paidamount = billDetail.Paidamount;
                        paymentcollection.Dueamount = billDetail.Dueamount;
                        paymentcollection.Billrefid = billDetail.Billrefid;
                        paymentcollection.Prvconsumerid = billDetail.Prvconsumerid;
                        paymentcollection.Finyearid = (int)billDetail.Finyearid;
                        paymentcollection.Finyeardetailid = (int)billDetail.Finyeardetailid;
                        paymentcollection.BillingHeaderId = (long)billDetail.BillingHeaderId;

                        paymentcollection.PaymentcollectionDetails = paymentcollectionDetail;
                        _paymentCollectionRepository.Update(paymentcollection);
                        await _paymentCollectionRepository.Save();

                        var cousumerbal = _context.Consumers.Where(c => c.Consumerid == paymentcollection.Consumerid).FirstOrDefault();
                        cousumerbal.CreditBalence = paymentcollection.Dueamount;
                        _context.Consumers.Update(cousumerbal);
                        await _context.SaveChangesAsync();

                        var monthId = billDetail?.Finyeardetailid ?? 0;
                        _ = Task.Run(async () =>
                        {
                            using var scope = _serviceProvider.CreateScope();
                            var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                            await financialYearService.UpdateFinyearMonthStatus(false, new List<int> { monthId }, null);
                        });
                    }

                }
                else if (billCancelStatus == PaymentCollectionStatus.PaymentProcessed.ToString())
                {
                    Monthlypaymentprocess paymentprocess = new Monthlypaymentprocess();
                    List<Monthlypaymentprocessdetail> monthlypaymentprocessdtls = new List<Monthlypaymentprocessdetail>();

                    //************* Monthly Payment Process Section ************** 
                    // get payment process details
                    var paymentProcessDetails = (from pp in _context.Monthlypaymentprocesses
                                                 join ppd in _context.Monthlypaymentprocessdetails
                                                 on pp.Monthlypaymentprocessid equals ppd.Monthlypaymentprocessid
                                                 where pp.Paymentcollectionid == billDetail.Paymentcollectionid
                                                 select new PaymentProcessViewModel
                                                 {
                                                     Consumerid = pp.Consumerid,
                                                     Paymentcollectionid = pp.Paymentcollectionid,
                                                     Monthlypaymentprocessid = pp.Monthlypaymentprocessid,
                                                     Monthlypaymentprocessmonth = pp.Monthlypaymentprocessmonth,
                                                     Monthlypaymentprocessyear = pp.Monthlypaymentprocessyear,
                                                     Divisionid = pp.Divisionid,
                                                     Subdivisionid = pp.Subdivisionid,
                                                     Billinggroupid = pp.Billinggroupid,
                                                     Tariffcategoryid = pp.Tariffcategoryid,
                                                     Payableamount = pp.Payableamount,
                                                     Paidamount = pp.Paidamount,
                                                     Dueamount = pp.Dueamount,
                                                     Paymentprocessstatus = pp.Paymentprocessstatus,
                                                     Totaladjustmentamount = pp.Totaladjustmentamount,
                                                     Paymentprocessdate = pp.Paymentprocessdate,
                                                     Finyearid = pp.Finyearid,
                                                     Finyeardetailid = pp.Finyeardetailid,
                                                     Monthlypaymentprocessdetailid = ppd.Monthlypaymentprocessdetailid,
                                                     Tariffcomponentid = ppd.Tariffcomponentid,
                                                     Componentamount = ppd.Componentamount,
                                                     Componentpaidamount = ppd.Componentpaidamount,
                                                     Componentdueamount = ppd.Componentdueamount,
                                                     Paymentadjustmentdate = ppd.Paymentadjustmentdate,

                                                 }).ToList();

                    if (paymentProcessDetails.Count > 0)
                    {
                        // insert into monthly payment process archival
                        await _paymentProcessArchivalService.InsertPaymentProcessArchivalAndDetail(billId, cancelReasonId, cancelReason, cancelOtherReason);

                        // update Monthlypaymentprocess table
                        paymentprocess.Paymentprocessstatus = PaymentCollectionStatus.Cancelled.ToString();
                        paymentprocess.IsActive = false;
                        paymentprocess.IsDeleted = true;
                        paymentprocess.CreatedOn = DateTime.SpecifyKind((DateTime)paymentprocess.CreatedOn, DateTimeKind.Utc);
                        paymentprocess.Updatedby = _signedInUserService.CurrentUserName();
                        paymentprocess.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                        paymentprocess.Monthlypaymentprocessid = paymentProcessDetails.FirstOrDefault().Monthlypaymentprocessid;
                        paymentprocess.Consumerid = paymentProcessDetails.FirstOrDefault().Consumerid;
                        paymentprocess.Paymentcollectionid = paymentProcessDetails.FirstOrDefault().Paymentcollectionid;
                        paymentprocess.Monthlypaymentprocessmonth = paymentProcessDetails.FirstOrDefault().Monthlypaymentprocessmonth;
                        paymentprocess.Monthlypaymentprocessyear = paymentProcessDetails.FirstOrDefault().Monthlypaymentprocessyear;
                        paymentprocess.Divisionid = paymentProcessDetails.FirstOrDefault().Divisionid;
                        paymentprocess.Subdivisionid = paymentProcessDetails.FirstOrDefault().Subdivisionid;
                        paymentprocess.Billinggroupid = paymentProcessDetails.FirstOrDefault().Billinggroupid;
                        paymentprocess.Tariffcategoryid = paymentProcessDetails.FirstOrDefault().Tariffcategoryid;
                        paymentprocess.Payableamount = paymentProcessDetails.FirstOrDefault().Payableamount;
                        paymentprocess.Paidamount = paymentProcessDetails.FirstOrDefault().Paidamount;
                        paymentprocess.Dueamount = paymentProcessDetails.FirstOrDefault().Dueamount;
                        paymentprocess.Totaladjustmentamount = paymentProcessDetails.FirstOrDefault().Totaladjustmentamount;
                        paymentprocess.Paymentprocessdate = paymentProcessDetails.FirstOrDefault().Paymentprocessdate;
                        paymentprocess.Finyearid = paymentProcessDetails.FirstOrDefault().Finyearid;
                        paymentprocess.Finyeardetailid = paymentProcessDetails.FirstOrDefault().Finyeardetailid;

                        // update Monthlypaymentprocessdetail table
                        foreach (var ppdtls in paymentProcessDetails)
                        {
                            Monthlypaymentprocessdetail paymentprocessdtl = new Monthlypaymentprocessdetail();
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
                            paymentprocessdtl.CreatedOn = DateTime.SpecifyKind((DateTime)paymentprocess.CreatedOn, DateTimeKind.Utc);
                            paymentprocessdtl.Updatedby = _signedInUserService.CurrentUserName();
                            paymentprocessdtl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                            monthlypaymentprocessdtls.Add(paymentprocessdtl);
                        }
                        paymentprocess.Monthlypaymentprocessdetails = monthlypaymentprocessdtls;
                        _context.Monthlypaymentprocesses.Update(paymentprocess);
                        await _context.SaveChangesAsync();
                    }

                    //************ Payment Collection Section ************************************
                    var payCollectionDetail = (from pcd in _context.PaymentcollectionDetails
                                               where pcd.Paymentcollectionid == billDetail.Paymentcollectionid &&
                                               (pcd.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString() || pcd.Paymentcollectionstatus == PaymentCollectionStatus.PaymentProcessed.ToString())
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
                                                   IsCleared = pcd.IsCleared,
                                                   ClearedOn = pcd.ClearedOn
                                               }).ToList();

                    if (payCollectionDetail != null && payCollectionDetail.Count() > 0)
                    {
                        // insert payment collection archival table
                        await _paymentCollectionArchivalService.SavePaymentCollectionArchival(billId, cancelReasonId, cancelReason, cancelOtherReason);

                        // update payment collection detail table
                        foreach (var detail in payCollectionDetail)
                        {
                            PaymentcollectionDetail paymentCollectionDtl = new PaymentcollectionDetail();

                            paymentCollectionDtl.Paymentcollectionstatus = PaymentCollectionStatus.Cancelled.ToString();    // "Cancelled";
                            paymentCollectionDtl.IsActive = false;
                            paymentCollectionDtl.IsDeleted = true;
                            paymentCollectionDtl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            paymentCollectionDtl.CreatedOn = DateTime.SpecifyKind((DateTime)detail.CreatedOn, DateTimeKind.Utc);
                            paymentCollectionDtl.Updatedby = _signedInUserService.CurrentUserName();
                            paymentCollectionDtl.Createdby = detail.Createdby;
                            paymentCollectionDtl.CancelReasonId = cancelReasonId;
                            paymentCollectionDtl.CancelReason = cancelReason;
                            paymentCollectionDtl.CancelOtherReason = cancelOtherReason != null ? cancelOtherReason.ToString() : "";
                            paymentCollectionDtl.Paymentcollectionid = detail.Paymentcollectionid;
                            paymentCollectionDtl.Paymentcollectionmonth = detail.Paymentcollectionmonth;
                            paymentCollectionDtl.Paymentcollectionyear = detail.Paymentcollectionyear;
                            paymentCollectionDtl.Consumerid = detail.Consumerid;
                            paymentCollectionDtl.Paymentcollectiondetailid = detail.Paymentcollectiondetailid;
                            paymentCollectionDtl.Billrefid = detail.Billrefid;
                            paymentCollectionDtl.Paymentmode = detail.Paymentmode;
                            paymentCollectionDtl.Paymentcollectiondate = detail.Paymentcollectiondate;
                            paymentCollectionDtl.Payableamount = detail.Payableamount;
                            paymentCollectionDtl.Paidamount = detail.Paidamount;
                            paymentCollectionDtl.Dueamount = detail.Dueamount;
                            paymentCollectionDtl.Chequeno = detail.Chequeno;
                            paymentCollectionDtl.Chequedate = detail.Chequedate;
                            paymentCollectionDtl.Draweebank = detail.Draweebank;
                            paymentCollectionDtl.Trasactionno = detail.Trasactionno;
                            paymentCollectionDtl.Trasactiondate = detail.Trasactiondate;
                            paymentCollectionDtl.Finyearid = detail.Finyearid;
                            paymentCollectionDtl.Finyeardetailid = detail.Finyeardetailid;
                            paymentCollectionDtl.PaymentReceiptNo = detail.PaymentReceiptNo;
                            paymentCollectionDtl.IsCleared = detail.IsCleared;
                            paymentCollectionDtl.ClearedOn = detail.ClearedOn;

                            paymentcollectionDetail.Add(paymentCollectionDtl);
                        }

                        // update payment collection
                        paymentcollection.Paymentcollectionstatus = PaymentCollectionStatus.Cancelled.ToString();   // "Cancelled";
                        paymentcollection.IsActive = false;
                        paymentcollection.IsDeleted = true;
                        paymentcollection.CreatedOn = DateTime.SpecifyKind((DateTime)paymentcollection.CreatedOn, DateTimeKind.Utc);
                        paymentcollection.Updatedby = _signedInUserService.CurrentUserName();
                        paymentcollection.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        paymentcollection.CancelReasonId = cancelReasonId;
                        paymentcollection.CancelReason = cancelReason;
                        paymentcollection.CancelOtherReason = cancelOtherReason != null ? cancelOtherReason.ToString() : "";

                        paymentcollection.Paymentcollectionid = billDetail.Paymentcollectionid;
                        paymentcollection.Paymentcollectionmonth = billDetail.Paymentcollectionmonth;
                        paymentcollection.Paymentcollectionyear = billDetail.Paymentcollectionyear;
                        paymentcollection.Consumerid = (int)billDetail.Consumerid;
                        paymentcollection.AdminHierarchyId = (int)billDetail.AdminHierarchyId;
                        paymentcollection.Billinggroupid = (int)billDetail.Billinggroupid;
                        paymentcollection.Payableamount = billDetail.Payableamount;
                        paymentcollection.Paidamount = billDetail.Paidamount;
                        paymentcollection.Dueamount = billDetail.Dueamount;

                        paymentcollection.Billrefid = billDetail.Billrefid;
                        paymentcollection.Prvconsumerid = billDetail.Prvconsumerid;
                        paymentcollection.Finyearid = (int)billDetail.Finyearid;
                        paymentcollection.Finyeardetailid = (int)billDetail.Finyeardetailid;

                        paymentcollection.PaymentcollectionDetails = paymentcollectionDetail;
                        _paymentCollectionRepository.Update(paymentcollection);
                        await _paymentCollectionRepository.Save();

                        var cousumerbal = _context.Consumers.Where(c => c.Consumerid == paymentcollection.Consumerid).FirstOrDefault();
                        cousumerbal.CreditBalence = paymentcollection.Dueamount;
                        _context.Consumers.Update(cousumerbal);
                        await _context.SaveChangesAsync();

                    }

                    //****************** Payment Posting Section ********************
                    PaymentPosting paymentposting = new PaymentPosting();
                    List<PaymentPostingDetail> paymentPostingDetails = new List<PaymentPostingDetail>();
                    List<PaymentPostingDetail> paymentPostingDetails2 = new List<PaymentPostingDetail>();

                    paymentposting = _context.PaymentPostings.Where(c => c.PaymentCollectionId == billDetail.Paymentcollectionid).FirstOrDefault();
                    paymentPostingDetails = _context.PaymentPostingDetails.Where(c => c.PaymentPostingId == paymentposting.PaymentPostingId).ToList();

                    // Payment posting table data insert
                    paymentposting.PaymentPostingId = 0;
                    paymentposting.CrAmount = paymentposting.CrAmount + paymentposting.DrAmount;
                    paymentposting.DrAmount = paymentposting.CrAmount - paymentposting.DrAmount;
                    paymentposting.CrAmount = paymentposting.CrAmount - paymentposting.DrAmount;
                    paymentposting.CreatedOn = DateTime.SpecifyKind(Convert.ToDateTime(DateTime.Now), DateTimeKind.Utc);
                    paymentposting.RefVoucherNo = Guid.NewGuid().ToString();

                    // details table data insert
                    int i = 1;

                    foreach (var pp in paymentPostingDetails)
                    {
                        PaymentPostingDetail paymentpostingdetail = new PaymentPostingDetail();
                        paymentpostingdetail.PaymentPostingId = paymentposting.PaymentPostingId;
                        paymentpostingdetail.SerialNo = i;
                        paymentpostingdetail.TariffCategoryId = pp.TariffCategoryId;
                        paymentpostingdetail.TariffComponentId = pp.TariffComponentId;
                        paymentpostingdetail.LedgerId = pp.LedgerId;
                        paymentpostingdetail.Narration = "";
                        paymentpostingdetail.AmtCr = pp.AmtCr + pp.AmtDr;
                        paymentpostingdetail.AmtDr = paymentpostingdetail.AmtCr - pp.AmtDr;
                        paymentpostingdetail.AmtCr = paymentpostingdetail.AmtCr - paymentpostingdetail.AmtDr;
                        paymentPostingDetails2.Add(paymentpostingdetail);
                        i++;
                    }

                    // Save Payment Posting header details
                    paymentposting.PaymentPostingDetaiils = paymentPostingDetails2;
                    _context.PaymentPostings.Add(paymentposting);
                    _context.SaveChanges();

                    var monthId = billDetail?.Finyeardetailid ?? 0;
                    _ = Task.Run(async () =>
                    {
                        using var scope = _serviceProvider.CreateScope();
                        var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                        await financialYearService.UpdateFinyearMonthStatus(false, new List<int> { monthId }, null);
                    });
                }
            }
            else
            {
                baseViewModel.Data = 0;
                baseViewModel.StatusMessage = _localizer["PaymentAlreadyCancelled"];
                return baseViewModel;
            }

            baseViewModel.Data = billId;
            baseViewModel.StatusMessage = _localizer["PaymentCancelled"];
            return baseViewModel;
        }

        public async Task<BaseViewModel> CancellationPaymentByPaymentReceiptNumber(string receiptNumber, int cancelReasonId, string? cancelReason, string? cancelOtherReason, int refId, FileDetail? fileDetail)
        {

            BaseViewModel baseViewModel = new BaseViewModel();
            decimal _paidamount = Convert.ToDecimal("0.00");

            Paymentcollection paymentcollection = new();
            List<PaymentcollectionDetail> paymentcollectionDetail = new List<PaymentcollectionDetail>();

            var billDetail = await _paymentCollectionRepository.GetById(refId, cancelReasonId, cancelReason, cancelOtherReason);
            long _Paymentcollectiondetailid = _context.PaymentcollectionDetails.Where(t => t.PaymentReceiptNo == receiptNumber).FirstOrDefault().Paymentcollectiondetailid;

            if (billDetail != null)
            {
                if (fileDetail != null && fileDetail.FileSize > 0)
                {
                    _fileDetailRepository.Add(fileDetail);
                    await _fileDetailRepository.Save();
                }

                // cancel payment collection detail and payment collection
                var billCancelStatus = billDetail.Paymentcollectionstatus;
                if (billCancelStatus == PaymentCollectionStatus.Completed.ToString() || billCancelStatus == PaymentCollectionStatus.PartPayment.ToString())
                {

                    var payCollectionDetail = (from pcd in _context.PaymentcollectionDetails
                                               where pcd.Paymentcollectionid == billDetail.Paymentcollectionid &&
                                               pcd.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString()
                                               && pcd.IsActive == true && pcd.IsDeleted == false
                                               && pcd.Paymentcollectiondetailid >= _Paymentcollectiondetailid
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
                                                   IsCleared = pcd.IsCleared,
                                                   ClearedOn = pcd.ClearedOn
                                               }).ToList();

                    if (payCollectionDetail != null && payCollectionDetail.Count() > 0)
                    {

                        int PaymentcollectionCount = _context.PaymentcollectionDetails.Where(t => t.Paymentcollectionid == payCollectionDetail.FirstOrDefault().Paymentcollectionid && t.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString()).Count();
                        var PaymentcollectionHeader = _context.Paymentcollections.Where(t => t.Paymentcollectionid == payCollectionDetail.FirstOrDefault().Paymentcollectionid).FirstOrDefault();

                        if (payCollectionDetail != null && payCollectionDetail.Count() > 1)
                        {
                            baseViewModel.Data = 0;
                            //baseViewModel.StatusMessage = "Please cancel all Receipts and/or Bill Payments made after Receipt No: " + receiptNumber;
                            baseViewModel.StatusMessage = string.Format(_localizer["CancelReceiptsAfterNumber"], receiptNumber);
                            return baseViewModel;
                        }
                        else if (payCollectionDetail.Count() == 1)
                        {
                            // insert payment collection archival table
                            await _paymentCollectionArchivalService.SavePaymentCollectionArchival(refId, cancelReasonId, cancelReason, cancelOtherReason);

                            // update payment collection detail table
                            foreach (var detail in payCollectionDetail)
                            {
                                PaymentcollectionDetail paymentCollectionDtl = new PaymentcollectionDetail();

                                _paidamount = detail.Paidamount;
                                paymentCollectionDtl.Paymentcollectionstatus = PaymentCollectionStatus.Cancelled.ToString();  //"Cancelled";
                                paymentCollectionDtl.IsActive = false;
                                paymentCollectionDtl.IsDeleted = true;
                                paymentCollectionDtl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                paymentCollectionDtl.CreatedOn = DateTime.SpecifyKind((DateTime)detail.CreatedOn, DateTimeKind.Utc);
                                paymentCollectionDtl.Updatedby = _signedInUserService.CurrentUserName();
                                paymentCollectionDtl.Createdby = detail.Createdby;
                                paymentCollectionDtl.CancelReasonId = cancelReasonId;
                                paymentCollectionDtl.CancelReason = cancelReason;
                                paymentCollectionDtl.CancelOtherReason = cancelOtherReason != null ? cancelOtherReason.ToString() : "";
                                paymentCollectionDtl.Paymentcollectionid = detail.Paymentcollectionid;
                                paymentCollectionDtl.Paymentcollectionmonth = detail.Paymentcollectionmonth;
                                paymentCollectionDtl.Paymentcollectionyear = detail.Paymentcollectionyear;
                                paymentCollectionDtl.Consumerid = detail.Consumerid;
                                paymentCollectionDtl.Paymentcollectiondetailid = detail.Paymentcollectiondetailid;
                                paymentCollectionDtl.Billrefid = detail.Billrefid;
                                paymentCollectionDtl.Paymentmode = detail.Paymentmode;
                                paymentCollectionDtl.Paymentcollectiondate = detail.Paymentcollectiondate;
                                paymentCollectionDtl.Payableamount = detail.Payableamount;
                                paymentCollectionDtl.Paidamount = detail.Paidamount;
                                paymentCollectionDtl.Dueamount = detail.Dueamount;
                                paymentCollectionDtl.Chequeno = detail.Chequeno;
                                paymentCollectionDtl.Chequedate = detail.Chequedate;
                                paymentCollectionDtl.Draweebank = detail.Draweebank;
                                paymentCollectionDtl.Trasactionno = detail.Trasactionno;
                                paymentCollectionDtl.Trasactiondate = detail.Trasactiondate;
                                paymentCollectionDtl.Finyearid = detail.Finyearid;
                                paymentCollectionDtl.Finyeardetailid = detail.Finyeardetailid;
                                paymentCollectionDtl.PaymentReceiptNo = detail.PaymentReceiptNo;
                                paymentCollectionDtl.IsCleared = detail.IsCleared;
                                paymentCollectionDtl.ClearedOn = detail.ClearedOn;

                                paymentcollectionDetail.Add(paymentCollectionDtl);
                            }

                            // update payment collection table
                            paymentcollection.Paymentcollectionstatus = PaymentcollectionCount == 1 ? PaymentCollectionStatus.Cancelled.ToString() : PaymentcollectionHeader.Paymentcollectionstatus;
                            paymentcollection.IsActive = PaymentcollectionCount == 1 ? false : PaymentcollectionHeader.IsActive;
                            paymentcollection.IsDeleted = PaymentcollectionCount == 1 ? true : PaymentcollectionHeader.IsDeleted;
                            paymentcollection.CreatedOn = DateTime.SpecifyKind((DateTime)paymentcollection.CreatedOn, DateTimeKind.Utc);
                            paymentcollection.Updatedby = _signedInUserService.CurrentUserName();
                            paymentcollection.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            paymentcollection.CancelReasonId = cancelReasonId;
                            paymentcollection.CancelReason = cancelReason;
                            paymentcollection.CancelOtherReason = cancelOtherReason != null ? cancelOtherReason.ToString() : "";
                            paymentcollection.Paymentcollectionid = billDetail.Paymentcollectionid;
                            paymentcollection.Paymentcollectionmonth = billDetail.Paymentcollectionmonth;
                            paymentcollection.Paymentcollectionyear = billDetail.Paymentcollectionyear;
                            paymentcollection.Consumerid = (int)billDetail.Consumerid;
                            paymentcollection.AdminHierarchyId = (int)billDetail.AdminHierarchyId;
                            paymentcollection.Billinggroupid = (int)billDetail.Billinggroupid;
                            paymentcollection.Payableamount = billDetail.Payableamount;
                            paymentcollection.Paidamount = billDetail.Paidamount - _paidamount;
                            paymentcollection.Dueamount = billDetail.Dueamount + _paidamount;
                            paymentcollection.Billrefid = billDetail.Billrefid;
                            paymentcollection.Prvconsumerid = billDetail.Prvconsumerid;
                            paymentcollection.Finyearid = (int)billDetail.Finyearid;
                            paymentcollection.Finyeardetailid = (int)billDetail.Finyeardetailid;

                            paymentcollection.PaymentcollectionDetails = paymentcollectionDetail;
                            _paymentCollectionRepository.Update(paymentcollection);
                            await _paymentCollectionRepository.Save();

                            var cousumerbal = _context.Consumers.Where(c => c.Consumerid == paymentcollection.Consumerid).FirstOrDefault();
                            cousumerbal.CreditBalence = paymentcollection.Dueamount;
                            _context.Consumers.Update(cousumerbal);
                            await _context.SaveChangesAsync();

                            var monthId = billDetail?.Finyeardetailid ?? 0;
                            _ = Task.Run(async () =>
                            {
                                using var scope = _serviceProvider.CreateScope();
                                var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                                await financialYearService.UpdateFinyearMonthStatus(false, new List<int> { monthId }, null);
                            });
                        }

                    }
                    else
                    {
                        baseViewModel.Data = 0;
                        baseViewModel.StatusMessage = _localizer["PaymentDtlNotFound"];
                        return baseViewModel;
                    }
                }
                else if (billCancelStatus == PaymentCollectionStatus.PaymentProcessed.ToString())
                {
                    baseViewModel.Data = 0;
                    baseViewModel.StatusMessage = _localizer["PaymentAlreadyProcessed"];
                    return baseViewModel;
                }

            }
            else
            {
                baseViewModel.Data = 0;
                baseViewModel.StatusMessage = _localizer["PaymentDtlNotFound"];
                return baseViewModel;
            }

            baseViewModel.Data = refId;
            baseViewModel.StatusMessage = _localizer["PaymentCancelled"];
            return baseViewModel;
        }

        #region Payment Cancellation Methods

        public async Task<BaseViewModel> CancelnPaymentWithFile(PaymentCancelByBillIdParams paymentCancelByBillView)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            var fileDetail = new FileDetail();

            #region Upload Files

            if (paymentCancelByBillView.File != null && paymentCancelByBillView.File.Length > 0)
            {
                try
                {
                    // Ensure the directory exists
                    if (!Directory.Exists(_fileStoragePath))
                    {
                        Directory.CreateDirectory(_fileStoragePath);
                    }

                    // Generate a new random file name
                    string fileExtension = Path.GetExtension(paymentCancelByBillView.File.FileName);
                    string newFileName = $"{Guid.NewGuid()}{fileExtension}";

                    // Combine the path and file name
                    string filePath = Path.Combine(_fileStoragePath, newFileName);

                    // Save the file to the specified path
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await paymentCancelByBillView.File.CopyToAsync(stream);
                    }

                    // Optionally, save the file details to the database
                    fileDetail = new FileDetail
                    {
                        FileName = newFileName,
                        OriginalFileName = paymentCancelByBillView.File.FileName,
                        FileSize = (int)paymentCancelByBillView.File.Length,
                        IsActive = true,
                        CreatedOn = DateTime.UtcNow,
                        Createdby = _signedInUserService.CurrentUserName()
                    };

                }
                catch (Exception ex)
                {
                    throw new Exception("File upload failed", ex);
                }
            }

            #endregion

            if (string.IsNullOrEmpty(paymentCancelByBillView.ReceiptNumber))
                baseViewModel = await CancellationPaymentByBillId(paymentCancelByBillView.RefId, paymentCancelByBillView.CancelReasonId, paymentCancelByBillView.CancelReason, paymentCancelByBillView.CancelOtherReason, fileDetail);
            else
                baseViewModel = await CancellationPaymentByPaymentReceiptNumber(paymentCancelByBillView.ReceiptNumber, paymentCancelByBillView.CancelReasonId, paymentCancelByBillView.CancelReason, paymentCancelByBillView.CancelOtherReason, paymentCancelByBillView.RefId, fileDetail);

            return baseViewModel;
        }
        #endregion

        public async Task<PaymentCollectionValidationStatusVM> PaymentCollectionDumpDataChecking()
        {
            PaymentCollectionValidationStatusVM validationStatus = new PaymentCollectionValidationStatusVM();
            int invalidRecord = 0;
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.PaymentCollection.ToString();
            var payments = await _dumpPaymentCollectionRepository.GetPaymentCollectionDataFromDump(FileUtilityType);
            if (payments == null || payments.Count == 0)
            {
                validationStatus.TotalRecord = 0;
                validationStatus.ValidRecord = 0;
                validationStatus.InValidRecord = 0;
                return validationStatus;
            }

            validationStatus.TotalRecord = payments.Count;

            string dataPattern = @"^\d+(\.\d+)?$";
            string paymentPattern = @"^[a-zA-Z0-9&]+$";
            string checkOnlyCharacter = @"^[a-zA-Z\s]+$";
            string decimalPattern = @"^\d{0,6}(\.\d{1,2})?$";

            var lstAdm = await _adminHierarchyRepository.GetAdminHierarchicalDataAll();
            var adminDict = lstAdm
                  .ToDictionary(x => x.Adminhierarchysyscode?.Trim() ?? "",
                  x => (object)x, // force paymentDate to object
                  StringComparer.OrdinalIgnoreCase);

            var bilgrp = await _billingGroupRepository.GetAllBillingGroup(new BaseSearchShortParams());
            var billGrpDict = bilgrp
                  .ToDictionary(x => x.Billinggroupsyscode?.Trim() ?? "",
                  x => (object)x,
                  StringComparer.OrdinalIgnoreCase);

            // Create validator
            var validator = new PaymentCollectionDumpValidator(dataPattern, paymentPattern, decimalPattern, checkOnlyCharacter, adminDict, billGrpDict);

            var errorLogs = new ConcurrentBag<PaymentCollectionImportValidationInfo>();
            var updatedPayments = new ConcurrentBag<PaymentCollectionImportDump>();

            Parallel.ForEach(payments, payment =>
            {
                // Run FluentValidation
                var validationResult = validator.Validate(payment);
                bool isValid = validationResult.IsValid;

                if (!isValid)
                {
                    foreach (var failure in validationResult.Errors)
                    {
                        errorLogs.Add(new PaymentCollectionImportValidationInfo
                        {
                            PaymentCollectionImportValidationInfoId = Guid.NewGuid().ToString(),
                            PaymentCollectionImportDumpId = payment.Id,
                            ValidationType = (int)ValidationType.Error,
                            PropertyName = failure.PropertyName ?? string.Empty,
                            Message = failure.ErrorMessage ?? string.Empty
                        });
                    }
                    payment.Isprocess = (int)ProcessFlowType.Error;
                }
                else
                {
                    payment.Isvalidate = true;
                }

                updatedPayments.Add(payment);
            });

            // Save error logs and updated meters
            if (errorLogs.Any())
            {
                await _dumpPaymentCollectionRepository.BulkInsertValidationAsync(errorLogs.ToList());
            }

            if (updatedPayments.Any())
            {
                await _dumpPaymentCollectionRepository.BulkUpdateAsync(updatedPayments.ToList());
            }

            validationStatus.InValidRecord = errorLogs.Select(e => e.PaymentCollectionImportDumpId).Distinct().Count();
            validationStatus.ValidRecord = validationStatus.TotalRecord - validationStatus.InValidRecord;

            return validationStatus;
        }

        public async Task<bool> PaymentCollectionDumpDataApproval()
        {
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.PaymentCollection.ToString();
            List<PaymentCollectionImportDump> lstPaymentDump = await _dumpPaymentCollectionRepository.GetValidatePaymentCollectionDataFromDump(FileUtilityType);

            if (lstPaymentDump != null && lstPaymentDump.Count > 0)
            {
                foreach (var paymentinfo in lstPaymentDump)
                {
                    paymentinfo.Isapprove = true;
                }
                await _dumpPaymentCollectionRepository.BulkUpdateAsync(lstPaymentDump); //For Bulk update
                return true;
            }
            return false;
        }

        public async Task<int> DumpPaymentCollectionDataPosting(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("--- DumpPaymentCollectionDataPosting service method enter ---");

            BaseViewModel baseViewModel = new BaseViewModel();
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            string textResult = textInfo.ToTitleCase(ServiceType.GAS.ToString().ToLower());
            string utilityType = textResult + FileCategory.MeterData.ToString();
            // Preload reference data into memory once
            var adminHierarchyData = await _adminHierarchyRepository.GetAdminHierarchicalDataAll();
            var billingGroups = await _billingGroupRepository.GetAllBillingGroup(new BaseSearchShortParams());
            var batchSize = Convert.ToInt32(_configuration["Settings:BatchDataLimit"] ?? "10000");
            var buffer = new List<Paymentcollection>(batchSize);
            var dumpIds = new List<long>(batchSize); // track processed dump IDs
            int totalInserted = 0;
            var financialYearData = _financialYearRepository.GetAllFinancialYear(new BaseSearchShortParams());
            var getApprovePaymentCollection = _context.PaymentCollectionImportDumps
                .Where(a => a.Isvalidate == true && a.Isapprove == true &&
                            a.UtilityType == utilityType &&
                            (a.Isprocess == (int)ProcessFlowType.Upload || a.Isprocess == (int)ProcessFlowType.Modify))
                .AsNoTracking()
                .AsAsyncEnumerable()
                .WithCancellation(cancellationToken);

            // Stream dump records instead of loading all in memory
            await foreach (var dump in getApprovePaymentCollection)
            {
                var paymentHdr = MapToPaymentCollection(dump, financialYearData, adminHierarchyData, billingGroups);

                buffer.Add(paymentHdr);
                dumpIds.Add(dump.Id);

                // once batch is full → insert + save
                if (buffer.Count >= batchSize)
                {
                    using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                    _logger.LogInformation("--- begin trans enter ---");

                    await _paymentCollectionRepository.BulkInsertAsync(buffer, new BulkConfig { IncludeGraph = true, BatchSize = batchSize }, cancellationToken);
                    await _context.ConsumerImportDumps
                        .Where(d => dumpIds.Contains(d.Id))
                        .ExecuteUpdateAsync(s => s
                            .SetProperty(x => x.Isprocess, _ => (int)ProcessFlowType.Processed)
                            .SetProperty(x => x.Isapprove, _ => true),
                            cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    totalInserted += buffer.Count;
                    buffer.Clear(); // free memory
                    dumpIds.Clear();
                }
            }

            // final flush
            if (buffer.Count > 0)
            {
                _logger.LogInformation("--- final flush method enter ---");

                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                await _paymentCollectionRepository.BulkInsertAsync(buffer, new BulkConfig { IncludeGraph = true, BatchSize = batchSize }, cancellationToken);

                await _context.ConsumerImportDumps
                    .Where(d => dumpIds.Contains(d.Id))
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.Isprocess, _ => (int)ProcessFlowType.Processed)
                        .SetProperty(x => x.Isapprove, _ => true),
                        cancellationToken);

                await transaction.CommitAsync(cancellationToken);
                totalInserted += buffer.Count;
            }

            _logger.LogInformation("--- delete query enter ---");
            // TRUNCATE after final successful commit
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM trans.payment_collection_import_dump where is_process = {0}", (int)ProcessFlowType.Processed);

            return totalInserted;
        }
        private Paymentcollection MapToPaymentCollection(PaymentCollectionImportDump dump, IList<FinancialYearViewModel>? financialYearData, IList<AdminHierarchyViewModel>? adminHierarchyData,
                                                        IList<BillingGroupViewModel>? billingGroups)
        {
            int GetAdminId(string code) => string.IsNullOrEmpty(code) ? 0 : adminHierarchyData?.FirstOrDefault(a => a.Adminhierarchysyscode == code)?.Adminhierarchyid ?? 0;
            long GetBillingGroupId(string code) => string.IsNullOrEmpty(code) ? 0 : billingGroups.FirstOrDefault(b => b.Billinggroupsyscode == code)?.Billinggroupid ?? 0;
            long Billinggroupid = (int)GetBillingGroupId(dump.BillingGroup ?? string.Empty);

            return new Paymentcollection
            {
                Paymentcollectionmonth = dump.PaymentCollectionDate.Month,
                Paymentcollectionyear = dump.PaymentCollectionDate.Year,
                Consumerid = int.Parse(dump.ConsumerId ?? string.Empty),
                Divisionid = GetAdminId(dump.DivisionCode ?? string.Empty),
                Subdivisionid = GetAdminId(dump.SubDivisionCode ?? string.Empty),
                Billinggroupid = Billinggroupid,
                Payableamount = dump.PayableAmount,
                Paidamount = dump.PaidAmount,
                Dueamount = dump.PayableAmount - dump.PaidAmount,
                Paymentcollectionstatus = PaymentCollectionStatus.PartPayment.ToString(),
                Billrefid = dump.BillNo,
                Finyearid = (int)financialYearData?.FirstOrDefault()?.financialYearDetailVM.FirstOrDefault()?.Finyearid,
                Finyeardetailid = (int)financialYearData?.FirstOrDefault()?.financialYearDetailVM.FirstOrDefault()?.Id,
                Createdby = _signedInUserService.CurrentUserName(),
                IsActive = true,
                IsDeleted = false,

                PaymentcollectionDetails = new List<PaymentcollectionDetail>
                {
                    new PaymentcollectionDetail
                    {
                        Paymentcollectionmonth = dump.PaymentCollectionDate.Month,
                        Paymentcollectionyear = dump.PaymentCollectionDate.Year,
                        Consumerid = int.Parse(dump.ConsumerId ?? string.Empty),
                        Paymentmode = dump.PaymentMode ?? string.Empty,
                        Paymentcollectiondate = dump.PaymentCollectionDate,
                        Payableamount = dump.PayableAmount,
                        Paidamount = dump.PaidAmount,
                        Dueamount = dump.PayableAmount - dump.PaidAmount,
                        Paymentcollectionstatus = PaymentCollectionStatus.Completed.ToString(),
                        Chequeno = (dump.PaymentMode == PaymentMode.CHEQUE.ToString()) ? dump.ChequeNo : string.Empty,
                        Chequedate = (dump.PaymentMode == PaymentMode.CHEQUE.ToString()) ? dump.ChequeDate : null,
                        Draweebank = (dump.PaymentMode == PaymentMode.CHEQUE.ToString()) ? dump.IFSCCode : string.Empty,
                        Trasactionno = (dump.PaymentMode != PaymentMode.CHEQUE.ToString() || dump.PaymentMode != PaymentMode.CASH.ToString()) ? dump.TransactionRefNo : string.Empty,
                        Trasactiondate = (dump.PaymentMode != PaymentMode.CHEQUE.ToString() || dump.PaymentMode != PaymentMode.CASH.ToString()) ? dump.TransactionDate : null,
                        Billrefid = dump.BillNo,
                        PaymentReceiptNo = dump.ReceiptNo,
                        Finyearid = financialYearData?.FirstOrDefault()?.financialYearDetailVM.FirstOrDefault()?.Finyearid,
                        Finyeardetailid = financialYearData?.FirstOrDefault()?.financialYearDetailVM.FirstOrDefault()?.Id,
                        Createdby = _signedInUserService.CurrentUserName(),
                        IsActive = true,
                        IsDeleted = false,
                        IsCleared = dump.PaymentMode == PaymentMode.CASH.ToString() ? true : false,
                        ClearedOn = dump.PaymentMode == PaymentMode.CASH.ToString() ? DateTime.UtcNow : (DateTime?)null
                    }
                }
            };

        }
        public async Task<List<PaymentCollectionValidationInfoViewModel>> GetPaymentCollectionValidationInfo()
        {
            return await _dumpPaymentCollectionRepository.GetPaymentCollectionValidationInfo();
        }

        public async Task<ValidationCount> GetPaymentCollectionValidationCount()
        {
            return await _dumpPaymentCollectionRepository.GetPaymentCollectionValidationCount();
        }

        public async Task<(List<PaymentCollectionImportDumpViewModel> ImportDumpDataViewModels, int Total)> GetImportDataByValidationStatus(BaseSearchShortParams searchParam, int itype)
        {
            Expression<Func<PaymentCollectionImportDump, bool>> ImportDumpPredicate = c => c.IsActive == true && c.IsDeleted == false;

            if (itype > 0)
            {
                if (itype == (int)ImportDataValidationStatus.All)
                {
                    ImportDumpPredicate = c => c.Isprocess != (int)ProcessFlowType.Processed;
                }
                else if (itype == (int)ImportDataValidationStatus.Valid)
                {
                    ImportDumpPredicate = c => c.Isvalidate == true && c.Isapprove == false;
                }
                else if (itype == (int)ImportDataValidationStatus.Invalid)
                {
                    ImportDumpPredicate = c => c.Isvalidate == false && c.Isapprove == false && c.Isprocess == (int)ProcessFlowType.Error;
                }
                else if (itype == (int)ImportDataValidationStatus.Approved)
                {
                    ImportDumpPredicate = c => c.Isvalidate == true && c.Isapprove == true && c.Isprocess != (int)ProcessFlowType.Processed;
                }
                else if (itype == (int)ImportDataValidationStatus.PendingValidation)
                {
                    ImportDumpPredicate = c => c.Isvalidate == false && c.Isapprove == false && c.Isprocess == (int)ProcessFlowType.Upload;
                }
            }

            return await _dumpPaymentCollectionRepository.GetImportDataByValidationStatus(ImportDumpPredicate, searchParam);
        }

        public async Task<(List<PaymentCollectionDetailsViewModel> list, int total)> PaymentHistoryDetailsByBillNo(BaseSearchShortParams paramObj, int? billNo)
        {
            return await _paymentCollectionRepository.PaymentHistoryDetailsByBillNo(paramObj, billNo);
        }

        public async Task<FileResponse> PaymentHistoryDetailsByBillNoExport(BaseSearchShortParams paramsObj, int? BillNo, string exportType)
        {
            paramsObj.PageSize = default;
            paramsObj.PageNo = default;


            var (paymentHistoryDetailReport, total) = await _paymentCollectionRepository.PaymentHistoryDetailsByBillNo(paramsObj, BillNo);

            string json = _localizer["PaymentDetailedReportHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(paymentHistoryDetailReport, _localizer["ReportPaymentHistoryDetail"], dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["ReportPaymentHistoryDetail"],
                    ContentType = _localizer["ContentTypeExcel"],
                    Extension = _localizer["ExtensionExcel"]
                };
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(paymentHistoryDetailReport, dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["ReportPaymentHistoryDetail"],
                    ContentType = _localizer["ContentTypeCsv"],
                    Extension = _localizer["ExtensionCsv"],
                };
            }
        }

        #region Advance Payment process
        // Perform Advance Payment Processing by allocating payments to future billing components based on precedence
        public async Task<(bool Success, string Message)> AdvancePaymentPostingAsync(DateTime current_date, CancellationToken cancellationToken = default)
        {
            // Implementation for Advance Payment Processing goes here
            var utilityType = _signedInUserService.CurrentUtilityName();
            int batchSize = Convert.ToInt32(_configuration["Settings:BillingBatchLimit"] ?? "5000");
            int monthId = 0;
            int yearId = 0;
            int billGroupId = 0;
            string fileNamePrefix = FileNamePrefix.AdvancePaymentProcess.ToString();
            var insertBuffer = new List<Paymentcollection>(batchSize);

            // create batch record
            var batchInfo = await _billingEngineRepository.SaveBatchProcessInfoAsync(billGroupId, yearId,
                                                monthId, utilityType, fileNamePrefix, cancellationToken).ConfigureAwait(false);
            var sw = Stopwatch.StartNew();
            long totalInserted = 0;
            // Load billing Header based on bill due date
            var billingHeaders = await _paymentCollectionRepository.GetBillingHeaderBillDueDateAsync(current_date, cancellationToken).ConfigureAwait(false);
            if (billingHeaders == null || billingHeaders.Count == 0)
                return (false, _localizer["NotFound"] ?? "No billing details.");

            // Preload financial year, admin hierarchy, billing group data
            var financialYearData = await _paymentCollectionRepository.GetFinYearDetailsAsync(current_date, cancellationToken).ConfigureAwait(false);
            if (financialYearData == null)
                return (false, _localizer["NotFound"] ?? "Record(s) not found.");

            var consumerBillSummery = await _paymentCollectionRepository.GetConsumerBillingSummeryDataAsync(billingHeaders, cancellationToken).ConfigureAwait(false);

            // Build quick lookup map for consumer summaries (if repository provided them)
            Dictionary<int, ConsumerBillingSummary>? consumerSummaryMap = null;
            if (consumerBillSummery != null && consumerBillSummery.Count > 0)
            {
                consumerSummaryMap = new Dictionary<int, ConsumerBillingSummary>(consumerBillSummery.Count);
                foreach (var s in consumerBillSummery)
                {
                    if (s.ConsumerId > 0)
                        //consumerSummaryMap[(int)s.ConsumerId] = s;
                        consumerSummaryMap[(int)s.ConsumerId] = new ConsumerBillingSummary
                        {
                            Id = s.Id,
                            ConsumerId = s.ConsumerId,
                            LastMeterReading = s.LastMeterReading,
                            LastMeterReadingDate = DateTime.SpecifyKind((DateTime)s.LastMeterReadingDate, DateTimeKind.Utc),
                            LastConsumeUnit = s.LastConsumeUnit,
                            AverageReading = s.AverageReading,
                            BillingHeaderId = s.BillingHeaderId,
                            LastBillNo = s.LastBillNo,
                            LastBillAmount = s.LastBillAmount,
                            PaymentCollectionDetailId = s.PaymentCollectionDetailId,
                            LastPaidAmount = s.LastPaidAmount,
                            LastPaymentDate = DateTime.SpecifyKind((DateTime)s.LastPaymentDate, DateTimeKind.Utc),
                            DueAmount = s.DueAmount,
                            AdvanceAmount = s.AdvanceAmount,
                            CreatedOn = DateTime.SpecifyKind((DateTime)s.CreatedOn, DateTimeKind.Utc),
                            Createdby = s.Createdby,
                            UpdatedOn = DateTime.SpecifyKind((DateTime)s.UpdatedOn, DateTimeKind.Utc),
                            Updatedby = s.Updatedby
                        };
                }
            }

            // We will accumulate per-consumer advance sums for the current insert-buffer to update summaries in one bulk update.
            var advanceSumByConsumer = new Dictionary<int, decimal>(batchSize);

            long totalBills = billingHeaders.Count;
            decimal advanceAmount = 0m;
            // Process in index-based batches to avoid repeated Skip/Take allocations
            for (int batchStart = 0; batchStart < totalBills; batchStart += batchSize)
            {
                cancellationToken.ThrowIfCancellationRequested();
                //var batch = billingHeaders.Skip(batchStart).Take(batchSize).ToList();
                int batch = (int)Math.Min(batchSize, totalBills - batchStart);
                for (int i = 0; i < batch; i++)
                {
                    var rec = billingHeaders[batchStart + i];

                    // compute advance amount only when payable > due
                    var totalPayable = rec.TotalPayableAmount.GetValueOrDefault();
                    var currentDue = rec.CurrentDueAmount.GetValueOrDefault();
                    if (totalPayable <= currentDue) continue;

                    advanceAmount = totalPayable - currentDue;
                    var paymentHdr = PaymentCollectionMapping(rec, financialYearData, advanceAmount);

                    insertBuffer.Add(paymentHdr);

                    // accumulate per-consumer advance for later summary update
                    if (rec.ConsumerId.HasValue)
                    {
                        int cid = (int)rec.ConsumerId.Value;
                        if (!advanceSumByConsumer.TryGetValue(cid, out var existing))
                            advanceSumByConsumer[cid] = advanceAmount;
                        else
                            advanceSumByConsumer[cid] = existing + advanceAmount;
                    }

                    // insert when buffer is full
                    if (insertBuffer.Count >= batchSize)
                    {
                        await _paymentCollectionRepository.InsertAdvanceBufferAsync(insertBuffer, advanceSumByConsumer, consumerSummaryMap, batchSize, cancellationToken).ConfigureAwait(false);
                        totalInserted += insertBuffer.Count;
                        insertBuffer.Clear();
                        advanceSumByConsumer.Clear();
                    }
                }

                // insert after processing the partial batch
                if (insertBuffer.Count > 0)
                {
                    await _paymentCollectionRepository.InsertAdvanceBufferAsync(insertBuffer, advanceSumByConsumer, consumerSummaryMap, batchSize, cancellationToken).ConfigureAwait(false);
                    totalInserted += insertBuffer.Count;
                    insertBuffer.Clear();
                    advanceSumByConsumer.Clear();
                }
            }
            sw.Stop();
            // update batch info
            await _billingEngineRepository.UpdateBatchProcessInfoAsync(batchInfo, true, totalInserted,
                                                totalBills, sw.Elapsed.Ticks,
                                                sw.Elapsed.TotalMinutes, null, cancellationToken).ConfigureAwait(false);
            return (true, _localizer["AdvancePaymentProcessSuccess"] ?? "Advance Payment Process Success.");
        }


        private Paymentcollection PaymentCollectionMapping(BillingHdrInfoViewModel dump, FinancialYearDetailViewModel financialYearData,
                                                           decimal advanceAmount)
        {
            DateTime? NormalizeUtc(DateTime? d) => d.HasValue ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : (DateTime?)null;

            return new Paymentcollection
            {
                Paymentcollectionmonth = dump.BillDueDate?.Month ?? 0,
                Paymentcollectionyear = dump.BillDueDate?.Year ?? 0,
                Consumerid = (int)dump.ConsumerId!,
                Divisionid = dump.AdminHierarchyId,
                Subdivisionid = dump.AdminHierarchyId,
                AdminHierarchyId = (int)dump.AdminHierarchyId!,
                Billinggroupid = (long)dump.BillingGroupId!,
                Payableamount = advanceAmount,
                Paidamount = advanceAmount,
                Dueamount = 0,
                Paymentcollectionstatus = PaymentCollectionStatus.PartPayment.ToString(),
                Billrefid = dump.BillNo,
                Finyearid = financialYearData.Finyearid,
                Finyeardetailid = financialYearData.Id,
                Createdby = _signedInUserService.CurrentUserName(),
                IsActive = true,
                IsDeleted = false,
                BillingHeaderId = (long)dump.BillingHeaderId!,


                PaymentcollectionDetails = new List<PaymentcollectionDetail>
                {
                    new PaymentcollectionDetail
                    {
                        Paymentcollectionmonth = dump.BillDueDate?.Month ?? 0,
                        Paymentcollectionyear = dump.BillDueDate?.Year ?? 0,
                        Consumerid = (int)dump.ConsumerId,
                        Paymentcollectiondate = (DateTime)NormalizeUtc(dump.BillDueDate),
                        Payableamount = advanceAmount,
                        Paidamount = advanceAmount,
                        Dueamount = 0,
                        Paymentcollectionstatus = PaymentCollectionStatus.Completed.ToString(),
                        Chequedate = NormalizeUtc(DateTime.UtcNow),
                        Trasactiondate = NormalizeUtc(DateTime.UtcNow),
                        Billrefid = dump.BillNo,
                        PaymentReceiptNo = Guid.NewGuid().ToString(),
                        Finyearid = financialYearData.Finyearid,
                        Finyeardetailid = financialYearData.Id,
                        Createdby = _signedInUserService.CurrentUserName(),
                        IsActive = true,
                        IsDeleted = false,
                        IsAutoPosting = true,
                    }
                }
            };

        }
        #endregion
    }
}
