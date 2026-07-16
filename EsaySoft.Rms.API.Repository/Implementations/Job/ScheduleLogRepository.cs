using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Job;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using System.Text.Json;

namespace EsaySoft.Rms.API.Repository.Implementations.Job
{
    public class ScheduleLogRepository : Repository<ScheduleLog>, IScheduleLogRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public ScheduleLogRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public IList<ScheduleLogViewModel> GetTodaysScheduledTask()
        {
            var slViewModel = (from pcd in _dbContext.Processcreationdetails
                               join pc in _dbContext.Processcreations on pcd.Processcreationid equals pc.Id
                               join pt in _dbContext.Processtypes on pc.Processtypeid equals pt.Id
                               where pcd.IsActive == true && DateTime.Compare(DateTime.SpecifyKind(pcd.Startdate.Value, DateTimeKind.Utc).Date, DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc).Date) == 0
                               && pt.IsActive == true
                               orderby pcd.Starttime
                               select new ScheduleLogViewModel()
                               {
                                   ExcutionOn = DateTime.SpecifyKind(new DateTime(pcd.Startdate.Value.Year, pcd.Startdate.Value.Month, pcd.Startdate.Value.Day, pcd.Starttime.Value.Hour, pcd.Starttime.Value.Minute, pcd.Starttime.Value.Second), DateTimeKind.Utc),
                                   ParentScheduleLogId = pc.Id,
                                   ProcessCraetionDetailId = pcd.Id,
                                   ApiUrl = pt.ApiName,
                                   MethodType = pt.ApiType,
                                   ProcessTypeId = pt.Id,
                                   Processdescription = pt.Processdescription,
                                   Billinggroupids = pc.Billgroupid,
                                   FinyearId = pc.Finyearid,
                                   BillMonthId = pcd.Finyeardetailid

                               }).ToList();
            if (slViewModel != null && slViewModel.Count > 0)
            {
                foreach (var item in slViewModel)
                {
                    var division_sub = (from bgm in _dbContext.BillingGroupMappings
                                        join bg in _dbContext.Billinggroups on bgm.Billinggroupid equals bg.Billinggroupid
                                        where bg.Billinggroupid == item.Billinggroupids
                                        select new
                                        {
                                            bgm.ParentAdminhierarchyid,
                                            bgm.Adminhierarchyid
                                        }).Distinct().FirstOrDefault();

                    if (division_sub != null)
                        item.Params = GetParam(item.Processdescription, (int)item.Billinggroupids, (int)item.FinyearId, (int)item.BillMonthId, (int)division_sub.Adminhierarchyid);
                }
            }

            return slViewModel;
        }

        public IList<ScheduleLogViewModel> GetUnScheduledTask()
        {
            var slViewModel = (from sl in _dbContext.ScheduleLogs
                               where sl.IsProcessed == false && sl.IsProcessing == false && sl.IsError == false && sl.IsDeleted == false && sl.IsDiscarded == false
                               && DateTime.Compare(DateTime.SpecifyKind(sl.ExcutionOn, DateTimeKind.Utc).Date, DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc).Date) <= 0
                               select new ScheduleLogViewModel()
                               {
                                   ScheduleLogId = sl.ScheduleLogId,
                                   CustomerId = sl.CustomerId,
                                   ApiUrl = sl.ApiUrl,
                                   MethodType = sl.MethodType,
                                   Params = sl.Params,
                                   ResultData = sl.ResultData,
                                   IsProcessed = sl.IsProcessed,
                                   IsProcessing = sl.IsProcessing,
                                   ProcessedOn = sl.ProcessedOn,
                                   IsError = sl.IsError,
                                   IsDiscarded = sl.IsDiscarded,
                                   LogMessage = sl.LogMessage,
                                   Reason = sl.Reason,
                                   ErrorLogTrace = sl.ErrorLogTrace,
                                   PostCompleteNotifyParams = sl.PostCompleteNotifyParams,
                                   ParentScheduleLogId = sl.ParentScheduleLogId,
                                   ProcessCraetionDetailId = sl.ProcessCraetionDetailId,
                                   Priority = sl.Priority,
                                   ExcutionOn = sl.ExcutionOn,
                                   IsActive = sl.IsActive,
                                   IsDeleted = sl.IsDeleted

                               }).ToList();


            return slViewModel;
        }

        public async Task<ScheduleLog> GetScheduleLog(long id)
        {
            return await _dbContext.ScheduleLogs.FindAsync(id);
        }

        public int GetDuplicateScheduleLog(long procceDetailId, DateTime dateTime)
        {
            var lstItems = _dbContext.ScheduleLogs.Count(s => s.ProcessCraetionDetailId == procceDetailId && s.ExcutionOn == dateTime);
            return lstItems;
        }

        private string GetParam(string paramtype, int billingGrpId, int FinyearId, int BillMonthId, int adminHierarchyId)
        {
            string serializeParam = string.Empty;

            switch (paramtype)
            {
                case "Meter Data Reading":

                    break;

                case "Meter Data Validation":
                    BillGenerationScheduleParam objParamMeterVerify = new BillGenerationScheduleParam();
                    objParamMeterVerify.billingCycleId = 1;
                    objParamMeterVerify.FinYearId = FinyearId;
                    objParamMeterVerify.finyeardetailId = BillMonthId;
                    objParamMeterVerify.billMonth = DateTime.Now.Month.ToString();
                    objParamMeterVerify.adminHierarchyId = adminHierarchyId;
                    objParamMeterVerify.billingGroupId = billingGrpId;
                    serializeParam = JsonSerializer.Serialize(objParamMeterVerify);

                    break;
                case "Monthly Bill Generation":
                    BillGenerationScheduleParam objParam = new BillGenerationScheduleParam();
                    objParam.SearchColumn = "";
                    objParam.SearchText = "";
                    objParam.SearchDataType = "";
                    objParam.OrderByColumn = "";
                    objParam.OrderBy = false;
                    objParam.PageNo = 0;
                    objParam.billYear = DateTime.Now.Year;
                    objParam.billMonth = DateTime.Now.Month.ToString();
                    objParam.billMonthId = BillMonthId;
                    objParam.FinYearId = FinyearId;
                    objParam.finyeardetailId = BillMonthId;
                    objParam.adminHierarchyId = adminHierarchyId;
                    objParam.billingGroupId = billingGrpId;
                    serializeParam = JsonSerializer.Serialize(objParam);

                    break;
                case "Bill Generation Verification":
                    BillGenerationScheduleParam objParamValidation = new BillGenerationScheduleParam();

                    objParamValidation.SearchColumn = "";
                    objParamValidation.SearchText = "";
                    objParamValidation.SearchDataType = "";
                    objParamValidation.OrderByColumn = "";
                    objParamValidation.OrderBy = false;
                    objParamValidation.PageNo = 0;
                    objParamValidation.billYear = DateTime.Now.Year;
                    objParamValidation.billMonth = DateTime.Now.Month.ToString();
                    objParamValidation.billMonthId = BillMonthId;
                    objParamValidation.FinYearId = FinyearId;
                    objParamValidation.finyeardetailId = BillMonthId;
                    objParamValidation.adminHierarchyId = adminHierarchyId;
                    objParamValidation.billingGroupId = billingGrpId;
                    serializeParam = JsonSerializer.Serialize(objParamValidation);

                    break;
                case "Bill Notification":

                    break;
                case "Payment Processing":
                    BillGenerationScheduleParam objParamProcess = new BillGenerationScheduleParam();
                    objParamProcess.billYear = DateTime.Now.Year;
                    objParamProcess.billMonth = DateTime.Now.Month.ToString();
                    objParamProcess.billingGroupId = billingGrpId;
                    objParamProcess.FinYearId = FinyearId;
                    objParamProcess.finyeardetailId = BillMonthId;
                    objParamProcess.billMonthId = BillMonthId;
                    objParamProcess.adminHierarchyId = adminHierarchyId;
                    serializeParam = JsonSerializer.Serialize(objParamProcess);
                    break;
                case "Bill Print":

                    break;
                default:

                    break;
            }
            return serializeParam;
        }
    }
}
