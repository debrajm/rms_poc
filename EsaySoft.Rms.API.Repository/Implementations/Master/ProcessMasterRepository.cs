using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Text.Json.Nodes;


namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ProcessMasterRepository : Repository<Processcreation>, IProcessMasterRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;
        public ProcessMasterRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public async Task<IList<BillingGroupViewModel>> GetBillingGroupDivisionWise(int adminHierarchyId, int parentAdminHierarchyId, int processtypeid)
        {
            if (adminHierarchyId > 0 && parentAdminHierarchyId == 0)
            {
                var billgroup1 = await _dbContext.Processcreations.Where(a => a.Processtypeid == processtypeid && a.IsActive == true).Select(b => b.Billgroupid).ToListAsync();

                var billgroup = await (from bg in _dbContext.Billinggroups
                                       join bgm in _dbContext.BillingGroupMappings on bg.Billinggroupid equals bgm.Billinggroupid
                                       where bgm.ParentAdminhierarchyid == parentAdminHierarchyId
                                       && !billgroup1.Contains(bg.Billinggroupid)

                                       select new BillingGroupViewModel()
                                       {
                                           Billinggroupid = bg.Billinggroupid,
                                           Billinggroupsyscode = bg.Billinggroupsyscode,
                                           Billinggroupshortdesc = bg.Billinggroupshortdesc

                                       }).Distinct().ToListAsync();


                return billgroup;
            }
            else if (parentAdminHierarchyId > 0 && adminHierarchyId > 0)
            {
                var billgroup1 = await _dbContext.Processcreations.Where(a => a.Processtypeid == processtypeid && a.IsActive == true).Select(b => b.Billgroupid).ToListAsync();

                var billgroup = await (from bg in _dbContext.Billinggroups
                                       join bgm in _dbContext.BillingGroupMappings on bg.Billinggroupid equals bgm.Billinggroupid
                                       where bgm.ParentAdminhierarchyid == parentAdminHierarchyId && bgm.Adminhierarchyid == adminHierarchyId
                                       && !billgroup1.Contains(bg.Billinggroupid)
                                       select new BillingGroupViewModel()
                                       {
                                           Billinggroupid = bg.Billinggroupid,
                                           Billinggroupsyscode = bg.Billinggroupsyscode,
                                           Billinggroupshortdesc = bg.Billinggroupshortdesc

                                       }).Distinct().ToListAsync();


                return billgroup;
            }
            else
                return null;
        }

        public IList<ProcessMasterViewModel> GetAllProcessMaster(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                List<ProcessMasterViewModel> lstprocessMasterDetail = (from pc in _dbContext.Processcreations
                                                                       join pt in _dbContext.Processtypes on pc.Processtypeid equals pt.Id
                                                                       join fy in _dbContext.FinancialYears on pc.Finyearid equals fy.Id
                                                                       join bg in _dbContext.Billinggroups on pc.Billgroupid equals bg.Billinggroupid
                                                                       join bgm in _dbContext.BillingGroupMappings on bg.Billinggroupid equals bgm.Billinggroupid
                                                                       join div in _dbContext.Adminhierarchies on bgm.ParentAdminhierarchyid equals div.Adminhierarchyid
                                                                       join subdiv in _dbContext.Adminhierarchies on bgm.Adminhierarchyid equals subdiv.Adminhierarchyid
                                                                       where pc.IsActive == true && pc.IsDeleted == false && pc.Finyearid == paramsObj.FinYearId
                                                                       && bgm.IsActive == true && bgm.IsDeleted == false
                                                                       && div.IsDeleted == false && div.IsActive == true
                                                                       && subdiv.IsDeleted == false && subdiv.IsActive == true

                                                                       select new ProcessMasterViewModel()
                                                                       {
                                                                           Id = pc.Id,
                                                                           Processname = pc.Processname,
                                                                           Processtypesettingid = pc.Processtypeid,
                                                                           Isactive = pc.IsActive,
                                                                           Billinggroupid = pc.Billgroupid,
                                                                           Startdayofmonth = pc.Startdayofmonth,
                                                                           Starttime = pc.Starttime,
                                                                           Createdon = pc.CreatedOn,
                                                                           Createdby = pc.Createdby,
                                                                           Updateddon = pc.UpdatedOn,
                                                                           Updatedby = pc.Updatedby,
                                                                           Processtypeid = pc.Processtypeid,
                                                                           ProcessTypeName = pt.Processdescription,
                                                                           Finyearid = pc.Finyearid,
                                                                           Year = Convert.ToInt32(fy.Finyearname),
                                                                           ProcessType_Id = pt.Id,
                                                                           BillinggroupNames = bg.Billinggroupshortdesc == null ? "" : bg.Billinggroupshortdesc,
                                                                           StartDay = pc.StartDay,
                                                                           Startdayofffset = pc.Startdayofffset,
                                                                           Cutoffday = pc.Cutoffday,
                                                                           Enddayoffset = pc.Enddayoffset,
                                                                           IsAutomated = pc.IsAutomated,
                                                                           RunTillEndOffset = pc.RunTillEndOffset,
                                                                           ParentAdminHierarchy = div.Adminhierarchyshortdesc == null ? "" : div.Adminhierarchyshortdesc,
                                                                           AdminHierarchy = subdiv.Adminhierarchyshortdesc == null ? "" : subdiv.Adminhierarchyshortdesc,
                                                                       }).ToList();


                var processMasterDetail = lstprocessMasterDetail.OrderBy(o => o.BillinggroupNames).ThenBy(p => p.ProcessType_Id).ToList();
                if (processMasterDetail != null && processMasterDetail.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        processMasterDetail = _genericUtility.FilterListData(processMasterDetail, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    totalnoRowCnt = processMasterDetail.Count;
                    processMasterDetail = _genericUtility.UsePagingSortingInData(processMasterDetail, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    processMasterDetail.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });

                    foreach (ProcessMasterViewModel item in processMasterDetail)
                    {
                        var processDetail = (from pc in _dbContext.Processcreationdetails
                                             where pc.Processcreationid == item.Id && pc.IsDeleted == false
                                             orderby pc.Id
                                             select new ProcessMasterDetailViewModel()
                                             {
                                                 Id = pc.Id,
                                                 Processcreationid = pc.Processcreationid,
                                                 Processdetailname = pc.Processdetailname,
                                                 Startdate = pc.Startdate,
                                                 Starttime = pc.Starttime,
                                                 Isactive = pc.IsActive,
                                                 Createdon = pc.CreatedOn,
                                                 Createdby = pc.Createdby,
                                                 Updateddon = pc.UpdatedOn,
                                                 Updatedby = pc.Updatedby,
                                                 CustomeStarttime = pc.CustomeStarttime,
                                                 CustomeStartdate = pc.CustomeStartdate
                                             }).ToList();

                        if (processDetail != null && processDetail.Count > 0)
                        {
                            item.lstProcessDetails = new List<ProcessMasterDetailViewModel>();
                            item.lstProcessDetails.AddRange(processDetail);
                        }
                    }
                }
                return processMasterDetail;
            }
            else
                return null;
        }

        public ProcessMasterViewModel GetProcessMasterById(long ProcessId)
        {
            if (ProcessId > 0)
            {
                var processMaster = (from pc in _dbContext.Processcreations
                                     join pt in _dbContext.Processtypes on pc.Processtypeid equals pt.Id
                                     join fy in _dbContext.FinancialYears on pc.Finyearid equals fy.Id
                                     join bg in _dbContext.Billinggroups on pc.Billgroupid equals bg.Billinggroupid

                                     where pc.Id.Equals(ProcessId)

                                     select new ProcessMasterViewModel()
                                     {
                                         Id = pc.Id,
                                         Processname = pc.Processname,
                                         Processtypesettingid = pc.Processtypeid,
                                         Isactive = pc.IsActive,
                                         Billinggroupid = pc.Billgroupid,
                                         Startdayofmonth = pc.Startdayofmonth,
                                         Starttime = pc.Starttime,
                                         Createdon = pc.CreatedOn,
                                         Createdby = pc.Createdby,
                                         Updateddon = pc.UpdatedOn,
                                         Updatedby = pc.Updatedby,
                                         Processtypeid = pc.Processtypeid,
                                         ProcessTypeName = pt.Processdescription,
                                         Year = Convert.ToInt32(fy.Finyearname),
                                         Starthr = pc.Starttime.Value.Hour,
                                         Startmin = pc.Starttime.Value.Minute,
                                         BillinggroupNames = bg.Billinggroupshortdesc,
                                         StartDay = pc.StartDay,
                                         Startdayofffset = pc.Startdayofffset,
                                         Cutoffday = pc.Cutoffday,
                                         Enddayoffset = pc.Enddayoffset,
                                         RunTillEndOffset = pc.RunTillEndOffset,
                                         IsAutomated = pc.IsAutomated,
                                         Finyearid = pc.Finyearid
                                     }).FirstOrDefault();

                if (processMaster != null)
                {

                    var processDetail = (from pc in _dbContext.Processcreationdetails
                                         where pc.Processcreationid == processMaster.Id && pc.IsDeleted == false
                                         orderby pc.Id
                                         select new ProcessMasterDetailViewModel()
                                         {
                                             Id = pc.Id,
                                             Processcreationid = pc.Processcreationid,
                                             Processdetailname = pc.Processdetailname,
                                             Startdate = pc.Startdate,
                                             Starttime = pc.Starttime,
                                             Isactive = pc.IsActive,
                                             Createdon = pc.CreatedOn,
                                             Createdby = pc.Createdby,
                                             Updateddon = pc.UpdatedOn,
                                             Updatedby = pc.Updatedby,
                                             CustomeStartdate = pc.CustomeStartdate,
                                             CustomeStarttime = pc.CustomeStarttime,
                                             Finyeardetailid = pc.Finyeardetailid
                                         }).ToList();

                    if (processDetail != null)
                    {
                        processMaster.lstProcessDetails = new List<ProcessMasterDetailViewModel>();
                        processMaster.lstProcessDetails.AddRange(processDetail);
                    }

                }
                return processMaster;
            }
            else
                return null;
        }

        public IList<ProcessMasterViewModel> GetAllProcessSettingDataWithDetail(ProcessArguments paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            if (paramsObj != null)
            {
                var processMasterDetail = (from pc in _dbContext.Processcreations
                                           join pt in _dbContext.Processtypes on pc.Processtypeid equals pt.Id
                                           join pcd in _dbContext.Processcreationdetails on pc.Id equals pcd.Processcreationid
                                           where pcd.Finyeardetailid == paramsObj.Month && pc.Finyearid == paramsObj.Year && pcd.IsDeleted == false
                                           orderby pc.Processname, pt.Id
                                           select new ProcessMasterViewModel()
                                           {
                                               Processtypeid = pt.Id,
                                               ProcessTypeName = pt.Processdescription,
                                               Isactive = pc.IsActive
                                           }).Distinct().ToList();

                if (processMasterDetail != null && processMasterDetail.Count > 0)
                {
                    foreach (ProcessMasterViewModel item in processMasterDetail)
                    {
                        var processDetail = (from pc in _dbContext.Processcreations
                                             join pt in _dbContext.Processtypes on pc.Processtypeid equals pt.Id
                                             join bg in _dbContext.Billinggroups on pc.Billgroupid equals bg.Billinggroupid
                                             join pcd in _dbContext.Processcreationdetails on pc.Id equals pcd.Processcreationid
                                             where pc.Processtypeid == item.Processtypeid && pcd.Finyeardetailid == paramsObj.Month
                                             && pc.Finyearid == paramsObj.Year && pcd.IsDeleted == false
                                             orderby bg.Billinggroupid, pcd.Startdate

                                             select new ProcessMasterDetailViewModel()
                                             {
                                                 Id = pcd.Id,
                                                 Processcreationid = pcd.Processcreationid,
                                                 Processdetailname = pcd.Processdetailname,
                                                 Startdate = pcd.Startdate,
                                                 Starttime = pcd.Starttime,
                                                 Isactive = pcd.IsActive,
                                                 Createdon = pcd.CreatedOn,
                                                 Createdby = pcd.Createdby,
                                                 Updateddon = pcd.UpdatedOn,
                                                 Updatedby = pcd.Updatedby,
                                                 CustomeStartdate = pcd.CustomeStartdate,
                                                 CustomeStarttime = pcd.CustomeStarttime,
                                                 BillingGroup = bg.Billinggroupshortdesc
                                             }).ToList();

                        if (processDetail != null && processDetail.Count > 0)
                        {
                            item.lstProcessDetails = new List<ProcessMasterDetailViewModel>();
                            item.lstProcessDetails.AddRange(processDetail);
                        }
                    }
                }
                return processMasterDetail;
            }
            else
                return null;
        }

        public ProcessMasterDetailViewModel GetProcessChildById(long ProcessChildId)
        {
            if (ProcessChildId > 0)
            {

                var processDetail = (from pc in _dbContext.Processcreationdetails
                                     where pc.Id == ProcessChildId
                                     orderby pc.Id
                                     select new ProcessMasterDetailViewModel()
                                     {
                                         Id = pc.Id,
                                         Processcreationid = pc.Processcreationid,
                                         Processdetailname = pc.Processdetailname,
                                         Startdate = pc.Startdate,
                                         Starttime = pc.Starttime,
                                         Isactive = pc.IsActive,
                                         Createdon = pc.CreatedOn,
                                         Createdby = pc.Createdby,
                                         Updateddon = pc.UpdatedOn,
                                         Updatedby = pc.Updatedby,
                                         CustomeStartdate = pc.CustomeStartdate,
                                         CustomeStarttime = pc.CustomeStarttime,
                                         Finyeardetailid = pc.Finyeardetailid
                                     }).FirstOrDefault();

                return processDetail;
            }
            else
                return null;
        }

        public IList<ProcessDataDateWiseViewModel> GetAllProcessSummaryMonthWise(int imonth, int iyear)
        {
            if (imonth > 0 && iyear > 0)
            {
                var processMasterDetail = _dbContext.Processcreationdetails
                                           //.Where(pc => pc.CustomeStartdate.Value.Month == imonth && pc.CustomeStartdate.Value.Year == iyear && pc.IsDeleted == false)
                                           .Where(pc => pc.Finyeardetailid == imonth && pc.IsDeleted == false)
                                           .GroupBy(g => new { g.CustomeStartdate })
                                           .Select(s => new ProcessDataDateWiseViewModel()
                                           {
                                               ProcessDate = s.Key.CustomeStartdate,
                                               Count = s.Count()

                                           }).ToList();


                return processMasterDetail;
            }
            else
                return null;
        }

        public IList<ProcessMasterDetailViewModel> GetAllProcessDetailMonthWise(DateTime processdt)
        {
            if (processdt != null)
            {
                var processDetail = (from pc in _dbContext.Processcreations
                                     join pt in _dbContext.Processtypes on pc.Processtypeid equals pt.Id
                                     join pcd in _dbContext.Processcreationdetails on pc.Id equals pcd.Processcreationid
                                     join sl in _dbContext.ScheduleLogs on pcd.Id equals sl.ProcessCraetionDetailId into ProcessCraetion
                                     from slx in ProcessCraetion.DefaultIfEmpty()
                                     where pcd.IsDeleted == false && DateTime.Compare(DateTime.SpecifyKind(pcd.CustomeStartdate.Value, DateTimeKind.Utc).Date, DateTime.SpecifyKind(processdt, DateTimeKind.Utc).Date) == 0
                                     orderby pc.Processname
                                     select new ProcessMasterDetailViewModel()
                                     {
                                         Id = pcd.Id,
                                         ProcessTypeName = pt.Processdescription,
                                         Processdetailname = pcd.Processdetailname,
                                         Startdate = pcd.Startdate,
                                         Starttime = pcd.Starttime,
                                         Isactive = pcd.IsActive,
                                         CustomeStartdate = pcd.CustomeStartdate,
                                         CustomeStarttime = pcd.CustomeStarttime,
                                         ProcessStatus = (slx.IsProcessed == true ? "Complete" : (slx.IsDiscarded == true ? "Cancel" : (slx.IsError == true ? "Error" : "Pending"))),
                                         ErrorReason = (!string.IsNullOrEmpty(slx.LogMessage) ? slx.LogMessage : (slx.IsDiscarded == true ? slx.Reason : ""))

                                     }).Distinct().ToList();

                return processDetail;
            }
            else
                return null;
        }

        public async Task<List<Processtype>> GetAllProcesstypes()
        {
            return await _dbContext.Processtypes.OrderBy(o => o.Id).ToListAsync();
        }

        public int IsProcessExistInScheduleLog(long ProcessId)
        {
            if (ProcessId > 0)
            {
                int iCount = 0;
                return iCount = (from pc in _dbContext.Processcreationdetails
                                 join schl in _dbContext.ScheduleLogs on pc.Id equals schl.ProcessCraetionDetailId
                                 where pc.Processcreationid == ProcessId
                                 select new ProcessMasterDetailViewModel()
                                 {
                                     Id = pc.Id,
                                     Processcreationid = pc.Processcreationid,
                                     Processdetailname = pc.Processdetailname,

                                 }).Count();

            }
            else
                return 0;
        }

        public IList<Processcreation> GetProcessMasterByProcessTypeId(int ProcessTypeId, bool IsActive)
        {
            if (ProcessTypeId > 0)
            {
                var processMaster = (from pc in _dbContext.Processcreations
                                     where pc.Processtypeid.Equals(ProcessTypeId)

                                     select new Processcreation()
                                     {
                                         Id = pc.Id,
                                         Processname = pc.Processname,
                                         Processtypeid = pc.Processtypeid,
                                         IsActive = IsActive,
                                         Billgroupid = pc.Billgroupid,
                                         Startdayofmonth = pc.Startdayofmonth,
                                         Starttime = pc.Starttime,
                                         CreatedOn = pc.CreatedOn,
                                         Createdby = pc.Createdby,
                                         UpdatedOn = pc.UpdatedOn,
                                         Updatedby = pc.Updatedby,
                                         StartDay = pc.StartDay,
                                         Startdayofffset = pc.Startdayofffset,
                                         Cutoffday = pc.Cutoffday,
                                         Enddayoffset = pc.Enddayoffset,
                                         RunTillEndOffset = pc.RunTillEndOffset,
                                         IsAutomated = pc.IsAutomated,
                                         Finyearid = pc.Finyearid
                                     }).ToList();

                if (processMaster != null && processMaster.Count > 0)
                {
                    foreach (var item in processMaster)
                    {
                        var processDetail = (from pc in _dbContext.Processcreationdetails
                                             where pc.Processcreationid == item.Id && pc.IsDeleted == false
                                             orderby pc.Id
                                             select new Processcreationdetail()
                                             {
                                                 Id = pc.Id,
                                                 Processcreationid = pc.Processcreationid,
                                                 Processdetailname = pc.Processdetailname,
                                                 Startdate = pc.Startdate,
                                                 Starttime = pc.Starttime,
                                                 IsActive = IsActive,
                                                 CreatedOn = pc.CreatedOn,
                                                 Createdby = pc.Createdby,
                                                 UpdatedOn = pc.UpdatedOn,
                                                 Updatedby = pc.Updatedby,
                                                 CustomeStartdate = pc.CustomeStartdate,
                                                 CustomeStarttime = pc.CustomeStarttime,
                                                 Finyeardetailid = pc.Finyeardetailid
                                             }).ToList();

                        if (processDetail != null)
                        {
                            item.Processcreationdetails = new List<Processcreationdetail>();
                            foreach (var item_child in processDetail)
                            {
                                item.Processcreationdetails.Add(item_child);
                            }
                        }
                    }

                }
                return processMaster;
            }
            else
                return null;
        }

        public Task<JsonArray> GetJobStatus(DateTime fromDate, DateTime toDate, int billingGroupId)
        {
            JsonArray jobStatusArray = [];
            int finYearId = 0;
            int minFinYearDetailId = 0;
            int maxFinYearDetailId = 0;

            // Initially predicate will be true
            Expression<Func<Consumer, bool>> consumerPredicate = c => true;
            Expression<Func<Processcreation, bool>> processCreationPredicate = pc => true;

            if (billingGroupId > 0)
            {
                consumerPredicate = c => c.Billinggroupid == billingGroupId;
                processCreationPredicate = pc => pc.Billgroupid == billingGroupId;
            }

            /*
             * Finyearid and Finyeardetailid
             */
            finYearId = _dbContext.FinancialYears.Where(f => f.Startdate.Year == fromDate.Year).Select(f => f.Id).FirstOrDefault();

            if (finYearId > 0)
            {
                minFinYearDetailId = _dbContext.FinancialYearDetails.Where(f => f.Finyearid == finYearId && f.Startdate.Month == fromDate.Month).Select(f => f.Id).FirstOrDefault();
                maxFinYearDetailId = _dbContext.FinancialYearDetails.Where(f => f.Finyearid == finYearId && f.Enddate.Month == toDate.Month).Select(f => f.Id).FirstOrDefault();
            }
            else
            {
                throw new Exception("Invalid date.");
            }

            if (minFinYearDetailId > 0 && maxFinYearDetailId > 0)
            {
                /*
                 *Process Types
                 */
                var processTypes = (
                    from pt in _dbContext.Processtypes
                    orderby pt.Id
                    select new
                    {
                        id = pt.Id,
                        description = pt.Processdescription
                    }).ToList();

                /*
                 * Process Creation
                 */
                var processCreationResult = (
                    from pc in _dbContext.Processcreations.Where(processCreationPredicate)
                        //where pc.Finyearid >= finYearId && pc.Finyearid <= finYearId
                        //    && pc.Finyeardetailid >= finYearDetailId && pc.Finyeardetailid <= finYearDetailId
                    select new
                    {
                        startDay = pc.StartDay,
                        billGroupId = pc.Billgroupid,
                        processTypeId = pc.Processtypeid
                    }).ToList();

                var processCreationGrouped = processCreationResult.GroupBy(pc => pc.billGroupId);


                /*
                 * Part 1 from Consumer and Meterreading
                 */
                var filteredReadings = (
                    from c in _dbContext.Consumers.Where(consumerPredicate)
                    join mr in _dbContext.Meterreadings
                        on c.Meterid equals mr.Meterid
                    where mr.Metercurrentreadingddate >= fromDate
                        && mr.Metercurrentreadingddate <= toDate
                        && mr.Finyearid == finYearId
                        && mr.Finyeardetailid >= minFinYearDetailId && mr.Finyeardetailid <= maxFinYearDetailId
                    select new
                    {
                        consumerId = c.Consumerid,
                        billingGroupId = c.Billinggroupid,
                        meterReadingId = mr.Meterreadingid,
                        validationStatus = mr.Validationstatus
                    }).ToList();

                /*
                 * part 2 from Consumer and Temptransbill
                 */
                var filteredBill = (
                    from ttb in _dbContext.BillingHeaders
                    join c in _dbContext.Consumers.Where(consumerPredicate)
                        on ttb.ConsumerId equals c.Consumerid
                    where _dbContext.Meterreadings.Any(mr =>
                        mr.Meterid == c.Meterid &&
                        mr.Metercurrentreadingddate >= fromDate
                        && mr.Metercurrentreadingddate <= toDate
                        && mr.Finyearid == finYearId
                        && mr.Finyeardetailid >= minFinYearDetailId && mr.Finyeardetailid <= maxFinYearDetailId) &&
                        ttb.FinyearId == finYearId &&
                        ttb.FinyearDetailId >= minFinYearDetailId && ttb.FinyearDetailId <= maxFinYearDetailId
                    group ttb by c.Billinggroupid into g
                    select new
                    {
                        billingGroupId = g.Key,
                        processed = g.Count(x => x.BillStatus == "Validated" || x.BillStatus == "Processed"),
                        validated = g.Count(x => x.BillStatus == "Validated")
                    }).ToList();

                /*
                 * Job status - Part 1 + Part 2
                 */
                var result = (
                    from fr in filteredReadings
                    join bg in _dbContext.Billinggroups
                        on fr.billingGroupId equals bg.Billinggroupid
                    join fb in filteredBill
                        on fr.billingGroupId equals fb.billingGroupId into frfbjoin
                    from fb in frfbjoin.DefaultIfEmpty()
                    group new { fr, bg, fb } by new
                    {
                        fr.billingGroupId,
                        bg.Billinggroupsyscode,
                        BillGen = fb?.processed ?? 0,
                        BillVer = fb?.validated ?? 0
                    } into g
                    select new
                    {
                        billingGroupId = g.Key.billingGroupId,
                        billingGroupSysCode = g.Key.Billinggroupsyscode,
                        consumers = g.Select(x => x.fr.consumerId).Distinct().Count(),
                        meterReading = g.Select(x => x.fr.meterReadingId).Distinct().Count(),
                        meterVerification = g.Where(x => x.fr.validationStatus == (int)MeterValidationTypeEnum.Valid).Select(x => x.fr.meterReadingId).Distinct().Count(),
                        billGeneration = g.Key.BillGen,
                        billVerification = g.Key.BillVer
                    }).ToList();

                if (result != null && result.Count > 0)
                {
                    foreach (var res in result)
                    {
                        var proCreation = processCreationGrouped.FirstOrDefault(g => g.Key == res.billingGroupId);

                        JsonObject jsonProCyc = new JsonObject();
                        int complete = 0;
                        JsonArray processArray = [];

                        foreach (var pt in processTypes)
                        {
                            var match = proCreation.FirstOrDefault(g => g.processTypeId == pt.id);
                            string totalNumber = "";

                            if (match != null)
                            {
                                DateTime now = DateTime.Now;
                                int daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
                                DateTime safeDate = new DateTime(now.Year, now.Month, Math.Min(daysInMonth, match.startDay ?? daysInMonth));

                                if (safeDate > now)
                                {
                                    processArray.Add(new JsonObject
                                    {
                                        ["process"] = pt.description,
                                        ["status"] = "Due",
                                        ["date"] = safeDate.ToString("dd/MM/yyyy")
                                    });
                                }
                                else
                                {
                                    switch (match.processTypeId)
                                    {
                                        case 1:
                                            totalNumber = res.meterReading + "/" + res.consumers;
                                            break;
                                        case 2:
                                            totalNumber = res.meterVerification + "/" + res.meterReading;
                                            break;
                                        case 3:
                                            totalNumber = res.billGeneration + "/" + res.meterVerification;
                                            break;
                                        case 4:
                                            totalNumber = res.billVerification + "/" + res.billGeneration;
                                            break;
                                        case 5:
                                            totalNumber = res.billVerification + "/" + res.billGeneration;
                                            break;
                                        case 6:
                                            totalNumber = res.billVerification + "/" + res.billGeneration;
                                            break;
                                        case 7:
                                            totalNumber = res.billVerification + "/" + res.billGeneration;
                                            break;
                                        default:
                                            break;
                                    }
                                    complete++;
                                    processArray.Add(new JsonObject
                                    {
                                        ["process"] = pt.description,
                                        ["status"] = "Done",
                                        ["date"] = safeDate.ToString("dd/MM/yyyy"),
                                        ["nos"] = totalNumber
                                    });
                                }
                            }
                            else
                            {
                                processArray.Add(new JsonObject
                                {
                                    ["process"] = pt.description,
                                    ["status"] = "N/A",
                                    ["date"] = "Not Assigned"
                                });
                            }
                        }

                        jsonProCyc.Add("processCycle", res.billingGroupSysCode ?? "");
                        jsonProCyc.Add("complete", complete);
                        jsonProCyc.Add("total", processTypes.Count);
                        jsonProCyc.Add("processCycleDetails", processArray);
                        jobStatusArray.Add(jsonProCyc);
                    }
                }
            }
            else
            {
                throw new Exception("Invalid date");
            }

            return Task.FromResult(jobStatusArray);
        }
    }
}
