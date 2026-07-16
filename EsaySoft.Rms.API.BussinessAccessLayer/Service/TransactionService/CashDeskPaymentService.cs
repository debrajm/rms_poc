using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class CashDeskPaymentService : ICashDeskPaymentService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly IBillingHeaderRepository _billingHeaderRepository;
        private readonly IConsumerBillingSummaryRepository _consumerBillingSummaryRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IConsumerAdvanceDetailRepository _consumerAdvanceDetailRepository;
        private readonly IFinancialYearRepository _financialYearRepository;
        private readonly IPaymentCollectionRepository _paymentCollectionRepository;
        private readonly IPaymentCollectionDetailRepository _paymentCollectionDetailRepository;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;

        public CashDeskPaymentService(ISignedInUserService signedInUserService, IBillingHeaderRepository billingHeaderRepository, IConsumerBillingSummaryRepository consumerBillingSummaryRepository,
                                    IStringLocalizer<SharedResource> localizer, IConsumerAdvanceDetailRepository consumerAdvanceDetailRepository, IFinancialYearRepository financialYearRepository,
                                    IPaymentCollectionRepository paymentCollectionRepository, IPaymentCollectionDetailRepository paymentCollectionDetailRepository,
                                    IAdminHierarchyRepository adminHierarchyRepository)
        {
            _signedInUserService = signedInUserService;
            _billingHeaderRepository = billingHeaderRepository;
            _consumerBillingSummaryRepository = consumerBillingSummaryRepository;
            _localizer = localizer;
            _consumerAdvanceDetailRepository = consumerAdvanceDetailRepository;
            _financialYearRepository = financialYearRepository;
            _paymentCollectionRepository = paymentCollectionRepository;
            _paymentCollectionDetailRepository = paymentCollectionDetailRepository;
            _adminHierarchyRepository = adminHierarchyRepository;
        }

        #region Cashdesk Payment Process

        /// <summary>
        /// Method to get cash desk details by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <param name="billNo"></param>   
        /// <returns></returns>
        public async Task<CashDeskDetailsViewModel?> GetCashDeskDetailsByConsumerNo(string consumerNo, string? billNo)
        {
            return await _billingHeaderRepository.GetCashDeskDetailsByConsumerNo(consumerNo, billNo);
        }

        /// <summary>
        /// Method for save cash desk payment
        /// </summary>
        /// <param name="cashDeskPaymentViewModel"></param>
        /// <returns></returns>
        public async Task<CashDeskResponseViewModel> SaveCashDeskPaymentAsync(CashDeskPaymentViewModel cashDeskPaymentViewModel)
        {
            CashDeskResponseViewModel result = new CashDeskResponseViewModel();

            var _consumerBillSummary = await _consumerBillingSummaryRepository.GetConsumerBillSummaryByConsumerId(cashDeskPaymentViewModel.Consumerid);
            if (_consumerBillSummary != null && _consumerBillSummary.Id > 0 && _consumerBillSummary.BillingHeaderId > 0)
            {
                var _billingHeader = await _billingHeaderRepository.GetBillingHeaderById((long)_consumerBillSummary.BillingHeaderId);
                var _paymentCollectionInfo = await _paymentCollectionRepository.GetPaymentCollectionInfoByBillingId(_billingHeader.BillingHeaderId);

                if (_paymentCollectionInfo != null && _paymentCollectionInfo.Paymentcollectionid > 0)
                {
                    if (_consumerBillSummary.DueAmount > 0)
                    {
                        result = await UpdatePaymentCollectionData(cashDeskPaymentViewModel, _paymentCollectionInfo, cashDeskPaymentViewModel.PaidAmount, _consumerBillSummary.DueAmount);
                    }
                    else
                    {
                        result = await SaveAdvanceEntryData(cashDeskPaymentViewModel, cashDeskPaymentViewModel.PaidAmount, 0, null);
                    }
                }
                else
                {
                    result = await InsertPaymentCollectionData(cashDeskPaymentViewModel, _billingHeader);
                }
                await UpdateConsumerBillSummaryInfo(_consumerBillSummary, cashDeskPaymentViewModel.Consumerid, cashDeskPaymentViewModel.PaidAmount, cashDeskPaymentViewModel.PaymentCollectionDate,
                                                    result.IsAdvance ? null : result.Data);
            }
            else
            {
                result = await SaveAdvanceEntryData(cashDeskPaymentViewModel, cashDeskPaymentViewModel.PaidAmount, 0, null);
                await UpdateConsumerBillSummaryInfo(_consumerBillSummary, cashDeskPaymentViewModel.Consumerid, cashDeskPaymentViewModel.PaidAmount, cashDeskPaymentViewModel.PaymentCollectionDate, null);
            }
            return result;
        }

        #endregion

        #region Cheque Clearing Process
        /// <summary>
        /// Method for return cheque clearing data for Payments
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<ChequeClearDataViewModel>, int totalRecords)> GetChequeClearDataViewsAsync(CheueClearSearchParam searchParams)
        {
            if (searchParams.AdminHierarchyId > 0)
            {
                var ids = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { (int)searchParams.AdminHierarchyId });
                searchParams.AdminHierarchyIds = ids;
            }
            return await _paymentCollectionDetailRepository.GetChequeClearDataViewsAsync(searchParams);
        }

        /// <summary>
        /// Method for save all cheque clear entry by search params
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveAllChequeClearEntryByParams(CheueClearSearchParam searchParams)
        {            
            var (result, count) = await this.GetChequeClearDataViewsAsync(searchParams);
            return await SaveAllChequeClearEntry(result); 
        }

        /// <summary>
        /// Method for save all cheque clear entry by search params
        /// </summary>
        /// <param name="chequeClearDataViewModels"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveAllChequeClearEntry(List<ChequeClearDataViewModel> chequeClearDataViewModels)
        {
            BaseViewModel baseViewModel = new();

            var _paymentCollectionDetails = await _paymentCollectionDetailRepository.GetPaymentCollectionDetailData(chequeClearDataViewModels.Select(x => x.PaymentCollectionDetailid).ToList());
            if (_paymentCollectionDetails != null && _paymentCollectionDetails.Count > 0)
            {
                foreach (var item in _paymentCollectionDetails)
                {
                    item.IsCleared = true;
                    item.ClearedOn = DateTime.UtcNow;
                    _paymentCollectionDetailRepository.Update(item);
                }
                await _paymentCollectionDetailRepository.Save();
                baseViewModel.StatusMessage = _localizer["ChequeClearSuccess"];
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            }
            else
            {
                baseViewModel.StatusMessage = _localizer["ChequeClearFailed"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
            }
            return baseViewModel;
        }
        #endregion


        #region Private Method - Cashdesk Payment Process
        /// <summary>
        /// Method for save advance entry data
        /// </summary>
        /// <param name="cashDeskPaymentViewModel"></param>
        /// <param name="paidAmount"></param>
        /// <param name="paymentCollectionId"></param>
        /// <param name="receiptNo"></param>
        /// <returns></returns>
        private async Task<CashDeskResponseViewModel> SaveAdvanceEntryData(CashDeskPaymentViewModel cashDeskPaymentViewModel, decimal paidAmount, long? paymentCollectionId, string? receiptNo)
        {
            CashDeskResponseViewModel result = new CashDeskResponseViewModel();
            var _financialYear = await _financialYearRepository.GetFinyearDetailByDate(DateTime.UtcNow.Date);

            var _advanceEntry = new ConsumerAdvanceDetail()
            {
                ConsumerId = cashDeskPaymentViewModel.Consumerid,
                FinyearId = _financialYear != null ? _financialYear.Finyearid : (int)cashDeskPaymentViewModel.Finyearid,
                FinyearDetailId = _financialYear != null ? _financialYear.Id : (int)cashDeskPaymentViewModel.Finyeardetailid,
                PaymentCollectionDetailId = paymentCollectionId > 0 ? paymentCollectionId : null,
                PaymentDate = DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.PaymentCollectionDate), DateTimeKind.Utc),
                ReceiptNo = (paymentCollectionId.HasValue && paymentCollectionId > 0) ? receiptNo : GenerateReceiptNo(true),
                PaidAmount = paidAmount,
                PaymentMode = cashDeskPaymentViewModel.PaymentMode,
                ChequeNo = Convert.ToString(cashDeskPaymentViewModel.ChequeNo) == "" ? null : cashDeskPaymentViewModel.ChequeNo,
                ChequeDate = cashDeskPaymentViewModel.ChequeDate == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.ChequeDate), DateTimeKind.Utc),
                DraweeBank = Convert.ToString(cashDeskPaymentViewModel.Draweebank) == "" ? null : cashDeskPaymentViewModel.Draweebank,
                IFSCCode = Convert.ToString(cashDeskPaymentViewModel.IFSCCode) == "" ? null : cashDeskPaymentViewModel.IFSCCode,
                TrasactionNo = Convert.ToString(cashDeskPaymentViewModel.TrasactionNo) == "" ? null : cashDeskPaymentViewModel.TrasactionNo,
                TrasactionDate = cashDeskPaymentViewModel.TrasactionDate == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.TrasactionDate), DateTimeKind.Utc),
                IsCanceled = false,
                IsCleared = cashDeskPaymentViewModel.PaymentMode.ToUpper() == "CHEQUE" ? false : true,
                ClearedOn = cashDeskPaymentViewModel.PaymentMode.ToUpper() == "CHEQUE" ? null : DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.PaymentCollectionDate), DateTimeKind.Utc),
                Createdby = _signedInUserService.CurrentUserName(),
                CreatedOn = DateTime.UtcNow
            };
            _consumerAdvanceDetailRepository.Add(_advanceEntry);
            await _consumerAdvanceDetailRepository.Save();
            result.Data = _advanceEntry.Id;
            result.IsAdvance = true;
            result.StatusMessage = _localizer["SaveSuccess"];
            result.StatusCode = HttpStatusCode.OK.ToString();
            return result;
        }

        /// <summary>
        /// method for update consumer bill summary info
        /// </summary>
        /// <param name="consumerBillingSummary"></param>
        /// <param name="consumerId"></param>
        /// <param name="paidAmount"></param>
        /// <param name="paidDate"></param>
        /// <param name="paymentId"></param>
        /// <returns></returns>
        private async Task UpdateConsumerBillSummaryInfo(ConsumerBillingSummary consumerBillingSummary, int consumerId, decimal paidAmount, DateTime paidDate, long? paymentId)
        {
            var advanceAmount = consumerBillingSummary.AdvanceAmount;
            if (consumerBillingSummary.DueAmount > 0)
                advanceAmount = (consumerBillingSummary.DueAmount - paidAmount) < 0 ? (consumerBillingSummary.DueAmount - paidAmount) * -1 : 0;
            else
                advanceAmount = paidAmount;

            if (consumerBillingSummary != null && consumerBillingSummary.Id > 0)
            {
                if (paymentId > 0)
                {
                    consumerBillingSummary.PaymentCollectionDetailId = paymentId;
                    consumerBillingSummary.LastPaidAmount = paidAmount;
                    consumerBillingSummary.LastPaymentDate = DateTime.SpecifyKind(Convert.ToDateTime(paidDate), DateTimeKind.Utc);
                }
                else
                {
                    consumerBillingSummary.LastPaymentDate = DateTime.SpecifyKind(Convert.ToDateTime(consumerBillingSummary.LastPaymentDate), DateTimeKind.Utc);
                }
                consumerBillingSummary.LastMeterReadingDate = DateTime.SpecifyKind(Convert.ToDateTime(consumerBillingSummary.LastMeterReadingDate), DateTimeKind.Utc);
                consumerBillingSummary.DueAmount = (consumerBillingSummary.DueAmount - paidAmount) < 0 ? 0 : (consumerBillingSummary.DueAmount - paidAmount);
                if (consumerBillingSummary.AdvanceAmount > 0)
                    consumerBillingSummary.AdvanceAmount = consumerBillingSummary.AdvanceAmount + advanceAmount;
                else
                    consumerBillingSummary.AdvanceAmount = advanceAmount;
                consumerBillingSummary.UpdatedOn = DateTime.UtcNow;
                consumerBillingSummary.Updatedby = _signedInUserService.CurrentUserName();
                _consumerBillingSummaryRepository.Update(consumerBillingSummary);
            }
            else
            {
                var _newConsumerBillSummary = new ConsumerBillingSummary()
                {
                    ConsumerId = consumerId,
                    LastMeterReading = 0,
                    LastMeterReadingDate = DateTime.UtcNow,
                    LastPaidAmount = paidAmount,
                    LastPaymentDate = DateTime.SpecifyKind(Convert.ToDateTime(paidDate), DateTimeKind.Utc),
                    DueAmount = 0,
                    AdvanceAmount = advanceAmount,
                    CreatedOn = DateTime.UtcNow,
                    Createdby = _signedInUserService.CurrentUserName(),
                };
                _consumerBillingSummaryRepository.Add(_newConsumerBillSummary);
            }
            await _consumerBillingSummaryRepository.Save();
        }

        /// <summary>
        /// method for update payment collection data
        /// </summary>
        /// <param name="cashDeskPaymentViewModel"></param>
        /// <param name="paymentcollection"></param>
        /// <param name="paidAmount"></param>
        /// <param name="dueAmount"></param>
        /// <returns></returns>
        private async Task<CashDeskResponseViewModel> UpdatePaymentCollectionData(CashDeskPaymentViewModel cashDeskPaymentViewModel, Paymentcollection paymentcollection, decimal paidAmount, decimal? dueAmount)
        {
            CashDeskResponseViewModel result = new CashDeskResponseViewModel();

            #region Calculate Payment Amounts
            var advanceAmount = 0M;
            var paymentAmount = 0M;
            var balanceAmount = 0M;
            if (paidAmount > dueAmount)
            {
                advanceAmount = paidAmount - (decimal)dueAmount;
                paymentAmount = (decimal)dueAmount;
                balanceAmount = 0M;
            }
            else
            {
                advanceAmount = 0M;
                paymentAmount = paidAmount;
                balanceAmount = (decimal)(dueAmount - paidAmount);
            }
            #endregion

            var _paymentEntry = new PaymentcollectionDetail()
            {
                Paymentcollectionid = paymentcollection.Paymentcollectionid,
                Paymentcollectionmonth = cashDeskPaymentViewModel.PaymentCollectionMonth,
                Paymentcollectionyear = cashDeskPaymentViewModel.PaymentCollectionYear,
                Billrefid = paymentcollection.Billrefid,
                Consumerid = cashDeskPaymentViewModel.Consumerid,
                Paymentmode = cashDeskPaymentViewModel.PaymentMode,
                Paymentcollectiondate = DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.PaymentCollectionDate), DateTimeKind.Utc),
                Payableamount = dueAmount,
                Paidamount = paymentAmount,
                Dueamount = balanceAmount,
                Paymentcollectionstatus = cashDeskPaymentViewModel.PaymentCollectionStatus,
                Chequeno = Convert.ToString(cashDeskPaymentViewModel.ChequeNo) == "" ? null : cashDeskPaymentViewModel.ChequeNo,
                Chequedate = cashDeskPaymentViewModel.ChequeDate == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.ChequeDate), DateTimeKind.Utc),
                Draweebank = Convert.ToString(cashDeskPaymentViewModel.Draweebank) == "" ? null : cashDeskPaymentViewModel.Draweebank,
                IFSCCode = Convert.ToString(cashDeskPaymentViewModel.IFSCCode) == "" ? null : cashDeskPaymentViewModel.IFSCCode,
                Trasactionno = Convert.ToString(cashDeskPaymentViewModel.TrasactionNo) == "" ? null : cashDeskPaymentViewModel.TrasactionNo,
                Trasactiondate = cashDeskPaymentViewModel.TrasactionDate == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.TrasactionDate), DateTimeKind.Utc),
                Finyearid = paymentcollection.Finyearid,
                Finyeardetailid = paymentcollection.Finyeardetailid,
                PaymentReceiptNo = GenerateReceiptNo(false),
                IsCleared = cashDeskPaymentViewModel.PaymentMode.ToUpper() == "CHEQUE" ? false : true,
                ClearedOn = cashDeskPaymentViewModel.PaymentMode.ToUpper() == "CHEQUE" ? null : DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.PaymentCollectionDate), DateTimeKind.Utc),
                BillingHeaderId = cashDeskPaymentViewModel.BillingHeaderId,
                Createdby = _signedInUserService.CurrentUserName(),
                IsActive = true,
                IsDeleted = false
            };
            _paymentCollectionDetailRepository.Add(_paymentEntry);
            await _paymentCollectionDetailRepository.Save();

            result.Data = _paymentEntry.Paymentcollectiondetailid;
            result.IsAdvance = false;

            paymentcollection.Paidamount = paymentcollection.Paidamount + paymentAmount;
            paymentcollection.Dueamount = paymentcollection.Dueamount - paymentAmount;
            paymentcollection.Paymentcollectionstatus = paymentcollection.Dueamount == 0 ? PaymentCollectionStatus.Completed.ToString() : PaymentCollectionStatus.PartPayment.ToString();
            _paymentCollectionRepository.Update(paymentcollection);
            await _paymentCollectionRepository.Save();

            if (advanceAmount > 0)
                await SaveAdvanceEntryData(cashDeskPaymentViewModel, advanceAmount, _paymentEntry.Paymentcollectiondetailid, _paymentEntry.PaymentReceiptNo);

            return result;
        }

        /// <summary>
        /// method for insert payment collection data
        /// </summary>
        /// <param name="cashDeskPaymentViewModel"></param>
        /// <param name="billingHeader"></param>
        /// <returns></returns>
        private async Task<CashDeskResponseViewModel> InsertPaymentCollectionData(CashDeskPaymentViewModel cashDeskPaymentViewModel, BillingHeader billingHeader)
        {
            CashDeskResponseViewModel result = new CashDeskResponseViewModel();

            #region Calculate Payment Amounts
            var advanceAmount = 0M;
            var paymentAmount = cashDeskPaymentViewModel.PaidAmount;
            var balanceAmount = 0M;
            if (cashDeskPaymentViewModel.PaidAmount > billingHeader.CurrentDueAmount)
            {
                advanceAmount = (decimal)billingHeader.CurrentDueAmount - cashDeskPaymentViewModel.PaidAmount;
                paymentAmount = (decimal)billingHeader.CurrentDueAmount;
                balanceAmount = 0M;
            }
            else
            {
                advanceAmount = 0M;
                paymentAmount = cashDeskPaymentViewModel.PaidAmount;
                balanceAmount = (decimal)cashDeskPaymentViewModel.DueAmount;
            }
            #endregion

            var _paymentCollection = new Paymentcollection()
            {
                Paymentcollectionmonth = cashDeskPaymentViewModel.PaymentCollectionMonth,
                Paymentcollectionyear = cashDeskPaymentViewModel.PaymentCollectionYear,
                Consumerid = cashDeskPaymentViewModel.Consumerid,
                AdminHierarchyId = billingHeader.AdminHierarchyId,
                BillingHeaderId = billingHeader.BillingHeaderId,
                Divisionid = billingHeader.DivisionId,
                Subdivisionid = billingHeader.SubDivisionId,
                Billinggroupid = (long)billingHeader.BillingGroupId,
                Payableamount = cashDeskPaymentViewModel.PayableAmount,
                Paidamount = paymentAmount,
                Dueamount = balanceAmount,
                Paymentcollectionstatus = PaymentCollectionStatus.PartPayment.ToString(),
                Billrefid = billingHeader.BillNo,
                Prvconsumerid = cashDeskPaymentViewModel.Prvconsumerid,
                Finyeardetailid = billingHeader.FinyearDetailId,
                Finyearid = billingHeader.FinyearId,
                Createdby = _signedInUserService.CurrentUserName(),
                IsActive = true
            };

            var _paymentEntry = new PaymentcollectionDetail()
            {
                Paymentcollectionid = _paymentCollection.Paymentcollectionid,
                Paymentcollectionmonth = cashDeskPaymentViewModel.PaymentCollectionMonth,
                Paymentcollectionyear = cashDeskPaymentViewModel.PaymentCollectionYear,
                Billrefid = _paymentCollection.Billrefid,
                Consumerid = cashDeskPaymentViewModel.Consumerid,
                Paymentmode = cashDeskPaymentViewModel.PaymentMode,
                Paymentcollectiondate = DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.PaymentCollectionDate), DateTimeKind.Utc),
                Payableamount = cashDeskPaymentViewModel.PayableAmount,
                Paidamount = paymentAmount,
                Dueamount = balanceAmount,
                Paymentcollectionstatus = cashDeskPaymentViewModel.PaymentCollectionStatus,
                Chequeno = Convert.ToString(cashDeskPaymentViewModel.ChequeNo) == "" ? null : cashDeskPaymentViewModel.ChequeNo,
                Chequedate = cashDeskPaymentViewModel.ChequeDate == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.ChequeDate), DateTimeKind.Utc),
                Draweebank = Convert.ToString(cashDeskPaymentViewModel.Draweebank) == "" ? null : cashDeskPaymentViewModel.Draweebank,
                IFSCCode = Convert.ToString(cashDeskPaymentViewModel.IFSCCode) == "" ? null : cashDeskPaymentViewModel.IFSCCode,
                Trasactionno = Convert.ToString(cashDeskPaymentViewModel.TrasactionNo) == "" ? null : cashDeskPaymentViewModel.TrasactionNo,
                Trasactiondate = cashDeskPaymentViewModel.TrasactionDate == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.TrasactionDate), DateTimeKind.Utc),
                Finyearid = billingHeader.FinyearId,
                Finyeardetailid = billingHeader.FinyearDetailId,
                PaymentReceiptNo = GenerateReceiptNo(false),
                BillingHeaderId = cashDeskPaymentViewModel.BillingHeaderId,
                Createdby = _signedInUserService.CurrentUserName(),
                IsActive = true,
                IsDeleted = false,
                IsCleared = cashDeskPaymentViewModel.PaymentMode.ToUpper() == "CHEQUE" ? false : true,
                ClearedOn = cashDeskPaymentViewModel.PaymentMode.ToUpper() == "CHEQUE" ? null : DateTime.SpecifyKind(Convert.ToDateTime(cashDeskPaymentViewModel.PaymentCollectionDate), DateTimeKind.Utc)
            };
            _paymentCollection.PaymentcollectionDetails = new List<PaymentcollectionDetail>();
            _paymentCollection.PaymentcollectionDetails.Add(_paymentEntry);
            _paymentCollectionRepository.Add(_paymentCollection);
            await _paymentCollectionRepository.Save();

            result.Data = _paymentEntry.Paymentcollectiondetailid;
            result.IsAdvance = false;
            result.StatusMessage = _localizer["SaveSuccess"];
            result.StatusCode = HttpStatusCode.OK.ToString();

            if (advanceAmount > 0)
                await SaveAdvanceEntryData(cashDeskPaymentViewModel, advanceAmount, _paymentEntry.Paymentcollectiondetailid, _paymentEntry.PaymentReceiptNo);

            return result;
        }

        /// <summary>
        /// method to generate receipt no
        /// </summary>
        /// <param name="isAdvance"></param>
        /// <returns></returns>
        private string GenerateReceiptNo(bool isAdvance)
        {
            if (isAdvance)
                return "ADV-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            else
                return "PAY-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        }

        #endregion
    }
}