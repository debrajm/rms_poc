using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Reports;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using System.Text.Json;

namespace EsaySoft.Rms.API.Service.Service.ReportDashboardView
{
    public class ConsumerStatusReportService : IConsumerStatusReportService
    {
        private readonly IConsumerStatusReportRepository _reportRepository;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IHierarchyNomenclatureRepository _hierarchyNomenclatureRepository;
        private readonly IFinancialYearService _financialYearService;

        public ConsumerStatusReportService(IConsumerStatusReportRepository reportRepository, IGeneticDataProcessService genericMethodUtility, IStringLocalizer<SharedResource> localizer,
                                            IAdminHierarchyRepository adminHierarchyRepository, ISignedInUserService signedInUserService, IHierarchyNomenclatureRepository hierarchyNomenclatureRepository,
                                            IFinancialYearService financialYearService)
        {
            _reportRepository = reportRepository;
            _genericMethodUtility = genericMethodUtility;
            _localizer = localizer;
            _adminHierarchyRepository = adminHierarchyRepository;
            _signedInUserService = signedInUserService;
            _hierarchyNomenclatureRepository = hierarchyNomenclatureRepository;
            _financialYearService = financialYearService;
        }

        #region Consumer Status Report
        /// <summary>
        /// Method for Consumer Status Summary Report
        /// </summary>
        /// <param name="reportFilters"></param>
        /// <returns></returns>
        public async Task<(ConsumerStatusSummaryViewModel data, int total)> ConsumerStatusSummaryReport(SummaryReportParam request)
        {
            ConsumerStatusSummaryViewModel reportData = new();
            if (request.AdminHierarchyIds == null || request.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                request.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            var tariffPredicate = ConsumerStatusSummaryPredicate(request);
            var (consumerStatusReport, total) = await _reportRepository.ConsumerStatusSummaryReport(request, tariffPredicate);
            if (consumerStatusReport != null && consumerStatusReport.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(request.AdminHierarchyIds.First());
                reportData.Data = consumerStatusReport;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        /// <summary>
        /// Builds filter predicates for financial year, administrative hierarchy, and tariff category based on the
        /// specified report filters.
        /// </summary>
        /// <returns></returns>
        private Expression<Func<LocationWiseProcessSummary, bool>> ConsumerStatusSummaryPredicate(SummaryReportParam request)
        {
            Expression<Func<LocationWiseProcessSummary, bool>> tariffPredicate = c => true;
            //Tariff
            if (request.TariffCategoryIds != null && request.TariffCategoryIds.Count > 0)
            {
                tariffPredicate = c => c.TariffId > 0 && request.TariffCategoryIds.Contains(c.TariffId);
            }
            return tariffPredicate;
        }

        /// <summary>
        /// Method for Consumer Status Summary Report Export
        /// </summary>
        /// <param name="exportType"></param>
        /// <param name="reportFilters"></param>
        /// <returns></returns>
        public async Task<FileResponse> ConsumerStatusSummaryReportExport(string exportType, SummaryReportParam request)
        {
            Dictionary<string, string>? dictionary = null;
            request.PageSize = default;
            request.PageNo = default;
            if (request.AdminHierarchyIds == null || request.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                request.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            var tariffPredicate = ConsumerStatusSummaryPredicate(request);
            var (consumerStatusReport, total) = await _reportRepository.ConsumerStatusSummaryReport(request, tariffPredicate);

            string json = _localizer["ConsumerStatusSummaryExportHeader"];
            var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(request.AdminHierarchyIds.First());

            if (adminHierarchyNomenclature != null && !string.IsNullOrWhiteSpace(adminHierarchyNomenclature.Hierarchynomenclaturelongdesc) && !string.IsNullOrWhiteSpace(adminHierarchyNomenclature.HierarchyNomenclarureParentDesc))
                dictionary = _genericMethodUtility.GetExcelHeaderList("ConsumerStatusSummaryExportHeader", adminHierarchyNomenclature.Hierarchynomenclaturelongdesc, adminHierarchyNomenclature.HierarchyNomenclarureParentDesc);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(consumerStatusReport, _localizer["ReportConsumerStatusSummary"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportConsumerStatusSummary"], exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(consumerStatusReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportConsumerStatusSummary"], exportType);
            }
        }

        public async Task<(Expression<Func<Consumer, bool>> consumerPredicate, Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate)> ConsumerStatusDetailPredicate(ConsumerStatusDetailFilter request)
        {
            Expression<Func<Consumer, bool>> consumerPredicate = c => true;
            Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate = c => true;

            if (request.FinYearDetailId.HasValue)
            {
                FinancialYearDetailViewModel? finanicalDetails = await _financialYearService.GetFinancialYearDetailById(request.FinYearDetailId.Value);

                if (finanicalDetails != null)
                {
                    if (request.ConsumerStatus == (int)ConsumerStatusEnum.Active)
                    {
                        consumerPredicate = c => c.ConsumerStatus == (int)ConsumerStatusEnum.Active;
                        consumerSupplyInfoPredicate = c => c.ServiceStartDate <= finanicalDetails.Enddate;
                    }
                    else if (request.ConsumerStatus == (int)ConsumerStatusEnum.TemporarilyDisconnected)
                    {
                        consumerPredicate = c => c.ConsumerStatus == (int)ConsumerStatusEnum.TemporarilyDisconnected && c.StatusChangeDate <= finanicalDetails.Enddate;
                    }
                    else if (request.ConsumerStatus == (int)ConsumerStatusEnum.PermanentlyDisconnected)
                    {
                        consumerPredicate = c => c.ConsumerStatus == (int)ConsumerStatusEnum.PermanentlyDisconnected && c.StatusChangeDate <= finanicalDetails.Enddate;
                    }
                }
            }

            return (consumerPredicate, consumerSupplyInfoPredicate);
        }

        /// <summary>
        /// Method for Consumer Status Detailed Report
        /// </summary>
        /// <param name="consumerStatusDetailFilter"></param>
        /// <returns></returns>
        public async Task<(List<ConsumerStatusDetailViewModel> list, int total)> ConsumerStatusDetailedReport(ConsumerStatusDetailFilter request)
        {
            var(consumerPredicate, consumerSupplyInfoPredicate) = await ConsumerStatusDetailPredicate(request);
            return await _reportRepository.ConsumerStatusDetailedReport(request, consumerPredicate, consumerSupplyInfoPredicate);
        }

        /// <summary>
        /// Method for Consumer Status Detailed Report Export
        /// </summary>
        /// <param name="exportType"></param>
        /// <param name="consumerStatusDetailFilter"></param>
        /// <returns></returns>
        public async Task<FileResponse> ConsumerStatusDetailedReportExport(string exportType, ConsumerStatusDetailFilter request)
        {
            request.PageSize = default;
            request.PageNo = default;
            Dictionary<string, string>? dictionary = null;

            var (consumerPredicate, consumerSupplyInfoPredicate) = await ConsumerStatusDetailPredicate(request);
            var (consumerStatusDetailReport, total) = await _reportRepository.ConsumerStatusDetailedReport(request, consumerPredicate, consumerSupplyInfoPredicate);

            var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(request.AdminHierarchyId);

            if (adminHierarchyNomenclature != null && !string.IsNullOrEmpty(adminHierarchyNomenclature.Hierarchynomenclaturelongdesc) && !string.IsNullOrEmpty(adminHierarchyNomenclature.HierarchyNomenclarureParentDesc))
                dictionary = _genericMethodUtility.GetExcelHeaderList("ConsumerStatusDetailReportHeader", adminHierarchyNomenclature.Hierarchynomenclaturelongdesc, adminHierarchyNomenclature.HierarchyNomenclarureParentDesc);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(consumerStatusDetailReport, _localizer["ReportConsumerStatusDetail"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportConsumerStatusDetail"], exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(consumerStatusDetailReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportConsumerStatusDetail"], exportType);
            }
        }

        #endregion

        #region Billing Proessing Group Mapping

        public async Task<(BillingCycleMapping data, int total)> BillingProcessingCycleMappingReport(BillingGroupFilter reportFilters)
        {
            BillingCycleMapping reportData = new();
            if (reportFilters.AdminHierarchyIds == null || reportFilters.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                reportFilters.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            Expression<Func<Billinggroup, bool>> BillingGroupPredicate = BillingGroupMappingPredicate(reportFilters);

            var (billproccessingcycle, total) = await _reportRepository.BillingProcessingCycleMappingReport(reportFilters, BillingGroupPredicate);
            if (billproccessingcycle != null && billproccessingcycle.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(reportFilters.AdminHierarchyIds.First());
                reportData.Data = billproccessingcycle;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        private Expression<Func<Billinggroup, bool>> BillingGroupMappingPredicate(BillingGroupFilter reportFilters)
        {
            Expression<Func<Billinggroup, bool>> BillingGroupPredicate = c => true;

            //Billing Group
            if (reportFilters.BillingGroupIds != null && reportFilters.BillingGroupIds.Count > 0)
            {
                BillingGroupPredicate = c => reportFilters.BillingGroupIds.Contains(c.Billinggroupid);
            }

            return BillingGroupPredicate;

        }

        public async Task<FileResponse> BillingProcessingCycleMappingExport(BillingGroupFilter reportFilters, string exportType)
        {
            reportFilters.PageSize = default;
            reportFilters.PageNo = default;

            Expression<Func<Billinggroup, bool>> BillingGroupPredicate = BillingGroupMappingPredicate(reportFilters);

            var (BillingGroup, total) = await _reportRepository.BillingProcessingCycleMappingReport(reportFilters, BillingGroupPredicate);

            string json = _localizer["BillingProcessingCycleMappingReportHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            var recordList = BillingGroup.Where(x => x.RecordList != null).SelectMany(x => x.RecordList).ToList();

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(recordList, _localizer["ReportBillingProcessingCyclemapping"], dictionary, 10);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportBillingProcessingCyclemapping"], exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(recordList, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportBillingProcessingCyclemapping"], exportType);
            }
        }

        #endregion

        #region Slab wise Consumption

        private (Expression<Func<Tariffcategory, bool>> TariffPredicate, Expression<Func<BillingHeader, bool>> FinancialYearPredicate, Expression<Func<BillingHeader, bool>> FromandToDatePredicate) SlabWiseConsumptionSummary(CommonReportFilters ReportFilters)
        {
            //Initially predicate will be true
            Expression<Func<BillingHeader, bool>> FromandToDatePredicate = c => true;
            Expression<Func<BillingHeader, bool>> FinancialYearPredicate = c => true;
            Expression<Func<Tariffcategory, bool>> TariffPredicate = c => true;

            //TariffCategory
            if (ReportFilters.TariffCategoryIds != null && ReportFilters.TariffCategoryIds.Count > 0)
            {
                TariffPredicate = c => ReportFilters.TariffCategoryIds.Contains(c.TariffCategoryId);
            }

            //From and To date
            if (ReportFilters.FromDate.HasValue && ReportFilters.ToDate.HasValue)
            {
                FromandToDatePredicate = c => c.BillDate >= DateTime.SpecifyKind(ReportFilters.FromDate.Value, DateTimeKind.Utc) && c.BillDate <= DateTime.SpecifyKind(ReportFilters.ToDate.Value, DateTimeKind.Utc);
            }

            //Year and month
            if (ReportFilters.FinYearId != null && ReportFilters.FinYearId > 0 && ReportFilters.FinYearDetailId != null && ReportFilters.FinYearDetailId > 0)
            {
                FinancialYearPredicate = c => c.FinyearDetailId == ReportFilters.FinYearDetailId;
            }


            return (TariffPredicate, FinancialYearPredicate, FromandToDatePredicate);
        }

        public async Task<(SlabWiseConsumptionSummaryViewModel data, int total)> SlabWiseConsumptionSummaryReport(CommonReportFilters reportFilters)
        {
            SlabWiseConsumptionSummaryViewModel reportData = new();
            if (reportFilters.AdminHierarchyIds == null || reportFilters.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                reportFilters.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            var (TariffPredicate, FinancialYearPredicate, FromandToDatePredicate) = SlabWiseConsumptionSummary(reportFilters);
            var (slabwiseConsumption, total) = await _reportRepository.SlabWiseConsumptionSummaryReport(reportFilters, TariffPredicate, FinancialYearPredicate, FromandToDatePredicate);

            if(slabwiseConsumption != null && slabwiseConsumption.Count > 0)
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(reportFilters.AdminHierarchyIds!.First());
                reportData.Data = slabwiseConsumption;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        public async Task<FileResponse> SlabWiseConsumptionSummaryReportExport(string exportType, CommonReportFilters reportFilters)
        {
            reportFilters.PageSize = default;
            reportFilters.PageNo = default;

            var (TariffPredicate, FinancialYearPredicate, FromandToDatePredicate) = SlabWiseConsumptionSummary(reportFilters);

            var (slabConsumptionSummaryReport, total) = await _reportRepository.SlabWiseConsumptionSummaryReport(reportFilters, TariffPredicate, FinancialYearPredicate, FromandToDatePredicate);

            if (reportFilters.FinYearId > 0 && reportFilters.FinYearDetailId > 0)
            {
                var exportList = slabConsumptionSummaryReport.Select(r =>
                {
                    var export = new SlabWiseConsumptionSummaryReportViewModel
                    {
                        Year = r.Year,
                        FromMonthText = r.FromMonthText,
                        AdminHierarchy = r.AdminHierarchy,
                        ParentAdminHierarchy = r.ParentAdminHierarchy,
                        TariffCategory = r.TariffCategory,
                        TotalBills = r.TotalBills,
                        TotalUnits = r.TotalUnits,
                        TotalAmount = r.TotalAmount
                    };
                    for (int i = 0; i < r.slabdetailModel.Count; i++)
                    {
                        var slab = r.slabdetailModel[i];
                        switch (i)
                        {
                            case 0:
                                export.Slab1_NoOfBill = slab.NoOfBill;
                                export.Slab1_UnitBilled = slab.UnitBilled;
                                export.Slab1_Amount = slab.Amount;
                                break;
                            case 1:
                                export.Slab2_NoOfBill = slab.NoOfBill;
                                export.Slab2_UnitBilled = slab.UnitBilled;
                                export.Slab2_Amount = slab.Amount;
                                break;

                            case 2:
                                export.Slab3_NoOfBill = slab.NoOfBill;
                                export.Slab3_UnitBilled = slab.UnitBilled;
                                export.Slab3_Amount = slab.Amount;
                                break;
                        }
                    }

                    return export;
                }).ToList();

                string json = _localizer["SlabWiseConsumptionSummaryNew"];
                Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

                if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
                {
                    byte[] byteArray = _genericMethodUtility.GenerateExcel(exportList, _localizer["ReportSlabwiseConsumption"], dictionary, null);
                    return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportSlabwiseConsumption"], exportType);
                }
                else
                {
                    byte[] byteArray = _genericMethodUtility.GenerateCsv(exportList, dictionary, null);
                    return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportSlabwiseConsumption"], exportType);
                }
            }

            else
            {
                var exportList = slabConsumptionSummaryReport.Select(r =>
                {
                    var export = new SlabWiseConsumptionSummaryReportViewModel
                    {
                        Year = r.Year,
                        FromMonthText = r.FromMonthText,
                        ToYear = r.ToYear,
                        ToMonthText = r.ToMonthText,
                        AdminHierarchy = r.AdminHierarchy,
                        ParentAdminHierarchy = r.ParentAdminHierarchy,
                        TariffCategory = r.TariffCategory,
                        TotalBills = r.TotalBills,
                        TotalUnits = r.TotalUnits,
                        TotalAmount = r.TotalAmount
                    };
                    for (int i = 0; i < r.slabdetailModel.Count; i++)
                    {
                        var slab = r.slabdetailModel[i];
                        switch (i)
                        {
                            case 0:
                                export.Slab1_NoOfBill = slab.NoOfBill;
                                export.Slab1_UnitBilled = slab.UnitBilled;
                                export.Slab1_Amount = slab.Amount;
                                break;
                            case 1:
                                export.Slab2_NoOfBill = slab.NoOfBill;
                                export.Slab2_UnitBilled = slab.UnitBilled;
                                export.Slab2_Amount = slab.Amount;
                                break;

                            case 2:
                                export.Slab3_NoOfBill = slab.NoOfBill;
                                export.Slab3_UnitBilled = slab.UnitBilled;
                                export.Slab3_Amount = slab.Amount;
                                break;
                        }
                    }

                    return export;
                }).ToList();

                string json = _localizer["SlabwiseConsumptionSummaryHeader"];
                Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

                if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
                {
                    byte[] byteArray = _genericMethodUtility.GenerateExcel(exportList, _localizer["ReportSlabwiseConsumption"], dictionary, null);
                    return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportSlabwiseConsumption"], exportType);
                }
                else
                {
                    byte[] byteArray = _genericMethodUtility.GenerateCsv(exportList, dictionary, null);
                    return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportSlabwiseConsumption"], exportType);
                }
            }
        }

        public async Task<(List<SlabWiseConsumptionDetailReportViewModel> list, int total)> SlabWiseConsumptionDetailedReport(SlabWiseConsumptionDetailSearchFilter slabWiseDetailSearchFilter)
        {
            return await _reportRepository.SlabWiseConsumptionDetailedReport(slabWiseDetailSearchFilter);
        }

        public async Task<FileResponse> SlabWiseConsumptionDetailedReportExport(string exportType, SlabWiseConsumptionDetailSearchFilter reportFilters)
        {
            reportFilters.PageSize = default;
            reportFilters.PageNo = default;

            var (slabConsumptionDetailedReport, total) = await _reportRepository.SlabWiseConsumptionDetailedReport(reportFilters);

            string json = _localizer["SlabwiseConsumptionDetailHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(slabConsumptionDetailedReport, _localizer["ReportSlabConsumptionDetailed"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportSlabConsumptionDetailed"], exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(slabConsumptionDetailedReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportSlabConsumptionDetailed"], exportType);
            }
        }
        #endregion Slab wise Consumption

    }
}