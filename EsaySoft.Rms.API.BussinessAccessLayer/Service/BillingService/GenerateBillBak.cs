using DocumentFormat.OpenXml.Wordprocessing;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Billing;
using EsaySoft.Rms.API.Utilities;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class GenerateBillBak
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IBillingEngineRepository _billingEngineRepository;
        private readonly ICalculatePercentageRate _calculatePercentageRate;
        public GenerateBillBak(EsaysoftRmsContext dbContext, IBillingEngineRepository billingEngineRepository, ICalculatePercentageRate calculatePercentageRate)
        {
            _dbContext = dbContext;
            _billingEngineRepository = billingEngineRepository;
            _calculatePercentageRate = calculatePercentageRate;
        }
        #region Energy
        public List<FinalBillModel> CalculateBillAmount(int conId, string consumerName,
                                                        decimal ConsumeUnit, List<RateChartModelViewModel> ratecharts,
                                                        int tc_id, bool isPFRuleApplied, decimal powerFactor,
                                                        decimal sanctionload, decimal mdkvah, decimal mdkwh,
                                                        decimal kwh1, decimal kwh2, decimal kwh3, decimal kwh4,
                                                        decimal kwh5, decimal kwh6, decimal kwh7, decimal kwh8,
                                                        decimal kvah1, decimal kvah2, decimal kvah3, decimal kvah4,
                                                        decimal kvah5, decimal kvah6, decimal kvah7, decimal kvah8,
                                                        decimal consumeUnitkvah, decimal correctionFactor,
                                                        int DivId, int SubDivId, int BillGrId, string MeterId,
                                                        int currYear, int currMonth, int monthId)
        {
            int icnt = 1, tariffRebateId = 0, tariffRebateCalculationType = 0;
            decimal ec_price = 0, rebatevalue = 0, totRebateAmt = 0, tariffplanmappingrebatevalue = 0, totTariffplanMappingRebateAmt = 0;
            decimal tot_amount = 0, totalPrice = 0, tariffRebateValue = 0;
            int rateSlabId, tariffCategoryId, ecRateSlabId, tariffComponentId, rebateid, rebatecalculationtype, tariffplanmappingrebateid;
            string uomdesc, componentType;

            List<FinalBillModel> finalbill = new List<FinalBillModel>();
            //Tariff wise rebate
            var tariffRebateDtails = (from rm in _dbContext.RebateTariffPlanMappings
                                      join r in _dbContext.RebateMasters on rm.RebateId equals r.RebateMasterId
                                      where rm.TariffCategoryId == tc_id
                                      && (rm.RebateStartMonthId <= monthId
                                      && rm.RebateEndMonthId >= monthId)
                                      select new
                                      {
                                          rebateid = rm.RebateId,
                                          rebatevalue = r.RebateValue,
                                          rebatecalculationtype = r.RebateCalculationType
                                      }).FirstOrDefault();
            if (tariffRebateDtails != null)
            {
                tariffRebateId = (int)tariffRebateDtails.rebateid;
                tariffRebateValue = tariffRebateDtails.rebatevalue;
                tariffRebateCalculationType = tariffRebateDtails.rebatecalculationtype;
            }
            foreach (RateChartModelViewModel model in ratecharts)
            {
                totalPrice = 0;
                FinalBillModel finalBillModel = new FinalBillModel();

                finalBillModel.SLNO = icnt;
                finalBillModel.ConsumerId = conId;
                finalBillModel.ConsumerName = consumerName;
                finalBillModel.RateCategoryDesc = model.RateCategoryDesc;
                finalBillModel.RateTypeLongDesc = model.RateTypeLongDesc;
                finalBillModel.SlabType = model.RateSlabType;
                finalBillModel.RateSlabId = model.RateSlabId;
                rateSlabId = model.RateSlabId; // rateslabid
                tariffCategoryId = model.RateCategoryId;
                finalBillModel.Tariffcomponentid = (int)model.RateTypeId;
                finalBillModel.Tariffcategoryid = model.RateCategoryId;
                finalBillModel.Divisionid = DivId;
                finalBillModel.Subdivisionid = SubDivId;
                finalBillModel.Billinggroupid = BillGrId;
                finalBillModel.ComponentRebateid = (int)model.ComponentRebateid;

                rebateid = (int)model.ComponentRebateid;
                rebatevalue = model.ComponentRebateValue ?? 0;
                rebatecalculationtype = model.RebateCalculationType ?? 0;
                uomdesc = model.UomDesc;

                string rebateCalculationType = _dbContext.Lookups.Where(l => l.Id == rebatecalculationtype).Select(x => x.Syscode).FirstOrDefault();

                if (model.RateSlabType == RateSlabType.FL.ToString())
                {   //--- for Flat rate calculation
                    //ec_price = consUnit * model.RateSlabPrice;
                    //var billCalculator = new CalculateFlatRate(_dbContext);
                    //totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId,
                    //                                                sanctionload, mdkvah, mdkwh,
                    //                                                tariffCategoryId, powerFactor,
                    //                                                consumeUnitkvah, correctionFactor,
                    //                                                uomdesc);

                    //finalBillModel.IsMMFCAdd = true;
                    //finalBillModel.IsAMFCAdd = true;

                    // rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }
                else if (model.RateSlabType == RateSlabType.FX.ToString())
                {   //--- for Fixed rate calculation
                    var billCalculator = new CalculateFixedRate(_dbContext);
                    totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, tariffCategoryId);

                    // rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }
                else if (model.RateSlabType == RateSlabType.PX.ToString())
                {   //--- for Percentage rate calculation based on energy charges/ component wise
                    //var billCalculator = new CalculatePercentageRate(_dbContext);
                    //var compSysCode = model.RateTypeSyscode;x => new { x.Unitprice, x.Unittype }
                    var percentageComponetId = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == rateSlabId).Select(x => x.PercentComponentid).FirstOrDefault();
                    //ecRateSlabId = ratecharts.Where(x => x.RateTypeId == percentageComponetId).Select(x => x.RateSlabId).FirstOrDefault();
                    var compPercentageDetail = ratecharts.Where(x => x.RateTypeId == percentageComponetId).Select(x => new { x.RateSlabId, x.RateSlabType }).FirstOrDefault();
                    ecRateSlabId = compPercentageDetail.RateSlabId;
                    componentType = compPercentageDetail.RateSlabType;
                    //totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, ecRateSlabId,
                    //                                                componentType, tariffCategoryId, kwh1,
                    //                                                kwh2, kwh3, kwh4, kwh5, kwh6, kwh7, kwh8,
                    //                                                kvah1, kvah2, kvah3, kvah4, kvah5, kvah6,
                    //                                                kvah7, kvah8, sanctionload, mdkvah, mdkwh,
                    //                                                powerFactor, consumeUnitkvah, correctionFactor,
                    //                                                uomdesc, model.RateSlabTypePeriodDesc, MeterId,
                    //                                                currYear, currMonth);

                    //finalBillModel.IsMMFCAdd = true;
                    //finalBillModel.IsAMFCAdd = true;
                    finalBillModel.TotalPrice = totalPrice;
                }
                else if (model.RateSlabType == RateSlabType.FA.ToString())
                {   //--- for Aditional Fixed rate calculation
                    var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == rateSlabId && i.Tariffcategoryid == tariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
                    var minSlabUnit = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == rateSlabId && i.ComponentId == componentId).Select(i => i.MinUnit).FirstOrDefault();
                    var validationApplied = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == rateSlabId).Select(i => i.ValidationApplied).FirstOrDefault();

                    if (validationApplied == false)
                    {   //----- Calculation for CESU ------
                        decimal excessLoadUnit = 0;
                        minSlabUnit = minSlabUnit == null ? 0 : minSlabUnit;
                        if (ConsumeUnit > minSlabUnit)
                        {
                            var billCalculator = new CalculateAditionalFixedRate(_dbContext);
                            totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, excessLoadUnit, tariffCategoryId, consumeUnitkvah);
                            finalBillModel.TotalPrice = totalPrice;
                        }
                    }
                    else
                    {
                        decimal validationValue = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == rateSlabId).Select(i => i.ValidationValue).FirstOrDefault().Value;
                        //-------- Calculation for MSEDCL ------------
                        if (sanctionload > validationValue)
                        {
                            decimal excessLoadUnit = (sanctionload - validationValue);
                            var billCalculator = new CalculateAditionalFixedRate(_dbContext);
                            totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, excessLoadUnit, tariffCategoryId, consumeUnitkvah);
                            //finalBillModel.TotalPrice = totalPrice;
                        }
                    }

                    // rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }
                else if (model.RateSlabType == RateSlabType.PF.ToString())
                {   //--- calculate PF rule
                    if (isPFRuleApplied == true)
                    {
                        var enrichPF = new EnrichPF(_dbContext);
                        decimal powerFactorRefVal = 0;

                        var pfCalculateUnits = (from con in _dbContext.Consumers
                                                join cts in _dbContext.Consumertariffcategorysupplytypes on con.Consumerid equals cts.Consumerid
                                                join tc in _dbContext.Tariffcategories on cts.Tariffcategoryid equals tc.TariffCategoryId
                                                join m in _dbContext.Meters on con.Meterid equals m.Meterid
                                                join mr in _dbContext.Meterreadings on m.Meterid equals mr.Meterid
                                                where tc.TariffCategoryId == tc_id && con.Consumerid == conId
                                                select new
                                                {
                                                    ConsId = con.Consumerid,
                                                    TariffcategoryId = tc.TariffCategoryId,
                                                    kwhvalueactualpwr = mr.Kwhvalueactualpwr,
                                                    kvahvalueapparentpwr = mr.Kvahvalueapparentpwr
                                                }).ToList();

                        foreach (var pf in pfCalculateUnits)
                        {
                            decimal kwhValueActualPower = Convert.ToDecimal(pf.kwhvalueactualpwr);
                            decimal kvahValueApparentPower = Convert.ToDecimal(pf.kvahvalueapparentpwr);
                            powerFactorRefVal = (kwhValueActualPower / kvahValueApparentPower);
                        }

                        decimal pfFlatPrice = enrichPF.CalculatePFAmount(tc_id, powerFactorRefVal);
                        if (powerFactor > powerFactorRefVal)
                        {
                            //Calculate Rebate
                            finalBillModel.TotalPrice = -pfFlatPrice;
                        }
                        else
                        {   // Calculate Penalty
                            finalBillModel.TotalPrice = pfFlatPrice;
                        }
                    }
                }
                else if (model.RateSlabType == RateSlabType.RR.ToString())
                {   //--- for Rebate rate calculation
                    var billCalculator = new CalculateRebateRate(_dbContext);
                    totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, consumeUnitkvah);

                    //finalBillModel.IsMMFCAdd = true;
                    //finalBillModel.IsAMFCAdd = true;
                    finalBillModel.TotalPrice = totalPrice;
                }
                else if (model.RateSlabType == RateSlabType.VR.ToString())
                {   //--- for Slab/Variable rate calculation
                    if (model.RateSlabTypePeriodDesc == PeriodType.YEARLY.ToString())
                    {
                        var billCalculator = new CalculateSlabRate(_dbContext);
                        totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, tariffCategoryId, kwh1,
                                                                        kwh2, kwh3, kwh4, kwh5, kwh6, kwh7, kwh8, kvah1,
                                                                        kvah2, kvah3, kvah4, kvah5, kvah6, kvah7, kvah8,
                                                                        consumeUnitkvah, correctionFactor,
                                                                        model.RateSlabTypePeriodDesc, MeterId,
                                                                        currYear, currMonth);
                    }
                    else
                    {
                        var billCalculator = new CalculateSlabRate(_dbContext);
                        totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, tariffCategoryId, kwh1,
                                                                        kwh2, kwh3, kwh4, kwh5, kwh6, kwh7, kwh8, kvah1,
                                                                        kvah2, kvah3, kvah4, kvah5, kvah6, kvah7, kvah8,
                                                                        consumeUnitkvah, correctionFactor,
                                                                        model.RateSlabTypePeriodDesc, MeterId,
                                                                        currYear, currMonth);
                    }

                    // rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }
                else if (model.RateSlabType == RateSlabType.MD.ToString())
                {
                    //--- for MD rate calculation
                    var billCalculator = new CalculateMDRate(_dbContext);
                    totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, sanctionload, mdkvah, mdkwh, powerFactor, tariffCategoryId, consumeUnitkvah);
                    finalBillModel.TotalPrice = totalPrice;
                }
                finalbill.Add(finalBillModel);

                var tot_bill_amt = finalbill.Sum(x => x.TotalPrice);

                // Tariff Rebate calculation
                if (tariffRebateCalculationType > 0)
                {
                    if (tariffRebateCalculationType == (int)RebateCalculationType.FIXAMT)
                    {
                        totTariffplanMappingRebateAmt = tariffRebateValue;
                    }
                    else if (tariffRebateCalculationType == (int)RebateCalculationType.PERC)
                    {
                        totTariffplanMappingRebateAmt = totalPrice * (tariffRebateValue / 100);
                    }
                    finalbill.Where(a => a.TariffPlanMappingRebateId > 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt);
                }
                else
                {
                    finalbill.Where(a => a.TariffPlanMappingRebateId == 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt);
                }

                finalBillModel.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt;
                finalbill.FirstOrDefault().TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt;


                var tot_bill_amt_after_rebate = tot_bill_amt - totTariffplanMappingRebateAmt;

                //finalbill.ForEach(s => s.TotalEnergyCharge = tot_amount);
                finalbill.ForEach(s => s.TotalBillAmount = tot_bill_amt_after_rebate);
                icnt++;
            }
            return finalbill;
        }

        #endregion

        #region Gas
        public (List<FinalBillModel>, List<DetailSlabRate>) CalculateGasBillAmount(int conId,
                                                        decimal ConsumeUnit, List<RateChartModelViewModel> ratecharts,
                                                        int tc_id, decimal correctionFactor,
                                                        int DivId, int SubDivId, int BillGrId, string MeterId,
                                                        int yearId, int monthId)
        {
            int icnt = 1, tariffRebateId = 0, tariffRebateCalculationType = 0, tariffSubsidyId = 0, tariffSubsidyCalculationType = 0;
            decimal ec_price = 0, rebatevalue = 0, totRebateAmt = 0, tariffplanmappingrebatevalue = 0, totTariffplanMappingRebateAmt = 0, totTariffplanMappingSubsidyAmt = 0;
            decimal tot_amount = 0, tariffRebateValue = 0, tariffSubsidyValue = 0, totalPrice = 0;
            int rateSlabId, tariffCategoryId, componentCategoryTypeId, ecRateSlabId, rebateType = 0, tariffComponentId, ComponentRebateid, rebatecalculationtype, tariffplanmappingrebateid;
            string uomdesc, componentType;

            List<FinalBillModel> finalbill = new List<FinalBillModel>();
            List<DetailSlabRate> slabRateDetails = new List<DetailSlabRate>();
            //Tariff wise rebate/subsidy
            var tariffRebateDtails = (from rm in _dbContext.RebateTariffPlanMappings
                                      join r in _dbContext.RebateMasters on rm.RebateId equals r.RebateMasterId
                                      where rm.TariffCategoryId == tc_id
                                      //&& r.RebateType == (int)RebateType.Rebate
                                      && (rm.RebateStartMonthId <= monthId
                                      && rm.RebateEndMonthId >= monthId)
                                      select new
                                      {
                                          rebateid = rm.RebateId,
                                          rebatevalue = r.RebateValue,
                                          rebatecalculationtype = r.RebateCalculationType,
                                          rebateType = r.RebateType
                                      }).FirstOrDefault();
            if (tariffRebateDtails != null)
            {
                tariffRebateId = (int)tariffRebateDtails.rebateid;
                tariffRebateValue = tariffRebateDtails.rebatevalue;
                tariffRebateCalculationType = tariffRebateDtails.rebatecalculationtype;
                rebateType = tariffRebateDtails.rebateType;
            }

            foreach (RateChartModelViewModel model in ratecharts)
            {
                FinalBillModel finalBillModel = new FinalBillModel();

                finalBillModel.SLNO = icnt;
                finalBillModel.ConsumerId = conId;
                finalBillModel.SlabType = model.RateSlabType;
                finalBillModel.RateSlabId = model.RateSlabId;
                finalBillModel.Tariffcomponentid = (int)model.RateTypeId;
                finalBillModel.Tariffcategoryid = model.RateCategoryId;
                finalBillModel.Divisionid = DivId;
                finalBillModel.Subdivisionid = SubDivId;
                finalBillModel.Billinggroupid = BillGrId;
                finalBillModel.TariffPlanMappingRebateId = tariffRebateId;
                //finalBillModel.TariffPlanMappingSubsidyId = tariffSubsidyId;
                finalBillModel.RebateType = rebateType;
                finalBillModel.ComponentRebateid = (int)(model.ComponentRebateid ?? 0);
                finalBillModel.ComponentCategoryType = model.ComponentCategoryTypeId;
                ComponentRebateid = (int)(model.ComponentRebateid ?? 0);
                rebatevalue = model.ComponentRebateValue ?? 0;
                rebatecalculationtype = model.RebateCalculationType ?? 0;
                uomdesc = model.UomDesc;
                rateSlabId = model.RateSlabId; // rateslabid
                tariffCategoryId = model.RateCategoryId;
                componentCategoryTypeId = model.ComponentCategoryTypeId ?? 0;

                string rebateCalculationType = _dbContext.Lookups.Where(l => l.Id == rebatecalculationtype).Select(x => x.Syscode).FirstOrDefault();

                if (model.RateSlabType == RateSlabType.FL.ToString())
                {   //--- for Flat rate calculation
                    //ec_price = consUnit * model.RateSlabPrice;
                    //var billCalculator = new CalculateFlatRate(_dbContext);
                    //totalPrice = billCalculator.CalculateGasTotalPrice(ConsumeUnit, rateSlabId,
                    //tariffCategoryId, correctionFactor, componentCategoryTypeId);
                    // rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.ComponentRebateamount = totRebateAmt;
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }
                else if (model.RateSlabType == RateSlabType.FX.ToString())
                {   //--- for Fixed rate calculation
                    var billCalculator = new CalculateFixedRate(_dbContext);
                    totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, tariffCategoryId);

                    // rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.ComponentRebateamount = totRebateAmt;
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }
                else if (model.RateSlabType == RateSlabType.PX.ToString())
                {   //--- for Percentage rate calculation based on energy charges/ component wise
                    //var billCalculator = new CalculatePercentageRate(_dbContext);
                    var percentageComponent = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == rateSlabId).Select(x => new { x.PercentComponentid, x.UnitPercentage }).FirstOrDefault();
                    var compPercentageDetail = ratecharts.Where(x => x.RateTypeId == percentageComponent?.PercentComponentid).Select(x => new { x.RateSlabId, x.RateSlabType }).FirstOrDefault();
                    ecRateSlabId = compPercentageDetail.RateSlabId;
                    componentType = compPercentageDetail.RateSlabType;
                    //totalPrice = billCalculator.CalculateGasTotalPrice(ConsumeUnit, rateSlabId, ecRateSlabId,
                    //                                                componentType, tariffCategoryId, correctionFactor,
                    //                                                uomdesc, model.RateSlabTypePeriodDesc, MeterId,
                    //                                                yearId, monthId, componentCategoryTypeId);
                    finalBillModel.UnitPercentage = percentageComponent.UnitPercentage;
                    finalBillModel.TotalPrice = totalPrice;
                    finalBillModel.ComponentTaxamount = totalPrice;
                }
                else if (model.RateSlabType == RateSlabType.VR.ToString())
                {   //--- for Slab/Variable rate calculation
                    var billCalculator = new CalculateSlabRate(_dbContext);
                    var (data, totPrice) = billCalculator.CalculateGasTotalPrice(ConsumeUnit, rateSlabId, tariffCategoryId,
                                                                    correctionFactor, MeterId, yearId, monthId);
                    totalPrice = totPrice;
                    slabRateDetails.AddRange(data);
                    //// rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.ComponentRebateamount = totRebateAmt;
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }

                finalbill.Add(finalBillModel);
                var tot_tax_amt = finalbill.Sum(x => x.ComponentTaxamount);
                var tot_component_rebate_amt = finalbill.Sum(x => x.ComponentRebateamount);
                var tot_component_subsidy_amt = finalbill.Sum(x => x.ComponentSubsidyamount);
                var tot_bill_amt = finalbill.Sum(x => x.TotalPrice);

                // Tariff Rebate calculation
                if (rebateType == (int)RebateType.Rebate)
                {
                    if (tariffRebateCalculationType > 0)
                    {
                        if (tariffRebateCalculationType == (int)RebateCalculationType.FIXAMT)
                        {
                            totTariffplanMappingRebateAmt = tariffRebateValue;
                        }
                        else if (tariffRebateCalculationType == (int)RebateCalculationType.PERC)
                        {
                            totTariffplanMappingRebateAmt = totalPrice * (tariffRebateValue / 100);
                        }
                        finalbill.Where(a => a.TariffPlanMappingRebateId > 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt);
                    }
                    else
                    {
                        finalbill.Where(a => a.TariffPlanMappingRebateId == 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt);
                    }
                }
                else if (rebateType == (int)RebateType.Subsidy)
                {
                    //Tariff Subsidy calculation
                    if (tariffRebateCalculationType > 0)
                    {
                        if (tariffRebateCalculationType == (int)RebateCalculationType.FIXAMT)
                        {
                            totTariffplanMappingSubsidyAmt = tariffRebateValue;
                        }
                        else if (tariffRebateCalculationType == (int)RebateCalculationType.PERC)
                        {
                            totTariffplanMappingSubsidyAmt = totalPrice * (tariffRebateValue / 100);
                        }
                        finalbill.Where(a => a.TariffPlanMappingRebateId > 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingSubsidyAmt);
                    }
                    else
                    {
                        finalbill.Where(a => a.TariffPlanMappingRebateId == 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingSubsidyAmt);
                    }
                }
                finalBillModel.TotalTaxAmount = (decimal)tot_tax_amt;

                //rebate
                finalBillModel.TotalRebateamount = tot_component_rebate_amt + totTariffplanMappingRebateAmt;
                finalBillModel.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt;
                //subsidy
                finalBillModel.TotalSubsidyAmount = tot_component_subsidy_amt + totTariffplanMappingSubsidyAmt;
                finalBillModel.TariffPlanMappingSubsidyAmount = totTariffplanMappingSubsidyAmt;

                finalbill.FirstOrDefault().TotalTaxAmount = (decimal)tot_tax_amt;

                //rebate
                finalbill.FirstOrDefault().TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt;
                finalbill.FirstOrDefault().TotalRebateamount = tot_component_rebate_amt + totTariffplanMappingRebateAmt;
                //subsidy
                finalbill.FirstOrDefault().TariffPlanMappingSubsidyAmount = totTariffplanMappingSubsidyAmt;
                finalbill.FirstOrDefault().TotalSubsidyAmount = tot_component_subsidy_amt + totTariffplanMappingSubsidyAmt;

                decimal tot_bill_amt_after_rebate = (tot_bill_amt - (tot_component_rebate_amt + totTariffplanMappingRebateAmt) - (tot_component_subsidy_amt + totTariffplanMappingSubsidyAmt)) ?? 0;

                //finalbill.ForEach(s => s.TotalEnergyCharge = tot_amount);
                finalbill.ForEach(s => s.TotalBillAmount = tot_bill_amt_after_rebate);
                icnt++;
            }
            return (finalbill, slabRateDetails);
        }

        public (List<FinalBillModel>, List<DetailSlabRate>) Calculate_Gas_Bill_Amount_1(
                                                            int conId, decimal ConsumeUnit, List<RateChartModelViewModel> ratecharts,
                                                            int? tc_id, decimal correctionFactor, int adminHierarchyId, int BillGrId,
                                                            string MeterId, int yearId, int monthId,
                                                            List<Meterreading> meterReadings,
                                                            Dictionary<int, string>? lookupDict,
                                                            List<RebateTariffMappingVM>? componentRebateList,
                                                            Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict,
                                                            Dictionary<string, List<Meterreading>> meterReadingsByMeterDict,
                                                            Dictionary<int?, long>? componentIdByRateSlab,
                                                            List<Rateslabdetail>? rateSlabDetails,
                                                            List<TariffRebateVM>? tariffRebateList,
                                                            CalculateFlatRate flatCalc, CalculateFixedRate fixedCalc,
                                                            CalculatePercentageRate percCalc, CalculateSlabRate slabCalc)
        {
            long tariffRebateId = tariffRebateList.FirstOrDefault().RebateId;
            decimal tariffRebateValue = tariffRebateList.FirstOrDefault()?.RebateValue ?? 0;
            int tariffRebateCalcType = tariffRebateList.FirstOrDefault()?.RebateCalculationType ?? 0;
            int rebateType = tariffRebateList.FirstOrDefault()?.RebateType ?? 0;

            decimal totalTax = 0;
            decimal totalComponentRebate = 0;
            decimal totalComponentSubsidy = 0, totTariffplanMappingRebateAmt = 0, totTariffplanMappingSubsidyAmt = 0;
            decimal totalBill = 0, rebatevalue;
            int rateSlabId, tariffCategoryId, componentCategoryTypeId, ecRateSlabId = 0, tariffComponentId, ComponentRebateid, rebatecalculationtypeid, tariffplanmappingrebateid;
            string uomdesc, componentType;
            List<FinalBillModel> finalbill = new();
            List<DetailSlabRate> slabDetails = new();

            int sl = 1;

            // ======================================
            // MAIN RATE LOOP (ZERO DB calls + O(n))
            // ======================================
            foreach (var model in ratecharts)
            {
                FinalBillModel bill = new();
                bill.SLNO = sl++;
                bill.ConsumerId = conId;
                bill.SlabType = model.RateSlabType;
                bill.RateSlabId = model.RateSlabId;
                bill.Tariffcomponentid = (int)model.RateTypeId;
                bill.Tariffcategoryid = model.RateCategoryId;
                bill.Divisionid = adminHierarchyId;
                bill.Subdivisionid = adminHierarchyId;
                bill.AdminHierarchyId = adminHierarchyId;
                bill.Billinggroupid = BillGrId;
                bill.TariffPlanMappingRebateId = (int)tariffRebateId;
                bill.RebateType = rebateType;
                bill.ComponentCategoryType = model.ComponentCategoryTypeId;
                bill.IsRebateApply = model.IsRebateApplicable;

                ComponentRebateid = componentRebateList.Where(r => r.TariffComponentId == model.RateTypeId && r.TariffCategoryId == model.RateCategoryId).FirstOrDefault() != null
                                    ? (int)componentRebateList.Where(r => r.TariffComponentId == model.RateTypeId && r.TariffCategoryId == model.RateCategoryId).FirstOrDefault().RebateId
                                    : 0;
                rebatevalue = componentRebateList.Where(r => r.TariffComponentId == model.RateTypeId && r.TariffCategoryId == model.RateCategoryId).FirstOrDefault() != null
                                    ? (decimal)componentRebateList.Where(r => r.TariffComponentId == model.RateTypeId && r.TariffCategoryId == model.RateCategoryId).FirstOrDefault().RebateValue
                                    : 0;
                rebatecalculationtypeid = componentRebateList.Where(r => r.TariffComponentId == model.RateTypeId && r.TariffCategoryId == model.RateCategoryId).FirstOrDefault() != null
                                    ? (int)componentRebateList.Where(r => r.TariffComponentId == model.RateTypeId && r.TariffCategoryId == model.RateCategoryId).FirstOrDefault().RebateCalculationTypeId
                                    : 0;

                bill.ComponentRebateid = ComponentRebateid;
                bill.TotalRebateamount = rebatevalue;

                uomdesc = model.UomDesc;
                rateSlabId = model.RateSlabId; // rateslabid
                tariffCategoryId = model.RateCategoryId;
                componentCategoryTypeId = model.ComponentCategoryTypeId ?? 0;

                decimal totalPrice = 0;
                decimal componentRebateAmt = 0;
                int TariffComponentId = (int)model.RateTypeId;
                string rebateCalcType = rebatecalculationtypeid > 0 ? lookupDict[rebatecalculationtypeid] : string.Empty;

                // FLAT RATE ---------------------------------------------------------
                if (model.RateSlabType == "FL")
                {
                    totalPrice = flatCalc.Calculate_Gas_Total_Price(
                        ConsumeUnit, model.RateSlabId, model.RateCategoryId, TariffComponentId,
                        correctionFactor, model.ComponentCategoryTypeId ?? 0, rateSlabDetailsDict);
                }
                // FIXED RATE --------------------------------------------------------
                else if (model.RateSlabType == "FX")
                {
                    totalPrice = fixedCalc.Calculate_Total_Price(
                        ConsumeUnit, model.RateSlabId, model.RateCategoryId, TariffComponentId, rateSlabDetailsDict);
                }
                // PERCENTAGE --------------------------------------------------------
                else if (model.RateSlabType == "PX")
                {
                    rateSlabId = model.RateSlabId;
                    var rate_slab_details_dict = rateSlabDetails
                        .GroupBy(x => x.RateSlabId).ToDictionary(g => g.Key, g => g
                            .Select(x => new { x.PercentComponentid, x.UnitPercentage })
                            .FirstOrDefault());

                    var rateChartsDict = ratecharts
                        .GroupBy(x => x.RateTypeId)
                        .ToDictionary(g => g.Key, g => g
                            .Select(x => new { x.RateSlabId, x.RateSlabType })
                            .FirstOrDefault());

                    var percentageComponent = rate_slab_details_dict[rateSlabId];
                    var compPercentageDetail =
                        rateChartsDict[percentageComponent.PercentComponentid.Value];

                    ecRateSlabId = compPercentageDetail.RateSlabId;
                    componentType = compPercentageDetail.RateSlabType;

                    totalPrice = percCalc.Calculate_Gas_Total_Price(
                                        ConsumeUnit, rateSlabId, ecRateSlabId,
                                        componentType, model.RateCategoryId, TariffComponentId,
                                        correctionFactor, model.UomDesc,
                                        model.RateSlabTypePeriodDesc,
                                        MeterId, yearId, monthId, model.ComponentCategoryTypeId ?? 0,
                                        meterReadings, meterReadingsByMeterDict, rateSlabDetails, rateSlabDetailsDict,
                                        componentIdByRateSlab);

                    bill.UnitPercentage = percentageComponent.UnitPercentage;
                    bill.ComponentTaxamount = totalPrice;
                }
                // VARIABLE / SLAB ---------------------------------------------------
                else if (model.RateSlabType == "VR")
                {
                    var (slabs, price) = slabCalc.Calculate_Gas_Total_Price_1(ConsumeUnit, model.RateSlabId,
                                                                            model.RateCategoryId, correctionFactor, yearId, monthId,
                                                                            meterReadings, meterReadingsByMeterDict,
                                                                            rateSlabDetailsDict, componentIdByRateSlab);

                    slabDetails.AddRange(slabs);
                    totalPrice = price;
                }

                // ------------------------------------
                // COMPONENT REBATE CALCULATION
                // ------------------------------------
                if (model.IsRebateApplicable == true)
                {
                    decimal val = rebatevalue;
                    componentRebateAmt = rebateCalcType switch
                    {
                        "FIXAMT" => val,
                        "PERC" => totalPrice * (val / 100),
                        _ => 0
                    };
                }

                bill.ComponentRebateamount = componentRebateAmt;
                bill.TotalPrice = totalPrice - componentRebateAmt;

                // Update totals incrementally
                totalComponentRebate += componentRebateAmt;
                totalComponentSubsidy += bill.ComponentSubsidyamount ?? 0;
                totalTax += bill.ComponentTaxamount ?? 0;
                totalBill += bill.TotalPrice;

                finalbill.Add(bill);
            }

            // ======================================
            // 4. APPLY TARIFF REBATE/SUBSIDY AT END (Only once)
            // ======================================
            decimal tariffFinalRebateAmt = 0, tariffFinalSubsidyAmt = 0;
            tariffCategoryId = ratecharts.FirstOrDefault()?.RateCategoryId ?? 0;
            var tariffRebateApplicable = tariffRebateList.FirstOrDefault(i => i.TariffCategoryId == tariffCategoryId);
            if (tariffRebateApplicable != null)
            {
                if (rebateType == (int)RebateType.Rebate)
                {
                    if (tariffRebateCalcType == (int)RebateCalculationType.FIXAMT)
                        tariffFinalRebateAmt = tariffRebateValue;
                    else if (tariffRebateCalcType == (int)RebateCalculationType.PERC)
                        tariffFinalRebateAmt = totalBill * (tariffRebateValue / 100);
                }
                else if (rebateType == (int)RebateType.Subsidy)
                {
                    if (tariffRebateCalcType == (int)RebateCalculationType.FIXAMT)
                        tariffFinalSubsidyAmt = tariffRebateValue;
                    else if (tariffRebateCalcType == (int)RebateCalculationType.PERC)
                        tariffFinalSubsidyAmt = totalBill * (tariffRebateValue / 100);
                }
            }
            // Assign to finalbill record 
            if (finalbill != null && finalbill.Count > 0)
            {
                finalbill.ForEach(item =>
                {
                    item.TotalTaxAmount = totalTax;
                    item.TariffPlanMappingRebateAmount = tariffFinalRebateAmt;
                    item.TotalRebateamount = totalComponentRebate + tariffFinalRebateAmt;
                    item.TariffPlanMappingSubsidyAmount = tariffFinalSubsidyAmt;
                    item.TotalSubsidyAmount = totalComponentSubsidy + tariffFinalSubsidyAmt;
                    item.TotalBillAmount = totalBill - tariffFinalRebateAmt - tariffFinalSubsidyAmt;
                });
            }

            return (finalbill, slabDetails);
        }


        //===========================================================================================
        // Optimized, split and lower-allocation version of Calculate_Gas_Bill_Amount and small helpers.
        // Replace the original method with the code below (inside the same GenerateBill class).
        //===========================================================================================
        public (List<FinalBillModel>, List<DetailSlabRate>) Calculate_Gas_Bill_Amount(
                int conId,
                decimal ConsumeUnit,
                List<RateChartModelViewModel> ratecharts,
                int? tc_id,
                decimal correctionFactor,
                int adminHierarchyId,
                int BillGrId,
                string MeterId,
                int yearId,
                int monthId,
                List<Meterreading> meterReadings,
                Dictionary<int, string>? lookupDict,
                List<RebateTariffMappingVM>? componentRebateList,
                Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict,
                Dictionary<string, List<Meterreading>> meterReadingsByMeterDict,
                Dictionary<int?, long>? componentIdByRateSlab,
                List<Rateslabdetail>? rateSlabDetails,
                List<TariffRebateVM>? tariffRebateList,
                List<ConsumerUnitDto>? consumerList,
                Dictionary<int, int> consumerStatusDict,
                CalculateFlatRate flatCalc,
                CalculateFixedRate fixedCalc,
                CalculatePercentageRate percCalc,
                CalculateSlabRate slabCalc)
        {
            // Defensive defaults
            if (ratecharts == null || ratecharts.Count == 0)
                return (new List<FinalBillModel>(), new List<DetailSlabRate>());

            tariffRebateList ??= new List<TariffRebateVM>();
            componentRebateList ??= new List<RebateTariffMappingVM>();
            rateSlabDetails ??= new List<Rateslabdetail>();
            lookupDict ??= new Dictionary<int, string>();
            consumerStatusDict ??= new Dictionary<int, int>();

            // get consumer status id (ACTIVE, TD, PD)
            //int consumerStatusId = consumerStatusDict.TryGetValueOrD (conId, out int statusId);
            int consumerStatusId = consumerStatusDict.GetValueOrDefault(conId);

            // extract tariff rebate summary (caller typically passes prefiltered list)
            var tariffRebateSummary = tariffRebateList.FirstOrDefault();
            long tariffRebateId = tariffRebateSummary?.RebateId ?? 0;
            decimal tariffRebateValue = tariffRebateSummary?.RebateValue ?? 0m;
            int tariffRebateCalcType = tariffRebateSummary?.RebateCalculationType ?? 0;
            int rebateType = tariffRebateSummary?.RebateType ?? 0;

            // Precompute small lookup maps once (O(n) upfront, O(1) per model)
            var compRebateMap = BuildComponentRebateMap(componentRebateList);
            var rateSlabPercentMap = BuildRateSlabPercentMap(rateSlabDetails);
            var rateChartByType = BuildRateChartByType(ratecharts);

            var finalbill = new List<FinalBillModel>(ratecharts.Count);
            var slabDetails = new List<DetailSlabRate>();

            decimal totalTax = 0m;
            decimal totalComponentRebate = 0m;
            decimal totalComponentSubsidy = 0m;
            decimal totalBill = 0m;

            for (int i = 0; i < ratecharts.Count; i++)
            {
                var model = ratecharts[i];

                var bill = new FinalBillModel
                {
                    SLNO = i + 1,
                    ConsumerId = conId,
                    SlabType = model.RateSlabType,
                    RateSlabId = model.RateSlabId,
                    Tariffcomponentid = (int)model.RateTypeId,
                    Tariffcategoryid = model.RateCategoryId,
                    Divisionid = adminHierarchyId,
                    Subdivisionid = adminHierarchyId,
                    AdminHierarchyId = adminHierarchyId,
                    Billinggroupid = BillGrId,
                    TariffPlanMappingRebateId = (int)tariffRebateId,
                    RebateType = rebateType,
                    ComponentCategoryType = model.ComponentCategoryTypeId,
                    IsRebateApply = model.IsRebateApplicable
                };

                // component rebate lookup (single map access)
                compRebateMap.TryGetValue(((long)model.RateTypeId, model.RateCategoryId), out var compRebate);
                if (compRebate != null)
                {
                    bill.ComponentRebateid = (int)compRebate.RebateId;
                    bill.TotalRebateamount = compRebate.RebateValue;
                }
                else
                {
                    bill.ComponentRebateid = 0;
                    bill.TotalRebateamount = 0;
                }

                int rateSlabId = model.RateSlabId;
                int tariffCategoryId = model.RateCategoryId;
                int componentCategoryTypeId = model.ComponentCategoryTypeId ?? 0;
                int tariffComponentId = (int)model.RateTypeId;
                decimal componentRebateAmt = 0m;
                decimal totalPrice = 0m;
                // Calculation based on FX for TD consumer
                if (consumerStatusId == (int)ConsumerStatusEnum.TemporarilyDisconnected && ConsumeUnit == 0)
                {
                    totalPrice = fixedCalc.Calculate_Total_Price(ConsumeUnit, rateSlabId, tariffCategoryId,
                                                        tariffComponentId, rateSlabDetailsDict);
                }
                else
                {
                    // Choose calculator by slab type (use pre-created calculators)
                    var slabType = model.RateSlabType;
                    if (string.Equals(slabType, "FL", StringComparison.OrdinalIgnoreCase))
                    {
                        totalPrice = flatCalc.Calculate_Gas_Total_Price(
                            ConsumeUnit, rateSlabId, tariffCategoryId, tariffComponentId,
                            correctionFactor, componentCategoryTypeId, rateSlabDetailsDict);

                        if (componentCategoryTypeId == (int)ComponentCategoryEnum.Tax)
                            bill.ComponentTaxamount = totalPrice;
                    }
                    else if (string.Equals(slabType, "FX", StringComparison.OrdinalIgnoreCase))
                    {
                        totalPrice = fixedCalc.Calculate_Total_Price(
                           ConsumeUnit, rateSlabId, tariffCategoryId,
                           tariffComponentId, rateSlabDetailsDict);
                    }
                    else if (string.Equals(slabType, "PX", StringComparison.OrdinalIgnoreCase))
                    {
                        // Percentage component requires percent-component lookup from rate slab details + ratecharts
                        if (rateSlabPercentMap.TryGetValue(rateSlabId, out var pctInfo) && pctInfo.PercentComponentId.HasValue)
                        {
                            var percentCompId = pctInfo.PercentComponentId.Value;
                            if (rateChartByType.TryGetValue(percentCompId, out var compDetail))
                            {
                                int ecRateSlabId = compDetail.RateSlabId;
                                string componentType = compDetail.RateSlabType;
                                totalPrice = percCalc.Calculate_Gas_Total_Price(
                                    ConsumeUnit, rateSlabId, ecRateSlabId,
                                    componentType, tariffCategoryId, tariffComponentId,
                                    correctionFactor, model.UomDesc,
                                    model.RateSlabTypePeriodDesc,
                                    MeterId, yearId, monthId, componentCategoryTypeId,
                                    meterReadings, meterReadingsByMeterDict, rateSlabDetails, rateSlabDetailsDict,
                                    componentIdByRateSlab);

                                bill.UnitPercentage = pctInfo.UnitPercentage;
                                bill.ComponentTaxamount = totalPrice;
                            }
                            else
                            {
                                totalPrice = 0m;
                            }
                        }
                        else
                        {
                            totalPrice = 0m;
                        }
                    }
                    else if (string.Equals(slabType, "VR", StringComparison.OrdinalIgnoreCase))
                    {
                        var (slabs, price) = slabCalc.Calculate_Gas_Total_Price_1(
                            ConsumeUnit, rateSlabId, tariffCategoryId, correctionFactor, yearId, monthId,
                            meterReadings, meterReadingsByMeterDict, rateSlabDetailsDict, componentIdByRateSlab);

                        if (slabs != null && slabs.Count > 0)
                            slabDetails.AddRange(slabs);
                        totalPrice = price;
                    }
                    else
                    {
                        // Unknown types default to 0
                        totalPrice = 0m;
                    }

                    // component rebate calculation (fast)
                    if ((model.IsRebateApplicable == true) && compRebate != null)
                    {
                        var calcTypeId = compRebate.RebateCalculationTypeId ?? 0;
                        if (calcTypeId > 0 && lookupDict.TryGetValue(calcTypeId, out var calcType))
                        {
                            if (string.Equals(calcType, "FIXAMT", StringComparison.OrdinalIgnoreCase))
                                componentRebateAmt = (decimal)compRebate.RebateValue;
                            else if (string.Equals(calcType, "PERC", StringComparison.OrdinalIgnoreCase))
                                componentRebateAmt = (decimal)(totalPrice * (compRebate.RebateValue / 100m));
                        }
                    }
                }
                bill.ComponentRebateamount = componentRebateAmt;
                bill.TotalPrice = totalPrice - componentRebateAmt;

                // update running totals (no LINQ)
                totalComponentRebate += componentRebateAmt;
                totalComponentSubsidy += bill.ComponentSubsidyamount ?? 0m;
                totalTax += bill.ComponentTaxamount ?? 0m;
                totalBill += bill.TotalPrice;

                finalbill.Add(bill);
            } // end loop

            // Apply tariff rebate/subsidy once (based on category)
            decimal tariffFinalRebateAmt = 0m, tariffFinalSubsidyAmt = 0m;
            int firstCategory = ratecharts[0].RateCategoryId;
            var tariffApplicable = tariffRebateList?.FirstOrDefault(t => t.TariffCategoryId == firstCategory);

            if (tariffApplicable != null)
            {
                if (tariffApplicable.RebateType == (int)RebateType.Rebate)
                {
                    if (tariffApplicable.RebateCalculationType == (int)RebateCalculationType.FIXAMT)
                        tariffFinalRebateAmt = tariffApplicable.RebateValue;
                    else if (tariffApplicable.RebateCalculationType == (int)RebateCalculationType.PERC)
                        tariffFinalRebateAmt = totalBill * (tariffApplicable.RebateValue / 100m);
                }
                else if (tariffApplicable.RebateType == (int)RebateType.Subsidy)
                {
                    if (tariffApplicable.RebateCalculationType == (int)RebateCalculationType.FIXAMT)
                        tariffFinalSubsidyAmt = tariffApplicable.RebateValue;
                    else if (tariffApplicable.RebateCalculationType == (int)RebateCalculationType.PERC)
                        tariffFinalSubsidyAmt = totalBill * (tariffApplicable.RebateValue / 100m);
                }
            }

            // Finalize per-item results in tight for-loop
            for (int i = 0; i < finalbill.Count; i++)
            {
                var item = finalbill[i];
                item.TotalTaxAmount = totalTax;
                item.TariffPlanMappingRebateAmount = tariffFinalRebateAmt;
                item.TotalRebateamount = totalComponentRebate + tariffFinalRebateAmt;
                item.TariffPlanMappingSubsidyAmount = tariffFinalSubsidyAmt;
                item.TotalSubsidyAmount = totalComponentSubsidy + tariffFinalSubsidyAmt;
                item.TotalBillAmount = totalBill - tariffFinalRebateAmt - tariffFinalSubsidyAmt;
            }

            return (finalbill, slabDetails);
        }

        /// <summary>
        /// Build component rebate map keyed by (TariffComponentId, TariffCategoryId).
        /// </summary>
        private static Dictionary<(long compId, int? catId), RebateTariffMappingVM> BuildComponentRebateMap(List<RebateTariffMappingVM> list)
        {
            var dict = new Dictionary<(long, int?), RebateTariffMappingVM>(list.Count);
            if (list == null) return dict;
            foreach (var r in list)
            {
                var key = ((long)(r.TariffComponentId ?? 0L), r.TariffCategoryId);
                // last-wins; list expected small
                dict[key] = r;
            }
            return dict;
        }

        /// <summary>
        /// Map Rateslabid -> (Percentcomponentid, Unitpercentage)
        /// </summary>
        private static Dictionary<int, (int? PercentComponentId, decimal? UnitPercentage)> BuildRateSlabPercentMap(List<Rateslabdetail> list)
        {
            var d = new Dictionary<int, (int?, decimal?)>();
            if (list == null) return d;
            foreach (var r in list)
            {
                int? id = r.RateSlabId;
                if (!d.ContainsKey((int)id))
                    d[(int)id] = ((int?)r.PercentComponentid, r.UnitPercentage);
            }
            return d;
        }

        /// <summary>
        /// Map RateTypeId -> representative RateChartModelViewModel (for PX lookup)
        /// </summary>
        private static Dictionary<long, RateChartModelViewModel> BuildRateChartByType(List<RateChartModelViewModel> ratecharts)
        {
            var d = new Dictionary<long, RateChartModelViewModel>(ratecharts.Count);
            if (ratecharts == null) return d;
            foreach (var rc in ratecharts)
            {
                d[(long)rc.RateTypeId] = rc;
            }
            return d;
        }


        #endregion

        #region GasBillSimulator
        public (List<FinalBillModel>, List<DetailSlabRate>) SimulatorCalculateGasBillAmount(decimal ConsumeUnit, decimal TotalReading,
                                                        List<RateChartModelViewModel> ratecharts,
                                                        int tc_id, decimal mf)
        {
            int icnt = 1, tariffRebateId = 0, tariffRebateCalculationType = 0, rebateType = 0, tariffSubsidyId = 0, tariffSubsidyCalculationType = 0;
            decimal ec_price = 0, rebatevalue = 0, totRebateAmt = 0, tariffplanmappingrebatevalue = 0, totTariffplanMappingRebateAmt = 0;
            decimal tot_amount = 0, tariffRebateValue = 0, totalPrice = 0, tariffSubsidyValue = 0, totTariffplanMappingSubsidyAmt = 0;
            int rateSlabId, tariffCategoryId, componentCategoryTypeId, ecRateSlabId, tariffComponentId, ComponentRebateid, rebatecalculationtype, tariffplanmappingrebateid;
            string uomdesc, componentType;

            List<FinalBillModel> finalbill = new List<FinalBillModel>();
            List<DetailSlabRate> slabRateDetails = new List<DetailSlabRate>();
            //Tariff wise rebate/subsidy
            var tariffRebateDtails = (from rm in _dbContext.RebateTariffPlanMappings
                                      join r in _dbContext.RebateMasters on rm.RebateId equals r.RebateMasterId
                                      where rm.TariffCategoryId == tc_id
                                      //&& r.RebateType == (int)RebateType.Rebate
                                      //&& (rm.RebateStartMonthId <= monthId
                                      //&& rm.RebateEndMonthId >= monthId)
                                      select new
                                      {
                                          rebateid = rm.RebateId,
                                          rebatevalue = r.RebateValue,
                                          rebatecalculationtype = r.RebateCalculationType,
                                          rebateType = r.RebateType
                                      }).FirstOrDefault();
            if (tariffRebateDtails != null)
            {
                tariffRebateId = (int)tariffRebateDtails.rebateid;
                tariffRebateValue = tariffRebateDtails.rebatevalue;
                tariffRebateCalculationType = tariffRebateDtails.rebatecalculationtype;
                rebateType = tariffRebateDtails.rebateType;
            }

            foreach (RateChartModelViewModel model in ratecharts)
            {
                FinalBillModel finalBillModel = new FinalBillModel();

                finalBillModel.SLNO = icnt;
                finalBillModel.SlabType = model.RateSlabType;
                finalBillModel.RateSlabId = model.RateSlabId;
                finalBillModel.Tariffcomponentid = (int)model.RateTypeId;
                finalBillModel.Tariffcategoryid = model.RateCategoryId;
                finalBillModel.Tariffcomponentdesc = model.Tariffcomponentdesc;
                finalBillModel.TariffPlanMappingRebateId = tariffRebateId;
                finalBillModel.RebateType = rebateType;
                finalBillModel.ComponentRebateid = (int)(model.ComponentRebateid ?? 0);
                finalBillModel.ComponentCategoryType = model.ComponentCategoryTypeId;
                ComponentRebateid = (int)(model.ComponentRebateid ?? 0);
                rebatevalue = model.ComponentRebateValue ?? 0;
                rebatecalculationtype = model.RebateCalculationType ?? 0;
                uomdesc = model.UomDesc ?? string.Empty;
                rateSlabId = model.RateSlabId; // rateslabid
                tariffCategoryId = model.RateCategoryId;
                componentCategoryTypeId = model.ComponentCategoryTypeId ?? 0;

                string rebateCalculationType = _dbContext.Lookups.Where(l => l.Id == rebatecalculationtype).Select(x => x.Syscode).FirstOrDefault();

                if (model.RateSlabType == RateSlabType.FL.ToString())
                {   //--- for Flat rate calculation
                    //ec_price = consUnit * model.RateSlabPrice;
                    //var billCalculator = new CalculateFlatRate(_dbContext);
                    //totalPrice = billCalculator.CalculateGasTotalPrice(ConsumeUnit, rateSlabId, tariffCategoryId, mf, componentCategoryTypeId);

                    // rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.ComponentRebateamount = totRebateAmt;
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }
                else if (model.RateSlabType == RateSlabType.FX.ToString())
                {   //--- for Fixed rate calculation
                    var billCalculator = new CalculateFixedRate(_dbContext);
                    totalPrice = billCalculator.CalculateTotalPrice(ConsumeUnit, rateSlabId, tariffCategoryId);

                    // rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.ComponentRebateamount = totRebateAmt;
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }
                else if (model.RateSlabType == RateSlabType.PX.ToString())
                {   //--- for Percentage rate calculation based on energy charges/ component wise
                    //var billCalculator = new CalculatePercentageRate(_dbContext, _billingEngineRepository);
                    var percentageComponent = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == rateSlabId).Select(x => new { x.PercentComponentid, x.UnitPercentage }).FirstOrDefault();
                    var compPercentageDetail = ratecharts.Where(x => x.RateTypeId == percentageComponent?.PercentComponentid).Select(x => new { x.RateSlabId, x.RateSlabType }).FirstOrDefault();
                    ecRateSlabId = compPercentageDetail.RateSlabId;
                    componentType = compPercentageDetail.RateSlabType;
                    totalPrice = _calculatePercentageRate.CalculateGasSimulatorTotalPrice(ConsumeUnit, TotalReading, rateSlabId, ecRateSlabId, tariffCategoryId, mf, componentType, componentCategoryTypeId);

                    finalBillModel.UnitPercentage = percentageComponent?.UnitPercentage;
                    finalBillModel.TotalPrice = totalPrice;
                    finalBillModel.ComponentTaxamount = totalPrice;
                }
                else if (model.RateSlabType == RateSlabType.VR.ToString())
                {   //--- for Slab/Variable rate calculation
                    var billCalculator = new CalculateSlabRate(_dbContext);
                    var (data, totPrice) = billCalculator.CalculateGasSimulatorTotalPrice(ConsumeUnit, TotalReading, rateSlabId, tariffCategoryId, mf);
                    totalPrice = totPrice;
                    slabRateDetails.AddRange(data);
                    //// rebate calculation
                    if (model.IsRebateApplicable == true)
                    {
                        if (rebateCalculationType != null)
                        {
                            if (rebateCalculationType == RebateCalculationType.FIXAMT.ToString())
                            {
                                totRebateAmt = rebatevalue;
                            }
                            else if (rebateCalculationType == RebateCalculationType.PERC.ToString())
                            {
                                totRebateAmt = totalPrice * (rebatevalue / 100);
                            }
                            finalbill.Where(a => a.ComponentRebateid > 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                        else
                        {
                            finalbill.Where(a => a.ComponentRebateid == 0).ToList().ForEach(x => x.ComponentRebateamount = totRebateAmt);
                        }
                    }
                    finalBillModel.ComponentRebateamount = totRebateAmt;
                    finalBillModel.TotalPrice = totalPrice - totRebateAmt;
                }

                finalbill.Add(finalBillModel);
                var tot_tax_amt = finalbill.Sum(x => x.ComponentTaxamount);
                var tot_component_rebate_amt = finalbill.Sum(x => x.ComponentRebateamount);
                var tot_component_subsidy_amt = finalbill.Sum(x => x.ComponentSubsidyamount);
                var tot_bill_amt = finalbill.Sum(x => x.TotalPrice);

                // Tariff Rebate calculation
                if (rebateType == (int)RebateType.Rebate)
                {
                    if (tariffRebateCalculationType > 0)
                    {
                        if (tariffRebateCalculationType == (int)RebateCalculationType.FIXAMT)
                        {
                            totTariffplanMappingRebateAmt = tariffRebateValue;
                        }
                        else if (tariffRebateCalculationType == (int)RebateCalculationType.PERC)
                        {
                            totTariffplanMappingRebateAmt = totalPrice * (tariffRebateValue / 100);
                        }
                        finalbill.Where(a => a.TariffPlanMappingRebateId > 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt);
                    }
                    else
                    {
                        finalbill.Where(a => a.TariffPlanMappingRebateId == 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt);
                    }
                }
                else if (rebateType == (int)RebateType.Subsidy)
                {
                    //Tariff Subsidy calculation
                    if (tariffRebateCalculationType > 0)
                    {
                        if (tariffRebateCalculationType == (int)RebateCalculationType.FIXAMT)
                        {
                            totTariffplanMappingSubsidyAmt = tariffRebateValue;
                        }
                        else if (tariffRebateCalculationType == (int)RebateCalculationType.PERC)
                        {
                            totTariffplanMappingSubsidyAmt = totalPrice * (tariffRebateValue / 100);
                        }
                        finalbill.Where(a => a.TariffPlanMappingRebateId > 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingSubsidyAmt);
                    }
                    else
                    {
                        finalbill.Where(a => a.TariffPlanMappingRebateId == 0).ToList().ForEach(x => x.TariffPlanMappingRebateAmount = totTariffplanMappingSubsidyAmt);
                    }
                }

                finalBillModel.TotalTaxAmount = (decimal)tot_tax_amt;
                //finalBillModel.TotalRebateamount = tot_component_rebate_amt + totTariffplanMappingRebateAmt;
                //finalBillModel.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt;
                //finalbill.FirstOrDefault().TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt;
                //finalbill.FirstOrDefault().TotalRebateamount = tot_component_rebate_amt + totTariffplanMappingRebateAmt;
                //finalbill.FirstOrDefault().TotalTaxAmount = tot_tax_amt;

                //finalBillModel.TariffPlanMappingSubsidyAmount = totTariffplanMappingSubsidyAmt;
                //finalbill.FirstOrDefault().TotalSubsidyAmount = tot_component_subsidy_amt + totTariffplanMappingSubsidyAmt;

                //decimal tot_bill_amt_after_rebate = (tot_bill_amt - (tot_component_rebate_amt + totTariffplanMappingRebateAmt)) ?? 0;
                //---------------------------
                //rebate
                finalBillModel.TotalRebateamount = tot_component_rebate_amt + totTariffplanMappingRebateAmt;
                finalBillModel.TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt;
                //subsidy
                finalBillModel.TotalSubsidyAmount = tot_component_subsidy_amt + totTariffplanMappingSubsidyAmt;
                finalBillModel.TariffPlanMappingSubsidyAmount = totTariffplanMappingSubsidyAmt;

                finalbill.FirstOrDefault().TotalTaxAmount = (decimal)tot_tax_amt;

                //rebate
                finalbill.FirstOrDefault().TariffPlanMappingRebateAmount = totTariffplanMappingRebateAmt;
                finalbill.FirstOrDefault().TotalRebateamount = tot_component_rebate_amt + totTariffplanMappingRebateAmt;
                //subsidy
                finalbill.FirstOrDefault().TariffPlanMappingSubsidyAmount = totTariffplanMappingSubsidyAmt;
                finalbill.FirstOrDefault().TotalSubsidyAmount = tot_component_subsidy_amt + totTariffplanMappingSubsidyAmt;

                decimal tot_bill_amt_after_rebate = (tot_bill_amt - (tot_component_rebate_amt + totTariffplanMappingRebateAmt) - (tot_component_subsidy_amt + totTariffplanMappingSubsidyAmt)) ?? 0;

                //----------------------------
                //finalbill.ForEach(s => s.TotalEnergyCharge = tot_amount);
                finalbill.ForEach(s => s.TotalBillAmount = tot_bill_amt_after_rebate);
                icnt++;
            }
            return (finalbill, slabRateDetails);
        }
        #endregion
    }
}