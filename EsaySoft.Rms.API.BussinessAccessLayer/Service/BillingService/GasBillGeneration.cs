using DocumentFormat.OpenXml.Spreadsheet;
using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Billing;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class GasBillGeneration : IGasBillGeneration
    {
        //private readonly IDbContextFactory<EsaysoftRmsContext> _dbContextFactory;
        private readonly ILogger<GasBillGeneration> _logger;
        protected readonly ISignedInUserService _signedInUserService;

        public GasBillGeneration(ILogger<GasBillGeneration> logger,
                                ISignedInUserService signedInUserService)
        {
            _logger = logger;
            _signedInUserService = signedInUserService;
        }

        #region Helper Methods & DTOs

        /// <summary>
        /// Build in-memory ratecharts list from preloaded master tables (no DB calls).
        /// </summary>
        private List<RateChartModelViewModel> BuildRateChartsInMemory(int tariffCategoryId, int monthId,
            List<Tariffcategorytariffcomponent> allTctcs,
            List<Tariffcomponent> allTariffComponents,
            List<Rateslab> allRateSlabs,
            List<Lookup> allLookups,
            List<RebateTariffMapping> allRebateTariffMappings,
            List<RebateMaster> allRebateMasters,
            List<Tariffcomponentcategoryrateslab> allTariffcomponentcategoryrateslabs)
        {
            var ratecharts = new List<RateChartModelViewModel>();

            // Filter relevant mappings
            var tctcForCategory = allTctcs.Where(t => t.Tariffcategoryid == tariffCategoryId).ToList();
            int slno = 1;
            foreach (var t in tctcForCategory)
            {
                var tcomp = allTariffComponents.FirstOrDefault(tc => tc.TariffComponentId == t.Tariffcomponentid);
                if (tcomp == null) continue;

                // find rateslabs for this tcc
                var tccrs = allTariffcomponentcategoryrateslabs.Where(r => r.Tariffcategoryid == t.Tariffcategoryid && r.Tariffcomponentid == t.Tariffcomponentid).ToList();
                foreach (var rc in tccrs)
                {
                    var rateSlab = allRateSlabs.FirstOrDefault(rs => rs.Rateslabid == rc.Rateslabid);
                    if (rateSlab == null) continue;

                    var lk = allLookups.FirstOrDefault(l => l.Id == rateSlab.Rateslabtypeperiodid);

                    int rebateId = 0; decimal rebateValue = 0m; int rebateCalcType = 0;
                    int subsidyId = 0; decimal subsidyValue = 0m; int subsidyCalcType = 0;

                    if ((bool)t.IsRebateApplicable)
                    {
                        var rebateDetail = (from rm in allRebateTariffMappings
                                            join r in allRebateMasters on rm.RebateId equals r.RebateMasterId
                                            where rm.TariffComponentId == t.Tariffcomponentid
                                                  && r.RebateType == (int)RebateType.Rebate
                                                  && rm.TariffCategoryId == t.Tariffcategoryid
                                                  && rm.RebateStartMonthId <= monthId && rm.RebateEndMonthId >= monthId
                                            select new { rm.RebateId, r.RebateValue, r.RebateCalculationType }).FirstOrDefault();
                        if (rebateDetail != null)
                        {
                            rebateId = (int)rebateDetail.RebateId;
                            rebateValue = rebateDetail.RebateValue;
                            rebateCalcType = rebateDetail.RebateCalculationType;
                        }

                        var subsidyDetail = (from rm in allRebateTariffMappings
                                             join r in allRebateMasters on rm.RebateId equals r.RebateMasterId
                                             where rm.TariffComponentId == t.Tariffcomponentid
                                                   && r.RebateType == (int)RebateType.Subsidy
                                                   && rm.TariffCategoryId == t.Tariffcategoryid
                                                   && rm.RebateStartMonthId <= monthId && rm.RebateEndMonthId >= monthId
                                             select new { rm.RebateId, r.RebateValue, r.RebateCalculationType }).FirstOrDefault();
                        if (subsidyDetail != null)
                        {
                            subsidyId = (int)subsidyDetail.RebateId;
                            subsidyValue = subsidyDetail.RebateValue;
                            subsidyCalcType = subsidyDetail.RebateCalculationType;
                        }
                    }

                    ratecharts.Add(new RateChartModelViewModel
                    {
                        SlNo = slno++,
                        RateCategoryId = t.Tariffcategoryid,
                        RateTypeId = t.Tariffcomponentid,
                        RateSlabId = rc.Rateslabid ?? 0,
                        RateSlabType = rateSlab?.Rateslabtype?.ToString(),
                        UomDesc = rateSlab?.Uomdesc,
                        RateSlabTypePeriodDesc = lk?.Syscode,
                        ComponentRebateid = rebateId,
                        ComponentRebateValue = rebateValue,
                        RebateCalculationType = rebateCalcType,
                        IsRebateApplicable = t.IsRebateApplicable,
                        ComponentCategoryTypeId = tcomp.CategoryTypeId
                    });
                }
            }

            return ratecharts;
        }

        // DTOs & small helpers used in this file - replace with your actual models if defined elsewhere.
        private class ConsumerUnitDto
        {
            public int ConsumerId { get; set; }
            public string PrvConsumerId { get; set; }
            public decimal? ConsumeUnit { get; set; }
            public decimal CF { get; set; }
            public int DivisionId { get; set; }
            public int SubDivisionId { get; set; }
            public int BillingGroupId { get; set; }
            public string MeterId { get; set; }
            public int FinYearId { get; set; }
            public int FinYearDetailId { get; set; }
            public string ServiceType { get; set; }
            public int ValidationStatus { get; set; }
            public decimal CorrectionFactor { get; set; }
        }

        private class ConsumerTariffDto
        {
            public int TariffCategoryId { get; set; }
            public int SupplyTypeId { get; set; }
            public string SupplyTypeShortDesc { get; set; }
        }

        #endregion

        #region Helper / In-memory generator & small DTOs
        /// <summary>
        /// In-memory generator that performs all billing math without DB calls.
        /// Uses preloaded maps passed in constructor.
        /// </summary>
        private class GenerateBillInMemory
        {
            private readonly Dictionary<int, List<RateChartModelViewModel>> _rateChartByCategory;
            private readonly Dictionary<(int Rateslabid, long Componentid), List<Rateslabdetail>> _rateDetailsByKey;
            private readonly Dictionary<int, long> _componentIdByRateSlab;
            private readonly Dictionary<string, decimal> _cumulativePrevByMeter;
            private readonly Dictionary<string, decimal> _cumulativeCurrByMeter;

            public GenerateBillInMemory(
                Dictionary<int, List<RateChartModelViewModel>> rateChartByCategory,
                Dictionary<(int Rateslabid, long Componentid), List<Rateslabdetail>> rateDetailsByKey,
                Dictionary<int, long> componentIdByRateSlab,
                Dictionary<string, decimal> cumulativePrevByMeter,
                Dictionary<string, decimal> cumulativeCurrByMeter)
            {
                _rateChartByCategory = rateChartByCategory;
                _rateDetailsByKey = rateDetailsByKey.ToDictionary(k => k.Key, v => v.Value); // same shape
                _componentIdByRateSlab = componentIdByRateSlab;
                _cumulativePrevByMeter = cumulativePrevByMeter.ToDictionary(x => x.Key, x => x.Value);
                _cumulativeCurrByMeter = cumulativeCurrByMeter.ToDictionary(x => x.Key, x => x.Value);
            }

            /// <summary>
            /// Primary method mirroring earlier Calculate_Gas_Bill_Amount but completely in-memory.
            /// Returns final bill rows (per component) and slab details (for all components).
            /// </summary>
            public (List<FinalBillModel> finalBills, List<DetailSlabRate> slabDetails) Calculate_Gas_Bill_Amount(
                int conId,
                decimal consumeUnit,
                List<RateChartModelViewModel> ratecharts,
                int tariffCategoryId,
                decimal correctionFactor,
                int divisionId,
                int subDivisionId,
                int billGroupId,
                string meterId,
                int yearId,
                int monthId)
            {
                var finalbill = new List<FinalBillModel>();
                var slabDetails = new List<DetailSlabRate>();
                int sl = 1;
                decimal totalBill = 0m;
                decimal totalComponentRebate = 0m;

                decimal prevCum = _cumulativePrevByMeter.GetValueOrDefault(meterId, 0m);
                decimal currCum = _cumulativeCurrByMeter.GetValueOrDefault(meterId, consumeUnit);

                foreach (var model in ratecharts)
                {
                    var bill = new FinalBillModel
                    {
                        SLNO = sl++,
                        ConsumerId = conId,
                        SlabType = model.RateSlabType,
                        RateSlabId = model.RateSlabId,
                        Tariffcomponentid = (int)model.RateTypeId,
                        Tariffcategoryid = model.RateCategoryId,
                        Divisionid = divisionId,
                        Subdivisionid = subDivisionId,
                        Billinggroupid = billGroupId,
                        ComponentRebateid = (int)model.ComponentRebateid
                    };

                    decimal totalPrice = 0m;
                    decimal compRebateAmt = 0m;

                    switch (model.RateSlabType)
                    {
                        case "FL":
                            totalPrice = CalcFlat(consumeUnit, model.RateSlabId, tariffCategoryId, correctionFactor, model.ComponentCategoryTypeId ?? 0);
                            break;
                        case "FX":
                            totalPrice = CalcFixed(consumeUnit, model.RateSlabId, tariffCategoryId);
                            break;
                        case "PX":
                            totalPrice = CalcPercentage(consumeUnit, model.RateSlabId, tariffCategoryId, correctionFactor, prevCum, currCum);
                            break;
                        case "VR":
                        default:
                            {
                                // Slab calculation using preloaded rate details
                                var compId = _componentIdByRateSlab.GetValueOrDefault(model.RateSlabId);
                                var key = (model.RateSlabId, compId);
                                if (!_rateDetailsByKey.TryGetValue(key, out var rateDtlList))
                                {
                                    // no slab details — skip
                                    totalPrice = 0m;
                                }
                                else
                                {
                                    var (slabs, price) = Calculate_Gas_Total_Price(consumeUnit, model.RateSlabId, tariffCategoryId, correctionFactor, prevCum, currCum, rateDtlList);
                                    totalPrice = price;
                                    // Map slabs into slabDetails with link to this component for later join
                                    foreach (var s in slabs)
                                    {
                                        slabDetails.Add(new DetailSlabRate
                                        {
                                            //relatedTariffComponentId = model.RateTypeId,
                                            rateSlabId = s.rateSlabId,
                                            rateSlabMin = s.rateSlabMin,
                                            rateSlabMax = s.rateSlabMax,
                                            rateSlabPrice = s.rateSlabPrice,
                                            unitConsume = s.unitConsume,
                                            calculatedSlabPrice = s.calculatedSlabPrice
                                        });
                                    }
                                }
                            }
                            break;
                    }

                    // component rebate
                    if (model.IsRebateApplicable == true && model.ComponentRebateValue.HasValue)
                    {
                        var val = model.ComponentRebateValue.Value;
                        // simple: assume RebateCalculationType: 1 => FIXAMT, 2 => PERC (you can adapt)
                        var rebateCalcType = model.RebateCalculationType;
                        if (rebateCalcType == 1)
                        {
                            compRebateAmt = val;
                        }
                        else // assume percentage
                        {
                            compRebateAmt = totalPrice * (val / 100m);
                        }
                    }

                    bill.ComponentRebateamount = compRebateAmt;
                    bill.TotalPrice = totalPrice - compRebateAmt;
                    totalComponentRebate += compRebateAmt;
                    totalBill += bill.TotalPrice;
                    finalbill.Add(bill);
                } // end foreach model

                // Tariff rebate/subsidy at end - simplified: no external DB call here.
                decimal tariffFinalAmt = 0m;
                // If you have tariff-level rebate mapping, you can pass it into constructor and compute similarly.

                if (finalbill.Count > 0)
                {
                    var root = finalbill[0];
                    root.TariffPlanMappingRebateAmount = tariffFinalAmt;
                    root.TotalRebateamount = totalComponentRebate + tariffFinalAmt;
                    root.TotalBillAmount = totalBill - tariffFinalAmt;
                }

                return (finalbill, slabDetails);
            }

            // Simplified flat / fixed / percentage calculators:
            private decimal CalcFlat(decimal consumeUnit, int rateSlabId, int tariffCategoryId, decimal correctionFactor, int componentCategoryTypeId)
            {
                // Attempt to find unit price from rate details for (rateSlabId, component) using provided map
                long compId = _componentIdByRateSlab.GetValueOrDefault(rateSlabId);
                var key = (rateSlabId, compId);
                if (!_rateDetailsByKey.TryGetValue(key, out var details) || details.Count == 0) return 0m;
                var price = details.First()?.UnitPrice ?? 0m;
                if (componentCategoryTypeId == (int)ComponentCategoryEnum.Tax)
                    return consumeUnit * price;
                return consumeUnit * price * correctionFactor;
            }

            private decimal CalcFixed(decimal consumeUnit, int rateSlabId, int tariffCategoryId)
            {
                long compId = _componentIdByRateSlab.GetValueOrDefault(rateSlabId);
                var key = (rateSlabId, compId);
                if (!_rateDetailsByKey.TryGetValue(key, out var details) || details.Count == 0) return 0m;
                var slabPrice = details.First()?.UnitPrice ?? 0m;
                return slabPrice; // fixed price per bill
            }

            private decimal CalcPercentage(decimal consumeUnit, int rateSlabId, int tariffCategoryId, decimal correctionFactor, decimal prevCum, decimal currCum)
            {
                // percentage applied on some component price — simplified version
                long compId = _componentIdByRateSlab.GetValueOrDefault(rateSlabId);
                var key = (rateSlabId, compId);
                if (!_rateDetailsByKey.TryGetValue(key, out var details) || details.Count == 0) return 0m;
                var unitpercent = details.First().UnitPercentage ?? 0m;
                // compute base using previous & curr cumulative difference or just consumeUnit
                var baseAmount = (currCum - prevCum);
                return baseAmount * (unitpercent / 100m) * correctionFactor;
            }

            /// <summary>
            /// The slab calculator replicates previous behavior but using the passed slab details (rateslabdetails).
            /// Returns per-slab allocations and total price.
            /// </summary>
            private (List<DetailSlabRate>, decimal) Calculate_Gas_Total_Price(decimal consumeUnit, int rateSlabId, int tariffCategoryId, decimal correctionFactor, decimal prevCumulative, decimal currCumulative, List<Rateslabdetail> rateslabDetails)
            {
                if (rateslabDetails == null) throw new ArgumentNullException(nameof(rateslabDetails));
                decimal before = prevCumulative;
                decimal after = currCumulative;
                if (after == 0 && consumeUnit > 0) { before = 0; after = consumeUnit; }

                var slabs = rateslabDetails.OrderBy(r => (r?.MinUnit ?? 0)).ToList();
                var result = new List<DetailSlabRate>();
                decimal totalPrice = 0m;

                foreach (var s in slabs)
                {
                    decimal slabMin = s?.MinUnit ?? 0;
                    decimal slabMax = (s.MaxUnit > 0) ? s.MaxUnit : decimal.MaxValue;
                    decimal unitPrice = s?.UnitPrice ?? 0m;

                    decimal start = Math.Max(before, slabMin);
                    decimal end = Math.Min(after, slabMax);
                    decimal unitsInThisSlab = end > start ? (end - start) : 0m;

                    if (unitsInThisSlab > 0m)
                    {
                        decimal slabAmount = Math.Round(unitsInThisSlab * unitPrice, 6);
                        totalPrice += slabAmount;
                        result.Add(new DetailSlabRate
                        {
                            rateSlabId = s.Id,
                            rateSlabMin = slabMin,
                            rateSlabMax = slabMax,
                            rateSlabPrice = unitPrice,
                            unitConsume = unitsInThisSlab,
                            calculatedSlabPrice = slabAmount
                        });
                    }
                    else
                    {
                        result.Add(new DetailSlabRate
                        {
                            rateSlabId = s.Id,
                            rateSlabMin = slabMin,
                            rateSlabMax = slabMax,
                            rateSlabPrice = unitPrice,
                            unitConsume = 0m,
                            calculatedSlabPrice = 0m
                        });
                    }
                }

                totalPrice = Math.Round(totalPrice * correctionFactor, 6);

                // adjust each slab price by correction factor
                foreach (var r in result)
                {
                    if (r.calculatedSlabPrice != 0m) r.calculatedSlabPrice = Math.Round(r.calculatedSlabPrice * correctionFactor, 6);
                }

                return (result, totalPrice);
            }
        }

        #endregion

    }
}
