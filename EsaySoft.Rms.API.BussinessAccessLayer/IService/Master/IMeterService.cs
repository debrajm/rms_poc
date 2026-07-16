using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IMeterService
    {
        Task<MeterMasterViewModel> GetMeterById(string meterId);
        Task<IList<MeterMasterViewModel>> GetAllMeterData(BaseSearchShortParams paramsObj);
        Task<BaseViewModel> DumpMeterDataPosting();
        Task<int> MeterDumpDataApproval();
        Task<MeterInfoValidationStatusViewModel> MeterDumpDataChecking();
        Task<IList<MeterDumpViewModel>> GetAllMeterDumpData(BaseSearchShortParams paramsObj);
        Task<MeterDumpViewModel> GetDumpMeterById(string meterId);
        Task<ValidationCount> GetMeterValidationCount();
        Task<(List<MeterImportDumpDisplayViewModel> ImportDumpDataViewModel, int Total)> GetMeterDataFromDumpAfterUpload(BaseSearchShortParams searchParam, int itype);
        Task<List<MeterMasterViewModel>> GetUnassignedMeterByMSN(string? msn);
        Task<List<MeterValidationInfoViewModel>> GetMeterValidationInfo();
        FileResponse MeterExport(string exportType, BaseSearchShortParams paramsObj);
    }
}
