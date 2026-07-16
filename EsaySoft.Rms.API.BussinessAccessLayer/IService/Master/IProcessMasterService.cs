using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using System.Text.Json.Nodes;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IProcessMasterService
    {
        Task<BaseViewModel> SaveProcessMaster(List<ProcessMasterViewModel> processMasterviewmodel);
        Task<IList<BillingGroupViewModel>> GetBillingGroupDivisionWise(int adminHierarchyId, int parentAdminHierarchyId, int processtypeid);
        Task<IList<ProcessMasterViewModel>> GetAllProcessMaster(BaseSearchShortParams paramsObj);
        Task<ProcessMasterViewModel> GetProcessMasterById(long ProcessId);
        Task<BaseViewModel> UpdateProcessMaster(UpdateProcessArguments processparam);
        Task<IList<ProcessMasterViewModel>> GetAllProcessSettingDataWithDetail(ProcessArguments paramsObj);
        Task<IList<ProcessDataDateWiseViewModel>> GetAllProcessSummaryMonthWise(int imonth, int iyear);
        Task<IList<ProcessMasterDetailViewModel>> GetAllProcessDetailMonthWise(DateTime processdt);
        Task<BaseViewModel> UpdateProcessTask(UpdateProcessTask updateProcessTask);
        Task<List<Processtype>> GetAllProcesstypes();
        Task<JsonArray> GetJobStatus(DateTime fromDate, DateTime toDate, int billingGroupId);
    }
}
