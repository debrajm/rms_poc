using System.Text.Json.Nodes;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IProcessMasterRepository : IRepository<Processcreation>
    {
        Task<IList<BillingGroupViewModel>> GetBillingGroupDivisionWise(int adminHierarchyId, int parentAdminHierarchyId, int processtypeid);
        IList<ProcessMasterViewModel> GetAllProcessMaster(BaseSearchShortParams paramsObj);
        ProcessMasterViewModel GetProcessMasterById(long ProcessId);
        IList<ProcessMasterViewModel> GetAllProcessSettingDataWithDetail(ProcessArguments paramsObj);
        ProcessMasterDetailViewModel GetProcessChildById(long ProcessChildId);
        IList<ProcessDataDateWiseViewModel> GetAllProcessSummaryMonthWise(int imonth, int iyear);
        IList<ProcessMasterDetailViewModel> GetAllProcessDetailMonthWise(DateTime processdt);

        Task<List<Processtype>> GetAllProcesstypes();
        int IsProcessExistInScheduleLog(long ProcessId);
        IList<Processcreation> GetProcessMasterByProcessTypeId(int ProcessTypeId, bool IsActive);
        Task<JsonArray> GetJobStatus(DateTime fromDate, DateTime toDate, int billingGroupId);
    }
}
