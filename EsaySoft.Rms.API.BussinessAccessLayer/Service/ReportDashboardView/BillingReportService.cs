using System.Linq.Expressions;
using System.Text.Json;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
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
    public class BillingReportService : IBillingReportService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;
        private readonly IBillingReportRepository _billingReportRepository;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IHierarchyNomenclatureRepository _hierarchyNomenclatureRepository;

        public BillingReportService(ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> stringLocalizer, IAdminHierarchyRepository adminHierarchyRepository,
                                    IBillingReportRepository billingReportRepository, IGeneticDataProcessService geneticDataProcessService, IHierarchyNomenclatureRepository hierarchyNomenclatureRepository)
        {
            _signedInUserService = signedInUserService;
            _localizer = stringLocalizer;
            _adminHierarchyRepository = adminHierarchyRepository;
            _billingReportRepository = billingReportRepository;
            _genericMethodUtility = geneticDataProcessService;
            _hierarchyNomenclatureRepository = hierarchyNomenclatureRepository;
        }

        public async Task<(BillCancellationReport data, int total)> BillCancellationSummaryReport(SummaryReportDateParam request)
        {
            BillCancellationReport reportData = new();
            List<BillCancellationReportViewModel> result = [];
            int total = default;

            if (request.AdminHierarchyIds == null || request.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                request.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            Expression<Func<Tariffcategory, bool>> tariffPredicate = BillCancellationSummaryPredicate(request);

            if (request.FromDate.HasValue && request.ToDate.HasValue)
            {
                DateTime fromDate = DateTime.SpecifyKind(request.FromDate.Value.Date, DateTimeKind.Utc);
                DateTime toDate = DateTime.SpecifyKind(request.ToDate.Value.Date, DateTimeKind.Utc).AddDays(1).AddTicks(-1);

                List<DateRange> dateRange = _genericMethodUtility.SplitIntoMonthlyRanges(fromDate, toDate);

                var (billCancellationReport, totalCount) = await _billingReportRepository.BillCancellationSummaryCustomizedReport(request, tariffPredicate, dateRange);
                result = billCancellationReport;
                total = totalCount;
            }
            else if (request.FinYearId.HasValue && request.FinYearDetailId.HasValue)
            {
                var (billCancellationReport, totalCount) = await _billingReportRepository.BillCancellationSummaryReport(request, tariffPredicate);
                result = billCancellationReport;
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

        public async Task<FileResponse> BillCancellationSummaryReportExport(string exportType, SummaryReportDateParam request)
        {
            request.PageSize = default;
            request.PageNo = default;

            Expression<Func<Tariffcategory, bool>> tariffPredicate = BillCancellationSummaryPredicate(request);

            var (billCancelReport, total) = await _billingReportRepository.BillCancellationSummaryReport(request, tariffPredicate);

            string json = _localizer["ExportBillCancellationSummaryReportHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(billCancelReport, _localizer["ReportBillCancellationSummary"], dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["ReportBillCancellationSummary"],
                    ContentType = _localizer["ContentTypeExcel"],
                    Extension = _localizer["ExtensionExcel"]
                };
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(billCancelReport, dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["ReportBillCancellationSummary"],
                    ContentType = _localizer["ContentTypeCsv"],
                    Extension = _localizer["ExtensionCsv"],
                };
            }
        }

        public async Task<(List<BillCancellationDetailReportViewModel> list, int total)> BillCancellationDetailedReport(DetailReportDateParam request)
        {
            Expression<Func<BillingHeader, bool>> fromandToDatePredicate = BillCancellationDetailedPredicate(request);
            return await _billingReportRepository.BillCancellationDetailedReport(request, fromandToDatePredicate);
        }

        public async Task<FileResponse> BillCancellationDetailedReportExport(string exportType, DetailReportDateParam request)
        {
            request.PageSize = default;
            request.PageNo = default;

            Expression<Func<BillingHeader, bool>> fromandToDatePredicate = BillCancellationDetailedPredicate(request);
            var (billCancelDetailReport, total) = await _billingReportRepository.BillCancellationDetailedReport(request, fromandToDatePredicate);

            string json = _localizer["ReportBillCancelDetailHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(billCancelDetailReport, _localizer["ReportBillCancellationDetail"], dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["ReportBillCancellationDetail"],
                    ContentType = _localizer["ContentTypeExcel"],
                    Extension = _localizer["ExtensionExcel"]
                };
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(billCancelDetailReport, dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["ReportBillCancellationDetail"],
                    ContentType = _localizer["ContentTypeCsv"],
                    Extension = _localizer["ExtensionCsv"],
                };
            }
        }

        private Expression<Func<Tariffcategory, bool>> BillCancellationSummaryPredicate(SummaryReportDateParam request)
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

        private Expression<Func<BillingHeader, bool>> BillCancellationDetailedPredicate(DetailReportDateParam request)
        {
            //Initially predicate will be true
            Expression<Func<BillingHeader, bool>> fromandToDatePredicate = c => true;

            if (request.FromDate.HasValue && request.ToDate.HasValue)
            {
                DateTime fromDate = new DateTime(request.FromDate.Value.Year, request.FromDate.Value.Month, 1);
                fromDate = DateTime.SpecifyKind(fromDate, DateTimeKind.Utc);

                DateTime toDate = DateTime.SpecifyKind(request.ToDate.Value.Date, DateTimeKind.Utc).AddDays(1).AddTicks(-1);

                fromandToDatePredicate = c => c.BillDate >= fromDate && c.BillDate <= toDate;
            }
            else if (request.FinYearDetailId.HasValue)
            {
                fromandToDatePredicate = c => c.FinyearDetailId == request.FinYearDetailId.Value;
            }

            return fromandToDatePredicate;
        }

    }
}
