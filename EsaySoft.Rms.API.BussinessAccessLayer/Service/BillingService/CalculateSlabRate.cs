using DocumentFormat.OpenXml.Bibliography;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Service.IService.Billing;
using System.Linq;
using System.Linq.Dynamic.Core;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class CalculateSlabRate : ICalculateSlabRate
    {
        private readonly EsaysoftRmsContext _dbContext;
        public CalculateSlabRate(EsaysoftRmsContext dbContext)
        {
            _dbContext = dbContext;
        }

        public decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId,
                                           int tariffCategoryId, decimal kwh1, decimal kwh2, decimal kwh3, decimal kwh4,
                                           decimal kwh5, decimal kwh6, decimal kwh7, decimal kwh8, decimal kvah1,
                                           decimal kvah2, decimal kvah3, decimal kvah4, decimal kvah5, decimal kvah6,
                                           decimal kvah7, decimal kvah8, decimal consumeUnitkvah, decimal correctionFactor,
                                           string periodType, string MeterId, int currYear, int currMonth)
        {
            try
            {
                decimal minVal = 0, maxVal = 0;
                int chkSlab = 0, cnt = 0;
                decimal totalBill = 0, calculatedPrice = 0, todPrice = 0, totTodPrice = 0, slabPrice = 0, consume_unit = 0, totRebateAmt = 0,
                currMonthConsumption = 0, prvRemConsumption = 0, currRemConsumption = 0, slabRangeValue = 0, currBillableConsumption = 0;

                var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == tariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
                var dtlSlabRates = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == RateSlabId && i.ComponentId == componentId).Select(x => new { x.MinUnit, x.MaxUnit, x.UnitPrice }).ToList();
                //var dtlSlabRates = _dbContext.Rateslabdetails.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == tariffCategoryId).ToList();
                if (periodType == "YEARLY")
                {
                    #region GasBilling
                    // for Gas calculation 
                    decimal totReading = (decimal)(_dbContext.Meterreadings.Where(o => o.Meterid == MeterId
                                                                               && o.Meterreadingmonth >= 1 && o.Meterreadingmonth <= currMonth
                                                                               && o.Meterreadingyear == currYear && o.Servicetype == "GAS" && o.Validationstatus == 355).Select(o => o.Meterconsumeunits).Sum() ?? 0);
                    decimal prvMonthsTotReading = (decimal)(_dbContext.Meterreadings.Where(o => o.Meterid == MeterId
                                                                               && o.Meterreadingmonth >= 1 && o.Meterreadingmonth <= (currMonth - 1)
                                                                               && o.Meterreadingyear == currYear && o.Servicetype == "GAS" && o.Validationstatus == 355).Select(o => o.Meterconsumeunits).Sum() ?? 0);

                    foreach (var dRateSlab in dtlSlabRates)
                    {
                        minVal = dRateSlab?.MinUnit ?? 0;
                        maxVal = dRateSlab?.MaxUnit ?? 0;
                        slabPrice = dRateSlab?.UnitPrice ?? 0;
                        cnt = cnt + 1;
                        // ---- case 1: First month consumption calculation
                        if (prvMonthsTotReading == 0)
                        {
                            if (ConsumeUnit <= maxVal)
                            {
                                if (minVal - 1 >= 0)
                                {
                                    minVal -= 1;
                                }
                                consume_unit = ConsumeUnit - minVal;
                                if (consume_unit > 0)
                                {
                                    totalBill = totalBill + Convert.ToDecimal(consume_unit * slabPrice);// * correctionFactor);
                                }
                            }
                            else
                            {   // Check consume unit is greater than Max consumstion slab value then calculate energe charges
                                if (minVal - 1 >= 0)
                                {
                                    minVal -= 1;
                                }
                                totalBill = totalBill + Convert.ToDecimal((maxVal - minVal) * slabPrice);// * correctionFactor);
                            }
                        }
                        // ------ case 2: Second months onworads
                        else
                        {
                            if (totReading <= maxVal)
                            {
                                if (minVal - 1 >= 0)
                                {
                                    minVal -= 1;
                                }
                                if (cnt > 1)
                                {
                                    if (chkSlab > 0)
                                    {
                                        consume_unit = totReading - minVal;
                                    }
                                    else
                                    {
                                        consume_unit = totReading - prvMonthsTotReading;
                                    }
                                }
                                else
                                {
                                    consume_unit = (totReading - prvMonthsTotReading) - minVal;
                                }
                                if (consume_unit > 0)
                                {
                                    totalBill = (totalBill + Convert.ToDecimal(consume_unit * slabPrice)); // * correctionFactor;
                                }
                                //}
                                chkSlab = 1;
                            }
                            else
                            {
                                if (minVal - 1 >= 0)
                                {
                                    minVal -= 1;
                                }
                                if (prvMonthsTotReading <= maxVal)
                                {
                                    prvRemConsumption = (minVal - prvMonthsTotReading);
                                    //currRemConsumption = (totReading - maxVal);
                                    slabRangeValue = (maxVal - minVal);
                                    currRemConsumption = prvRemConsumption > 0 ? (ConsumeUnit - prvRemConsumption) : (ConsumeUnit - prvMonthsTotReading);
                                    // Check current consume unit is greater than consumstion slab value then calculate gas charges
                                    if (currRemConsumption > slabRangeValue)
                                    {
                                        currBillableConsumption = slabRangeValue;
                                    }
                                    else
                                    {
                                        currBillableConsumption = (maxVal - prvMonthsTotReading);
                                    }

                                    if (prvRemConsumption >= 0)
                                    {
                                        totalBill = totalBill + Convert.ToDecimal(currBillableConsumption * slabPrice); // * correctionFactor);
                                    }
                                    else
                                    {
                                        totalBill = totalBill + Convert.ToDecimal(currBillableConsumption * slabPrice); // * correctionFactor);                                                                                                                     
                                    }
                                    chkSlab = 1;
                                }
                            }
                        }


                        //if (ConsumeUnit <= maxVal)
                        //{
                        //    //if (prvMonthConsumption == 0 && currMonthConsumption > 0)
                        //    //{
                        //    //    totalBill = totalBill + Convert.ToDecimal(ConsumeUnit * slabPrice * correctionFactor);
                        //    //}
                        //    //else if (prvMonthConsumption > 0 && currMonthConsumption > 0)
                        //    //{
                        //    //Calculate remaining consume unit 
                        //    if (minVal - 1 >= 0)
                        //    {
                        //        minVal -= 1;
                        //    }
                        //    consume_unit = ConsumeUnit - minVal;
                        //    if (consume_unit > 0)
                        //    {
                        //        if (cnt > 0)
                        //        {
                        //            totalBill = totalBill + Convert.ToDecimal(ConsumeUnit * slabPrice * correctionFactor);
                        //        }
                        //        else
                        //        {
                        //            totalBill = totalBill + Convert.ToDecimal(consume_unit * slabPrice * correctionFactor);
                        //        }
                        //    }
                        //    //}
                        //}
                        //else
                        //{
                        //    //if (prvMonthConsumption > 0 && currMonthConsumption > 0)
                        //    //{
                        //    //    if (minVal - 1 >= 0)
                        //    //    {
                        //    //        minVal -= 1;
                        //    //    }
                        //    //    //consume_unit = ConsumeUnit - minVal;
                        //    //    totalBill = totalBill + Convert.ToDecimal((maxVal - minVal) * slabPrice * correctionFactor);
                        //    //    //if (consume_unit > 0)
                        //    //    //{
                        //    //    //    if (cnt > 0)
                        //    //    //    {
                        //    //    //        totalBill = totalBill + Convert.ToDecimal(ConsumeUnit * slabPrice * correctionFactor);
                        //    //    //    }
                        //    //    //    else
                        //    //    //    {
                        //    //    //        totalBill = totalBill + Convert.ToDecimal(consume_unit * slabPrice * correctionFactor);
                        //    //    //    }
                        //    //    //}
                        //    //}
                        //    cnt++;
                        //}
                        ////else
                        ////{   // Check consume unit is greater than Max consumstion slab value then calculate energe charges
                        ////    if (minVal - 1 >= 0)
                        ////    {
                        ////        minVal -= 1;
                        ////    }
                        ////    totalBill = totalBill + Convert.ToDecimal((maxVal - minVal) * slabPrice * correctionFactor);
                        ////}
                    }
                    totalBill = totalBill * correctionFactor;
                    #endregion
                }
                else
                {
                    #region EnergyBilling
                    // for Energy calculation
                    var isTodApply = _dbContext.Tariffcomponents.Where(i => i.TariffComponentId == componentId).Select(x => x.IsTODApply).FirstOrDefault();
                    // for TOD meter calculation
                    if (isTodApply)
                    {
                        //var todConfigDetails = (from tmcd in _dbContext.TODSetupDetails
                        //                        join tmc in _dbContext.TODSetups on tmcd.TODSetupId equals tmc.Id
                        //                        where tmcd.Componentid == componentId
                        //                        select new
                        //                        {
                        //                            todUnitPrice = tmcd.Unitprice,
                        //                            todSyscode = tmc.Todmeterconfigsyscode,
                        //                        }).ToList();
                        //foreach (var todConfig in todConfigDetails)
                        //{
                        //    todPrice = todConfig.todUnitPrice ?? 0;
                        //    if (todConfig.todSyscode == "TOD1")
                        //    {
                        //        totTodPrice = totTodPrice + (kwh1 * todPrice);
                        //    }
                        //    if (todConfig.todSyscode == "TOD2")
                        //    {
                        //        totTodPrice = totTodPrice + (kwh2 * todPrice);
                        //    }
                        //    if (todConfig.todSyscode == "TOD3")
                        //    {
                        //        totTodPrice = totTodPrice + (kwh3 * todPrice);
                        //    }
                        //    if (todConfig.todSyscode == "TOD4")
                        //    {
                        //        totTodPrice = totTodPrice + (kwh4 * todPrice);
                        //    }
                        //    if (todConfig.todSyscode == "TOD5")
                        //    {
                        //        totTodPrice = totTodPrice + (kwh5 * todPrice);
                        //    }
                        //}
                    }
                    foreach (var dRateSlab in dtlSlabRates)
                    {
                        minVal = dRateSlab?.MinUnit ?? 0;
                        maxVal = dRateSlab?.MaxUnit ?? 0;
                        slabPrice = dRateSlab?.UnitPrice ?? 0;

                        if (ConsumeUnit <= maxVal)
                        {
                            //Calculate remaining consume unit and energy charges
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            consume_unit = ConsumeUnit - minVal;
                            if (consume_unit > 0)
                            {
                                totalBill = totalBill + Convert.ToDecimal(consume_unit * slabPrice * correctionFactor);
                            }
                        }
                        else
                        {   // Check consume unit is greater than Max consumstion slab value then calculate energe charges
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            totalBill = totalBill + Convert.ToDecimal((maxVal - minVal) * slabPrice * correctionFactor);
                        }
                    }
                    // for TOD meter calculation
                    if (isTodApply)
                    {
                        totalBill = totTodPrice + totalBill;
                    }
                    #endregion
                }

                return totalBill;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public (List<DetailSlabRate>, decimal) CalculateGasTotalPrice(decimal ConsumeUnit, int RateSlabId,
                                              int tariffCategoryId, decimal correctionFactor,
                                              string MeterId, int currYear, int currMonth)
        {
            try
            {
                decimal minVal = 0, maxVal = 0;
                int chkSlab = 0, cnt = 0;
                decimal totalBill = 0, calculatedPrice = 0, todPrice = 0, totTodPrice = 0, slabPrice = 0, consume_unit = 0, totRebateAmt = 0,
                currMonthConsumption = 0, prvRemConsumption = 0, currRemConsumption = 0, slabRangeValue = 0, currBillableConsumption = 0;

                var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == tariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
                var dtlSlabRates = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == RateSlabId && i.ComponentId == componentId).Select(x => new { x.MinUnit, x.MaxUnit, x.UnitPrice, x.Id }).ToList();
                //var dtlSlabRates = _dbContext.Rateslabdetails.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == tariffCategoryId).ToList();

                List<DetailSlabRate> detailSlabRateLst = new List<DetailSlabRate>();
                #region GasBilling
                // for Gas calculation 
                decimal totReading = (decimal)(_dbContext.Meterreadings.Where(o => o.Meterid == MeterId
                                                                            && o.Meterreadingmonth >= 1 && o.Meterreadingmonth <= currMonth
                                                                            && o.Meterreadingyear == currYear && o.Servicetype == "GAS" && o.Validationstatus == 355).Select(o => o.Meterconsumeunits).Sum() ?? 0);
                decimal prvMonthsTotReading = (decimal)(_dbContext.Meterreadings.Where(o => o.Meterid == MeterId
                                                                            && o.Meterreadingmonth >= 1 && o.Meterreadingmonth <= (currMonth - 1)
                                                                            && o.Meterreadingyear == currYear && o.Servicetype == "GAS" && o.Validationstatus == 355).Select(o => o.Meterconsumeunits).Sum() ?? 0);

                foreach (var dRateSlab in dtlSlabRates)
                {
                    minVal = dRateSlab?.MinUnit ?? 0;
                    maxVal = dRateSlab?.MaxUnit ?? 0;
                    slabPrice = dRateSlab?.UnitPrice ?? 0;
                    cnt = cnt + 1;
                    DetailSlabRate detailSlabRate = new DetailSlabRate();
                    detailSlabRate.rateSlabId = dRateSlab.Id;
                    // ---- case 1: First month consumption calculation
                    if (prvMonthsTotReading == 0)
                    {
                        if (ConsumeUnit <= maxVal)
                        {
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            consume_unit = ConsumeUnit - minVal;
                            detailSlabRate.unitConsume = consume_unit;
                            if (consume_unit > 0)
                            {
                                calculatedPrice = Convert.ToDecimal(consume_unit * slabPrice);
                                detailSlabRate.calculatedSlabPrice = calculatedPrice;
                                totalBill = totalBill + Convert.ToDecimal(consume_unit * slabPrice);// * correctionFactor);
                            }
                        }
                        else
                        {   // Check consume unit is greater than Max consumstion slab value then calculate energe charges
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            detailSlabRate.unitConsume = maxVal - minVal;
                            calculatedPrice = Convert.ToDecimal((maxVal - minVal) * slabPrice);
                            detailSlabRate.calculatedSlabPrice = calculatedPrice;
                            totalBill = totalBill + Convert.ToDecimal((maxVal - minVal) * slabPrice);// * correctionFactor);
                        }
                    }
                    // ------ case 2: Second months onworads
                    else
                    {
                        if (totReading <= maxVal)
                        {
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            if (cnt > 1)
                            {
                                if (chkSlab > 0)
                                {
                                    consume_unit = totReading - minVal;
                                    detailSlabRate.unitConsume = consume_unit;
                                }
                                else
                                {
                                    consume_unit = totReading - prvMonthsTotReading;
                                    detailSlabRate.unitConsume = consume_unit;
                                }
                            }
                            else
                            {
                                consume_unit = (totReading - prvMonthsTotReading) - minVal;
                                detailSlabRate.unitConsume = consume_unit;
                            }
                            if (consume_unit > 0)
                            {
                                calculatedPrice = Convert.ToDecimal(consume_unit * slabPrice);
                                detailSlabRate.calculatedSlabPrice = calculatedPrice;
                                totalBill = (totalBill + Convert.ToDecimal(consume_unit * slabPrice)); // * correctionFactor;
                            }
                            //}
                            chkSlab = 1;
                        }
                        else
                        {
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            if (prvMonthsTotReading <= maxVal)
                            {
                                prvRemConsumption = (minVal - prvMonthsTotReading);
                                //currRemConsumption = (totReading - maxVal);
                                slabRangeValue = (maxVal - minVal);
                                currRemConsumption = prvRemConsumption > 0 ? (ConsumeUnit - prvRemConsumption) : (ConsumeUnit - prvMonthsTotReading);
                                // Check current consume unit is greater than consumstion slab value then calculate gas charges
                                if (currRemConsumption > slabRangeValue)
                                {
                                    currBillableConsumption = slabRangeValue;
                                    detailSlabRate.unitConsume = currBillableConsumption;
                                }
                                else
                                {
                                    currBillableConsumption = (maxVal - prvMonthsTotReading);
                                    detailSlabRate.unitConsume = currBillableConsumption;
                                }

                                if (prvRemConsumption >= 0)
                                {
                                    calculatedPrice = Convert.ToDecimal(currBillableConsumption * slabPrice);
                                    detailSlabRate.calculatedSlabPrice = calculatedPrice;
                                    totalBill = totalBill + Convert.ToDecimal(currBillableConsumption * slabPrice); // * correctionFactor);
                                }
                                else
                                {
                                    calculatedPrice = Convert.ToDecimal(currBillableConsumption * slabPrice);
                                    detailSlabRate.calculatedSlabPrice = calculatedPrice;
                                    totalBill = totalBill + Convert.ToDecimal(currBillableConsumption * slabPrice); // * correctionFactor);                                                                                                                     
                                }
                                chkSlab = 1;
                            }
                        }
                    }

                    detailSlabRateLst.Add(detailSlabRate);
                }
                totalBill = totalBill * correctionFactor;
                #endregion

                return (detailSlabRateLst, totalBill);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // Calculate Gas Total Price
        // - consumeUnit: the units for the *current month* (use MeterReading.Meterconsumeunits typically)
        // - prevCumulative: cumulative units up to previous month (prvMonthsTotReading in your old code)
        // - currCumulative: cumulative units up to current month (totReading in your old code)
        // - rateslabDetails: list of Rateslabdetail records for the given RateslabId & component (min/max/unitprice)
        // Returns: list of detail slab allocations and the total price (already multiplied by correctionFactor)
        public (List<DetailSlabRate>, decimal) Calculate_Gas_Total_Price_Old(decimal consumeUnit, int rateSlabId,
                                                                         int tariffCategoryId, decimal correctionFactor,
                                                                         decimal prevCumulative, decimal currCumulative,
                                                                         List<Rateslabdetail>? rateslabDetails,
                                                                         Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict)
        {
            if (rateslabDetails == null) throw new ArgumentNullException(nameof(rateslabDetails));

            // Defensive: if prevCumulative == 0 and currCumulative == 0, fall back to consumeUnit as current usage
            // but prefer the cumulative inputs (caller should compute them once).
            decimal before = prevCumulative;
            decimal after = currCumulative;
            // If caller didn't provide cumulative, use consumeUnit relative to 0
            if (after == 0 && consumeUnit > 0)
            {
                before = 0;
                after = consumeUnit;
            }

            // Sort slabs by Minunit ascending (makes algorithm robust)
            var slabs = rateslabDetails
                .OrderBy(r => (r?.MinUnit ?? 0))
                .ToList();

            var result = new List<DetailSlabRate>(slabs.Count);
            decimal totalPrice = 0m;

            foreach (var s in slabs)
            {
                decimal slabMin = s?.MinUnit ?? 0;
                // treat Maxunit null or 0 as infinity (open-ended upper)
                decimal slabMax = (s?.MaxUnit > 0) ? s.MaxUnit : decimal.MaxValue;
                decimal unitPrice = s?.UnitPrice ?? 0m;

                // Compute overlap between (before, after] and [slabMin, slabMax]
                // We'll treat slab ranges as inclusive of Minunit up to Maxunit.
                decimal start = Math.Max(before, slabMin);
                decimal end = Math.Min(after, slabMax);

                decimal unitsInThisSlab = end > start ? (end - start) : 0m;

                // If slabMin is 0 and before is 0, we also allow units up to end
                // (the above covers that already)

                if (unitsInThisSlab > 0m)
                {
                    decimal slabAmount = Math.Round(unitsInThisSlab * unitPrice, 6); // rounding small to avoid FP drift
                    totalPrice += slabAmount;

                    result.Add(new DetailSlabRate
                    {
                        rateSlabId = s.Id,
                        unitConsume = unitsInThisSlab,
                        calculatedSlabPrice = slabAmount
                    });
                }
                else
                {
                    // Keep empty rows if you like — for compactness only add non-zero rows
                    result.Add(new DetailSlabRate
                    {
                        rateSlabId = s.Id,
                        unitConsume = 0m,
                        calculatedSlabPrice = 0m
                    });
                }
            }

            // Apply correction factor once at the end
            totalPrice = Math.Round(totalPrice * correctionFactor, 6);

            // Also adjust each slab price by correctionFactor for consistency
            if (correctionFactor != 1m)
            {
                foreach (var r in result)
                {
                    if (r.calculatedSlabPrice != null)
                        r.calculatedSlabPrice = Math.Round(r.calculatedSlabPrice * correctionFactor, 6);
                }
            }

            return (result, totalPrice);
        }

        public (List<DetailSlabRate>, decimal) Calculate_Gas_Total_Price_1(decimal consumeUnit, int rateSlabId,
                                                                        int tariffCategoryId, decimal correctionFactor, int yearId, int monthId,
                                                                        List<Meterreading> meterReadings, Dictionary<string, List<Meterreading>> meterReadingsByMeterDict,
                                                                        Dictionary<(int? slabId, long compId), List<RateslabdetailVM>> rateSlabDetailsDict,
                                                                        Dictionary<int?, long> componentIdByRateSlab)
        {
            try
            {
                decimal totalReading = (decimal)(meterReadings.Where(o => o.Meterid == meterReadingsByMeterDict.Keys.FirstOrDefault()
                            && o.Finyeardetailid >= 1 && o.Finyeardetailid <= monthId
                            && o.Finyearid == yearId)
                            .Select(o => o.Meterconsumeunits).Sum() ?? 0);

                decimal prevMonthTotalReading = (decimal)(meterReadings.Where(o => o.Meterid == meterReadingsByMeterDict.Keys.FirstOrDefault()
                            && o.Finyeardetailid >= 1 && o.Finyeardetailid <= (monthId - 1))
                            //&& o.Finyearid == yearId)
                            .Select(o => o.Meterconsumeunits).Sum() ?? 0);

                // ----------------------------------
                // FAST LOOKUP (0 I/O)
                // ----------------------------------
                if (!componentIdByRateSlab.TryGetValue(rateSlabId, out long compId))
                    return (new List<DetailSlabRate>(), 0);

                if (!rateSlabDetailsDict.TryGetValue((rateSlabId, compId), out var slabList))
                    return (new List<DetailSlabRate>(), 0);

                // ----------------------------------
                // LOCAL INIT — avoid GC pressure
                // ----------------------------------
                var detailSlabRates = new List<DetailSlabRate>(slabList.Count);
                decimal totalBill = 0;
                bool slabTriggered = false;
                int index = 0;

                // ----------------------------------
                // FIRST / REPEATED MONTH CONDITIONS
                // ----------------------------------
                bool isFirstMonth = prevMonthTotalReading == 0;

                // ----------------------------------
                // LOOP — HOT PATH OPTIMIZED
                // ----------------------------------
                foreach (var s in slabList)
                {
                    decimal min = s.Minunit ?? 0;
                    decimal max = s.Maxunit ?? 0;
                    decimal price = s.Unitprice ?? 0;

                    // because stored as min(1)–max(n), we adjust once
                    if (min > 0) min--;

                    decimal consumed = 0;

                    var ds = new DetailSlabRate
                    {
                        rateSlabId = s.Id ?? 0
                    };

                    // -------------------------------------------------
                    // FIRST MONTH BILLING (FAST)
                    // -------------------------------------------------
                    if (isFirstMonth)
                    {
                        if (consumeUnit <= max)
                        {
                            consumed = consumeUnit - min;
                            if (consumed > 0)
                            {
                                ds.unitConsume = consumed;
                                ds.calculatedSlabPrice = consumed * price;
                                totalBill += ds.calculatedSlabPrice;
                            }
                        }
                        else
                        {
                            consumed = max - min;
                            ds.unitConsume = consumed;
                            ds.calculatedSlabPrice = consumed * price;
                            totalBill += ds.calculatedSlabPrice;
                        }
                    }
                    // -------------------------------------------------
                    // SECOND MONTH ONWARDS (OPTIMIZED)
                    // -------------------------------------------------
                    else
                    {
                        if (totalReading <= max)
                        {
                            consumed =
                                index == 0
                                ? (totalReading - prevMonthTotalReading) - min
                                : (slabTriggered ? totalReading - min : totalReading - prevMonthTotalReading);

                            if (consumed > 0)
                            {
                                ds.unitConsume = consumed;
                                ds.calculatedSlabPrice = consumed * price;
                                totalBill += ds.calculatedSlabPrice;
                            }

                            slabTriggered = true;
                        }
                        else
                        {
                            // range length
                            decimal slabRange = max - min;

                            decimal prevRem = min - prevMonthTotalReading;

                            decimal currRem = prevRem > 0
                                ? consumeUnit - prevRem
                                : consumeUnit - prevMonthTotalReading;

                            consumed = currRem > slabRange ? slabRange : (max - prevMonthTotalReading);

                            if (consumed > 0)
                            {
                                ds.unitConsume = consumed;
                                ds.calculatedSlabPrice = consumed * price;
                                totalBill += ds.calculatedSlabPrice;
                            }

                            slabTriggered = true;
                        }
                    }

                    detailSlabRates.Add(ds);
                    index++;
                }

                // CORRECTION FACTOR (apply once)
                totalBill *= correctionFactor;

                return (detailSlabRates, totalBill);
            }
            catch
            {
                throw; // preserve call stack
            }
        }


        #region Slab Calculation
        public (List<DetailSlabRate>, decimal) Calculate_Gas_Total_Price(
            decimal consumeUnit,
            int rateSlabId,
            int tariffCategoryId,
            decimal correctionFactor,
            int yearId,
            int monthId,
            List<Meterreading> meterReadings,
            Dictionary<string, List<Meterreading>> meterReadingsByMeter,
            Dictionary<(int? slabId, long compId), List<RateslabdetailVM>> rateSlabDetailsDict,
            Dictionary<int?, long> componentIdByRateSlab)
        {
            // -----------------------------
            // 1. Resolve component & slabs
            // -----------------------------
            if (!TryGetSlabs(rateSlabId, componentIdByRateSlab, rateSlabDetailsDict, out var slabs))
                return (new List<DetailSlabRate>(), 0);

            // -----------------------------
            // 2. Get readings (O(1))
            // -----------------------------
            var (totalReading, prevReading) =
                GetTotalReadings(meterReadingsByMeter, yearId, monthId);

            // -----------------------------
            // 3. Calculate slab price
            // -----------------------------
            var slabRates = prevReading == 0
                ? CalculateFirstMonthSlabs(consumeUnit, slabs)
                : CalculateSubsequentMonthSlabs(consumeUnit, totalReading, prevReading, slabs);

            // -----------------------------
            // 4. Apply correction factor
            // -----------------------------
            decimal totalAmount = slabRates.Sum(x => (decimal)x.calculatedSlabPrice);
            totalAmount *= correctionFactor;

            return (slabRates, totalAmount);
        }
        private static (decimal total, decimal previous) GetTotalReadings(
            Dictionary<string, List<Meterreading>> readingsByMeter,
            int yearId,
            int monthId)
        {
            decimal total = 0;
            decimal previous = 0;

            foreach (var readings in readingsByMeter.Values)
            {
                foreach (var r in readings)
                {
                    if (r.Finyearid != yearId) continue;

                    if (r.Finyeardetailid <= monthId)
                        total += r.Meterconsumeunits ?? 0;

                    if (r.Finyeardetailid < monthId)
                        previous += r.Meterconsumeunits ?? 0;
                }
            }

            return (total, previous);
        }

        private static bool TryGetSlabs(
            int rateSlabId,
            Dictionary<int?, long> componentIdByRateSlab,
            Dictionary<(int? slabId, long compId), List<RateslabdetailVM>> rateSlabDetailsDict,
            out List<RateslabdetailVM> slabs)
        {
            slabs = null;

            if (!componentIdByRateSlab.TryGetValue(rateSlabId, out var compId))
                return false;

            return rateSlabDetailsDict.TryGetValue((rateSlabId, compId), out slabs);
        }
        private static List<DetailSlabRate> CalculateFirstMonthSlabs(
            decimal consumeUnit,
            List<RateslabdetailVM> slabs)
        {
            var result = new List<DetailSlabRate>(slabs.Count);

            foreach (var s in slabs)
            {
                decimal min = (s.Minunit ?? 0) - 1;
                decimal max = s.Maxunit ?? 0;
                decimal price = s.Unitprice ?? 0;

                decimal consumed =
                    consumeUnit <= max
                        ? consumeUnit - min
                        : max - min;

                if (consumed < 0) consumed = 0;

                result.Add(new DetailSlabRate
                {
                    rateSlabId = s.Id ?? 0,
                    unitConsume = consumed,
                    calculatedSlabPrice = consumed * price
                });
            }

            return result;
        }
        private static List<DetailSlabRate> CalculateSubsequentMonthSlabs(
            decimal consumeUnit,
            decimal totalReading,
            decimal prevReading,
            List<RateslabdetailVM> slabs)
        {
            var result = new List<DetailSlabRate>(slabs.Count);
            bool slabCrossed = false;

            foreach (var s in slabs)
            {
                decimal min = (s.Minunit ?? 0) - 1;
                decimal max = s.Maxunit ?? 0;
                decimal price = s.Unitprice ?? 0;

                decimal consumed;

                if (totalReading <= max)
                {
                    consumed = slabCrossed
                        ? totalReading - min
                        : totalReading - prevReading - min;

                    slabCrossed = true;
                }
                else
                {
                    decimal slabRange = max - min;
                    decimal available = consumeUnit - Math.Max(0, min - prevReading);
                    consumed = Math.Min(slabRange, available);
                    slabCrossed = true;
                }

                if (consumed < 0) consumed = 0;

                result.Add(new DetailSlabRate
                {
                    rateSlabId = s.Id ?? 0,
                    unitConsume = consumed,
                    calculatedSlabPrice = consumed * price
                });
            }

            return result;
        }



        #endregion

        // Gas Simulator Total Price Calculation
        public (List<DetailSlabRate>, decimal) CalculateGasSimulatorTotalPrice(decimal ConsumeUnit, decimal TotalReading, int RateSlabId,
                                              int tariffCategoryId, decimal mf)
        {
            try
            {
                decimal minVal = 0, maxVal = 0;
                int chkSlab = 0, cnt = 0;
                decimal totalBill = 0, calculatedPrice = 0, todPrice = 0, totTodPrice = 0, slabPrice = 0, consume_unit = 0, totRebateAmt = 0,
                currMonthConsumption = 0, prvRemConsumption = 0, currRemConsumption = 0, slabRangeValue = 0, currBillableConsumption = 0;

                var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == tariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
                var dtlSlabRates = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == RateSlabId && i.ComponentId == componentId).Select(x => new { x.MinUnit, x.MaxUnit, x.UnitPrice, x.Id }).ToList();
               
                List<DetailSlabRate> detailSlabRateLst = new List<DetailSlabRate>();
                #region GasBillingSimulator
                // for Gas calculation 
                decimal totReading = TotalReading;

                decimal prvMonthsTotReading = TotalReading - ConsumeUnit;

                foreach (var dRateSlab in dtlSlabRates)
                {
                    minVal = dRateSlab?.MinUnit ?? 0;
                    maxVal = dRateSlab?.MaxUnit ?? 0;
                    slabPrice = dRateSlab?.UnitPrice ?? 0;
                    cnt = cnt + 1;
                    DetailSlabRate detailSlabRate = new DetailSlabRate();
                    detailSlabRate.rateSlabId = dRateSlab.Id;
                    // ---- case 1: First month consumption calculation
                    if (prvMonthsTotReading == 0)
                    {
                        if (ConsumeUnit <= maxVal)
                        {
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            consume_unit = ConsumeUnit - minVal;
                            detailSlabRate.unitConsume = consume_unit > 0 ? consume_unit : 0;
                            if (consume_unit > 0)
                            {
                                calculatedPrice = Convert.ToDecimal(consume_unit * slabPrice);
                                detailSlabRate.calculatedSlabPrice = calculatedPrice;
                                totalBill = totalBill + Convert.ToDecimal(consume_unit * slabPrice);// * correctionFactor);
                            }
                        }
                        else
                        {   // Check consume unit is greater than Max consumstion slab value then calculate energe charges
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            detailSlabRate.unitConsume = maxVal - minVal;
                            calculatedPrice = Convert.ToDecimal((maxVal - minVal) * slabPrice);
                            detailSlabRate.calculatedSlabPrice = calculatedPrice;
                            totalBill = totalBill + Convert.ToDecimal((maxVal - minVal) * slabPrice);// * correctionFactor);
                        }
                    }
                    // ------ case 2: Second months onworads
                    else
                    {
                        if (totReading <= maxVal)
                        {
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            if (cnt > 1)
                            {
                                if (chkSlab > 0)
                                {
                                    consume_unit = totReading - minVal;
                                    detailSlabRate.unitConsume = consume_unit;
                                }
                                else
                                {
                                    consume_unit = totReading - prvMonthsTotReading;
                                    detailSlabRate.unitConsume = consume_unit;
                                }
                            }
                            else
                            {
                                consume_unit = (totReading - prvMonthsTotReading) - minVal;
                                detailSlabRate.unitConsume = consume_unit;
                            }
                            if (consume_unit > 0)
                            {
                                calculatedPrice = Convert.ToDecimal(consume_unit * slabPrice);
                                detailSlabRate.calculatedSlabPrice = calculatedPrice;
                                totalBill = (totalBill + Convert.ToDecimal(consume_unit * slabPrice)); // * correctionFactor;
                            }
                            //}
                            chkSlab = 1;
                        }
                        else
                        {
                            if (minVal - 1 >= 0)
                            {
                                minVal -= 1;
                            }
                            if (prvMonthsTotReading <= maxVal)
                            {
                                prvRemConsumption = (minVal - prvMonthsTotReading);
                                //currRemConsumption = (totReading - maxVal);
                                slabRangeValue = (maxVal - minVal);
                                currRemConsumption = prvRemConsumption > 0 ? (ConsumeUnit - prvRemConsumption) : (ConsumeUnit - prvMonthsTotReading);
                                // Check current consume unit is greater than consumstion slab value then calculate gas charges
                                if (currRemConsumption > slabRangeValue)
                                {
                                    currBillableConsumption = slabRangeValue;
                                    detailSlabRate.unitConsume = currBillableConsumption;
                                }
                                else
                                {
                                    currBillableConsumption = (maxVal - prvMonthsTotReading);
                                    detailSlabRate.unitConsume = currBillableConsumption;
                                }

                                if (prvRemConsumption >= 0)
                                {
                                    calculatedPrice = Convert.ToDecimal(currBillableConsumption * slabPrice);
                                    detailSlabRate.calculatedSlabPrice = calculatedPrice;
                                    totalBill = totalBill + Convert.ToDecimal(currBillableConsumption * slabPrice); // * correctionFactor);
                                }
                                else
                                {
                                    calculatedPrice = Convert.ToDecimal(currBillableConsumption * slabPrice);
                                    detailSlabRate.calculatedSlabPrice = calculatedPrice;
                                    totalBill = totalBill + Convert.ToDecimal(currBillableConsumption * slabPrice); // * correctionFactor);                                                                                                                     
                                }
                                chkSlab = 1;
                            }
                        }
                    }

                    detailSlabRateLst.Add(detailSlabRate);
                }
                totalBill = totalBill * mf;
                #endregion

                return (detailSlabRateLst, totalBill);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
