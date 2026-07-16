using System.Linq.Expressions;
using System.Text.Json;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Reports;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Service.Service.ReportDashboardView
{
    public class MeterStatusReportService : IMeterStatusReportService
    {
        private readonly IMeterStatusReportRepository _meterStatusReportRepository;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IHierarchyNomenclatureRepository _hierarchyNomenclatureRepository;
        private readonly IFinancialYearRepository _financialYearRepository;

        public MeterStatusReportService(IMeterStatusReportRepository meterStatusReportRepository, IGeneticDataProcessService genericMethodUtility, IStringLocalizer<SharedResource> localizer,
                                            EsaysoftRmsContext DbContext, IAdminHierarchyRepository adminHierarchyRepository, ISignedInUserService signedInUserService,
                                            IHierarchyNomenclatureRepository hierarchyNomenclatureRepository, IFinancialYearRepository financialYearRepository)
        {
            _meterStatusReportRepository = meterStatusReportRepository;
            _genericMethodUtility = genericMethodUtility;
            _localizer = localizer;
            _dbContext = DbContext;
            _adminHierarchyRepository = adminHierarchyRepository;
            _signedInUserService = signedInUserService;
            _hierarchyNomenclatureRepository = hierarchyNomenclatureRepository;
            _financialYearRepository = financialYearRepository;
        }

        #region Meter Status Report
        /// <summary>
        /// Method for Meter Status Summary Report
        /// </summary>
        /// <param name="reportFilters"></param>
        /// <returns></returns>
        public async Task<(MeterStatusSummaryViewModel list, int total)> MeterStatusSummaryReport(CommonReportFilters reportFilters)
        {
            MeterStatusSummaryViewModel reportData = new();
            if (reportFilters.AdminHierarchyIds != null && reportFilters.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                reportFilters.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            var (TariffPredicate, FinancialYearPredicate) = ReportPradicate(reportFilters);

            var (meterStatusReport, total) = await _meterStatusReportRepository.MeterStatusSummaryReport(reportFilters, TariffPredicate, FinancialYearPredicate);
            if (meterStatusReport != null && meterStatusReport.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(reportFilters.AdminHierarchyIds.First());
                reportData.Data = meterStatusReport;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        /// <summary>
        /// Method for Meter Status Detailed Report
        /// </summary>
        /// <param name="meterStatusDetailFilter"></param>
        /// <returns></returns>
        public async Task<(List<MeterStatusDetailViewModel> list, int total)> MeterStatusDetailedReport(MeterStatusDetailFilter meterStatusDetailFilter)
        {
            return await _meterStatusReportRepository.MeterStatusDetailedReport(meterStatusDetailFilter);
        }

        /// <summary>
        /// Method for Meter Status Summary Report Export
        /// </summary>
        /// <param name="exportType"></param>
        /// <param name="reportFilters"></param>
        /// <returns></returns>
        public async Task<FileResponse> MeterStatusSummaryReportExport(string exportType, CommonReportFilters reportFilters)
        {
            reportFilters.PageSize = default;
            reportFilters.PageNo = default;
            if (reportFilters.AdminHierarchyIds != null && reportFilters.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                reportFilters.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            var (TariffPredicate, FinancialYearPredicate) = ReportPradicate(reportFilters);

            var (meterStatusReport, total) = await _meterStatusReportRepository.MeterStatusSummaryReport(reportFilters, TariffPredicate, FinancialYearPredicate);

            var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(reportFilters.AdminHierarchyIds.First());
            var dictionary = _genericMethodUtility.GetExcelHeaderList("MeterStatusSummaryReportHeader", adminHierarchyNomenclature.Hierarchynomenclaturelongdesc, adminHierarchyNomenclature.HierarchyNomenclarureParentDesc);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(meterStatusReport, _localizer["ReportMeterStausSummary"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportMeterStausSummary", exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(meterStatusReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportMeterStausSummary", exportType);
            }
        }

        /// <summary>
        /// Method for Meter Status Detailed Report Export
        /// </summary>
        /// <param name="exportType"></param>
        /// <param name="meterStatusDetailFilter"></param>
        /// <returns></returns>
        public async Task<FileResponse> MeterStatusDetailedReportExport(string exportType, MeterStatusDetailFilter meterStatusDetailFilter)
        {
            meterStatusDetailFilter.PageSize = default;
            meterStatusDetailFilter.PageNo = default;

            var (meterStatusReport, total) = await _meterStatusReportRepository.MeterStatusDetailedReport(meterStatusDetailFilter);
            var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(meterStatusReport.FirstOrDefault().AdminHierarchyId);

            var dictionary = _genericMethodUtility.GetExcelHeaderList("MeterStatusDetailReportHeader", adminHierarchyNomenclature.Hierarchynomenclaturelongdesc, adminHierarchyNomenclature.HierarchyNomenclarureParentDesc);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(meterStatusReport, _localizer["ReportMeterStatusDetail"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportMeterStatusDetail", exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(meterStatusReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportMeterStatusDetail", exportType);
            }
        }
        #endregion

        #region Billing Status Report

        public async Task<(BillingStatusReportSummaryViewModel data, int total)> BillingStatusReport(SummaryReportDateParam request)
        {
            BillingStatusReportSummaryViewModel reportData = new();
            List<BillingStatusReportViewModel> result = [];
            int total = default;

            if (request.AdminHierarchyIds == null || request.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                request.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            Expression<Func<Tariffcategory, bool>> tariffPredicate = BillingStatusReportPradicate(request);

            if (request.FromDate.HasValue && request.ToDate.HasValue)
            {
                DateTime fromDate = DateTime.SpecifyKind(request.FromDate.Value.Date, DateTimeKind.Utc);
                DateTime toDate = DateTime.SpecifyKind(request.ToDate.Value.Date, DateTimeKind.Utc).AddDays(1).AddTicks(-1);

                List<DateRange> dateRange = _genericMethodUtility.SplitIntoMonthlyRanges(fromDate, toDate);

                var (billingStatusReport, totalCount) = await _meterStatusReportRepository.BillingStatusCustomizedReport(request, tariffPredicate, dateRange);

                result = billingStatusReport;
                total = totalCount;
            }
            else if (request.FinYearId.HasValue && request.FinYearDetailId.HasValue)
            {
                var (billingStatusReport, totalCount) = await _meterStatusReportRepository.BillingStatusReport(request, tariffPredicate);

                result = billingStatusReport;
                total = totalCount;
            }

            if (result != null && result.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(request.AdminHierarchyIds.First());
                reportData.Data = result;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        public async Task<FileResponse> BillingStatusReportExport(string exportType, SummaryReportDateParam request)
        {
            request.PageSize = default;
            request.PageNo = default;

            if (request.AdminHierarchyIds == null || request.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                request.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            Expression<Func<Tariffcategory, bool>> tariffPredicate = BillingStatusReportPradicate(request);

            var (billingStatusReport, totalCount) = await _meterStatusReportRepository.BillingStatusReport(request, tariffPredicate);

            string json = _localizer["BillingStatusReportHeader"];
            var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(request.AdminHierarchyIds!.First());
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(billingStatusReport, _localizer["ReportBillingStatus"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportBillingStatus", exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(billingStatusReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportBillingStatus", exportType);
            }
        }

        #endregion

        #region Monthly Meter Reading Summary Report
        /// <summary>
        /// Method for Monthly Meter Reading Summary Report
        /// </summary>
        /// <param name="reportFilters"></param>
        /// <returns></returns>
        public async Task<(MeterReadingReportViewModel list, int total)> MonthlyMeterReadingSummaryReport(MeterReadingSummaryReportFilter request)
        {
            MeterReadingReportViewModel reportData = new();
            List<MeterReadingDataReportViewModel> result = [];
            int total = default;
            Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate = c => true;

            if (request.AdminHierarchyIds == null || request.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                request.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            var (MeterreadingPredicate, TariffPredicate, MeterMakePredicate) = MeterReadingSummaryPradicate(request);
            
            if (request.FromDate.HasValue && request.ToDate.HasValue)
            {
                DateTime fromDate = DateTime.SpecifyKind(request.FromDate.Value.Date, DateTimeKind.Utc);
                DateTime toDate = DateTime.SpecifyKind(request.ToDate.Value.Date, DateTimeKind.Utc).AddDays(1).AddTicks(-1);

                consumerSupplyInfoPredicate = c => c.ServiceStartDate <= fromDate;
                List<DateRange> dateRange = _genericMethodUtility.SplitIntoMonthlyRanges(fromDate, toDate);

                var (meterReadingStatusReport, totalCount) = await _meterStatusReportRepository.MonthlyMeterReadingSummaryCustomizedReport(request, MeterreadingPredicate, TariffPredicate, MeterMakePredicate, consumerSupplyInfoPredicate, dateRange);
                result = meterReadingStatusReport;
                total = totalCount;
            }
            else if (request.FinYearId.HasValue && request.FinYearDetailId.HasValue)
            {
                FinancialYearDetailViewModel? finYearDetail = await _financialYearRepository.GetFinancialYearDetailById(request.FinYearDetailId.Value);
                if (finYearDetail != null)
                {
                    consumerSupplyInfoPredicate = c => c.ServiceStartDate <= finYearDetail.Startdate;

                    var (meterReadingStatusReport, totalCount) = await _meterStatusReportRepository.MonthlyMeterReadingSummaryReport(request, MeterreadingPredicate, TariffPredicate, MeterMakePredicate, consumerSupplyInfoPredicate);
                    result = meterReadingStatusReport;
                    total = totalCount;
                }
            }

            if (result != null && result.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(request.AdminHierarchyIds.First());
                reportData.Data = result;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        /// <summary>
        /// Method for Monthly Meter Reading Summary Report Export
        /// </summary>
        /// <param name="exportType"></param>
        /// <param name="reportFilters"></param>
        /// <returns></returns>
        public async Task<FileResponse> MonthlyMeterReadingSummaryReportExport(string exportType, MeterReadingSummaryReportFilter reportFilters)
        {
            reportFilters.PageSize = default;
            reportFilters.PageNo = default;
            Expression<Func<Meterreading, bool>> fromandToDatePredicate = c => true;
            Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate = c => true;

            if (reportFilters.AdminHierarchyIds == null || reportFilters.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                reportFilters.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            var (MeterreadingPredicate, TariffPredicate, MeterMakePredicate) = MeterReadingSummaryPradicate(reportFilters);
            var (meterReadingSummaryReport, total) = await _meterStatusReportRepository.MonthlyMeterReadingSummaryReport(reportFilters, MeterreadingPredicate, TariffPredicate, MeterMakePredicate, consumerSupplyInfoPredicate);

            var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(reportFilters.AdminHierarchyIds.First());
            var dictionary = _genericMethodUtility.GetExcelHeaderList("MeterReadingStatusSummaryReportHeader", adminHierarchyNomenclature.Hierarchynomenclaturelongdesc, adminHierarchyNomenclature.HierarchyNomenclarureParentDesc);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(meterReadingSummaryReport, _localizer["ReportMeterReadingSummary"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportMeterReadingSummary", exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(meterReadingSummaryReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportMeterReadingSummary", exportType);
            }
        }

        /// <summary>
        /// Method for Monthly Meter Reading Detailed Report
        /// </summary>
        /// <param name="meterReadingDetailFilter"></param>
        /// <returns></returns>
        public async Task<(List<MeterReadingDetailViewModel> list, int total)> MonthlyMeterReadingDetailedReport(MeterReadingDetailFilter request)
        {
            var (MeterMakePredicate, fromandToDatePredicate) = MeterReadingDetailedPradicate(request);
            if (request.IsMeterReadingReceived)
            {
                return await _meterStatusReportRepository.MonthlyMeterReadingDetailedReceivedReport(request, MeterMakePredicate, fromandToDatePredicate);
            }
            else
            {
                return await _meterStatusReportRepository.MonthlyMeterReadingDetailedNotReceivedReport(request, MeterMakePredicate, fromandToDatePredicate);
            }
        }

        /// <summary>
        /// Method for Monthly Meter Reading Detailed Report Export
        /// </summary>
        /// <param name="exportType"></param>
        /// <param name="reportFilters"></param>
        /// <returns></returns>
        public async Task<FileResponse> MonthlyMeterReadingDetailedReportExport(string exportType, MeterReadingDetailFilter request)
        {
            request.PageSize = default;
            request.PageNo = default;
            List<MeterReadingDetailViewModel> meterReadingDetailReport;

            var (MeterMakePredicate, fromandToDatePredicate) = MeterReadingDetailedPradicate(request);
            if (request.IsMeterReadingReceived)
            {
                var (list, total) = await _meterStatusReportRepository.MonthlyMeterReadingDetailedReceivedReport(request, MeterMakePredicate, fromandToDatePredicate);
                meterReadingDetailReport = list;
            }
            else
            {
                var (list, total) = await _meterStatusReportRepository.MonthlyMeterReadingDetailedNotReceivedReport(request, MeterMakePredicate, fromandToDatePredicate);
                meterReadingDetailReport = list;
            }

            var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(request.AdminHierarchyId);
            var dictionary = _genericMethodUtility.GetExcelHeaderList("MeterReadingDetailedReportHeader", adminHierarchyNomenclature.Hierarchynomenclaturelongdesc, adminHierarchyNomenclature.HierarchyNomenclarureParentDesc);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(meterReadingDetailReport, _localizer["ReportMeterReadingDetail"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportMeterReadingDetail", exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(meterReadingDetailReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportMeterReadingDetail", exportType);
            }
        }

        #endregion

        #region Meter Make Details
        public async Task<List<MeterDetailsV1>> GetMeterMake()
        {
            return await _meterStatusReportRepository.GetMeterMake();
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Method for Report Pradicate
        /// </summary>
        /// <param name="ReportFilters"></param>
        /// <returns></returns>
        private (Expression<Func<Tariffcategory, bool>> TariffPredicate, Expression<Func<(Meter mt, ConsumerWiseMeter cwm), bool>> FinancialYearPredicate) ReportPradicate(CommonReportFilters ReportFilters)
        {
            Expression<Func<Tariffcategory, bool>> TariffPredicate = c => true;
            Expression<Func<(Meter mt, ConsumerWiseMeter cwh), bool>> FinancialYearPredicate = c => true;

            //TariffCategory
            if (ReportFilters.TariffCategoryIds != null && ReportFilters.TariffCategoryIds.Count > 0)
            {
                TariffPredicate = c => ReportFilters.TariffCategoryIds.Contains(c.TariffCategoryId);
            }

            //Year and month
            if (ReportFilters.FinYearId != null && ReportFilters.FinYearId > 0 && ReportFilters.FinYearDetailId != null && ReportFilters.FinYearDetailId > 0)
            {
                FinancialYearPredicate = c => c.mt.IsActive == true && c.mt.IsDeleted == false
                                     && ((c.mt.Status == (int)MeterStatus.AVAILABLE)
                                     || (c.mt.Status == (int)MeterStatus.INSTALLED && c.cwh.MeterInstallDate.Year == ReportFilters.FinYearId && c.cwh.MeterInstallDate.Month == ReportFilters.FinYearDetailId)
                                     || (c.mt.Status == (int)MeterStatus.DEFECTIVE && c.cwh.MeterLastUsedDate.Value.Year == ReportFilters.FinYearId && c.cwh.MeterLastUsedDate.Value.Month == ReportFilters.FinYearDetailId)
                                     );
            }

            return (TariffPredicate, FinancialYearPredicate);
        }

        private Expression<Func<Tariffcategory, bool>> BillingStatusReportPradicate(SummaryReportDateParam request)
        {
            //Initially predicate will be true
            Expression<Func<Tariffcategory, bool>> tariffPredicate = c => true;

            //TariffCategory
            if (request.TariffCategoryIds != null && request.TariffCategoryIds.Count > 0)
            {
                tariffPredicate = c => request.TariffCategoryIds.Contains(c.TariffCategoryId);
            }

            return tariffPredicate;
        }

        /// <summary>
        /// Method for Meter Reading Pradicate
        /// </summary>
        /// <param name="ReportFilters"></param>
        /// <returns></returns>
        private (Expression<Func<Meterreading, bool>> MeterreadingPredicate, Expression<Func<Tariffcategory, bool>> TariffPredicate,
            Expression<Func<Meter, bool>> MeterMakePredicate) MeterReadingSummaryPradicate(MeterReadingSummaryReportFilter request)
        {
            //Initially predicate will be true
            Expression<Func<Meterreading, bool>> MeterreadingPredicate = c => true;
            Expression<Func<Tariffcategory, bool>> TariffPredicate = c => true;
            Expression<Func<Meter, bool>> MeterMakePredicate = c => true;

            //MeterReading
            MeterreadingPredicate = c => c.Validationstatus == (int)MeterValidationTypeEnum.Valid;

            //TariffCategory
            if (request.TariffCategoryIds != null && request.TariffCategoryIds.Count > 0)
            {
                TariffPredicate = c => request.TariffCategoryIds.Contains(c.TariffCategoryId);
            }

            //Meter Make and Meter Type
            if (request.ManufactureNames != null && request.ManufactureNames.Count > 0)
            {
                List<string> lowerCase = request.ManufactureNames.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.ToLower()).ToList();
                MeterMakePredicate = c => c.Metermanufacturename != null && lowerCase.Contains(c.Metermanufacturename.ToLower());
            }

            return (MeterreadingPredicate, TariffPredicate, MeterMakePredicate);
        }

        private (Expression<Func<Meter, bool>> MeterMakePredicate, Expression<Func<Meterreading, bool>> fromandToDatePredicate) MeterReadingDetailedPradicate(MeterReadingDetailFilter request)
        {
            //Initially predicate will be true
            Expression<Func<Meter, bool>> MeterMakePredicate = c => true;
            Expression<Func<Meterreading, bool>> fromandToDatePredicate = c => true;

            //Meter Make and Meter Type
            if (request.ManufactureNames != null && request.ManufactureNames.Count > 0)
            {
                List<string> lowerCase = request.ManufactureNames.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.ToLower()).ToList();
                MeterMakePredicate = c => c.Metermanufacturename != null && lowerCase.Contains(c.Metermanufacturename.ToLower());
            }

            if (request.FromDate.HasValue && request.ToDate.HasValue)
            {
                DateTime fromDate = new DateTime(request.FromDate.Value.Year, request.FromDate.Value.Month, 1);
                fromDate = DateTime.SpecifyKind(fromDate, DateTimeKind.Utc);

                DateTime toDate = DateTime.SpecifyKind(request.ToDate.Value.Date, DateTimeKind.Utc).AddDays(1).AddTicks(-1);

                fromandToDatePredicate = c => c.Metercurrentreadingddate.HasValue && c.Metercurrentreadingddate.Value >= fromDate && c.Metercurrentreadingddate.Value <= toDate;
            }
            else if (request.FinYearDetailId.HasValue)
            {
                fromandToDatePredicate = c => c.Finyeardetailid == request.FinYearDetailId.Value;
            }

            return (MeterMakePredicate, fromandToDatePredicate);
        }
        #endregion
    }
}