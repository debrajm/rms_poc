using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Reports;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Service.Service.ReportDashboardView
{
    public class DashboardService : IDashboardService
    {
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;
        private readonly IDashboardRepository _dashboardRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly ICompanyRepository _companyRepository;
        private readonly IFinancialYearRepository _financialYearRepository;

        public DashboardService(IGeneticDataProcessService genericMethodUtility, IStringLocalizer<SharedResource> localizer, IAdminHierarchyRepository adminHierarchyRepository, IDashboardRepository dashboardRepository,
                                ISignedInUserService signedInUserService, ICompanyRepository companyRepository, IFinancialYearRepository financialYearRepository)
        {
            _genericMethodUtility = genericMethodUtility;
            _localizer = localizer;
            _adminHierarchyRepository = adminHierarchyRepository;
            _dashboardRepository = dashboardRepository;
            _signedInUserService = signedInUserService;
            _companyRepository = companyRepository;
            _financialYearRepository = financialYearRepository;
        }

        /// <summary>
        /// Method for Get Dashboard Widget Data
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<DashboardViewModel> GetDashboardWidgetData(DashboardParamViewModel param)
        {
            var _adminHierarchyList = new List<int>();
            if (param.AdminHierarchyId.HasValue && param.AdminHierarchyId.Value > 0)
                _adminHierarchyList.Add((int)param.AdminHierarchyId);
            else
            {
                var adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                _adminHierarchyList = adminHierarchyList.Select(x => x.Adminhierarchyid).ToList();
            }
            _adminHierarchyList = (List<int>)await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(_adminHierarchyList);

            var _company = await _companyRepository.GetCompany(_signedInUserService.CurrentCompanyId());
            var _currency = _company != null ? _company.Currency : null;
            var monthlist = await _financialYearRepository.GetLastMonthDetails(param.FinyearDetailId, 3);

            // Determine divisor and unit suffix based on currency
            var isINR = _currency.CurrencyCode.Equals("INR", StringComparison.OrdinalIgnoreCase);
            var divisor = isINR ? 10000000.0m : 1000000.000m; 
            var unitSuffix = isINR ? "Cr" : "M";
            var symbol = _currency.CurrencySymbol;

            // Determine consumption unit based on utility type
            var utilityName = _signedInUserService.CurrentUtilityName();
            var consumptionUnit = utilityName.Equals("GAS", StringComparison.OrdinalIgnoreCase) ? "SCM" : "kWh";

            var _result = new DashboardViewModel();
            var (widgetData, lastProcessedOn) = await GetDashboardWidgetData((int)param.FinYearId, param.FinyearDetailId, _adminHierarchyList, symbol, unitSuffix, divisor, consumptionUnit);
            _result.Widgets = widgetData;
            _result.LastUpdatedOn = lastProcessedOn;
            _result.CurrencyCode = _currency.CurrencyCode;
            _result.CurrencySymbol = symbol;
            _result.LastThreeMonthData = await GetDashboardTableData((int)param.FinYearId, param.FinyearDetailId, _adminHierarchyList, monthlist, symbol, unitSuffix, divisor, consumptionUnit);
            _result.OfficeWiseData = await GetDashboardOfficeData((int)param.FinYearId, param.FinyearDetailId, param.AdminHierarchyId, symbol, unitSuffix, divisor, consumptionUnit);
            _result.DefaulterData = await GetDefaulterAnalysisData((int)param.FinYearId, param.FinyearDetailId, _adminHierarchyList, symbol, unitSuffix, divisor);
            _result.ConsumerTrendData = await GetDashboardConsumerTrendData((int)param.FinYearId, param.FinyearDetailId, _adminHierarchyList, monthlist);
            _result.ConsumerBilledStatusData = await GetDashboardConsumerBilledStatusData((int)param.FinYearId, param.FinyearDetailId, _adminHierarchyList, monthlist, symbol, unitSuffix, divisor, consumptionUnit);
            _result.ConsumerCollectionStatusData = await GetDashboardConsumerCollectionStatusData((int)param.FinYearId, param.FinyearDetailId, _adminHierarchyList, monthlist, symbol, unitSuffix, divisor, consumptionUnit);
            return _result;
        }

        #region Private Method
        /// <summary>
        /// Method for Get Dashboard Widget Data
        /// </summary>
        /// <param name="finyearId"></param>
        /// <param name="finyearDetailId"></param>
        /// <param name="adminHierarchyList"></param>
        /// <param name="symbol"></param>
        /// <param name="unitSuffix"></param>
        /// <param name="divisor"></param>
        /// <returns></returns>
        private async Task<(List<DashboardWidgetViewModel> data, DateTime lastProcessedOn)> GetDashboardWidgetData(int finyearId, int finyearDetailId, List<int> adminHierarchyList,
                            string symbol, string unitSuffix, decimal divisor, string consumptionUnit)
        {
            var finalData = await _dashboardRepository.GetLocationWiseSummaryData(finyearId, finyearDetailId, adminHierarchyList);

            // Aggregate data from all locations
            var totalActiveConsumers = finalData.Sum(x => x.ActiveConsumerCount);
            var totalTempDisconnect = finalData.Sum(x => x.TempDisconnectConsumerCount);
            var totalPermDisconnect = finalData.Sum(x => x.PermDisconnetConsumerCount);
            var totalConsumers = totalActiveConsumers;
            var totalReadingReceive = finalData.Sum(x => x.TotalReadingReceiveCount);
            var totalBilledConsumers = finalData.Sum(x => x.TotalBilledConsumerCount);
            var totalUnBilledConsumers = finalData.Sum(x => x.TotalUnBilledCounsumerCount);
            var totalUnits = finalData.Sum(x => x.TotalConsumerUnit);
            var totalBilledAmount = finalData.Sum(x => x.TotalBilledAmount);
            var totalCollection = finalData.Sum(x => x.TotalReceiveAmount);
            var totalDefaulters = finalData.Sum(x => x.DefaulterCount);
            var totalDefaultAmount = finalData.Sum(x => x.TotalDefaulterAmount);

            var childs = new List<DashboardWidgetViewModel>();

            var categoryData = new List<DashboardWidgetViewModel>
                                {
                                    new DashboardWidgetViewModel
                                    {
                                        Title = "Active",
                                        Value = finalData.Sum(x => x.ActiveConsumerCount).ToString("N0")
                                    },
                                    new DashboardWidgetViewModel
                                    {
                                        Title = "Temp Disconnected",
                                        Value = finalData.Sum(x => x.TempDisconnectConsumerCount).ToString("N0")
                                    },
                                    new DashboardWidgetViewModel
                                    {
                                        Title = "Perm Disconnected",
                                        Value = finalData.Sum(x => x.PermDisconnetConsumerCount).ToString("N0")
                                    }
                                };

            var _result = new List<DashboardWidgetViewModel>
            {
                new DashboardWidgetViewModel
                {
                    Title = "Total Consumers",
                    Value = totalConsumers.ToString("N0"),
                    Childs = categoryData
                },
                new DashboardWidgetViewModel
                {
                    Title = "To Be Billed",
                    Value = totalActiveConsumers.ToString("N0")
                },
                new DashboardWidgetViewModel
                {
                    Title = "Billed",
                    Value = totalBilledConsumers.ToString("N0")
                },
                new DashboardWidgetViewModel
                {
                    Title = "Un-Billed",
                    Value = totalUnBilledConsumers.ToString("N0")
                },
                new DashboardWidgetViewModel
                {
                    Title = "Total Billed Units",
                    Value = $"{(totalUnits / 1000000.0):N3} {consumptionUnit}"
                },
                new DashboardWidgetViewModel
                {
                    Title = "Total Billed Amount",
                    Value = $"{symbol} {(totalBilledAmount / divisor):N3} {unitSuffix}"
                },
                new DashboardWidgetViewModel
                {
                    Title = "Total Collection",
                    Value = $"{symbol} {(totalCollection / divisor):N3} {unitSuffix}"
                },
                new DashboardWidgetViewModel
                {
                    Title = "Total Defaulters",
                    Value = totalDefaulters.ToString("N0")
                },
                new DashboardWidgetViewModel
                {
                    Title = "Total Default Amount",
                    Value = $"{symbol} {(totalDefaultAmount / divisor):N3} {unitSuffix}"
                }
            };
            var _lastProcessedOn = (finalData != null && finalData.Any()) ? (finalData.OrderByDescending(s => s.LastProcessedOn).FirstOrDefault().LastProcessedOn) : DateTime.UtcNow;
            return (_result, _lastProcessedOn);
        }

        /// <summary>
        /// Method for Get Dashboard Table Data
        /// </summary>
        /// <param name="finyearId"></param>
        /// <param name="finyearDetailId"></param>
        /// <param name="adminHierarchyList"></param>
        /// <param name="monthlist"></param>
        /// <param name="symbol"></param>
        /// <param name="unitSuffix"></param>
        /// <param name="divisor"></param>
        /// <param name="consumptionUnit"></param>
        /// <returns></returns>
        private async Task<List<DashboardThreeMonthDataViewModel>> GetDashboardTableData(int finyearId, int finyearDetailId, List<int> adminHierarchyList, List<FinancialYearDetail> monthlist,
                                                                                            string symbol, string unitSuffix, decimal divisor, string consumptionUnit)
        {
            var result = new List<DashboardThreeMonthDataViewModel>();
            var _montids = monthlist.OrderByDescending(s => s.Startdate).Select(x => x.Id).ToList();
            var finalData = await _dashboardRepository.GetDashboardLastThreeMonthData(_montids, adminHierarchyList);

            if (finalData != null && finalData.Count > 0)
            {
                foreach (var month in _montids)
                {
                    var monthData = finalData.Where(x => x.FinyearDetailId == month).ToList();
                    if (monthData != null && monthData.Count > 0)
                    {
                        var totalActiveConsumers = monthData.Sum(x => x.ActiveConsumerCount);
                        var totalConsumers = totalActiveConsumers;
                        var totalReadingReceive = monthData.Sum(x => x.TotalReadingReceiveCount);
                        var totalBilledConsumers = monthData.Sum(x => x.TotalBilledConsumerCount);
                        var totalUnBilledConsumers = monthData.Sum(x => x.TotalUnBilledCounsumerCount);
                        var totalUnits = monthData.Sum(x => x.TotalConsumerUnit);
                        var totalBilledAmount = monthData.Sum(x => x.TotalBilledAmount);
                        var totalCollection = monthData.Sum(x => x.TotalReceiveAmount);
                        var totalPaidConsumers = monthData.Sum(x => x.FullPaidConsumerCount) + monthData.Sum(x => x.PartialPaidConsumerCount);
                        var totalDefaulters = monthData.Sum(x => x.DefaulterCount);
                        var totalDefaultAmount = monthData.Sum(x => x.TotalDefaulterAmount);
                        result.Add(new DashboardThreeMonthDataViewModel
                        {
                            MonthId = month,
                            MonthName = monthData.FirstOrDefault().MonthName,
                            TotalConsumer = totalConsumers,
                            TotalToBeBilled = totalActiveConsumers,
                            TotalBilled = totalBilledConsumers,
                            TotalUnBilled = totalUnBilledConsumers,
                            TotalConsumerUnit = $"{(totalUnits / 1000000.000):N3} {consumptionUnit}",
                            TotalBilledAmount = $"{symbol} {(totalBilledAmount / divisor):N3} {unitSuffix}",
                            TotalConsumerPaid = totalPaidConsumers,
                            TotalReceiveAmount = $"{symbol} {(totalCollection / divisor):N3} {unitSuffix}",
                            DefaulterCount = totalDefaulters,
                            TotalDefaulterAmount = $"{symbol} {(totalDefaultAmount / divisor):N3} {unitSuffix}"
                        });
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Method for Get Location wise Data
        /// </summary>
        /// <param name="finyearId"></param>
        /// <param name="finyearDetailId"></param>
        /// <param name="adminHierarchyId"></param>
        /// <param name="symbol"></param>
        /// <param name="unitSuffix"></param>
        /// <param name="divisor"></param>
        /// <param name="consumptionUnit"></param>
        /// <returns></returns>
        private async Task<List<DashboardOfficeWiseDataViewModel>> GetDashboardOfficeData(int finyearId, int finyearDetailId, int? adminHierarchyId, string symbol, string unitSuffix, decimal divisor,
                                                                                            string consumptionUnit)
        {
            var _adminHierarchyList = new List<int>();
            var result = new List<DashboardOfficeWiseDataViewModel>();

            if (adminHierarchyId.HasValue && adminHierarchyId.Value > 0)
                _adminHierarchyList.Add((int)adminHierarchyId);
            else
            {
                var adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                _adminHierarchyList = adminHierarchyList.Select(x => x.Adminhierarchyid).ToList();
            }
            var _officeList = await _adminHierarchyRepository.GetAll();
            foreach (var adminHierarchy in _adminHierarchyList)
            {
                var _ids = new List<int>();
                _ids.Add(adminHierarchy);
                _ids = (List<int>)await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(_ids);
                var finalData = await _dashboardRepository.GetLocationWiseSummaryData(finyearId, finyearDetailId, _ids);

                if (finalData != null && finalData.Count > 0)
                {
                    var totalActiveConsumers = finalData.Sum(x => x.ActiveConsumerCount);
                    var totalConsumers = totalActiveConsumers;
                    var totalReadingReceive = finalData.Sum(x => x.TotalReadingReceiveCount);
                    var totalBilledConsumers = finalData.Sum(x => x.TotalBilledConsumerCount);
                    var totalUnBilledConsumers = finalData.Sum(x => x.TotalUnBilledCounsumerCount);
                    var totalUnits = finalData.Sum(x => x.TotalConsumerUnit);
                    var totalBilledAmount = finalData.Sum(x => x.TotalBilledAmount);
                    var totalCollection = finalData.Sum(x => x.TotalReceiveAmount);
                    var totalPaidConsumers = finalData.Sum(x => x.FullPaidConsumerCount) + finalData.Sum(x => x.PartialPaidConsumerCount);
                    var totalDefaulters = finalData.Sum(x => x.DefaulterCount);
                    var totalDefaultAmount = finalData.Sum(x => x.TotalDefaulterAmount);
                    var _adminName = _officeList.Where(s => s.Adminhierarchyid == adminHierarchy).FirstOrDefault().Adminhierarchylongdesc;
                    result.Add(new DashboardOfficeWiseDataViewModel
                    {
                        AdminHierarchyId = adminHierarchy,
                        AdminHierarchyName = _adminName,
                        TotalConsumer = totalConsumers,
                        TotalToBeBilled = totalActiveConsumers,
                        TotalBilled = totalBilledConsumers,
                        TotalUnBilled = totalUnBilledConsumers,
                        TotalConsumerUnit = $"{(totalUnits / 1000000.000):N3} {consumptionUnit}",
                        TotalBilledAmount = $"{symbol} {(totalBilledAmount / divisor):N3} {unitSuffix}",
                        TotalConsumerPaid = totalPaidConsumers,
                        TotalReceiveAmount = $"{symbol} {(totalCollection / divisor):N3} {unitSuffix}",
                        DefaulterCount = totalDefaulters,
                        TotalDefaulterAmount = $"{symbol} {(totalDefaultAmount / divisor):N3} {unitSuffix}"
                    });
                }
            }
            return result;
        }

        /// <summary>
        /// Method for Get Default Data
        /// </summary>
        /// <param name="finyearId"></param>
        /// <param name="finyearDetailId"></param>
        /// <param name="adminHierarchyIds"></param>
        /// <param name="symbol"></param>
        /// <param name="unitSuffix"></param>
        /// <param name="divisor"></param>
        /// <returns></returns>
        private async Task<List<DashboardDefaulterAnalysisViewModel>> GetDefaulterAnalysisData(int finyearId, int finyearDetailId, List<int> adminHierarchyIds, string symbol, string unitSuffix, decimal divisor)
        {
            var _data = await _dashboardRepository.GetDefaulterAnalysisData(finyearId, finyearDetailId, adminHierarchyIds, symbol, unitSuffix, divisor);
            if (_data != null && _data.Any())
            {
                DashboardDefaulterAnalysisViewModel _total = new DashboardDefaulterAnalysisViewModel()
                {
                    CategoryName = "Total",
                    ColorCode = "#2e2982",
                    DefaulterAmount = Math.Round(_data.Sum(s => s.DefaulterAmount), 2),
                    DefaulterCount = _data.Sum(_ => _.DefaulterCount),
                    Unit = unitSuffix,
                    Currency = symbol
                };
                _data.Add(_total);
            }

            return _data;
        }

        /// <summary>
        /// Method for Consumer Trend Data
        /// </summary>
        /// <param name="finyearId"></param>
        /// <param name="finyearDetailId"></param>
        /// <param name="adminHierarchyList"></param>
        /// <param name="monthlist"></param>
        /// <returns></returns>
        private async Task<DashboardConsumerTrendViewModel> GetDashboardConsumerTrendData(int finyearId, int finyearDetailId, List<int> adminHierarchyList, List<FinancialYearDetail> monthlist)
        {
            DashboardConsumerTrendViewModel result = new();
            var _montids = monthlist.OrderByDescending(s => s.Startdate).Select(x => x.Id).ToList();
            var finalData = await _dashboardRepository.GetDashboardLastThreeMonthData(_montids, adminHierarchyList);

            if (finalData != null && finalData.Count > 0)
            {
                // Get unique categories from the data
                var categories = finalData
                    .GroupBy(x => new { x.CategoryId, x.CategoryName, x.CategoryColorCode })
                    .Select(g => g.Key)
                    .OrderBy(c => c.CategoryId)
                    .ToList();

                // Build tariff category list
                var tariffCategoryList = new List<TariffCategoryViewModel>();

                for (int i = 0; i < categories.Count; i++)
                {
                    tariffCategoryList.Add(new TariffCategoryViewModel()
                    {
                        Title = categories[i].CategoryName,
                        ColorCode = categories[i].CategoryColorCode
                    });
                }
                tariffCategoryList.Add(new TariffCategoryViewModel()
                {
                    Title = "Total",
                    ColorCode = "#2e2982"
                });

                // Build monthly data
                var chartData = new List<dynamic>();
                foreach (var month in _montids)
                {
                    var monthData = finalData.Where(x => x.FinyearDetailId == month).ToList();
                    if (monthData != null && monthData.Count > 0)
                    {
                        var monthName = monthData.FirstOrDefault()?.MonthName ?? "";
                        var dataPoint = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        dataPoint["YearMonth"] = monthName;

                        long totalActiveConsumers = 0;

                        // Add category-wise consumer counts
                        foreach (var category in categories)
                        {
                            var categoryCount = monthData.Where(x => x.CategoryId == category.CategoryId).Sum(x => x.ActiveConsumerCount);
                            dataPoint[category.CategoryName] = categoryCount;
                            totalActiveConsumers += categoryCount;
                        }
                        dataPoint["Total"] = totalActiveConsumers;

                        chartData.Add(dataPoint);
                    }
                }

                result.TariffCategory = tariffCategoryList;
                result.Data = chartData;
            }

            return result;
        }

        /// <summary>
        /// Method for Consumer Billed Status Data
        /// </summary>
        /// <param name="finyearId"></param>
        /// <param name="finyearDetailId"></param>
        /// <param name="adminHierarchyList"></param>
        /// <param name="monthlist"></param>
        /// <param name="symbol"></param>
        /// <param name="unitSuffix"></param>
        /// <param name="divisor"></param>
        /// <param name="consumptionUnit"></param>
        /// <returns></returns>
        private async Task<DashboardConsumerBilledStatusViewModel> GetDashboardConsumerBilledStatusData(int finyearId, int finyearDetailId, List<int> adminHierarchyList, List<FinancialYearDetail> monthlist,
                                                                                         string symbol, string unitSuffix, decimal divisor, string consumptionUnit)
        {
            DashboardConsumerBilledStatusViewModel result = new();
            var _montids = monthlist.OrderByDescending(s => s.Startdate).Select(x => x.Id).ToList();
            var finalData = await _dashboardRepository.GetDashboardLastThreeMonthData(_montids, adminHierarchyList);

            if (finalData != null && finalData.Count > 0)
            {
                // Get unique categories from the data
                var categories = finalData
                    .GroupBy(x => new { x.CategoryId, x.CategoryName, x.CategoryColorCode })
                    .Select(g => g.Key)
                    .OrderBy(c => c.CategoryId)
                    .ToList();

                // Build tariff category list
                var tariffCategoryList = new List<TariffCategoryViewModel>();

                for (int i = 0; i < categories.Count; i++)
                {
                    tariffCategoryList.Add(new TariffCategoryViewModel()
                    {
                        Title = categories[i].CategoryName,
                        ColorCode = categories[i].CategoryColorCode,
                        Category = categories[i].CategoryName
                    });
                }
                tariffCategoryList.Add(new TariffCategoryViewModel()
                {
                    Title = "Total Billed",
                    ColorCode = "#2e2982",
                    Category = "Total"
                });

                // Build amount metadata (root level)
                var amountMetadata = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                amountMetadata["title"] = "Amount";
                amountMetadata["unit"] = unitSuffix;
                amountMetadata["currency"] = symbol;
                amountMetadata["colorCode"] = "#5a78fd";

                // Build BilledUnits metadata (root level)
                var billedUnitsMetadata = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                billedUnitsMetadata["title"] = "Billed Units";
                billedUnitsMetadata["unit"] = consumptionUnit;
                billedUnitsMetadata["colorCode"] = "#6735ca";

                // Build monthly data
                var chartData = new List<dynamic>();
                foreach (var month in _montids)
                {
                    var monthData = finalData.Where(x => x.FinyearDetailId == month).ToList();
                    if (monthData != null && monthData.Count > 0)
                    {
                        var monthName = monthData.FirstOrDefault()?.MonthName ?? "";
                        var dataPoint = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        dataPoint["YearMonth"] = monthName;

                        // Build amount object for this month
                        var amountObject = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        decimal totalBilledAmount = 0;

                        foreach (var category in categories)
                        {
                            var categoryBilledAmount = monthData.Where(x => x.CategoryId == category.CategoryId).Sum(x => x.TotalBilledAmount);
                            var categoryAmountData = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                            categoryAmountData["title"] = category.CategoryName;
                            categoryAmountData["value"] = Math.Round(categoryBilledAmount / divisor, 3);
                            amountObject[category.CategoryName] = categoryAmountData;
                            totalBilledAmount += categoryBilledAmount;
                        }

                        // Add total to amount object
                        var totalAmountData = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        totalAmountData["title"] = "Total";
                        totalAmountData["value"] = Math.Round(totalBilledAmount / divisor, 3);
                        amountObject["Total"] = totalAmountData;

                        dataPoint["amount"] = amountObject;

                        // Build BilledUnits object for this month
                        var billedUnitsObject = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        decimal totalConsumerUnits = 0;

                        foreach (var category in categories)
                        {
                            var categoryUnits = monthData.Where(x => x.CategoryId == category.CategoryId).Sum(x => x.TotalConsumerUnit);
                            var categoryUnitsData = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                            categoryUnitsData["title"] = category.CategoryName;
                            categoryUnitsData["value"] = categoryUnits / 1000000.000m;
                            billedUnitsObject[category.CategoryName] = categoryUnitsData;
                            totalConsumerUnits += categoryUnits;
                        }

                        // Add total to BilledUnits object
                        var totalUnitsData = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        totalUnitsData["title"] = "Total";
                        totalUnitsData["value"] = totalConsumerUnits / 1000000.000m;
                        billedUnitsObject["Total"] = totalUnitsData;

                        dataPoint["billedUnits"] = billedUnitsObject;

                        chartData.Add(dataPoint);
                    }
                }

                result.TariffCategory = tariffCategoryList;
                result.Amount = amountMetadata;
                result.BilledUnits = billedUnitsMetadata;
                result.Data = chartData;
            }

            return result;
        }

        /// <summary>
        /// Method for Consumer Collection Status Data
        /// </summary>
        /// <param name="finyearId"></param>
        /// <param name="finyearDetailId"></param>
        /// <param name="adminHierarchyList"></param>
        /// <param name="monthlist"></param>
        /// <param name="symbol"></param>
        /// <param name="unitSuffix"></param>
        /// <param name="divisor"></param>
        /// <param name="consumptionUnit"></param>
        /// <returns></returns>
        private async Task<DashboardConsumerCollectionStatusViewModel> GetDashboardConsumerCollectionStatusData(int finyearId, int finyearDetailId, List<int> adminHierarchyList, List<FinancialYearDetail> monthlist,
                                                                                         string symbol, string unitSuffix, decimal divisor, string consumptionUnit)
        {
            DashboardConsumerCollectionStatusViewModel result = new();
            var _montids = monthlist.OrderByDescending(s => s.Startdate).Select(x => x.Id).ToList();
            var finalData = await _dashboardRepository.GetDashboardLastThreeMonthData(_montids, adminHierarchyList);

            if (finalData != null && finalData.Count > 0)
            {
                // Get unique categories from the data
                var categories = finalData
                    .GroupBy(x => new { x.CategoryId, x.CategoryName, x.CategoryColorCode })
                    .Select(g => g.Key)
                    .OrderBy(c => c.CategoryId)
                    .ToList();

                // Build tariff category list
                var tariffCategoryList = new List<TariffCategoryViewModel>();

                for (int i = 0; i < categories.Count; i++)
                {
                    tariffCategoryList.Add(new TariffCategoryViewModel()
                    {
                        Title = categories[i].CategoryName,
                        ColorCode = categories[i].CategoryColorCode,
                        Category = categories[i].CategoryName
                    });
                }
                tariffCategoryList.Add(new TariffCategoryViewModel()
                {
                    Title = "Total Collections",
                    ColorCode = "#2e2982",
                    Category = "Total"
                });

                // Build amount metadata (root level)
                var amountMetadata = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                amountMetadata["title"] = "Amount";
                amountMetadata["unit"] = unitSuffix;
                amountMetadata["currency"] = symbol;
                amountMetadata["colorCode"] = "#5a78fd";

                // Build ConsumersPaid metadata (root level)
                var consumersPaidMetadata = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                consumersPaidMetadata["title"] = "Consumers Paid";
                consumersPaidMetadata["unit"] = consumptionUnit;
                consumersPaidMetadata["colorCode"] = "#6735ca";

                // Build monthly data
                var chartData = new List<dynamic>();
                foreach (var month in _montids)
                {
                    var monthData = finalData.Where(x => x.FinyearDetailId == month).ToList();
                    if (monthData != null && monthData.Count > 0)
                    {
                        var monthName = monthData.FirstOrDefault()?.MonthName ?? "";
                        var dataPoint = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        dataPoint["YearMonth"] = monthName;

                        // Billed amount object for this month
                        var amountObject = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        decimal totalBilledAmount = 0;

                        foreach (var category in categories)
                        {
                            var categoryCollectionAmount = monthData.Where(x => x.CategoryId == category.CategoryId).Sum(x => x.TotalReceiveAmount);
                            var categoryAmountData = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                            categoryAmountData["title"] = category.CategoryName;
                            categoryAmountData["value"] = Math.Round(categoryCollectionAmount / divisor, 3);
                            amountObject[category.CategoryName] = categoryAmountData;
                            totalBilledAmount += categoryCollectionAmount;
                        }

                        // Add total to amount object
                        var totalAmountData = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        totalAmountData["title"] = "Total";
                        totalAmountData["value"] = Math.Round(totalBilledAmount / divisor, 3);
                        amountObject["Total"] = totalAmountData;

                        dataPoint["amount"] = amountObject;

                        // Build ConsumersPaid object for this month
                        var consumersPaidObject = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        decimal totalConsumersPaid = 0;

                        foreach (var category in categories)
                        {
                            var categoryConsumersPaidCount = monthData.Where(x => x.CategoryId == category.CategoryId).Sum(x => x.FullPaidConsumerCount + x.PartialPaidConsumerCount);
                            var categoryConsumersPaidData = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                            categoryConsumersPaidData["title"] = category.CategoryName;
                            categoryConsumersPaidData["value"] = categoryConsumersPaidCount;
                            consumersPaidObject[category.CategoryName] = categoryConsumersPaidData;
                            totalConsumersPaid += categoryConsumersPaidCount;
                        }

                        // Add total to ConsumersPaid object
                        var totalConsumersPaidData = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        totalConsumersPaidData["title"] = "Total";
                        totalConsumersPaidData["value"] = totalConsumersPaid;
                        consumersPaidObject["Total"] = totalConsumersPaidData;

                        dataPoint["consumersPaid"] = consumersPaidObject;

                        chartData.Add(dataPoint);
                    }
                }

                result.TariffCategory = tariffCategoryList;
                result.Amount = amountMetadata;
                result.ConsumersPaid = consumersPaidMetadata;
                result.Data = chartData;
            }

            return result;
        }
        #endregion
    }
}