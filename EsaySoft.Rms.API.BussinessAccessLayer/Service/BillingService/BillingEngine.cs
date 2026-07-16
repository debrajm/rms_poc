using DocumentFormat.OpenXml.Wordprocessing;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Billing;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class BillingEngine : IBillingEngine
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BillingEngine> _logger;
        private readonly int _maxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1);
        protected readonly ISignedInUserService _signedInUserService;
        private readonly IConsumerBillService _consumerBillService;
        private readonly IFinancialYearRepository _financialYearRepository;
        private readonly IBillingHeaderRepository _billingHeaderRepository;
        private readonly IRateslabDetailRepository _rateslabDetailRepository;
        private readonly IBillingEngineRepository _billingEngineRepository;
        private readonly IFinancialYearService _financialYearService;
        private readonly IServiceProvider _serviceProvider;
        private readonly IGenerateBill _generateBill;

        public BillingEngine(EsaysoftRmsContext dbContext, IConfiguration configuration, ISignedInUserService signedInUserService,
                             ILogger<BillingEngine> logger, IStringLocalizer<SharedResource> localizer,
                             IConsumerBillService consumerBillService, IFinancialYearRepository financialYearRepository,
                             IBillingHeaderRepository billingHeaderRepository, IRateslabDetailRepository rateslabDetailRepository,
                             IBillingEngineRepository billingEngineRepository, IFinancialYearService financialYearService,
                             IServiceProvider serviceProvider, IGenerateBill generateBill)
        {
            _dbContext = dbContext;
            _localizer = localizer;
            _configuration = configuration;
            _logger = logger;
            _signedInUserService = signedInUserService;
            _consumerBillService = consumerBillService;
            _financialYearRepository = financialYearRepository;
            _billingHeaderRepository = billingHeaderRepository;
            _rateslabDetailRepository = rateslabDetailRepository;
            _billingEngineRepository = billingEngineRepository;
            _financialYearService = financialYearService;
            _serviceProvider = serviceProvider;
            _generateBill = generateBill;
        }


        #region BulkBillGeneration
        public void BillGeneration(int yearId, int monthId, int divisionId, int subDivisionId, int billGroupId, CancellationToken cancellationToken = default)
        {
            List<FinalBillModel> finalbill;
            List<DetailSlabRate> detailSlabRateLst = new List<DetailSlabRate>();
            var finYr = (from fyd in _dbContext.FinancialYearDetails
                         join fy in _dbContext.FinancialYears on fyd.Finyearid equals fy.Id
                         where fyd.Finyearid == yearId && fyd.Id == monthId
                         select new { monthname = fyd.Monthname, startdt = fyd.Startdate, compid = fy.Companyid, yearname = fy.Finyearname }).FirstOrDefault();

            int RebateId = 0, tariffRebateId = 0, SubsidyId = 0;
            decimal RebateValue = 0, SubsidyValue = 0, tariffRebateValue = 0;
            int RebateCalculationType = 0, SubsidyCalculationType = 0, tariffRebateCalculationType = 0;

            var consumersUnits = (from con in _dbContext.Consumers
                                  join sub in _dbContext.Adminhierarchies on con.Adminhierarchyid equals sub.Adminhierarchyid
                                  join div in _dbContext.Adminhierarchies on sub.Adminhierarchyparentid equals div.Adminhierarchyid
                                  join bg in _dbContext.Billinggroups on con.Billinggroupid equals bg.Billinggroupid
                                  join m in _dbContext.Meters on con.Meterid equals m.Meterid
                                  join mr in _dbContext.Meterreadings on m.Meterid equals mr.Meterid
                                  where con.Adminhierarchyid == divisionId && con.Adminhierarchyid == subDivisionId && con.Billinggroupid == billGroupId &&
                                  mr.Finyeardetailid == monthId && mr.Finyearid == yearId && con.IsActive == true && m.IsActive == true
                                  && mr.Validationstatus == (int)MeterValidationTypeEnum.Valid
                                  select new
                                  {
                                      ConsId = con.Consumerid,
                                      ConsOldId = con.Prvconsumerid,
                                      ConsumeUnit = mr.Meterconsumeunits,
                                      cf = mr.cf,
                                      DivId = div.Adminhierarchyid,
                                      SubDivId = div.Adminhierarchyid,
                                      BillGrId = bg.Billinggroupid,
                                      MeterId = m.Meterid,
                                      FinYearId = yearId,
                                      FinYearDetailId = monthId,
                                      ServiceType = mr.Servicetype,
                                      validationstatus = mr.Validationstatus
                                  }).ToList();

            foreach (var conUnit in consumersUnits)
            {
                if (conUnit.validationstatus == (int)MeterValidationTypeEnum.Valid)
                {
                    var conId = conUnit.ConsId;
                    var consOldId = conUnit.ConsOldId;
                    var consUnit = conUnit.ConsumeUnit ?? 0;
                    decimal correctionFactor = conUnit.cf;
                    string MeterId = conUnit.MeterId;
                    string UtilityType = conUnit.ServiceType;

                    var lastMonthCollection = _dbContext.Paymentcollections.Where(x => x.Consumerid == conId && x.Finyearid == yearId && x.Finyeardetailid == (monthId - 1) && x.Paymentcollectionstatus != PaymentCollectionStatus.Cancelled.ToString());
                    decimal arrear_amt = lastMonthCollection?.FirstOrDefault()?.Dueamount ?? 0;
                    var isBillGenerated = _dbContext.BillingHeaders.Count(x => x.ConsumerId == conId && x.FinyearId == yearId && x.FinyearDetailId == monthId && x.BillStatus != BillStatus.Cancelled.ToString()) > 0;
                    if (!isBillGenerated)
                    {
                        var consumertariffdetails = (from ctcompst in _dbContext.Consumertariffcategorysupplytypes
                                                     join tcat in _dbContext.Tariffcategories on ctcompst.Tariffcategoryid equals tcat.TariffCategoryId
                                                     join st in _dbContext.Supplytypes on ctcompst.Supplytypeid equals st.Supplytypeid
                                                     where ctcompst.Consumerid == conId
                                                     select new
                                                     {
                                                         TariffCategoryId = tcat.TariffCategoryId,
                                                         ConsumerTypeId = st.Supplytypeid,
                                                         ConsumerType = st.Supplytypeshortdesc
                                                     }).ToList();
                        if (consumertariffdetails.Any())
                        {
                            //Get the Tariff Category Id, Tariff Category Description
                            int tc_id = consumertariffdetails.FirstOrDefault().TariffCategoryId;

                            List<RateChartModelViewModel> ratecharts = new List<RateChartModelViewModel>();
                            var query = (from tcc in _dbContext.Tariffcategorytariffcomponents
                                         join tcomp in _dbContext.Tariffcomponents on tcc.Tariffcomponentid equals tcomp.TariffComponentId
                                         join tcat in _dbContext.Tariffcategories on tcc.Tariffcategoryid equals tcat.TariffCategoryId
                                         join tccrs in _dbContext.Tariffcomponentcategoryrateslabs on new { tcc.Tariffcategoryid, tcc.Tariffcomponentid } equals new { tccrs.Tariffcategoryid, tccrs.Tariffcomponentid }
                                         join rateSlab in _dbContext.Rateslabs on tccrs.Rateslabid equals rateSlab.Rateslabid
                                         join lk in _dbContext.Lookups on rateSlab.Rateslabtypeperiodid equals lk.Id
                                         where tcat.TariffCategoryId == tc_id && tcomp.IsDeleted == false && rateSlab.IsDeleted == false
                                         select new
                                         {
                                             SLNO = 0, // Since EF Core doesn't support ROW_NUMBER() directly, you may need to fetch all records and then use LINQ to perform ROW_NUMBER() operation
                                             TCId = tcat.TariffCategoryId,
                                             TCompId = tcomp.TariffComponentId,
                                             RSlabType = rateSlab.Rateslabtype,
                                             RSId = rateSlab.Rateslabid,
                                             Uomdesc = rateSlab.Uomdesc,
                                             RateSlabTypePeriodDesc = lk.Syscode,
                                             IsRebateApplicable = tcc.IsRebateApplicable,
                                             ComponentCategoryTypeId = tcomp.CategoryTypeId
                                         }).ToList();

                            // Perform ROW_NUMBER() operation using LINQ
                            var result = query.Select((x, i) => new
                            {
                                SLNO = i + 1,
                                x.TCId,
                                x.TCompId,
                                x.RSlabType,
                                x.RSId,
                                x.Uomdesc,
                                x.RateSlabTypePeriodDesc,
                                x.IsRebateApplicable,
                                x.ComponentCategoryTypeId
                            });

                            foreach (var item in result.ToList())
                            {
                                //Tariff Component wise rebate
                                if (item.IsRebateApplicable == true)
                                {
                                    var rebateDtails = (from rm in _dbContext.RebateTariffMappings
                                                        join r in _dbContext.RebateMasters on rm.RebateId equals r.RebateMasterId
                                                        where rm.TariffComponentId == item.TCompId
                                                        && r.RebateType == (int)RebateType.Rebate
                                                        && rm.TariffCategoryId == item.TCId
                                                        && (rm.RebateStartMonthId <= monthId
                                                        && rm.RebateEndMonthId >= monthId)
                                                        select new
                                                        {
                                                            rebateid = rm.RebateId,
                                                            rebatevalue = r.RebateValue,
                                                            rebatecalculationtype = r.RebateCalculationType
                                                        }).FirstOrDefault();
                                    if (rebateDtails != null)
                                    {
                                        RebateId = (int)rebateDtails.rebateid;
                                        RebateValue = rebateDtails.rebatevalue;
                                        RebateCalculationType = rebateDtails.rebatecalculationtype;
                                    }

                                    //******Tariff Component wise subsidy
                                    var subsidyDtails = (from rm in _dbContext.RebateTariffMappings
                                                         join r in _dbContext.RebateMasters on rm.RebateId equals r.RebateMasterId
                                                         where rm.TariffComponentId == item.TCompId
                                                         && r.RebateType == (int)RebateType.Subsidy
                                                         && rm.TariffCategoryId == item.TCId
                                                         && (rm.RebateStartMonthId <= monthId
                                                         && rm.RebateEndMonthId >= monthId)
                                                         select new
                                                         {
                                                             subsidyid = rm.RebateId,
                                                             subsidyvalue = r.RebateValue,
                                                             subsidycalculationtype = r.RebateCalculationType
                                                         }).FirstOrDefault();
                                    if (subsidyDtails != null)
                                    {
                                        SubsidyId = (int)subsidyDtails.subsidyid;
                                        SubsidyValue = subsidyDtails.subsidyvalue;
                                        SubsidyCalculationType = subsidyDtails.subsidycalculationtype;
                                    }
                                }
                                else
                                {
                                    RebateId = 0;
                                    RebateValue = 0;
                                    RebateCalculationType = 0;
                                    SubsidyId = 0;
                                    SubsidyValue = 0;
                                    SubsidyCalculationType = 0;
                                }
                                ratecharts.Add(new RateChartModelViewModel
                                {
                                    SlNo = Convert.ToInt32(item.SLNO),
                                    RateCategoryId = Convert.ToInt32(item.TCId),
                                    RateTypeId = Convert.ToInt32(item.TCompId),
                                    RateSlabId = Convert.ToInt32(item.RSId),
                                    RateSlabType = item.RSlabType.ToString(),
                                    UomDesc = item.Uomdesc.ToString(),
                                    RateSlabTypePeriodDesc = item.RateSlabTypePeriodDesc.ToString(),
                                    ComponentRebateid = RebateId,
                                    ComponentRebateValue = RebateValue,
                                    RebateCalculationType = RebateCalculationType,
                                    IsRebateApplicable = item.IsRebateApplicable,
                                    ComponentCategoryTypeId = item.ComponentCategoryTypeId
                                });
                            }

                            //call final bill model               
                            //var generateBill = new GenerateBill(_dbContext, _billingEngineRepository);

                            //if(utilityType == ServiceType.GAS.ToString())
                            (finalbill, detailSlabRateLst) = _generateBill.CalculateGasBillAmount(conId, consUnit,
                                                                        ratecharts, tc_id,
                                                                        correctionFactor, divisionId, subDivisionId,
                                                                        billGroupId, MeterId, yearId, monthId);

                            long? refId = _dbContext.BillingHeaders.Max(x => x.BillNo);
                            DateTime dt = DateTime.Now.ToUniversalTime();
                            Console.WriteLine("-------------------------------------------------------------");
                            if (!refId.HasValue)
                            {
                                refId = 1;
                            }
                            else
                            {
                                refId = refId + 1;
                            }

                            decimal totReading = (decimal)(_dbContext.Meterreadings.Where(o => o.Meterid == MeterId
                                                            && o.Finyeardetailid >= 1 && o.Finyeardetailid <= monthId
                                                            && o.Finyearid == yearId).Select(o => o.Meterconsumeunits).Sum() ?? 0);
                            decimal totConsumeReadingUnit = totReading;

                            //Save the billing header table
                            BillingHeader billingHeader = new BillingHeader();

                            billingHeader.BillNo = refId;
                            billingHeader.ConsumerId = conId;
                            billingHeader.TariffCategoryId = (int)finalbill?.FirstOrDefault()?.Tariffcategoryid;
                            billingHeader.DivisionId = divisionId;
                            billingHeader.SubDivisionId = subDivisionId;
                            billingHeader.BillingGroupId = billGroupId;
                            billingHeader.FinyearId = yearId;
                            billingHeader.FinyearDetailId = monthId;
                            billingHeader.TotalConsumtionUnit = consUnit;
                            billingHeader.TotalRebateAmount = finalbill?.FirstOrDefault()?.TotalRebateamount;
                            billingHeader.TotalSubsidyAmount = finalbill?.FirstOrDefault()?.TotalSubsidyAmount;
                            if (finalbill.Any(x => x.SlabType == RateSlabType.PX.ToString()))
                                billingHeader.TotalTaxAmount = (decimal)(finalbill?.FirstOrDefault()?.TotalTaxAmount);
                            else
                                billingHeader.TotalTaxAmount = 0;

                            billingHeader.BillStatus = BillStatus.Processed.ToString();
                            billingHeader.YearMonth = finYr?.monthname + '-' + finYr?.yearname;
                            billingHeader.BillDate = (DateTime)finYr?.startdt;
                            billingHeader.BillDueDate = (DateTime)finYr?.startdt.AddDays(10);
                            billingHeader.ServiceId = _signedInUserService.CurrentServiceId();
                            billingHeader.Createdby = _signedInUserService.CurrentUserName();
                            billingHeader.BillBasis = BillBasis.ACT.ToString();
                            billingHeader.ArrearAmount = arrear_amt;

                            //Save rebate detail table
                            long? iExists = 0;
                            if (finalbill?.FirstOrDefault()?.RebateType == (int)RebateType.Rebate)
                                iExists = billingHeader.GetBillingRebateDetails.Where(r => r.RebateId == finalbill?.FirstOrDefault()?.TariffPlanMappingRebateId && r.BillNo == refId).FirstOrDefault()?.RebateId;
                            else if (finalbill?.FirstOrDefault()?.RebateType == (int)RebateType.Subsidy)
                                iExists = billingHeader.GetBillingRebateDetails.Where(r => r.RebateId == finalbill?.FirstOrDefault()?.TariffPlanMappingRebateId && r.BillNo == refId).FirstOrDefault()?.RebateId;

                            if (iExists == null)
                            {
                                // save billing rebate details table
                                BillingRebateDetail billingRebateDetail = new BillingRebateDetail();
                                List<BillingRebateDetail> billingRebateDetails = new List<BillingRebateDetail>();
                                billingRebateDetail.RebateId = finalbill?.FirstOrDefault()?.TariffPlanMappingRebateId;
                                billingRebateDetail.BillingHeaderId = billingHeader.BillingHeaderId;
                                billingRebateDetail.BillNo = refId;
                                billingRebateDetail.TariffCategoryId = finalbill?.FirstOrDefault()?.Tariffcategoryid;
                                billingRebateDetail.RebateAmount = finalbill?.FirstOrDefault()?.TariffPlanMappingRebateAmount ?? 0;
                                billingRebateDetail.Createdby = _signedInUserService.CurrentUserName();
                                billingRebateDetail.SubsidyAmount = finalbill?.FirstOrDefault()?.TariffPlanMappingSubsidyAmount ?? 0;
                                billingHeader.GetBillingRebateDetails.Add(billingRebateDetail);
                            }
                            foreach (var fb in finalbill)
                            {
                                // save billing details table
                                //var detailsViewModel = billingHeader.BillingDetails.FirstOrDefault();
                                BillingDetail billingDetail = new BillingDetail();
                                List<BillingDetail> billingDetails = new List<BillingDetail>();

                                billingDetail.BillHeaderId = billingHeader.BillingHeaderId;
                                billingDetail.BillNo = refId;
                                billingDetail.TariffCategoryId = fb.Tariffcategoryid;
                                billingDetail.TariffComponentId = fb.Tariffcomponentid;
                                billingDetail.SlabType = fb.SlabType;
                                billingDetail.UnitPercent = fb.UnitPercentage;
                                billingDetail.ComponentRebateId = fb.ComponentRebateid;
                                billingDetail.TotalPrice = fb.TotalPrice + (fb.ComponentRebateamount ?? 0);
                                billingDetail.ComponentRebateAmount = fb.ComponentRebateamount ?? 0;
                                billingDetail.UnitConsume = consUnit;
                                billingDetail.CalculatedAmount = fb.TotalPrice;
                                billingDetail.BillStatus = BillStatus.Processed.ToString();
                                billingDetail.Createdby = _signedInUserService.CurrentUserName();
                                billingDetail.ComponentSubsidyAmount = fb.ComponentSubsidyamount ?? 0;

                                var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == fb.RateSlabId && i.Tariffcategoryid == fb.Tariffcategoryid).Select(x => x.Tariffcomponentid).FirstOrDefault();
                                var rateDtls = _dbContext.Rateslabdetails
                                                         .Where(i => i.RateSlabId == fb.RateSlabId && i.ComponentId == componentId
                                                          && i.IsActive == true && i.IsDeleted == false && i.MinUnit <= totConsumeReadingUnit)
                                                         .Select(x => new { x.Id, x.MinUnit, x.MaxUnit, x.UnitPrice }).OrderBy(i => i.Id).ToList();

                                foreach (var rds in rateDtls)
                                {
                                    decimal min_slab = rds.MinUnit;
                                    decimal max_slab = rds.MaxUnit;
                                    decimal? slab_price = rds.UnitPrice;
                                    decimal? calculatedConsumeUnit = detailSlabRateLst.Where(i => i.rateSlabId == rds.Id).FirstOrDefault()?.unitConsume;
                                    decimal? calculatedSlabPrice = detailSlabRateLst.Where(i => i.rateSlabId == rds.Id).FirstOrDefault()?.calculatedSlabPrice;

                                    if (fb.SlabType == RateSlabType.VR.ToString())
                                    {
                                        BillingSlabDetail billingSlabDetail = new BillingSlabDetail();
                                        List<BillingSlabDetail> billingSlabDetails = new List<BillingSlabDetail>();

                                        billingSlabDetail.BillingDetailId = billingDetail.BillingDetailId;
                                        billingSlabDetail.BillNo = refId;
                                        billingSlabDetail.MinUnit = min_slab;
                                        billingSlabDetail.MaxUnit = max_slab;
                                        billingSlabDetail.UnitPrice = slab_price;
                                        billingSlabDetail.ConsumeUnit = calculatedConsumeUnit;
                                        billingSlabDetail.UnitAmount = calculatedSlabPrice;
                                        billingSlabDetail.Createdby = _signedInUserService.CurrentUserName();
                                        billingDetail.GenerateBillSlabDetail.Add(billingSlabDetail);
                                    }                                    
                                }
                                billingHeader.BillingDetails.Add(billingDetail);
                            }
                            billingHeader.TotalBillAmount = (decimal)billingHeader.BillingDetails.Sum(x => x.TotalPrice);
                            billingHeader.TotalPayableAmount = (decimal)(billingHeader.TotalBillAmount + arrear_amt - billingHeader.TotalRebateAmount - billingHeader.TotalSubsidyAmount);

                            _dbContext.BillingHeaders.Add(billingHeader);
                            _dbContext.SaveChanges();
                            Console.WriteLine("-------------------------------------------------------------");
                            Console.WriteLine("Bill Reference No: " + refId);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Bill already generated for this Consumer");
                    }
                }
                else
                {
                    Console.WriteLine("Meter Reading Not Validated!");
                }
            }
        }
        #endregion

        #region ConsumerBillValidation
        public async Task ConsumerBillValidation(int yearId, int monthId, int adminHierarchyId, int billingGroupId, string? filePath)
        {
            try
            {
                var finYr = await _dbContext.FinancialYearDetails
                    .Where(fy => fy.Finyearid == yearId && fy.Id == monthId)
                    .Select(fy => new { fy.Monthname, fy.Startdate })
                    .FirstOrDefaultAsync();

                if (finYr == null) return;

                int year = finYr.Startdate.Year;
                int month = finYr.Startdate.Month;
                string monthName = finYr.Monthname;

                var lstConsumerDtls = await (
                    from con in _dbContext.Consumers
                    join m in _dbContext.Meters on con.Meterid equals m.Meterid
                    join mr in _dbContext.Meterreadings on m.Meterid equals mr.Meterid
                    join cwm in _dbContext.ConsumerWiseMeters on con.Consumerid equals cwm.ConsumerId
                    where mr.Finyeardetailid == monthId && mr.Finyearid == yearId
                          && con.Adminhierarchyid == adminHierarchyId
                          && con.Billinggroupid == billingGroupId
                          && m.IsActive && con.IsActive
                    select new
                    {
                        con.Consumerid,
                        mr.Meterconsumeunits,
                        cwm.Sanctionload,
                        mr.Mdkva,
                        mr.Mdkw,
                        mr.Powerfactorrefvalue,
                        mr.cf,
                        mr.Servicetype,
                        mr.Minthresholdlimit,
                        mr.Maxthresholdlimit,
                        mr.Metercurrreading,
                        mr.Meterpastreading
                    }
                ).ToListAsync();

                if (lstConsumerDtls == null || !lstConsumerDtls.Any()) return;

                var consumerIds = lstConsumerDtls.Select(x => x.Consumerid).Distinct().ToList();

                var billingHeaders = await _dbContext.BillingHeaders
                .AsNoTracking()
                .Where(c => c.BillingGroupId == billingGroupId
                         && c.FinyearId == yearId
                         && c.FinyearDetailId == monthId
                         && c.AdminHierarchyId == adminHierarchyId
                         && c.BillStatus == BillStatus.Processed.ToString()
                         && consumerIds.Contains(c.ConsumerId)).ToListAsync();

                List<BillingHeader> headersToUpdate = new List<BillingHeader>();

                foreach (var coninfo in lstConsumerDtls)
                {
                    var matchedHeaders = billingHeaders
                        .Where(bh => bh.ConsumerId == coninfo.Consumerid && bh.IsCancel == false)
                        .ToList();

                    foreach (var billingHeader in matchedHeaders)
                    {
                        if (coninfo.Metercurrreading > coninfo.Meterpastreading)
                        {
                            bool isValid = coninfo.Metercurrreading > coninfo.Minthresholdlimit &&
                                           coninfo.Metercurrreading <= coninfo.Maxthresholdlimit;

                            if (coninfo.Servicetype.ToUpper() == ServiceType.GAS.ToString())
                                billingHeader.BillStatus = isValid ? BillStatus.Validated.ToString() : BillStatus.InValid.ToString();

                            else if (coninfo.Servicetype.ToUpper() == ServiceType.ENERGY.ToString())
                                billingHeader.BillStatus = isValid ? BillStatus.Validated.ToString() : BillStatus.InValid.ToString();
                        }
                        else
                        {
                            billingHeader.BillStatus = BillStatus.InValid.ToString();
                        }
                        billingHeader.Updatedby = _signedInUserService.CurrentUserName();
                        billingHeader.UpdatedOn = DateTime.UtcNow;
                        headersToUpdate.Add(billingHeader);
                    }
                }

                if (headersToUpdate.Any())
                {
                    _dbContext.BillingHeaders.UpdateRange(headersToUpdate);
                    await _dbContext.SaveChangesAsync();

                    // Generate bills for validated headers
                    var requestModel = new BillGenerationRequestModel
                    {
                        BillGroupId = billingGroupId,
                        FinYearId = yearId,
                        FinYearDetailId = monthId,
                        AdminHierarchyId = adminHierarchyId,
                        Createdby = _signedInUserService.CurrentUserName(),
                        JobType = JobName.GasBillGenerationJob.ToString()
                    };
                    var result = await _consumerBillService.GenerateBillsForGasPdf(requestModel, filePath ?? string.Empty);
                }
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                throw; // Let the exception propagate
            }
        }
        #endregion

        #region ConsumerWiseBillGeneration
        public void BillGenerationForSingleConsumer(int yearId, int monthId, int consumerId)
        {
            List<FinalBillModel> finalbill;
            try
            {

                var finYr = (from fy in _dbContext.FinancialYearDetails
                             where fy.Finyearid == yearId && fy.Id == monthId
                             select new { monthname = fy.Monthname, startdt = fy.Startdate }).FirstOrDefault();
                int year = finYr.startdt.Year;
                int month = finYr.startdt.Month;
                string billmonth = (month < 10) ? billmonth = "0" + month.ToString() : month.ToString();
                var yrmonth = year.ToString() + billmonth;
                var monthName = finYr.monthname;
                int BillGrId = 0;
                var RebateId = 0;
                decimal RebateValue = 0;
                var RebateCalculationType = 0;
                var consumersUnits = (from con in _dbContext.Consumers
                                      join p in _dbContext.Persons on con.PersonId equals p.PersonId
                                      join sub in _dbContext.Adminhierarchies on con.Adminhierarchyid equals sub.Adminhierarchyid
                                      join div in _dbContext.Adminhierarchies on sub.Adminhierarchyparentid equals div.Adminhierarchyid
                                      join bg in _dbContext.Billinggroups on con.Billinggroupid equals bg.Billinggroupid
                                      join m in _dbContext.Meters on con.Meterid equals m.Meterid
                                      join cwm in _dbContext.ConsumerWiseMeters on con.Consumerid equals cwm.ConsumerId
                                      join mr in _dbContext.Meterreadings on m.Meterid equals mr.Meterid
                                      where mr.Finyeardetailid == monthId && mr.Finyearid == yearId
                                            && con.Consumerid == consumerId
                                      select new
                                      {
                                          ConsId = con.Consumerid,
                                          ConsOldId = con.Prvconsumerid,
                                          ConsumerName = con.Fullname,
                                          ConsumerAddress = p.FullAddress,
                                          ConsumeUnit = mr.Meterconsumeunits,
                                          DivDesc = div.Adminhierarchyshortdesc,
                                          SubDivDesc = sub.Adminhierarchyshortdesc,
                                          BillGrDesc = bg.Billinggrouplongdesc,
                                          kwhvalueactualpwr = mr.Kwhvalueactualpwr,
                                          kvahvalueapparentpwr = mr.Kvahvalueapparentpwr,
                                          Sanctionload = cwm.Sanctionload ?? 0,
                                          mdkvah = mr.Mdkva ?? 0,
                                          mdkwh = mr.Mdkw ?? 0,
                                          pf = mr.Powerfactorrefvalue,
                                          kwh1 = mr.Kwhimp1 ?? 0,
                                          kwh2 = mr.Kwhimp2 ?? 0,
                                          kwh3 = mr.Kwhimp3 ?? 0,
                                          kwh4 = mr.Kwhimp4 ?? 0,
                                          kwh5 = mr.Kwhimp5 ?? 0,
                                          kwh6 = mr.Kwhimp6 ?? 0,
                                          kwh7 = mr.Kwhimp7 ?? 0,
                                          kwh8 = mr.Kwhimp8 ?? 0,
                                          kvah1 = mr.Kvahimp1 ?? 0,
                                          kvah2 = mr.Kvahimp2 ?? 0,
                                          kvah3 = mr.Kvahimp3 ?? 0,
                                          kvah4 = mr.Kvahimp4 ?? 0,
                                          kvah5 = mr.Kvahimp5 ?? 0,
                                          kvah6 = mr.Kvahimp6 ?? 0,
                                          kvah7 = mr.Kvahimp7 ?? 0,
                                          kvah8 = mr.Kvahimp8 ?? 0,
                                          kvah = mr.Kvahimp ?? 0,
                                          cf = mr.cf,
                                          DivId = div.Adminhierarchyid,
                                          SubDivId = sub.Adminhierarchyid,
                                          BillGrId = bg.Billinggroupid,
                                          MeterId = m.Meterid,
                                          ServiceType = mr.Servicetype,
                                          validationstatus = mr.Validationstatus
                                      }).ToList();

                foreach (var conUnit in consumersUnits)
                {
                    if (conUnit.validationstatus == 355)
                    {
                        var conId = conUnit.ConsId;
                        var consOldId = conUnit.ConsOldId;
                        var consUnit = conUnit.ConsumeUnit ?? 0;
                        var consumerName = conUnit.ConsumerName;
                        var consumerAddress = conUnit.ConsumerAddress;
                        var DivDesc = conUnit.DivDesc;
                        var SubDivDesc = conUnit.SubDivDesc;
                        var BillGrDesc = conUnit.BillGrDesc;
                        var Sanctionload = conUnit.Sanctionload;
                        var mdKvah = conUnit.mdkvah;
                        var mdKwh = conUnit.mdkwh;
                        decimal powerFactor = conUnit.pf ?? 0;
                        decimal kwh1 = conUnit.kwh1;
                        decimal kwh2 = conUnit.kwh2;
                        decimal kwh3 = conUnit.kwh3;
                        decimal kwh4 = conUnit.kwh4;
                        decimal kwh5 = conUnit.kwh5;
                        decimal kwh6 = conUnit.kwh6;
                        decimal kwh7 = conUnit.kwh7;
                        decimal kwh8 = conUnit.kwh8;
                        decimal kvah1 = conUnit.kvah1;
                        decimal kvah2 = conUnit.kvah2;
                        decimal kvah3 = conUnit.kvah3;
                        decimal kvah4 = conUnit.kvah4;
                        decimal kvah5 = conUnit.kvah5;
                        decimal kvah6 = conUnit.kvah6;
                        decimal kvah7 = conUnit.kvah7;
                        decimal kvah8 = conUnit.kvah8;
                        decimal consumeUnitkvah = conUnit.kvah;
                        decimal correctionFactor = conUnit.cf;
                        int DivId = conUnit.DivId;
                        int SubDivId = conUnit.SubDivId;
                        BillGrId = (int)conUnit.BillGrId;
                        string MeterId = conUnit.MeterId;
                        string ServiceType = conUnit.ServiceType;

                        //var isBillGenerated = _dbContext.Temptransbills.Count(x => x.Consumerid == conId && x.Yearmonth == yrmonth && x.Billstatus == "Validated") > 0;
                        var isBillGenerated = _dbContext.Temptransbills.Count(x => x.Consumerid == conId && x.Finyearid == yearId && x.Finyeardetailid == monthId && x.Billstatus != "Cancelled") > 0;
                        if (!isBillGenerated)
                        {
                            var usrdetails = (from ctcompst in _dbContext.Consumertariffcategorysupplytypes
                                              join tcat in _dbContext.Tariffcategories on ctcompst.Tariffcategoryid equals tcat.TariffCategoryId
                                              join st in _dbContext.Supplytypes on ctcompst.Supplytypeid equals st.Supplytypeid
                                              where ctcompst.Consumerid == conId
                                              //&& tcat.Ispfruleapplied == true
                                              select new
                                              {
                                                  TariffCategoryId = tcat.TariffCategoryId,
                                                  TariffCategoryDesc = tcat.TariffCategoryShortDesc,
                                                  ConsumerTypeId = st.Supplytypeid,
                                                  ConsumerType = st.Supplytypeshortdesc,
                                                  //PF = tcat.Powerfactor,
                                                  //IsPFRuleApplied = tcat.Ispfruleapplied
                                              }).ToList();
                            if (usrdetails.Count > 0)
                            {
                                //Get the Tariff Category Id, Tariff Category Description
                                var tc_id = usrdetails.Select(consumer => consumer.TariffCategoryId).FirstOrDefault();
                                var tariffCategoryDesc = usrdetails.Select(consumer => consumer.TariffCategoryDesc).FirstOrDefault();
                                bool isPFRuleApplied = false; //usrdetails.Select(x => x.IsPFRuleApplied).FirstOrDefault().Value;
                                                              //decimal powerFactor = usrdetails.Select(x => x.PF).FirstOrDefault().Value;

                                Console.WriteLine(" ");
                                Console.WriteLine("Consumer Name: " + consumerName);
                                Console.WriteLine("Address: " + consumerAddress);
                                Console.WriteLine("Division: " + DivDesc);
                                Console.WriteLine("Sub Division: " + SubDivDesc);
                                Console.WriteLine("Billing Group: " + BillGrDesc);
                                Console.WriteLine("Year: " + year + " Month: " + monthName);

                                List<RateChartModelViewModel> ratecharts = new List<RateChartModelViewModel>();
                                var query = (from tcc in _dbContext.Tariffcategorytariffcomponents
                                             join tcomp in _dbContext.Tariffcomponents on tcc.Tariffcomponentid equals tcomp.TariffComponentId
                                             join tcat in _dbContext.Tariffcategories on tcc.Tariffcategoryid equals tcat.TariffCategoryId
                                             join tccrs in _dbContext.Tariffcomponentcategoryrateslabs on new { tcc.Tariffcategoryid, tcc.Tariffcomponentid } equals new { tccrs.Tariffcategoryid, tccrs.Tariffcomponentid }
                                             join rateSlab in _dbContext.Rateslabs on tccrs.Rateslabid equals rateSlab.Rateslabid
                                             join lk in _dbContext.Lookups on rateSlab.Rateslabtypeperiodid equals lk.Id
                                             where tcat.TariffCategoryId == tc_id && tcomp.IsDeleted == false && rateSlab.IsDeleted == false
                                             select new
                                             {
                                                 SLNO = 0, // Since EF Core doesn't support ROW_NUMBER() directly, you may need to fetch all records and then use LINQ to perform ROW_NUMBER() operation
                                                 TCId = tcat.TariffCategoryId,
                                                 TCategory = tcat.TariffCategorySysCode,
                                                 TCDesc = tcat.TariffCategoryLongDesc,
                                                 TCompId = tcomp.TariffComponentId,
                                                 TCompSysCode = tcomp.TariffComponentSysCode,
                                                 TCompLongDesc = tcomp.TariffComponentLongDesc,
                                                 RSlabType = rateSlab.Rateslabtype,
                                                 RSId = rateSlab.Rateslabid,
                                                 Uomdesc = rateSlab.Uomdesc,
                                                 RateSlabTypePeriodDesc = lk.Syscode
                                             }).ToList();

                                // Perform ROW_NUMBER() operation using LINQ
                                var result = query.Select((x, i) => new
                                {
                                    SLNO = i + 1,
                                    x.TCId,
                                    x.TCategory,
                                    x.TCDesc,
                                    x.TCompId,
                                    x.TCompSysCode,
                                    x.TCompLongDesc,
                                    x.RSlabType,
                                    x.RSId,
                                    x.Uomdesc,
                                    x.RateSlabTypePeriodDesc
                                });

                                foreach (var item in result.ToList())
                                {
                                    var rebateDtails = (from rm in _dbContext.RebateTariffMappings
                                                        join r in _dbContext.RebateMasters on rm.RebateId equals r.RebateMasterId
                                                        where rm.TariffComponentId == item.TCompId && rm.TariffCategoryId == item.TCId
                                                        && rm.RebateStartMonthId <= rm.RebateStartMonthId
                                                        && rm.RebateEndMonthId >= rm.RebateEndMonthId
                                                        select new
                                                        {
                                                            rebateid = rm.RebateId,
                                                            rebatevalue = r.RebateValue,
                                                            rebatecalculationtype = r.RebateCalculationType
                                                        }).FirstOrDefault();
                                    if (rebateDtails != null)
                                    {
                                        RebateId = (int)rebateDtails.rebateid;
                                        RebateValue = rebateDtails.rebatevalue;
                                        RebateCalculationType = rebateDtails.rebatecalculationtype;
                                    }
                                    else
                                    {
                                        RebateId = 0;
                                        RebateValue = 0;
                                        RebateCalculationType = 0;
                                    }
                                    ratecharts.Add(new RateChartModelViewModel
                                    {
                                        SlNo = Convert.ToInt32(item.SLNO),
                                        RateCategoryId = Convert.ToInt32(item.TCId),
                                        RateCategory = item.TCategory.ToString(),
                                        RateCategoryDesc = item.TCDesc.ToString(),
                                        RateTypeId = Convert.ToInt32(item.TCompId),
                                        RateTypeSyscode = item.TCompSysCode.ToString(),
                                        RateTypeLongDesc = item.TCompLongDesc.ToString(),
                                        RateSlabId = Convert.ToInt32(item.RSId),
                                        RateSlabType = item.RSlabType.ToString(),
                                        UomDesc = item.Uomdesc.ToString(),
                                        RateSlabTypePeriodDesc = item.RateSlabTypePeriodDesc.ToString(),
                                        ComponentRebateid = RebateId,
                                        ComponentRebateValue = RebateValue,
                                        RebateCalculationType = RebateCalculationType
                                    });
                                }

                                ////calculate PF rule
                                //if(isPFRuleApplied == true)
                                //{
                                //    var enrichPF = new EnrichPF(context);
                                //    decimal pfValue = enrichPF.CalculatePFAmount(tc_id, powerFactor, powerFactorRuleVal);
                                //}

                                //call final bill model               
                                //var generateBill = new GenerateBill(_dbContext, _billingEngineRepository);

                                finalbill = _generateBill.CalculateBillAmount(conId, consumerName, consUnit,
                                                                             ratecharts, tc_id, isPFRuleApplied,
                                                                             powerFactor, Sanctionload, mdKvah,
                                                                             mdKwh, kwh1, kwh2, kwh3, kwh4, kwh5,
                                                                             kwh6, kwh7, kwh8, kvah1, kvah2, kvah3,
                                                                             kvah4, kvah5, kvah6, kvah7, kvah8,
                                                                             consumeUnitkvah, correctionFactor,
                                                                             DivId, SubDivId, BillGrId, MeterId,
                                                                             year, month, monthId);
                                long? refId = _dbContext.Temptransbills.Max(x => x.Refid);
                                DateTime dt = DateTime.Now.ToUniversalTime();
                                string tariffCategory = finalbill.FirstOrDefault().RateCategoryDesc;
                                Console.WriteLine("Category of Consumer: " + tariffCategory);
                                Console.WriteLine("-------------------------------------------------------------");
                                if (!refId.HasValue)
                                {
                                    refId = 1;
                                }
                                else
                                {
                                    refId = refId + 1;
                                }

                                foreach (var fb in finalbill)
                                {
                                    if (fb.SlabType == "VR")
                                    {
                                        //if(fb.)
                                        decimal totReading = (decimal)(_dbContext.Meterreadings.Where(o => o.Meterid == MeterId
                                                                                   && o.Meterreadingmonth >= 1 && o.Meterreadingmonth <= month
                                                                                   && o.Meterreadingyear == year && o.Validationstatus == 355).Select(o => o.Meterconsumeunits).Sum() ?? 0);

                                        var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == fb.RateSlabId && i.Tariffcategoryid == fb.Tariffcategoryid).Select(x => x.Tariffcomponentid).FirstOrDefault();
                                        decimal totConsumeReadingUnit = 0;
                                        if (ServiceType == "GAS")
                                        {
                                            totConsumeReadingUnit = totReading;
                                        }
                                        else
                                        {
                                            totConsumeReadingUnit = consUnit;
                                        }
                                        var rateDtls = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == fb.RateSlabId && i.ComponentId == componentId && i.IsActive == true && i.IsDeleted == false && i.MinUnit <= totConsumeReadingUnit).Select(x => new { x.Id, x.MinUnit, x.MaxUnit, x.UnitPrice }).OrderBy(i => i.Id).ToList();

                                        foreach (var rds in rateDtls)
                                        {
                                            decimal? min_slab = _dbContext.Rateslabdetails?.Where(i => i.RateSlabId == fb.RateSlabId && i.Id == rds.Id && i.IsActive == true && i.IsDeleted == false).Select(x => x.MinUnit).FirstOrDefault() ?? 0;
                                            decimal? max_slab = _dbContext.Rateslabdetails?.Where(i => i.RateSlabId == fb.RateSlabId && i.Id == rds.Id && i.IsActive == true && i.IsDeleted == false).Select(x => x.MaxUnit).FirstOrDefault() ?? 0;
                                            decimal? slab_price = _dbContext.Rateslabdetails?.Where(i => i.RateSlabId == fb.RateSlabId && i.Id == rds.Id && i.IsActive == true && i.IsDeleted == false).Select(x => x.UnitPrice).FirstOrDefault() ?? 0;

                                            //Save the bill for print
                                            Temptransbill tempTransBill = new Temptransbill();
                                            tempTransBill.Slabtype = fb.SlabType;
                                            tempTransBill.Tariffcomponentlongdesc = fb.RateTypeLongDesc;
                                            tempTransBill.Tariffcategorydesc = fb.RateCategoryDesc;
                                            tempTransBill.Consumerid = conId;
                                            tempTransBill.Consumername = consumerName;
                                            tempTransBill.CreatedOn = dt;
                                            tempTransBill.Totalprice = fb.TotalPrice;
                                            tempTransBill.Totalbillamount = fb.TotalBillAmount;
                                            tempTransBill.Refid = refId;
                                            tempTransBill.Billstatus = "Processed";
                                            tempTransBill.Unitconsume = consUnit;
                                            tempTransBill.Minunit = min_slab;
                                            tempTransBill.Maxunit = max_slab;
                                            tempTransBill.Unitprice = slab_price;

                                            tempTransBill.Yearmonth = year.ToString() + month.ToString();
                                            tempTransBill.Divisiondesc = DivDesc;
                                            tempTransBill.Subdivisiondesc = SubDivDesc;
                                            tempTransBill.Billinggroupdesc = BillGrDesc;

                                            tempTransBill.Tariffcategoryid = fb.Tariffcategoryid;
                                            tempTransBill.Tariffcomponentid = fb.Tariffcomponentid;
                                            tempTransBill.Divisionid = DivId;
                                            tempTransBill.Subdivisionid = SubDivId;
                                            tempTransBill.Billinggroupid = BillGrId;
                                            tempTransBill.IsActive = true;
                                            tempTransBill.Finyeardetailid = monthId;
                                            tempTransBill.Finyearid = yearId;
                                            tempTransBill.Rebateid = RebateId;
                                            tempTransBill.Rebateamount = fb.ComponentRebateamount;

                                            _dbContext.Temptransbills.Add(tempTransBill);
                                        }

                                    }
                                    else
                                    {
                                        decimal min_slab = _dbContext.Rateslabdetails?.Where(i => i.RateSlabId == fb.RateSlabId && i.IsActive == true && i.IsDeleted == false).Select(x => x.MinUnit).FirstOrDefault() ?? 0;
                                        decimal max_slab = _dbContext.Rateslabdetails?.Where(i => i.RateSlabId == fb.RateSlabId && i.IsActive == true && i.IsDeleted == false).Select(x => x.MaxUnit).FirstOrDefault() ?? 0;
                                        decimal? slab_price = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == fb.RateSlabId && i.IsActive == true && i.IsDeleted == false).Select(x => x.UnitPrice).FirstOrDefault();

                                        //Save the bill for print
                                        Temptransbill tempTransBill = new Temptransbill();
                                        tempTransBill.Slabtype = fb.SlabType;
                                        tempTransBill.Tariffcomponentlongdesc = fb.RateTypeLongDesc;
                                        tempTransBill.Tariffcategorydesc = fb.RateCategoryDesc;
                                        tempTransBill.Consumerid = conId;
                                        tempTransBill.Consumername = consumerName;
                                        tempTransBill.CreatedOn = dt;
                                        tempTransBill.Totalprice = fb.TotalPrice;
                                        tempTransBill.Totalbillamount = fb.TotalBillAmount;
                                        tempTransBill.Refid = refId;
                                        tempTransBill.Billstatus = "Processed";
                                        tempTransBill.Unitconsume = consUnit;
                                        tempTransBill.Minunit = min_slab;
                                        tempTransBill.Maxunit = max_slab;
                                        tempTransBill.Unitprice = slab_price;

                                        tempTransBill.Yearmonth = year.ToString() + month.ToString();
                                        tempTransBill.Divisiondesc = DivDesc;
                                        tempTransBill.Subdivisiondesc = SubDivDesc;
                                        tempTransBill.Billinggroupdesc = BillGrDesc;
                                        tempTransBill.Tariffcategoryid = fb.Tariffcategoryid;
                                        tempTransBill.Tariffcomponentid = fb.Tariffcomponentid;
                                        tempTransBill.Divisionid = DivId;
                                        tempTransBill.Subdivisionid = SubDivId;
                                        tempTransBill.Billinggroupid = BillGrId;
                                        tempTransBill.IsActive = true;
                                        tempTransBill.Finyeardetailid = monthId;
                                        tempTransBill.Finyearid = yearId;
                                        tempTransBill.Rebateid = RebateId;
                                        tempTransBill.Rebateamount = fb.ComponentRebateamount;
                                        _dbContext.Temptransbills.Add(tempTransBill);
                                    }

                                    Console.WriteLine(fb.RateTypeLongDesc + ": " + fb.TotalPrice);
                                }
                                _dbContext.SaveChanges();
                                Console.WriteLine("-------------------------------------------------------------");
                                Console.WriteLine("Bill Reference No: " + refId + " Bill Date: " + dt.ToShortDateString());
                                Console.WriteLine("Total Bill Amount: " + finalbill.Select(x => x.TotalBillAmount).FirstOrDefault());

                            }
                        }
                        else
                        {
                            Console.WriteLine($"Bill already generated for Consumer: {consumerName} on month of {monthName}-{year}");
                        }
                    }
                    //}
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GasBillGenerationForSingleConsumer
        public async Task<(bool Success, string Message)> GasBillGenerationForSingleConsumer(int yearId, int monthId, int consumerId, int adminHierarchyId, int billGroupId, CancellationToken cancellationToken = default)
        {
            //List<FinalBillModel> finalbill;
            //List<DetailSlabRate> detailSlabRateLst = new List<DetailSlabRate>();
            var utilityType = _signedInUserService.CurrentUtilityName();
            var userName = _signedInUserService.CurrentUserName();
            var serviceId = _signedInUserService.CurrentServiceId();
            int BatchSize = 1, i = 0;
            try
            {
                // 1) Preload all reference data (single DB pass for each required table)
                var preload = await PreloadReferenceDataAsync(yearId, monthId, adminHierarchyId, billGroupId, consumerId, cancellationToken).ConfigureAwait(false);

                if (preload.FinYear == null)
                    return (false, _localizer["FinYearNotFound"] ?? "Financial year not found.");

                if (!preload.Consumers.Any())
                    return (true, _localizer["ConsumerNotFound"] ?? "Consumer details not found.");

                if (preload.MeterReadings == null)
                    return (false, _localizer["MeterReadingNotFound"] ?? "Meter reading not found.");

                // 2) Prepare calculators and generator (single-threaded usage)
                //var generator = new GenerateBill(_dbContext, _billingEngineRepository);
                //var flatCalc = new CalculateFlatRate(_billingEngineRepository);
                //var fixedCalc = new CalculateFixedRate(_dbContext);
                //var percCalc = new CalculatePercentageRate(_dbContext, _billingEngineRepository);
                //var slabCalc = new CalculateSlabRate(_dbContext);

                // seed BillNo
                long currentBillNo = await _billingHeaderRepository.GetMaxBillNo(cancellationToken);

                // 3) Process consumers in sequential batches
                //for (i = 0; i < preload.Consumers.Count; i += BatchSize)
                //{
                cancellationToken.ThrowIfCancellationRequested();

                var batch = preload.Consumers.Skip(i).Take(BatchSize).ToList();
                var headers = BuildHeadersForBatch(
                    batch,
                    preload,
                    adminHierarchyId, billGroupId, yearId, monthId,
                    serviceId, userName,
                    ref currentBillNo,
                    cancellationToken);

                //if (headers.Count == 0) continue;

                // 4) Bulk insert headers and their graphs in one shot
                await BulkInsertHeadersAsync(headers, BatchSize, cancellationToken).ConfigureAwait(false);

                //}

                // Parallel update month status
                _ = Task.Run(async () =>
                {
                    using var scope = _serviceProvider.CreateScope();
                    var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                    await financialYearService.UpdateFinyearMonthStatus(false, new List<int> { monthId }, null);
                });

                return (true, _localizer["GenerateBillSuccess"]);
            }
            catch (OperationCanceledException)
            {
                return (false, "Operation cancelled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BillGenerationAsync failed");
                return (false, ex.Message);
            }

        }
        #endregion

        #region GasBillGenerationSimulator
        public async Task<BillingHeaderViewModel> BillGenerationSimulator(int tariffCategoryId, int noDays, decimal unitConsume, decimal totalReading)
        {
            List<FinalBillModel> finalbill;
            List<DetailSlabRate> detailSlabRateLst = new List<DetailSlabRate>();
            try
            {
                var RebateId = 0;
                decimal RebateValue = 0;
                var RebateCalculationType = 0;
                decimal mf = 1.15M;
                int tc_id = tariffCategoryId;

                List<RateChartModelViewModel> ratecharts = new List<RateChartModelViewModel>();
                var query = (from tcc in _dbContext.Tariffcategorytariffcomponents
                             join tcomp in _dbContext.Tariffcomponents on tcc.Tariffcomponentid equals tcomp.TariffComponentId
                             join tcat in _dbContext.Tariffcategories on tcc.Tariffcategoryid equals tcat.TariffCategoryId
                             join tccrs in _dbContext.Tariffcomponentcategoryrateslabs on new { tcc.Tariffcategoryid, tcc.Tariffcomponentid } equals new { tccrs.Tariffcategoryid, tccrs.Tariffcomponentid }
                             join rateSlab in _dbContext.Rateslabs on tccrs.Rateslabid equals rateSlab.Rateslabid
                             join lk in _dbContext.Lookups on rateSlab.Rateslabtypeperiodid equals lk.Id
                             where tcat.TariffCategoryId == tc_id && tcomp.IsDeleted == false && rateSlab.IsDeleted == false
                             select new
                             {
                                 SLNO = 0, // Since EF Core doesn't support ROW_NUMBER() directly, you may need to fetch all records and then use LINQ to perform ROW_NUMBER() operation
                                 TCId = tcat.TariffCategoryId,
                                 TCompId = tcomp.TariffComponentId,
                                 RSlabType = rateSlab.Rateslabtype,
                                 RSId = rateSlab.Rateslabid,
                                 Uomdesc = rateSlab.Uomdesc,
                                 RateSlabTypePeriodDesc = lk.Syscode,
                                 IsRebateApplicable = tcc.IsRebateApplicable,
                                 TariffComponentDesc = tcomp.TariffComponentShortDesc,
                                 TariffcategoryDesc = tcat.TariffCategoryShortDesc,
                                 ComponentCategoryTypeId = tcomp.CategoryTypeId
                             }).ToList();

                // Perform ROW_NUMBER() operation using LINQ
                var result = query.Select((x, i) => new
                {
                    SLNO = i + 1,
                    x.TCId,
                    x.TCompId,
                    x.RSlabType,
                    x.RSId,
                    x.Uomdesc,
                    x.RateSlabTypePeriodDesc,
                    x.IsRebateApplicable,
                    x.TariffcategoryDesc,
                    x.TariffComponentDesc,
                    x.ComponentCategoryTypeId
                });

                foreach (var item in result.ToList())
                {
                    //Tariff Component wise rebate
                    if (item.IsRebateApplicable == true)
                    {
                        var rebateDtails = (from rm in _dbContext.RebateTariffMappings
                                            join r in _dbContext.RebateMasters on rm.RebateId equals r.RebateMasterId
                                            where rm.TariffComponentId == item.TCompId
                                            && rm.TariffCategoryId == item.TCId
                                            //&& (rm.RebateStartMonthId <= monthId
                                            //&& rm.RebateEndMonthId >= monthId)
                                            select new
                                            {
                                                rebateid = rm.RebateId,
                                                rebatevalue = r.RebateValue,
                                                rebatecalculationtype = r.RebateCalculationType
                                            }).FirstOrDefault();
                        if (rebateDtails != null)
                        {
                            RebateId = (int)rebateDtails.rebateid;
                            RebateValue = rebateDtails.rebatevalue;
                            RebateCalculationType = rebateDtails.rebatecalculationtype;
                        }
                    }
                    else
                    {
                        RebateId = 0;
                        RebateValue = 0;
                        RebateCalculationType = 0;
                    }
                    ratecharts.Add(new RateChartModelViewModel
                    {
                        SlNo = Convert.ToInt32(item.SLNO),
                        RateCategoryId = Convert.ToInt32(item.TCId),
                        RateTypeId = Convert.ToInt32(item.TCompId),
                        RateSlabId = Convert.ToInt32(item.RSId),
                        RateSlabType = item.RSlabType.ToString(),
                        UomDesc = item.Uomdesc.ToString(),
                        RateSlabTypePeriodDesc = item.RateSlabTypePeriodDesc.ToString(),
                        ComponentRebateid = RebateId,
                        ComponentRebateValue = RebateValue,
                        RebateCalculationType = RebateCalculationType,
                        IsRebateApplicable = item.IsRebateApplicable,
                        Tariffcategorydesc = item.TariffcategoryDesc.ToString(),
                        Tariffcomponentdesc = item.TariffComponentDesc.ToString(),
                        ComponentCategoryTypeId = item.ComponentCategoryTypeId
                    });
                }

                //call final bill model               
                //var generateBill = new GenerateBill(_dbContext, _billingEngineRepository);

                (finalbill, detailSlabRateLst) = _generateBill.SimulatorCalculateGasBillAmount(unitConsume, totalReading,
                                                    ratecharts, tc_id, mf);

                long? refId = _dbContext.BillingHeaders.Max(x => x.BillNo);
                DateTime dt = DateTime.Now.ToUniversalTime();
                Console.WriteLine("-------------------------------------------------------------");
                if (!refId.HasValue)
                {
                    refId = 1;
                }
                else
                {
                    refId = refId + 1;
                }

                //decimal totReading = (decimal)(_dbContext.Meterreadings.Where(o => o.Meterid == MeterId
                //                                && o.Finyeardetailid >= 1 && o.Finyeardetailid <= monthId
                //                                && o.Finyearid == yearId).Select(o => o.Meterconsumeunits).Sum() ?? 0);
                decimal totConsumeReadingUnit = totalReading;

                //Save the billing header table
                BillingHeaderViewModel billingHeader = new BillingHeaderViewModel();
                billingHeader.BillingRebateDetailVM = new();
                billingHeader.BillingDetailVM = new();

                billingHeader.BillNo = refId;
                billingHeader.TariffCategoryDesc = finalbill?.FirstOrDefault()?.Tariffcategorydesc;
                billingHeader.TotalConsumtionUnit = unitConsume;
                billingHeader.TotalRebateAmount = finalbill?.FirstOrDefault()?.TotalRebateamount;
                billingHeader.TotalSubsidyAmount = finalbill?.FirstOrDefault()?.TotalSubsidyAmount;
                if (finalbill.Any(x => x.SlabType == RateSlabType.PX.ToString()))
                    billingHeader.TotalTaxAmount = finalbill?.FirstOrDefault()?.TotalTaxAmount;
                else
                    billingHeader.TotalTaxAmount = 0;

                //Save rebate detail table
                long? iExists = 0;
                if (finalbill?.FirstOrDefault()?.RebateType == (int)RebateType.Rebate)
                    iExists = billingHeader.BillingRebateDetailVM.Where(r => r.RebateId == finalbill?.FirstOrDefault()?.TariffPlanMappingRebateId && r.BillNo == refId).FirstOrDefault()?.RebateId;
                else if (finalbill?.FirstOrDefault()?.RebateType == (int)RebateType.Subsidy)
                    iExists = billingHeader.BillingRebateDetailVM.Where(r => r.RebateId == finalbill?.FirstOrDefault()?.TariffPlanMappingRebateId && r.BillNo == refId).FirstOrDefault()?.RebateId;

                if (iExists == null)
                {
                    // save billing rebate details table
                    BillingRebateDetailViewModel billingRebateDetail = new BillingRebateDetailViewModel();
                    List<BillingRebateDetail> billingRebateDetails = new List<BillingRebateDetail>();
                    billingRebateDetail.RebateId = finalbill?.FirstOrDefault()?.TariffPlanMappingRebateId;
                    billingRebateDetail.BillingHeaderId = billingHeader.BillingHeaderId;
                    billingRebateDetail.BillNo = refId;
                    billingRebateDetail.TariffCategoryId = finalbill?.FirstOrDefault()?.Tariffcategoryid;
                    billingRebateDetail.RebateAmount = finalbill?.FirstOrDefault()?.TariffPlanMappingRebateAmount ?? 0;
                    billingRebateDetail.SubsidyAmount = finalbill?.FirstOrDefault()?.TariffPlanMappingSubsidyAmount ?? 0;
                    billingRebateDetail.RebateType = finalbill?.FirstOrDefault()?.RebateType;
                    billingHeader.BillingRebateDetailVM.Add(billingRebateDetail);
                }

                foreach (var fb in finalbill)
                {
                    // save billing details table
                    //var detailsViewModel = billingHeader.BillingDetails.FirstOrDefault();
                    BillingDetailViewModel billingDetail = new BillingDetailViewModel();
                    billingDetail.BillingSlabDetailVM = new();
                    List<BillingDetail> billingDetails = new List<BillingDetail>();

                    billingDetail.BillNo = refId;
                    billingDetail.TariffComponentDesc = fb.Tariffcomponentdesc;
                    billingDetail.SlabType = fb.SlabType;
                    billingDetail.UnitPercent = fb.UnitPercentage;
                    billingDetail.TotalPrice = fb.TotalPrice + (fb.ComponentRebateamount ?? 0);
                    billingDetail.ComponentRebateAmount = fb.ComponentRebateamount ?? 0;
                    billingDetail.UnitConsume = unitConsume;
                    billingDetail.CalculatedAmount = fb.TotalPrice;

                    var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == fb.RateSlabId && i.Tariffcategoryid == fb.Tariffcategoryid).Select(x => x.Tariffcomponentid).FirstOrDefault();
                    var rateDtls = _dbContext.Rateslabdetails
                                                .Where(i => i.RateSlabId == fb.RateSlabId && i.ComponentId == componentId
                                                && i.IsActive == true && i.IsDeleted == false && i.MinUnit <= totConsumeReadingUnit)
                                                .Select(x => new { x.Id, x.MinUnit, x.MaxUnit, x.UnitPrice }).OrderBy(i => i.Id).ToList();

                    foreach (var rds in rateDtls)
                    {
                        decimal? min_slab = rds?.MinUnit ?? 0; 
                        decimal? max_slab = rds?.MaxUnit ?? 0; 
                        decimal? slab_price = rds?.UnitPrice ?? 0; 
                        decimal? calculatedConsumeUnit = detailSlabRateLst.Where(i => i.rateSlabId == rds.Id).FirstOrDefault()?.unitConsume;
                        decimal? calculatedSlabPrice = detailSlabRateLst.Where(i => i.rateSlabId == rds.Id).FirstOrDefault()?.calculatedSlabPrice;

                        if (fb.SlabType == RateSlabType.VR.ToString())
                        {
                            // save billing slab details table
                            //var slabDetailsViewModel = billingDetail.GenerateBillSlabDetail.FirstOrDefault();
                            BillingSlabDetailViewModel billingSlabDetail = new BillingSlabDetailViewModel();
                            List<BillingSlabDetail> billingSlabDetails = new List<BillingSlabDetail>();

                            billingSlabDetail.BillNo = refId;
                            billingSlabDetail.MinUnit = min_slab;
                            billingSlabDetail.MaxUnit = max_slab;
                            billingSlabDetail.UnitPrice = slab_price;
                            billingSlabDetail.ConsumeUnit = calculatedConsumeUnit;
                            billingSlabDetail.UnitamoUnt = calculatedSlabPrice;
                            billingDetail?.BillingSlabDetailVM?.Add(billingSlabDetail);
                        }

                    }
                    billingHeader?.BillingDetailVM?.Add(billingDetail);
                }
                billingHeader.TotalBillAmount = (billingHeader.BillingDetailVM == null ? 0 : billingHeader.BillingDetailVM.Sum(x => x.TotalPrice));
                billingHeader.TotalPayableAmount = (billingHeader.TotalBillAmount - billingHeader.TotalRebateAmount - billingHeader.TotalSubsidyAmount);

                Console.WriteLine("Bill No: " + refId);
                return billingHeader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region BulkGasBillGenerationScheduler
        //----- Performing a bulk Gas bill generation and insert per batch ------
        public async Task<(bool Success, string Message)> BillGenerationAsync(
            int yearId,
            int monthId,
            int adminHierarchyId,
            int billGroupId,
            CancellationToken cancellationToken = default)
        {
            if (yearId <= 0 || monthId <= 0) throw new ArgumentException("yearId and monthId must be valid.");

            var utilityType = _signedInUserService.CurrentUtilityName();
            var userName = _signedInUserService.CurrentUserName();
            var serviceId = _signedInUserService.CurrentServiceId();
            int BatchSize = Convert.ToInt32(_configuration["Settings:BillingBatchLimit"] ?? "5000");
            int consumerId = 0;
            string fileNamePrefix = FileNamePrefix.BillGeneration.ToString();
            // create batch record
            var batchInfo = await _billingEngineRepository.SaveBatchProcessInfoAsync(billGroupId, yearId,
                                                monthId, utilityType, fileNamePrefix, cancellationToken).ConfigureAwait(false);

            var sw = Stopwatch.StartNew();
            long totalInserted = 0;

            try
            {
                // 1) Preload all reference data (single DB pass for each required table)
                var preload = await PreloadReferenceDataAsync(yearId, monthId, adminHierarchyId, billGroupId, consumerId, cancellationToken).ConfigureAwait(false);

                if (preload.FinYear == null)
                    return (false, _localizer["FinYearNotFound"] ?? "Financial year not found.");

                if (!preload.Consumers.Any())
                    return (true, _localizer["ConsumerNotFound"] ?? "Consumer details not found.");

                if (preload.MeterReadings == null)
                    return (false, _localizer["MeterReadingNotFound"] ?? "Meter reading not found.");

                // 2) Seed BillNo
                long currentBillNo = await _billingHeaderRepository.GetMaxBillNo(cancellationToken);

                // 3) Process consumers in sequential batches
                for (int i = 0; i < preload.Consumers.Count; i += BatchSize)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var batch = preload.Consumers.Skip(i).Take(BatchSize).ToList();
                    var headers = BuildHeadersForBatch(
                        batch,
                        preload,
                        adminHierarchyId, billGroupId, yearId, monthId,
                        serviceId, userName,
                        ref currentBillNo,
                        cancellationToken);

                    if (headers.Count == 0) continue;

                    // 4) Bulk insert headers and their graphs in one shot
                    await BulkInsertHeadersAsync(headers, BatchSize, cancellationToken).ConfigureAwait(false);

                    totalInserted += headers.Count;
                }

                sw.Stop();

                // update batch info
                await _billingEngineRepository.UpdateBatchProcessInfoAsync(batchInfo, true, totalInserted,
                                                    preload.Consumers.Count, sw.Elapsed.Ticks,
                                                    sw.Elapsed.TotalMinutes, null, cancellationToken).ConfigureAwait(false);

                // Parallel update month status
                _ = Task.Run(async () =>
                {
                    using var scope = _serviceProvider.CreateScope();
                    var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                    await financialYearService.UpdateFinyearMonthStatus(false, new List<int> { monthId }, null);
                });

                return (true, _localizer["GenerateBillSuccess"]);
            }
            catch (OperationCanceledException)
            {
                return (false, "Operation cancelled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BillGenerationAsync failed");
                // attempt to persist failure reason
                try
                {
                    await _billingEngineRepository.UpdateBatchProcessInfoAsync(batchInfo, false, 0, 0, sw.Elapsed.Ticks,
                                                    sw.Elapsed.TotalMinutes, ex.Message, cancellationToken).ConfigureAwait(false);
                }
                catch { /* ignore */ }

                return (false, ex.Message);
            }
        }

        // Preload data for bill computation
        private async Task<PreloadResult> PreloadReferenceDataAsync(int yearId, int monthId, int adminHierarchyId, int billGroupId, int consumerId, CancellationToken cancellationToken)
        {
            var finYr = await _financialYearRepository.GetFinancialYearinfo(yearId, monthId, cancellationToken).ConfigureAwait(false);

            var rateSlabDetails = await _billingEngineRepository.GetAllActiveRateSlabDetailsAsync(cancellationToken);

            var rateSlabDetailsDict = rateSlabDetails.GroupBy(r => (r.RateSlabId, r.ComponentId))
                                                     .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Id)
                                                     .Select(x => new RateslabdetailVM
                                                     {
                                                         Id = x.Id,
                                                         RateSlabId = x.RateSlabId,
                                                         Minunit = x.MinUnit,
                                                         Maxunit = x.MaxUnit,
                                                         Unitprice = x.UnitPrice,
                                                         ComponentId = (int)x.ComponentId,
                                                         UnitPercent = x.UnitPercentage
                                                     }).ToList());

            // component mapping
            var tccRateSlabs = await _billingEngineRepository.GetTariffComponentCategoryRateSlabsAsync(cancellationToken);
            var componentIdByRateSlab = tccRateSlabs.GroupBy(x => x.Rateslabid)
                                                    .ToDictionary(g => g.Key, g => g.Select(z => z.Tariffcomponentid)
                                                    .FirstOrDefault());

            // lookups
            var lookups = await _billingEngineRepository.GetAllLookupAsync(cancellationToken);
            var lookupDict = lookups.ToDictionary(x => x.Id, x => x.Syscode);

            // tariff rebates
            var tariffRebateList = await _billingEngineRepository.GetAllTariffRebatesAsync(cancellationToken);

            // component rebates for the month window
            var componentRebateList = await _billingEngineRepository.GetAllComponentRebateAsync(monthId, cancellationToken);

            // meter readings for month
            var meterReadings = await _billingEngineRepository.GetAllMeterReadingAsync(monthId, yearId, cancellationToken);
            var meterReadingsByMeterDict = meterReadings.GroupBy(m => m.Meterid).ToDictionary(g => g.Key, g => g.ToList());

            // consumers (only those to be billed)
            var consumers = await _billingEngineRepository.GetAllConsumerUnitsAsync(monthId, yearId, adminHierarchyId, billGroupId, consumerId, cancellationToken);
            var consumerStatusDict = consumers.ToDictionary(c => c.ConsumerId, c => c.ConsumerStatus);

            // existing bills to skip
            var existingBillConsumers = await _billingEngineRepository.GetAllExistingBillConsumersAsync(monthId, yearId, cancellationToken);

            // arrears map
            var arrears = await _billingEngineRepository.GetAllArearsAsync(monthId, yearId, cancellationToken);

            // advance amounts map
            var advanceAmounts = await _billingEngineRepository.GetAllAdvanceAmountsAsync(monthId, yearId, cancellationToken);

            // tariff per consumer map
            var tariffByConsumer = await _billingEngineRepository.GetAllConsumersTariff(cancellationToken);

            // rate charts organized by category
            var rateCharts = await _billingEngineRepository.GetAllRateChartsAsync(cancellationToken);
            var rateChartByCategory = rateCharts.GroupBy(x => x.RateCategoryId)
                                                .ToDictionary(g => g.Key, g => g.ToList());
            // tariff category details
            var tariffCategories = await _billingEngineRepository.GetAllTariffCategoriesAsync(cancellationToken);
            var tariffCategoriesDict = tariffCategories
                                       .GroupBy(x => x.Tariffcategoryid)
                                       .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Tariffcategoryid)
                                       .Select(x => new TariffCategoryViewModel
                                       {
                                           DueDayBasis = x.DueDayBasis,
                                           DueDay = x.DueDay,
                                       }).ToList());

            return new PreloadResult
            {
                FinYear = finYr,
                RateSlabDetails = rateSlabDetails,
                RateSlabDetailsDict = rateSlabDetailsDict,
                ComponentIdByRateSlab = componentIdByRateSlab,
                LookupDict = lookupDict,
                TariffRebateList = tariffRebateList,
                ComponentRebateList = componentRebateList,
                MeterReadings = meterReadings,
                MeterReadingsByMeter = meterReadingsByMeterDict,
                Consumers = consumers,
                ConsumerStatusDict = consumerStatusDict,
                ExistingBillConsumers = existingBillConsumers,
                Arrears = arrears,
                AdvanceAmounts = advanceAmounts,
                TariffByConsumer = tariffByConsumer.Where(kv => kv.Key.HasValue && kv.Value.HasValue)
                                    .ToDictionary(kv => kv.Key.Value, kv => kv.Value.Value),
                RateChartByCategory = rateChartByCategory,
                TariffCategoriesDict = tariffCategoriesDict
            };
        }

        // Build billing headers for a batch of consumers
        private List<BillingHeader> BuildHeadersForBatch(
            List<ConsumerUnitDto> batch,
            PreloadResult preload,
            int adminHierarchyId,
            int billGroupId,
            int yearId,
            int monthId,
            int serviceId,
            string userName,
            ref long currentBillNo,
            CancellationToken cancellationToken)
        {
            var headers = new List<BillingHeader>(batch.Count);

            foreach (var c in batch)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (preload.ExistingBillConsumers.Contains(c.ConsumerId))
                    continue;

                if (!preload.TariffByConsumer.TryGetValue(c.ConsumerId, out int tariffId))
                    continue;

                if (!preload.RateChartByCategory.TryGetValue(tariffId, out var ratecharts))
                    continue;

                var arrear = preload.Arrears.GetValueOrDefault(c.ConsumerId);

                var advance = preload.AdvanceAmounts.GetValueOrDefault(c.ConsumerId);


                // single-threaded increment of BillNo
                currentBillNo++;

                // compute bill (in-memory work inside generator)
                var (finalBills, slab) = _generateBill.Calculate_Gas_Bill_Amount(
                    c.ConsumerId,
                    c.ConsumeUnit,
                    ratecharts,
                    tariffId,
                    c.CorrectionFactor,
                    adminHierarchyId,
                    billGroupId,
                    c.MeterId,
                    yearId,
                    monthId,
                    preload.MeterReadings,
                    preload.LookupDict,
                    preload.ComponentRebateList,
                    preload.RateSlabDetailsDict,
                    preload.MeterReadingsByMeter,
                    preload.ComponentIdByRateSlab,
                    preload.RateSlabDetails,
                    preload.TariffRebateList,
                    preload.Consumers,
                    preload.ConsumerStatusDict,
                    preload.TariffCategoriesDict);

                if (finalBills == null || finalBills.Count == 0)
                    continue;

                var fbHeader = finalBills[0];
                //var fbTaxHeader = finalBills.FirstOrDefault(x => x.SlabType == RateSlabType.PX.ToString());
                var fbTaxHeader = finalBills.FirstOrDefault(x => x.ComponentCategoryType == (int)ComponentCategoryEnum.Tax);

                // Billing Header instance
                var header = CreateBillingHeader(
                    c, fbHeader, preload, adminHierarchyId, billGroupId,
                    yearId, monthId, serviceId, userName, currentBillNo, arrear, fbTaxHeader);

                var isRebate = finalBills?.FirstOrDefault(x => x.IsRebateApply == true)?.IsRebateApply;
                if (isRebate == null) isRebate = false;

                // Billing rebate details instance
                CreateBillingRebateDetail(header, fbHeader, isRebate, userName);

                decimal detailTotal = 0m;
                decimal totalSubsidy = fbHeader.TotalSubsidyAmount ?? 0;
                decimal totalRebate = fbHeader.TotalRebateamount ?? 0;

                foreach (var fb in finalBills)
                {
                    // Billing detail instance
                    var detail = CreateBillingDetail(fb, c.ConsumeUnit, userName, totalSubsidy, currentBillNo);

                    // Billing slab details instance
                    CreateBillingSlabDetail(detail, fb, slab, preload, userName, currentBillNo);

                    detailTotal += (decimal)detail.TotalPrice;
                    header.BillingDetails.Add(detail);
                }

                header.TotalBillAmount = detailTotal;
                header.TotalPayableAmount = detailTotal - totalSubsidy - totalRebate + arrear;
                if (advance > 0)
                {
                    header.CurrentDueAmount = header.TotalPayableAmount - advance;
                }
                else
                {
                    header.CurrentDueAmount = header.TotalPayableAmount;
                }

                // Billing arrear details instance
                if (arrear > 0)
                {
                    CreateBillingArrearDetail(header, fbHeader, userName);
                }

                headers.Add(header);
                preload.ExistingBillConsumers.Add(c.ConsumerId);

            }

            return headers;
        }

        // Bulk insert billing headers
        private async Task BulkInsertHeadersAsync(List<BillingHeader> headers, int batchSize, CancellationToken cancellationToken)
        {
            if (headers == null || headers.Count == 0) return;

            // Use a fresh DbContext for bulk operations.
            await _billingEngineRepository.BulkInsertBillGenerationAsync(headers, batchSize);
        }

        // DTO to carry preloaded reference data.
        private sealed class PreloadResult
        {
            public FinancialYearDetailViewModel? FinYear { get; init; }
            public List<Rateslabdetail>? RateSlabDetails { get; init; }
            public Dictionary<(int? slabId, long compId), List<RateslabdetailVM>> RateSlabDetailsDict { get; init; } = new();
            public Dictionary<int?, long> ComponentIdByRateSlab { get; init; } = new();
            public Dictionary<int, string> LookupDict { get; init; } = new();
            public List<TariffRebateVM> TariffRebateList { get; init; } = new();
            public List<RebateTariffMappingVM> ComponentRebateList { get; init; } = new();
            public List<Meterreading> MeterReadings { get; init; } = new();
            public Dictionary<string, List<Meterreading>> MeterReadingsByMeter { get; init; } = new();
            public List<ConsumerUnitDto> Consumers { get; init; } = new();
            public Dictionary<long, int> ConsumerStatusDict { get; init; } = new();
            public HashSet<long> ExistingBillConsumers { get; init; } = new();
            public Dictionary<long, decimal> Arrears { get; init; } = new();
            public Dictionary<long, decimal> AdvanceAmounts { get; init; } = new();
            public Dictionary<long, int> TariffByConsumer { get; init; } = new();
            public Dictionary<int, List<RateChartModelViewModel>> RateChartByCategory { get; init; } = new();
            public Dictionary<int, List<TariffCategoryViewModel>> TariffCategoriesDict { get; init; } = new();
        }

        // Create Billing Header instance
        private BillingHeader CreateBillingHeader(
            ConsumerUnitDto c,
            FinalBillModel fb,
            PreloadResult preload,
            int adminHierarchyId,
            int billGroupId,
            int yearId,
            int monthId,
            int serviceId,
            string userName,
            long billNo,
            decimal? arrear,
            FinalBillModel fbTaxHeader)
        {
            // get due date basis from tariff category details
            DateTime billDate = DateTime.UtcNow.Date;
            DateTime dueDate = DateTime.UtcNow.Date;
            var billDateAndDueDate = GetBillDateAndDueDate(billDate, dueDate, fb.DueDateBasis, fb.DueDay, preload.FinYear);

            return new BillingHeader
            {
                BillNo = billNo,
                ConsumerId = c.ConsumerId,
                TariffCategoryId = fb.Tariffcategoryid,
                DivisionId = adminHierarchyId,
                SubDivisionId = adminHierarchyId,
                AdminHierarchyId = adminHierarchyId,
                BillingGroupId = billGroupId,
                FinyearId = yearId,
                FinyearDetailId = monthId,
                TotalConsumtionUnit = c.ConsumeUnit,
                TotalRebateAmount = fb.TotalRebateamount,
                TotalSubsidyAmount = fb.TotalSubsidyAmount,
                BillStatus = BillStatus.Processed.ToString(),
                YearMonth = $"{preload.FinYear?.Monthname}-{preload.FinYear?.Finyearname}",
                BillDate = billDateAndDueDate.billDate,
                BillDueDate = billDateAndDueDate.dueDate,
                ArrearAmount = arrear,
                CurrentDueAmount = 0,
                ServiceId = serviceId,
                Createdby = userName,
                BillBasis = BillBasis.ACT.ToString(),
                TotalTaxAmount = fbTaxHeader?.TotalTaxAmount ?? 0,
                BillingDetails = new List<BillingDetail>(),
                GetBillingRebateDetails = new List<BillingRebateDetail>()
            };
        }

        // Create Billing Rebate Detail instance
        private void CreateBillingRebateDetail(
            BillingHeader header,
            FinalBillModel fb,
            bool? isRebate,
            string userName)
        {
            if (isRebate != true)
                return;

            if (fb.TariffPlanMappingRebateId <= 0)
                return;

            if (fb.RebateType != (int)RebateType.Rebate &&
                fb.RebateType != (int)RebateType.Subsidy)
                return;

            header.GetBillingRebateDetails.Add(new BillingRebateDetail
            {
                RebateId = fb.TariffPlanMappingRebateId,
                BillNo = header.BillNo,
                TariffCategoryId = header.TariffCategoryId,
                RebateAmount = fb.TariffPlanMappingRebateAmount ?? 0,
                SubsidyAmount = fb.TariffPlanMappingSubsidyAmount ?? 0,
                Createdby = userName
            });
        }

        // Create Billing Detail instance
        private BillingDetail CreateBillingDetail(
            FinalBillModel f,
            decimal consumeUnit,
            string userName,
            decimal totalSubsidy,
            long billNo)
        {
            return new BillingDetail
            {
                BillNo = billNo, // set later
                TariffCategoryId = f.Tariffcategoryid,
                TariffComponentId = f.Tariffcomponentid,
                SlabType = f.SlabType,
                UnitPercent = f.UnitPercentage,
                ComponentRebateId = f.ComponentRebateid,
                TotalPrice = f.TotalPrice + f.ComponentRebateamount,
                ComponentRebateAmount = f.ComponentRebateamount,
                UnitConsume = consumeUnit,
                CalculatedAmount = f.TotalPrice,
                DueAmount = f.TotalPrice - totalSubsidy,
                Createdby = userName,
                ComponentSubsidyAmount = f.ComponentSubsidyamount ?? 0,
                BillStatus = BillStatus.Processed.ToString(),
                GenerateBillSlabDetail = new List<BillingSlabDetail>()
            };
        }

        // Create Billing Slab Detail instances
        private void CreateBillingSlabDetail(
            BillingDetail detail,
            FinalBillModel f,
            List<DetailSlabRate> slabResults,
            PreloadResult preload,
            string userName,
            long billNo)
        {
            if (f.SlabType != RateSlabType.VR.ToString())
                return;

            if (!preload.ComponentIdByRateSlab.TryGetValue(f.RateSlabId, out var compId))
                return;

            if (!preload.RateSlabDetailsDict.TryGetValue((f.RateSlabId, compId), out var slabDefs))
                return;

            foreach (var rds in slabDefs)
            {
                var calc = slabResults.FirstOrDefault(s => s.rateSlabId == rds.Id);
                if (calc == null) continue;

                detail.GenerateBillSlabDetail.Add(new BillingSlabDetail
                {
                    BillNo = billNo,
                    MinUnit = rds.Minunit ?? 0,
                    MaxUnit = rds.Maxunit ?? 0,
                    UnitPrice = rds.Unitprice ?? 0,
                    ConsumeUnit = calc.unitConsume,
                    UnitAmount = calc.calculatedSlabPrice,
                    Createdby = userName,
                    RateSlabDetailId = rds.Id
                });
            }
        }

        // Create Billing Arrear Detail instance
        private void CreateBillingArrearDetail(
            BillingHeader header,
            FinalBillModel fb,
            string userName)
        {
            var lastBillInfo = _billingHeaderRepository.GetLastBillInfoByConsumerId(header.ConsumerId).Result;
            foreach (var item in lastBillInfo)
            {
                header.BillingArrearDetails.Add(new BillingArrearDetail
                {
                    BillNo = header.BillNo,
                    ArrearBillHeaderId = item.BillingHeaderId,
                    ArrearBillNo = item.BillNo,
                    ArrearAmount = item.DueAmount ?? 0,
                    BillDate = (DateTime)item.BillDate!,
                    Createdby = userName
                });
            }
        }

        // Get bill date and due date based on due date basis and due day
        private (DateTime billDate, DateTime dueDate) GetBillDateAndDueDate(DateTime billDate, DateTime dueDate, int? dueDateBasis, int? dueDay, FinancialYearDetailViewModel? FinYrDtl)
        {
            if (dueDateBasis == (int)DueDateType.SAMMON)
            {
                // For SAMMON, bill date is the first day of the month and due date is the last day of the month
                billDate = FinYrDtl!.Startdate.Date;
                dueDate = FinYrDtl.Enddate.Date;
            }
            else if (dueDateBasis == (int)DueDateType.FIXDATE)
            {
                // For FIXDATE, bill date is the first day of the month and due date is based on the fixed day
                billDate = FinYrDtl!.Startdate.Date;
                dueDate = FinYrDtl.Startdate.Date.AddDays(dueDay!.Value);
            }
            else if (dueDateBasis == (int)DueDateType.RELDATE)
            {
                // For RELDATE, due date is relative to the current date
                dueDate = DateTime.UtcNow.Date.AddDays(dueDay!.Value);
            }
            return (billDate, dueDate);
        }

        #endregion

    }
}