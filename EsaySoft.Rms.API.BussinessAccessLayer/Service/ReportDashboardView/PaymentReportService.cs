using Azure.Core;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Vml;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Reports;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Reports;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using System.Text.Json;
using ZXing;

namespace EsaySoft.Rms.API.Service.Service.ReportDashboardView
{
    public class PaymentReportService : IPaymentReportService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly IPaymentReportRepository _paymentReportRepository;
        private readonly IFinancialYearRepository _financialYearRepository;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;
        private readonly IHierarchyNomenclatureRepository _hierarchyNomenclatureRepository;

        public PaymentReportService(ISignedInUserService signedInUserService, IPaymentReportRepository paymentReportRepository, IFinancialYearRepository financialYearRepository,
                                    IGeneticDataProcessService geneticDataProcessService, IStringLocalizer<SharedResource> stringLocalizer, IAdminHierarchyRepository adminHierarchyRepository,
                                    IHierarchyNomenclatureRepository hierarchyNomenclatureRepository)
        {
            _signedInUserService = signedInUserService;
            _paymentReportRepository = paymentReportRepository;
            _financialYearRepository = financialYearRepository;
            _genericMethodUtility = geneticDataProcessService;
            _localizer = stringLocalizer;
            _adminHierarchyRepository = adminHierarchyRepository;
            _hierarchyNomenclatureRepository = hierarchyNomenclatureRepository;
        }

        public async Task<(ConsumerWisePaymentReport data, int total)> GetConsumerPaymentReportByParams(PaymentProcessReport paymentProcessReport)
        {
            ConsumerWisePaymentReport reportData = new();
            if (paymentProcessReport.AdminHierarchyIds == null || paymentProcessReport.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                paymentProcessReport.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            var (consumerIdPredicate, modeOfPaymentPredicate, fromandToDatePredicate) = await ConsumerPaymentPerdicate(paymentProcessReport);
            var (consumerReport, total) = await _paymentReportRepository.GetConsumerPaymentReportByParams(paymentProcessReport, modeOfPaymentPredicate,
                fromandToDatePredicate, consumerIdPredicate);

            if (consumerReport != null && consumerReport.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(paymentProcessReport.AdminHierarchyIds.First());
                reportData.Data = consumerReport;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        public async Task<FileResponse> ConsumerWisePaymentExport(string exportType, PaymentProcessReport paymentProcessReport)
        {
            paymentProcessReport.PageSize = default;
            paymentProcessReport.PageNo = default;

            var (consumerIdPredicate, modeOfPaymentPredicate, fromandToDatePredicate) = await ConsumerPaymentPerdicate(paymentProcessReport);

            var (consumerReport, total) = await _paymentReportRepository.GetConsumerPaymentReportByParams(paymentProcessReport, modeOfPaymentPredicate,
                fromandToDatePredicate, consumerIdPredicate);

            string json = _localizer["ExportConsumerWisePaymentHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.Equals(ExportType.Excel.ToString()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(consumerReport, _localizer["ReportConsumerWisePayment"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportConsumerWisePayment"], exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(consumerReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportConsumerWisePayment"], exportType);
            }
        }

        public async Task<FileResponse> AreaWisePaymentExport(string exportType, PaymentProcessReport paymentProcessReport)
        {
            paymentProcessReport.PageSize = default;
            paymentProcessReport.PageNo = default;
            var (consumerPredicate, modeOfPaymentPredicate, fromandToDatePredicate) = await AreaPaymentPredicate(paymentProcessReport);

            var (areaReport, total) = await _paymentReportRepository.GetAreaPaymentReportByParams(paymentProcessReport, consumerPredicate,
                modeOfPaymentPredicate, fromandToDatePredicate);
            string json = _localizer["ExportAreaWisePaymentHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.Equals(ExportType.Excel.ToString()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(areaReport, _localizer["ReportAreaWisePayment"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportAreaWisePayment"], exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(areaReport, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportAreaWisePayment"], exportType);
            }
        }

        public async Task<(AreaWisePaymentReport data, int total)> GetAreaPaymentReportByParams(PaymentProcessReport paymentProcessReport)
        {
            AreaWisePaymentReport reportData = new();
            if (paymentProcessReport.AdminHierarchyIds == null || paymentProcessReport.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                paymentProcessReport.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            var (consumerPredicate, modeOfPaymentPredicate, fromandToDatePredicate) = await AreaPaymentPredicate(paymentProcessReport);

            var (areaReport, total) = await _paymentReportRepository.GetAreaPaymentReportByParams(paymentProcessReport, consumerPredicate,
                modeOfPaymentPredicate, fromandToDatePredicate);

            if (areaReport != null && areaReport.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(paymentProcessReport.AdminHierarchyIds!.First());
                reportData.Data = areaReport;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        public async Task<(PaymentModeReportViewModel Report, int Total)> GetPaymentModeReportByParams(PaymentProcessReport paymentProcessReport)
        {
            //Initially predicate will be true
            Expression<Func<Paymentcollection, bool>> paymentCollectionPredicate = c => true;
            Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate = c => true;
            Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate = c => true;
            Expression<Func<Consumer, bool>> consumerPredicate = c => true;
            Expression<Func<Paymentcollection, bool>> paymentCollectionFinancialYearPredicate = c => true;

            //Division and Subdivision
            if (paymentProcessReport.SubDivisionIds != null && paymentProcessReport.SubDivisionIds.Count > 0 &&
                paymentProcessReport.DivisionIds != null && paymentProcessReport.DivisionIds.Count > 0)
            {
                paymentCollectionPredicate = c => c.Divisionid.HasValue && paymentProcessReport.DivisionIds.Contains(c.Divisionid.Value) &&
                    c.Subdivisionid.HasValue && paymentProcessReport.SubDivisionIds.Contains(c.Subdivisionid.Value);

            }
            else if (paymentProcessReport.DivisionIds != null && paymentProcessReport.DivisionIds.Count > 0)
            {
                paymentCollectionPredicate = c => c.Divisionid.HasValue && paymentProcessReport.DivisionIds.Contains(c.Divisionid.Value);
            }

            //Admin Hierarchy Filters
            if (paymentProcessReport.AdminHierarchyIds != null && paymentProcessReport.AdminHierarchyIds.Count > 0)
            {
                var _childAdminHirness = _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(paymentProcessReport.AdminHierarchyIds).Result;
                if (_childAdminHirness != null && _childAdminHirness.Any() && _childAdminHirness.Count > 0)
                    consumerPredicate = c => c.Adminhierarchyid > 0 && _childAdminHirness.Contains(c.Adminhierarchyid);

            }
            //From and To date
            if (paymentProcessReport.FromDate.HasValue && paymentProcessReport.ToDate.HasValue)
            {
                fromandToDatePredicate = c => c.Paymentcollectiondate >= DateTime.SpecifyKind(paymentProcessReport.FromDate.Value, DateTimeKind.Utc) && c.Paymentcollectiondate <= DateTime.SpecifyKind(paymentProcessReport.ToDate.Value, DateTimeKind.Utc);
            }

            //Year and month
            if (paymentProcessReport.FinYearId != null && paymentProcessReport.FinYearId > 0 && paymentProcessReport.FinYearDetailId != null && paymentProcessReport.FinYearDetailId > 0)
            {
                paymentCollectionFinancialYearPredicate = c => c.Finyeardetailid == paymentProcessReport.FinYearDetailId;
            }

            return await _paymentReportRepository.GetPaymentModeReportByParams(paymentProcessReport, paymentCollectionPredicate, modeOfPaymentPredicate,
                                                                                    fromandToDatePredicate, paymentCollectionFinancialYearPredicate, consumerPredicate);
        }

        public async Task<(PaymentCancellationSummaryReportViewModel data, int total)> PaymentCancellationSummaryReport(PaymentCancellationReport paymentCancellationReport)
        {
            PaymentCancellationSummaryReportViewModel reportData = new();
            if (paymentCancellationReport.AdminHierarchyIds == null || paymentCancellationReport.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                paymentCancellationReport.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            var (fromandToDatePredicate, tariffPredicate) = await PaymentCancellationPredicate(paymentCancellationReport);
            var (list, total) = await _paymentReportRepository.PaymentCancellationSummaryReport(paymentCancellationReport, fromandToDatePredicate, tariffPredicate);

            if (list != null && list.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(paymentCancellationReport.AdminHierarchyIds.First());
                reportData.Data = list;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        public async Task<(PaymentCancellationReportViewModel? data, int total)> PaymentCancellationDetailReport(PaymentCancellationReport paymentCancellationReport)
        {
            if (paymentCancellationReport.AdminHierarchyIds == null || paymentCancellationReport.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                paymentCancellationReport.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            var (fromandToDatePredicate, tariffPredicate) = await PaymentCancellationPredicate(paymentCancellationReport);
            var (data, total) = await _paymentReportRepository.PaymentCancellationDetailReport(paymentCancellationReport, fromandToDatePredicate, tariffPredicate);

            if (data != null)
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(paymentCancellationReport.AdminHierarchyIds.First());
                data.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                data.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (data, total);
        }

        public async Task<(CollectionBillingHeadWiseSummaryReport data, int total)> CollectionBillingHeadWiseSummaryReport(PaymentReport paymentReport)
        {
            CollectionBillingHeadWiseSummaryReport reportData = new();
            if (paymentReport.AdminHierarchyIds == null || paymentReport.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                paymentReport.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            var (financialYearPredicate, tariffPredicate) = CollectionBillingHeadWisePredicate(paymentReport);
            var (list, total) = await _paymentReportRepository.CollectionBillingHeadWiseSummaryReport(paymentReport, financialYearPredicate, tariffPredicate);

            if (list != null && list.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(paymentReport.AdminHierarchyIds.First());
                reportData.Data = list;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        public async Task<(CollectionBillingHeadWiseReportViewModel? data, int total)> CollectionBillingHeadWiseDetailReport(PaymentReport paymentReport)
        {
            if (paymentReport.AdminHierarchyIds == null || paymentReport.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                paymentReport.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }
            var (financialYearPredicate, tariffPredicate) = CollectionBillingHeadWisePredicate(paymentReport);
            var (list, total) = await _paymentReportRepository.CollectionBillingHeadWiseDetailReport(paymentReport, financialYearPredicate, tariffPredicate);
            if (list != null)
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(paymentReport.AdminHierarchyIds.First());
                list.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                list.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (list, total);
        }

        public async Task<FileResponse> PaymentCancellationSummaryExport(string exportType, PaymentCancellationReport paymentCancellationReport)
        {
            paymentCancellationReport.PageSize = default;
            paymentCancellationReport.PageNo = default;
            var (fromandToDatePredicate, tariffPredicate) = await PaymentCancellationPredicate(paymentCancellationReport);
            var (paymentCancellation, total) = await _paymentReportRepository.PaymentCancellationSummaryReport(paymentCancellationReport, fromandToDatePredicate, tariffPredicate);

            string json = _localizer["ExportPaymentCancellationSummaryHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.Equals(ExportType.Excel.ToString()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(paymentCancellation, _localizer["ReportPaymentCancellationSummary"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportPaymentCancellationSummary"], exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(paymentCancellation, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportPaymentCancellationSummary"], exportType);
            }
        }

        public async Task<FileResponse?> PaymentCancellationDetailExport(string exportType, PaymentCancellationReport paymentCancellationReport)
        {
            paymentCancellationReport.PageSize = default;
            paymentCancellationReport.PageNo = default;

            var (fromandToDatePredicate, tariffPredicate) = await PaymentCancellationPredicate(paymentCancellationReport);
            var (paymentCancellation, total) = await _paymentReportRepository.PaymentCancellationDetailReport(paymentCancellationReport, fromandToDatePredicate, tariffPredicate);

            if (paymentCancellation == null || paymentCancellation.Details == null || paymentCancellation.Details.Count == default) return null;

            string title = _localizer["ReportPaymentCancellationDetailTitle"];
            string[] headers = new string[7];

            if (paymentCancellation.FromDate.HasValue && paymentCancellation.ToDate.HasValue)
            {
                headers[0] = _localizer["PaymentFromDate"] + $" : {paymentCancellation.FromDate.Value.Date:yyyy-MM-dd}";
                headers[1] = _localizer["PaymentToDate"] + $" : {paymentCancellation.ToDate.Value.Date:yyyy-MM-dd}";
            }
            else
            {
                headers[0] = _localizer["PaymentMonth"] + $" : {paymentCancellation.PaymentMonth}";
                headers[1] = _localizer["PaymentYear"] + $" : {paymentCancellation.PaymentYear}";
            }
            //headers[2] = _localizer["Division"] + $" : {paymentCancellation.Division}";
            //headers[3] = _localizer["SubDivision"] + $" : {paymentCancellation.Subdivision}";
            headers[4] = _localizer["Tariff"] + $" : {paymentCancellation.Tariff}";
            headers[5] = _localizer["BillMonth"] + $" : {paymentCancellation.BillMonth}";
            headers[6] = _localizer["BillYear"] + $" : {paymentCancellation.BillYear}";

            string json = _localizer["ExportPaymentCancellationDetailHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.Equals(ExportType.Excel.ToString()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(paymentCancellation.Details, title, headers, _localizer["ReportPaymentCancellationDetail"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportPaymentCancellationDetail"], exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(paymentCancellation.Details, title, headers, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, _localizer["ReportPaymentCancellationDetail"], exportType);
            }
        }

        //public async Task<(List<UnbilledSummaryReport> list, int total)> UnbilledSummaryReport_old(UnBilledReport unBilledReport)
        //{
        //    var (adminHierarchyPredicate, financialYearPredicate, readingFinancialYearPredicate, tariffPredicate) = await UnbilledReportPredicate(unBilledReport);
        //    return await _paymentReportRepository.UnbilledSummaryReport(unBilledReport, adminHierarchyPredicate, financialYearPredicate, tariffPredicate);
        //}


        public async Task<(UnbilledSummaryReportViewModel list, int total)> UnbilledSummaryReport(SummaryReportDateParam requestParams)
        {
            UnbilledSummaryReportViewModel reportData = new();
            List<UnbilledSummaryReport> result = [];
            int total = default;

            Expression<Func<Consumer, bool>> adminHierarchyPredicate = c => true;
            Expression<Func<BillingHeader, bool>> financialYearPredicate = c => true;
            Expression<Func<Tariffcategory, bool>> tariffPredicate = c => true;
            Expression<Func<Meterreading, bool>> readingFinancialYearPredicate = c => true;

            if (requestParams.AdminHierarchyIds == null || requestParams.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                requestParams.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            //Tariff
            if (requestParams.TariffCategoryIds != null && requestParams.TariffCategoryIds.Count > 0)
            {
                tariffPredicate = c => requestParams.TariffCategoryIds.Contains(c.TariffCategoryId);
            }

            if (requestParams.FinYearId.HasValue && requestParams.FinYearDetailId.HasValue)
            {
                FinancialYearDetailViewModel? finYearDetail = await _financialYearRepository.GetFinancialYearDetailById(requestParams.FinYearDetailId.Value);
                if (finYearDetail != null)
                {
                    financialYearPredicate = c => c.FinyearId == requestParams.FinYearId.Value && c.FinyearDetailId == requestParams.FinYearDetailId.Value;
                    readingFinancialYearPredicate = c => c.Finyeardetailid == requestParams.FinYearDetailId;

                    var (unbilledStatusReport, totalCount) = await _paymentReportRepository.UnbilledSummaryReport(requestParams, readingFinancialYearPredicate, financialYearPredicate, tariffPredicate);
                    result = unbilledStatusReport;
                    total = totalCount;
                }
            }
            if (result != null && result.Any())
            {
                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(requestParams.AdminHierarchyIds.First());
                reportData.Data = result;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        public async Task<FileResponse> UnbilledSummaryReportExport(string exportType, SummaryReportDateParam requestParams)
        {
            requestParams.PageSize = default;
            requestParams.PageNo = default;

            UnbilledSummaryReportViewModel reportData = new();
            List<UnbilledSummaryReport> result = [];
            int total = default;

            Expression<Func<Consumer, bool>> adminHierarchyPredicate = c => true;
            Expression<Func<BillingHeader, bool>> financialYearPredicate = c => true;
            Expression<Func<Tariffcategory, bool>> tariffPredicate = c => true;
            Expression<Func<Meterreading, bool>> readingFinancialYearPredicate = c => true;

            if (requestParams.AdminHierarchyIds == null || requestParams.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                requestParams.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            //Tariff
            if (requestParams.TariffCategoryIds != null && requestParams.TariffCategoryIds.Count > 0)
            {
                tariffPredicate = c => requestParams.TariffCategoryIds.Contains(c.TariffCategoryId);
            }

            if (requestParams.FinYearId.HasValue && requestParams.FinYearDetailId.HasValue)
            {
                FinancialYearDetailViewModel? finYearDetail = await _financialYearRepository.GetFinancialYearDetailById(requestParams.FinYearDetailId.Value);
                if (finYearDetail != null)
                {
                    financialYearPredicate = c => c.FinyearId == requestParams.FinYearId.Value && c.FinyearDetailId == requestParams.FinYearDetailId.Value;
                    readingFinancialYearPredicate = c => c.Finyeardetailid == requestParams.FinYearDetailId;
                }
            }
            var (unbilledStatusReport, totalCount) = await _paymentReportRepository.UnbilledSummaryReport(requestParams, readingFinancialYearPredicate, financialYearPredicate, tariffPredicate);
            result = unbilledStatusReport;


            var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(requestParams.AdminHierarchyIds.First());
            var dictionary = _genericMethodUtility.GetExcelHeaderList("ReportUnbilledSummaryHeader", adminHierarchyNomenclature.Hierarchynomenclaturelongdesc, adminHierarchyNomenclature.HierarchyNomenclarureParentDesc);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(result, _localizer["ReportUnbilledSummary"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportUnbilledSummary", exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(result, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportUnbilledSummary", exportType);
            }
        }

        //public async Task<(UnbilledReport data, int total)> UnbilledDetailReport_old(UnBilledReport unBilledReport)
        //{
        //    var (adminHierarchyPredicate, financialYearPredicate, readingFinancialYearPredicate, tariffPredicate) = await UnbilledReportPredicate(unBilledReport);
        //    return await _paymentReportRepository.UnbilledDetailReport(unBilledReport, adminHierarchyPredicate, financialYearPredicate, readingFinancialYearPredicate, tariffPredicate);
        //}

        public async Task<(List<UnbilledDetailReport> data, int total)> UnbilledDetailReport(UnBilledDetailedReportSearchParams unBilledReportDetailSearch)
        {

            return await _paymentReportRepository.UnbilledDetailReport(unBilledReportDetailSearch);
        }

        public async Task<FileResponse> UnbilledDetailedReportExport(string exportType, UnBilledDetailedReportSearchParams unBilledReportDetailSearch)
        {
            unBilledReportDetailSearch.PageSize = default;
            unBilledReportDetailSearch.PageNo = default;
            List<UnbilledDetailReport> result = [];

            var (unbilledDetailedReportList, total) = await _paymentReportRepository.UnbilledDetailReport(unBilledReportDetailSearch);
            result = unbilledDetailedReportList;

            var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(unBilledReportDetailSearch.AdminHierarchyId);
            var dictionary = _genericMethodUtility.GetExcelHeaderList("ReportUnbilledDetailHeader", adminHierarchyNomenclature.Hierarchynomenclaturelongdesc, adminHierarchyNomenclature.HierarchyNomenclarureParentDesc);

            if (exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(result, _localizer["ReportUnbilledDetail"], dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportUnbilledDetail", exportType);
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(result, dictionary, null);
                return _genericMethodUtility.CreateFileResponse(byteArray, "ReportUnbilledDetail", exportType);
            }
        }
        public async Task<(BillingSummaryReport3 data, int total)> BillingSummaryReport(BillingSummaryReportParams billingSummaryReportParams)
        {
            BillingSummaryReport3 reportData = new();
            List<BillingSummaryReport2> billingSummaryReport = new List<BillingSummaryReport2>();

            if (billingSummaryReportParams.AdminHierarchyIds == null || billingSummaryReportParams.AdminHierarchyIds.Count == 0)
            {
                var _adminHierarchyList = await _adminHierarchyRepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
                billingSummaryReportParams.AdminHierarchyIds = _adminHierarchyList.Select(a => a.Adminhierarchyid).ToList();
            }

            var (financialYearPredicate, tariffPredicate, billingGroupPredicate) = BillingSummaryReportPredicate(billingSummaryReportParams);
            var (data, total) = await _paymentReportRepository.BillingSummaryReport(billingSummaryReportParams, financialYearPredicate, tariffPredicate, billingGroupPredicate);

            if (data != null && data.Count > default(int))
            {
                var groupes = data
                    .GroupBy(d => new
                    {
                        d.Month,
                        d.Year,
                        d.ParentAdminHierarchy,
                        d.AdminHierarchy,
                        d.Tariff,
                        d.BillingGroup
                    });

                foreach (var group in groupes)
                {
                    BillingSummaryReport2 row = new();

                    foreach (var item in group)
                    {
                        if (item.BillBasis == BillBasis.ACT.ToString())
                        {
                            BillingSummaryReportHelper(row.NumberOfBillGenerated.Actual, item);
                        }
                        else
                        {
                            BillingSummaryReportHelper(row.NumberOfBillGenerated.Average, item);
                        }
                        BillingSummaryReportHelper(row.NumberOfBillGenerated.Total, item);

                        row.Month = item.Month;
                        row.Year = item.Year;
                        row.ParentAdminHierarchy = item.ParentAdminHierarchy;
                        row.AdminHierarchy = item.AdminHierarchy;
                        row.Tariff = item.Tariff;
                        row.BillingGroup = item.BillingGroup;
                    }

                    billingSummaryReport.Add(row);
                }

                var adminHierarchyNomenclature = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureParentName(billingSummaryReportParams.AdminHierarchyIds!.First());
                total = billingSummaryReport.Count;
                billingSummaryReport = _genericMethodUtility.UsePagingSortingInData(billingSummaryReport, billingSummaryReportParams.PageNo, billingSummaryReportParams.PageSize, billingSummaryReportParams.OrderByColumn, billingSummaryReportParams.OrderBy);

                reportData.Data = billingSummaryReport;
                reportData.ParentCaption = adminHierarchyNomenclature.HierarchyNomenclarureParentDesc;
                reportData.ChildCaption = adminHierarchyNomenclature.Hierarchynomenclaturelongdesc;
            }
            return (reportData, total);
        }

        #region Private Method

        private async Task<(Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate,
            Expression<Func<Tariffcategory, bool>> tariffPredicate)> PaymentCancellationPredicate(PaymentCancellationReport paymentCancellationReport)
        {
            //Initially predicate will be true
            Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate = c => true;
            Expression<Func<Tariffcategory, bool>> tariffPredicate = c => true;

            //From and To date
            if (paymentCancellationReport.FromDate.HasValue && paymentCancellationReport.ToDate.HasValue)
            {
                fromandToDatePredicate = c => c.UpdatedOn >= new DateTime(paymentCancellationReport.FromDate.Value.Year, paymentCancellationReport.FromDate.Value.Month, paymentCancellationReport.FromDate.Value.Day, 0, 0, 0, DateTimeKind.Utc)
                   && c.UpdatedOn <= new DateTime(paymentCancellationReport.ToDate.Value.Year, paymentCancellationReport.ToDate.Value.Month, paymentCancellationReport.ToDate.Value.Day, 0, 0, 0, DateTimeKind.Utc).AddDays(1).AddTicks(-1);
            }
            else if (paymentCancellationReport.FinYearId.HasValue && paymentCancellationReport.FinYearDetailId.HasValue)
            {
                FinancialYearDetailViewModel? finYearDetail = await _financialYearRepository.GetFinancialYearDetailById(paymentCancellationReport.FinYearDetailId.Value);
                if (finYearDetail != null)
                {
                    fromandToDatePredicate = c => c.UpdatedOn >= finYearDetail.Startdate && c.UpdatedOn <= finYearDetail.Enddate;

                }
            }

            //Tariff
            if (paymentCancellationReport.TariffCategoryId.HasValue && paymentCancellationReport.TariffCategoryId > 0)
            {
                tariffPredicate = c => c.TariffCategoryId == paymentCancellationReport.TariffCategoryId;
            }

            return (fromandToDatePredicate, tariffPredicate);
        }

        private async Task<(Expression<Func<Consumer, bool>> consumerPredicate,
           Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate, Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate)> AreaPaymentPredicate(PaymentProcessReport paymentProcessReport)
        {
            //Initially predicate will be true
            Expression<Func<Consumer, bool>> consumerPredicate = c => true;
            Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate = c => true;
            Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate = c => true;

            //Mode of payment
            if (paymentProcessReport.ModeOfPayments != null && paymentProcessReport.ModeOfPayments.Count > 0)
            {
                modeOfPaymentPredicate = c => paymentProcessReport.ModeOfPayments.Contains(c.Paymentmode);
            }

            //From and To date
            if (paymentProcessReport.FromDate.HasValue && paymentProcessReport.ToDate.HasValue)
            {
                fromandToDatePredicate = c => c.Paymentcollectiondate >= new DateTime(paymentProcessReport.FromDate.Value.Year, paymentProcessReport.FromDate.Value.Month, paymentProcessReport.FromDate.Value.Day, 0, 0, 0, DateTimeKind.Utc)
                    && c.Paymentcollectiondate <= new DateTime(paymentProcessReport.ToDate.Value.Year, paymentProcessReport.ToDate.Value.Month, paymentProcessReport.ToDate.Value.Day, 0, 0, 0, DateTimeKind.Utc).AddDays(1).AddTicks(-1);
            }
            else if (paymentProcessReport.FinYearId.HasValue && paymentProcessReport.FinYearDetailId.HasValue)
            {
                FinancialYearDetailViewModel? finYearDetail = await _financialYearRepository.GetFinancialYearDetailById(paymentProcessReport.FinYearDetailId.Value);
                if (finYearDetail != null)
                {
                    fromandToDatePredicate = c => c.Paymentcollectiondate >= finYearDetail.Startdate && c.Paymentcollectiondate <= finYearDetail.Enddate;

                }
            }

            return (consumerPredicate, modeOfPaymentPredicate, fromandToDatePredicate);
        }

        private async Task<(Expression<Func<Consumer, bool>> consumerIdPredicate,
                Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate, Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate)> ConsumerPaymentPerdicate(PaymentProcessReport paymentProcessReport)
        {
            //Initially predicate will be true
            Expression<Func<Consumer, bool>> consumerIdPredicate = c => true;
            Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate = c => true;
            Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate = c => true;

            //Mode of payment
            if (paymentProcessReport.ModeOfPayments != null && paymentProcessReport.ModeOfPayments.Count > 0)
            {
                modeOfPaymentPredicate = c => paymentProcessReport.ModeOfPayments.Contains(c.Paymentmode);
            }

            //From and To date
            if (paymentProcessReport.FromDate.HasValue && paymentProcessReport.ToDate.HasValue)
            {
                fromandToDatePredicate = c => c.Paymentcollectiondate >= new DateTime(paymentProcessReport.FromDate.Value.Year, paymentProcessReport.FromDate.Value.Month, paymentProcessReport.FromDate.Value.Day, 0, 0, 0, DateTimeKind.Utc)
                       && c.Paymentcollectiondate <= new DateTime(paymentProcessReport.ToDate.Value.Year, paymentProcessReport.ToDate.Value.Month, paymentProcessReport.ToDate.Value.Day, 0, 0, 0, DateTimeKind.Utc).AddDays(1).AddTicks(-1);
            }
            else if (paymentProcessReport.FinYearId.HasValue && paymentProcessReport.FinYearDetailId.HasValue)
            {
                FinancialYearDetailViewModel? finYearDetail = await _financialYearRepository.GetFinancialYearDetailById(paymentProcessReport.FinYearDetailId.Value);
                if (finYearDetail != null)
                {
                    fromandToDatePredicate = c => c.Paymentcollectiondate >= finYearDetail.Startdate && c.Paymentcollectiondate <= finYearDetail.Enddate;

                }
            }

            //ConsumerId
            if (paymentProcessReport.ConsumerNo != null && paymentProcessReport.ConsumerNo.Length > 0)
            {
                consumerIdPredicate = c => c.ConsumerNo == paymentProcessReport.ConsumerNo;
            }
            return (consumerIdPredicate, modeOfPaymentPredicate, fromandToDatePredicate);
        }

        private (Expression<Func<BillingHeader, bool>> financialYearPredicate,
             Expression<Func<BillingHeader, bool>> tariffPredicate) CollectionBillingHeadWisePredicate(PaymentReport paymentReport)
        {
            Expression<Func<BillingHeader, bool>> financialYearPredicate = c => true;
            Expression<Func<BillingHeader, bool>> tariffPredicate = c => true;

            //Year and month
            if (paymentReport.FinYearId != null && paymentReport.FinYearId > 0 && paymentReport.FinYearDetailId != null && paymentReport.FinYearDetailId > 0)
            {
                financialYearPredicate = c => c.FinyearDetailId == paymentReport.FinYearDetailId;
            }
            else if (paymentReport.FromDate.HasValue && paymentReport.ToDate.HasValue)
            {
                financialYearPredicate = c => c.BillDate >= new DateTime(paymentReport.FromDate.Value.Year, paymentReport.FromDate.Value.Month, paymentReport.FromDate.Value.Day, 0, 0, 0, DateTimeKind.Utc)
                    && c.BillDate <= new DateTime(paymentReport.ToDate.Value.Year, paymentReport.ToDate.Value.Month, paymentReport.ToDate.Value.Day, 0, 0, 0, DateTimeKind.Utc).AddDays(1).AddTicks(-1);
            }

            //Tariff
            if (paymentReport.TariffCategoryIds != null && paymentReport.TariffCategoryIds.Count > 0)
            {
                tariffPredicate = c => c.TariffCategoryId > 0 && paymentReport.TariffCategoryIds.Contains(c.TariffCategoryId);
            }

            return (financialYearPredicate, tariffPredicate);
        }


        private async Task<(Expression<Func<Consumer, bool>> adminHierarchyPredicate, Expression<Func<BillingHeader, bool>> financialYearPredicate, Expression<Func<Meterreading, bool>> readingFinancialYearPredicate,
            Expression<Func<Tariffcategory, bool>> tariffPredicate)> UnbilledReportPredicate(UnBilledReport unBilledReport)
        {
            Expression<Func<Consumer, bool>> adminHierarchyPredicate = c => true;
            Expression<Func<BillingHeader, bool>> financialYearPredicate = c => true;
            Expression<Func<Tariffcategory, bool>> tariffPredicate = c => true;
            Expression<Func<Meterreading, bool>> readingFinancialYearPredicate = c => true;

            //Admin Hierarchy Filters
            if (unBilledReport.AdminHierarchyIds != null && unBilledReport.AdminHierarchyIds.Count > 0)
            {
                var _childAdminHirness = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(unBilledReport.AdminHierarchyIds);
                if (_childAdminHirness != null && _childAdminHirness.Any() && _childAdminHirness.Count > 0)
                    adminHierarchyPredicate = c => c.Adminhierarchyid > 0 && _childAdminHirness.Contains(c.Adminhierarchyid);
            }

            //Tariff
            if (unBilledReport.TariffCategoryId.HasValue && unBilledReport.TariffCategoryId > 0)
            {
                tariffPredicate = c => c.TariffCategoryId == unBilledReport.TariffCategoryId;
            }

            //Year and month
            if (unBilledReport.FinYearId != null && unBilledReport.FinYearId > 0 && unBilledReport.FinYearDetailId != null && unBilledReport.FinYearDetailId > 0)
            {
                financialYearPredicate = c => c.FinyearDetailId == unBilledReport.FinYearDetailId;
                readingFinancialYearPredicate = c => c.Finyeardetailid == unBilledReport.FinYearDetailId;
            }

            return (adminHierarchyPredicate, financialYearPredicate, readingFinancialYearPredicate, tariffPredicate);
        }

        private BillingSummaryDetails BillingSummaryReportHelper(BillingSummaryDetails detail, BillingSummaryReport item)
        {
            detail.NumberOfBills = (detail.NumberOfBills ?? 0) + item.NumberOfBills;
            detail.UnitBilled = (detail.UnitBilled ?? 0) + item.UnitBilled;
            detail.ECAmount = (detail.ECAmount ?? 0) + item.ECAmount;
            detail.MTax = (detail.MTax ?? 0) + item.MTax;
            detail.VAT = (detail.VAT ?? 0) + item.VAT;
            detail.RebateAmount = (detail.RebateAmount ?? 0) + item.RebateAmount;
            detail.TotalBillAmount = (detail.TotalBillAmount ?? 0) + item.TotalBillAmount;
            return detail;
        }

        private (Expression<Func<BillingHeader, bool>> financialYearPredicate, Expression<Func<BillingHeader, bool>> tariffPredicate,
            Expression<Func<BillingHeader, bool>> billingGroupPredicate) BillingSummaryReportPredicate(BillingSummaryReportParams billingSummaryReportParams)
        {
            Expression<Func<BillingHeader, bool>> financialYearPredicate = c => true;
            Expression<Func<BillingHeader, bool>> tariffPredicate = c => true;
            Expression<Func<BillingHeader, bool>> billingGroupPredicate = c => true;

            //Year and month
            if (billingSummaryReportParams.FinYearId != null && billingSummaryReportParams.FinYearId > 0 && billingSummaryReportParams.FinYearDetailId != null && billingSummaryReportParams.FinYearDetailId > 0)
            {
                financialYearPredicate = c => c.FinyearDetailId == billingSummaryReportParams.FinYearDetailId;
            }
            else if (billingSummaryReportParams.FromDate.HasValue && billingSummaryReportParams.ToDate.HasValue)
            {
                financialYearPredicate = c => c.BillDate >= new DateTime(billingSummaryReportParams.FromDate.Value.Year, billingSummaryReportParams.FromDate.Value.Month, billingSummaryReportParams.FromDate.Value.Day, 0, 0, 0, DateTimeKind.Utc)
                    && c.BillDate <= new DateTime(billingSummaryReportParams.ToDate.Value.Year, billingSummaryReportParams.ToDate.Value.Month, billingSummaryReportParams.ToDate.Value.Day, 0, 0, 0, DateTimeKind.Utc).AddDays(1).AddTicks(-1);
            }

            //Tariff
            if (billingSummaryReportParams.TariffCategoryIds != null && billingSummaryReportParams.TariffCategoryIds.Count > 0)
            {
                tariffPredicate = c => c.TariffCategoryId > 0 && billingSummaryReportParams.TariffCategoryIds.Contains(c.TariffCategoryId);
            }

            //BillingGroup
            if (billingSummaryReportParams.BillingGroupIds != null && billingSummaryReportParams.BillingGroupIds.Count > 0)
            {
                billingGroupPredicate = c => c.BillingGroupId.HasValue && billingSummaryReportParams.BillingGroupIds.Contains(c.BillingGroupId.Value);
            }

            return (financialYearPredicate, tariffPredicate, billingGroupPredicate);
        }


        #endregion
    }
}
