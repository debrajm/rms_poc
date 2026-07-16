using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.Repository.IRepository.Job;
using EsaySoft.Rms.API.Service.IService.Job;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.JobService
{
    public class ScheduleLogService : IScheduleLogService
    {
        private IScheduleLogRepository _scheduleLogRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        protected readonly ISignedInUserService _signedInUserService;
        public ScheduleLogService(IScheduleLogRepository scheduleLogRepository, IStringLocalizer<SharedResource> localizer, ISignedInUserService signedInUserService)
        {
            _scheduleLogRepository = scheduleLogRepository;
            _localizer = localizer;
            _signedInUserService = signedInUserService;
        }

        public async Task<BaseViewModel> SaveSchedulerLog(string url)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            try
            {
                IList<ScheduleLogViewModel> lstSLViewModel = new List<ScheduleLogViewModel>();
                lstSLViewModel = _scheduleLogRepository.GetTodaysScheduledTask();
                if (lstSLViewModel != null && lstSLViewModel.Count > 0)
                {
                    foreach (ScheduleLogViewModel item in lstSLViewModel)
                    {
                        int iCount = _scheduleLogRepository.GetDuplicateScheduleLog(item.ProcessCraetionDetailId, item.ExcutionOn);
                        if (iCount == 0)
                        {
                            ScheduleLog schldlog = new();
                            //schldlog.CustomerId = 1;
                            schldlog.Createdby = _signedInUserService.CurrentUserName();
                            schldlog.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            schldlog.ApiUrl = url + item.ApiUrl;
                            schldlog.Params = item.Params;
                            schldlog.MethodType = item.MethodType;
                            schldlog.ExcutionOn = item.ExcutionOn;
                            schldlog.IsActive = true;
                            //schldlog.ParentScheduleLogId = 1;
                            schldlog.ProcessCraetionDetailId = item.ProcessCraetionDetailId;
                            schldlog.IsActive = true;
                            schldlog.IsProcessed = false;
                            schldlog.IsDiscarded = false;
                            schldlog.IsDeleted = false;
                            schldlog.IsError = false;
                            schldlog.Priority = 1;

                            if (schldlog.ScheduleLogId > 0)
                                _scheduleLogRepository.Update(schldlog);
                            else
                                _scheduleLogRepository.Add(schldlog);
                            await _scheduleLogRepository.Save();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            baseViewModel.Data = 1;
            baseViewModel.StatusMessage = _localizer["CreateSuccess"];        // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<ScheduleLogViewModel>> GetUnScheduledTask()
        {
            IList<ScheduleLogViewModel> iScheduledTask = new List<ScheduleLogViewModel>();
            try
            {
                iScheduledTask = _scheduleLogRepository.GetUnScheduledTask();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iScheduledTask;
        }

        public async Task<bool> UpdateScheduleLogStatus(ScheduleLogProcessTypeViewModel logProcessTypeViewModel)
        {
            var _data = await _scheduleLogRepository.GetScheduleLog(logProcessTypeViewModel.Id);

            switch (logProcessTypeViewModel.ProcessType)
            {
                case SchduleLogProcessTypeEnum.IsProcessing:
                    _data.IsProcessing = true;
                    _data.IsProcessed = false;
                    _data.IsDiscarded = false;
                    _data.IsError = false;
                    _data.Reason = logProcessTypeViewModel.Reason;
                    break;
                case SchduleLogProcessTypeEnum.Processed:
                    _data.IsProcessing = false;
                    _data.IsProcessed = true;
                    _data.IsDiscarded = false;
                    _data.IsError = false;
                    _data.ProcessedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    _data.Reason=logProcessTypeViewModel.Reason;
                    break;
                case SchduleLogProcessTypeEnum.IsDiscarded:
                    _data.IsProcessing = false;
                    _data.IsProcessed = false;
                    _data.IsDiscarded = true;
                    _data.IsError = false;
                    _data.Reason = logProcessTypeViewModel.Reason;
                    _data.ProcessedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    break;
                case SchduleLogProcessTypeEnum.IsError:
                    _data.IsProcessing = false;
                    _data.IsProcessed = false;
                    _data.IsDiscarded = false;
                    _data.IsError = true;
                    _data.ErrorLogTrace = logProcessTypeViewModel.ErrorTrace;
                    _data.LogMessage = logProcessTypeViewModel.ErrorMessage;
                    _data.ProcessedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    break;
            }
            _scheduleLogRepository.Update(_data);
            await _scheduleLogRepository.Save();
            return true;
        }
    }
}
