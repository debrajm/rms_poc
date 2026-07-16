using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Net;
using System.Text.Json.Nodes;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ProcessMasterService : IProcessMasterService
    {
        private IProcessMasterRepository _processMasterRepository;
        private IProcessCreationDetailRepository _processCreationDetailRepository;
        private IFinancialYearRepository _financialYearRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ISignedInUserService _signedInUserService;
        public ProcessMasterService(IProcessMasterRepository processMasterRepository, IProcessCreationDetailRepository processCreationDetailRepository, IFinancialYearRepository financialYearRepository, IStringLocalizer<SharedResource> localizer, ISignedInUserService signedInUserService)
        {
            _processMasterRepository = processMasterRepository;
            _processCreationDetailRepository = processCreationDetailRepository;
            _financialYearRepository = financialYearRepository;
            _localizer = localizer;
            _signedInUserService = signedInUserService;
        }

        public async Task<BaseViewModel> SaveProcessMaster(List<ProcessMasterViewModel> lstprocessMasterviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            if (lstprocessMasterviewmodel != null && lstprocessMasterviewmodel.Count > 0)
            {
                foreach (var processMasterviewmodel in lstprocessMasterviewmodel)
                {
                    if (processMasterviewmodel.Id > 0)
                    {
                        if (_processMasterRepository.IsProcessExistInScheduleLog(processMasterviewmodel.Id) > 0)
                        {
                            baseViewModel.Data = (int)processMasterviewmodel.Id;
                            baseViewModel.StatusMessage = "Process is already scheduled";
                            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                            return baseViewModel;
                        }
                    }
                }

                foreach (var processMasterviewmodel in lstprocessMasterviewmodel)
                {

                    Processcreation processcreation = new Processcreation();
                    processcreation.Id = processMasterviewmodel.Id;
                    //processcreation.Calendaryearid = processMasterviewmodel.Calendaryearid;
                    processcreation.Processtypeid = processMasterviewmodel.Processtypeid;
                    processcreation.Billgroupid = processMasterviewmodel.Billinggroupid;
                    processcreation.Processname = processMasterviewmodel.Processname;
                    processcreation.Startdayofmonth = processMasterviewmodel.StartDay;
                    processcreation.Starttime = new TimeOnly(processMasterviewmodel.Starthr, processMasterviewmodel.Startmin);
                    processcreation.IsActive = processMasterviewmodel.Isactive ?? false;
                    processcreation.IsDeleted = false;
                    processcreation.StartDay = processMasterviewmodel.StartDay;
                    processcreation.Startdayofffset = processMasterviewmodel.Startdayofffset;
                    processcreation.Cutoffday = processMasterviewmodel.Cutoffday;
                    processcreation.Enddayoffset = processMasterviewmodel.Enddayoffset;
                    processcreation.IsAutomated = processMasterviewmodel.IsAutomated ?? false;
                    processcreation.RunTillEndOffset = processMasterviewmodel.RunTillEndOffset;
                    processcreation.Finyearid = processMasterviewmodel.Finyearid;

                    int innerloopcnt = 0;
                    if ((bool)processcreation.RunTillEndOffset)
                        innerloopcnt = (((int)processMasterviewmodel.Cutoffday + (int)processMasterviewmodel.Enddayoffset) - (int)processMasterviewmodel.StartDay) + 1;
                    else
                        innerloopcnt = (1 + (int)processMasterviewmodel.Startdayofffset);

                    if (processMasterviewmodel.Finyearid > 0)
                    {
                        FinancialYearViewModel objFinyear = _financialYearRepository.GetFinancialYearById((long)processMasterviewmodel.Finyearid);
                        if (objFinyear != null)
                        {
                            if (processMasterviewmodel.Id > 0)
                            {
                                await DeleteProcessDetailsById(processMasterviewmodel.Id);
                            }
                            processcreation.Processcreationdetails = new List<Processcreationdetail>();
                            for (int i = 0; i < objFinyear.financialYearDetailVM.Count; i++)
                            {
                                for (int j = 0; j < innerloopcnt; j++)
                                {
                                    Processcreationdetail processcreationdetail = new Processcreationdetail();
                                    processcreationdetail.Id = 0;
                                    processcreationdetail.Processcreationid = processcreation.Id;
                                    processcreationdetail.Processdetailname = processMasterviewmodel.Processname + "_" + objFinyear.financialYearDetailVM[i].Monthname + "_" + ((int)processMasterviewmodel.StartDay + j).ToString(); //DateTime.SpecifyKind(new DateTime(2024, i, processMasterviewmodel.Startdayofmonth ?? 1), DateTimeKind.Utc).ToString("MMMM");
                                    processcreationdetail.Startdate = DateTime.SpecifyKind(new DateTime(objFinyear.financialYearDetailVM[i].Startdate.Year, objFinyear.financialYearDetailVM[i].Monthno, (processMasterviewmodel.Startdayofmonth ?? 1) + j), DateTimeKind.Utc);
                                    processcreationdetail.Starttime = new TimeOnly(processMasterviewmodel.Starthr, processMasterviewmodel.Startmin);
                                    processcreationdetail.CustomeStartdate = DateTime.SpecifyKind(new DateTime(objFinyear.financialYearDetailVM[i].Startdate.Year, objFinyear.financialYearDetailVM[i].Monthno, (processMasterviewmodel.Startdayofmonth ?? 1) + j), DateTimeKind.Utc);
                                    processcreationdetail.CustomeStarttime = new TimeOnly(processMasterviewmodel.Starthr, processMasterviewmodel.Startmin);

                                    processcreationdetail.IsActive = false;
                                    processcreationdetail.Finyeardetailid = objFinyear.financialYearDetailVM[i].Id;
                                    processcreation.Processcreationdetails.Add(processcreationdetail);
                                }
                            }

                            if (processMasterviewmodel.Id > 0)
                                _processMasterRepository.Update(processcreation);
                            else
                                _processMasterRepository.Add(processcreation);


                            await _processMasterRepository.Save();
                        }
                    }
                }
            }

            baseViewModel.Data = 1;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<BillingGroupViewModel>> GetBillingGroupDivisionWise(int adminHierarchyId, int parentAdminHierarchyId, int processtypeid)
        {
            return await _processMasterRepository.GetBillingGroupDivisionWise(adminHierarchyId, parentAdminHierarchyId, processtypeid);
        }

        public async Task<IList<ProcessMasterViewModel>> GetAllProcessMaster(BaseSearchShortParams paramsObj)
        {
            return _processMasterRepository.GetAllProcessMaster(paramsObj);
        }

        public async Task<ProcessMasterViewModel> GetProcessMasterById(long ProcessId)
        {
            return _processMasterRepository.GetProcessMasterById(ProcessId);
        }

        public async Task<IList<ProcessMasterViewModel>> GetAllProcessSettingDataWithDetail(ProcessArguments paramsObj)
        {
            return _processMasterRepository.GetAllProcessSettingDataWithDetail(paramsObj);
        }

        /// <summary>
        /// Active button enable/disable in main and child
        /// </summary>
        /// <param name="processparam"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> UpdateProcessMaster(UpdateProcessArguments processparam)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            if (processparam.Type.ToLower() == "p")
            {
                List<ProcessMasterViewModel> lstObjNew = new List<ProcessMasterViewModel>();
                //ProcessMasterViewModel objMaster = new ProcessMasterViewModel();
                var lstObj = _processMasterRepository.GetProcessMasterByProcessTypeId((int)processparam.Id, processparam.IsActive);
                if (lstObj != null)
                {
                    foreach (var item in lstObj)
                    {
                        //if(item.Processcreationdetails != null && item.Processcreationdetails.Count>0)
                        //{
                        //    foreach (var item_child in item.Processcreationdetails)
                        //    {
                        //        _processCreationDetailRepository.Update(item_child);
                        //        await _processCreationDetailRepository.Save();
                        //    }

                        //}
                        _processMasterRepository.Update(item);
                    }
                    await _processMasterRepository.Save();
                }

            }
            else
            {
                ProcessMasterDetailViewModel objChild = new ProcessMasterDetailViewModel();
                objChild = _processMasterRepository.GetProcessChildById(processparam.Id);
                if (objChild != null)
                {
                    Processcreationdetail processcreationdetail = new Processcreationdetail();
                    processcreationdetail.Id = objChild.Id;
                    processcreationdetail.Processcreationid = objChild.Processcreationid;
                    processcreationdetail.Processdetailname = objChild.Processdetailname;
                    processcreationdetail.Startdate = DateTime.SpecifyKind((DateTime)objChild.Startdate, DateTimeKind.Utc);
                    processcreationdetail.Starttime = objChild.Starttime;
                    processcreationdetail.IsActive = processparam.IsActive;
                    processcreationdetail.Createdby =_signedInUserService.CurrentUserName();
                    processcreationdetail.CreatedOn = DateTime.SpecifyKind((DateTime)objChild.Createdon, DateTimeKind.Utc);
                    processcreationdetail.Updatedby = _signedInUserService.CurrentUserName();
                    processcreationdetail.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    processcreationdetail.IsDeleted = false;
                    processcreationdetail.CustomeStartdate = objChild.CustomeStartdate;
                    processcreationdetail.CustomeStarttime = objChild.CustomeStarttime;
                    processcreationdetail.Finyeardetailid = objChild.Finyeardetailid;

                    _processCreationDetailRepository.Update(processcreationdetail);
                    await _processCreationDetailRepository.Save();
                }
            }

            baseViewModel.Data = (int)processparam.Id;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }


        public async Task<IList<ProcessDataDateWiseViewModel>> GetAllProcessSummaryMonthWise(int imonth, int iyear)
        {
            return _processMasterRepository.GetAllProcessSummaryMonthWise(imonth, iyear);
        }

        public async Task<IList<ProcessMasterDetailViewModel>> GetAllProcessDetailMonthWise(DateTime processdt)
        {
            return _processMasterRepository.GetAllProcessDetailMonthWise(processdt);
        }

        public async Task<BaseViewModel> UpdateProcessTask(UpdateProcessTask updateProcessTask)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            ProcessMasterDetailViewModel objChild = new ProcessMasterDetailViewModel();
            objChild = _processMasterRepository.GetProcessChildById(updateProcessTask.Id);
            if (objChild != null)
            {
                Processcreationdetail processcreationdetail = new Processcreationdetail();
                processcreationdetail.Id = objChild.Id;
                processcreationdetail.Processcreationid = objChild.Processcreationid;
                processcreationdetail.Processdetailname = objChild.Processdetailname;
                processcreationdetail.Startdate = DateTime.SpecifyKind((DateTime)objChild.Startdate, DateTimeKind.Utc);
                processcreationdetail.Starttime = objChild.Starttime;
                processcreationdetail.CustomeStartdate = DateTime.SpecifyKind((DateTime)updateProcessTask.CustomeStartdate, DateTimeKind.Utc);
                processcreationdetail.CustomeStarttime = new TimeOnly(updateProcessTask.Starthr, updateProcessTask.Startmin);
                processcreationdetail.IsActive = objChild.Isactive ?? false;
                processcreationdetail.Createdby = _signedInUserService.CurrentUserName();
                processcreationdetail.CreatedOn = DateTime.SpecifyKind((DateTime)objChild.Createdon, DateTimeKind.Utc);
                processcreationdetail.Updatedby = _signedInUserService.CurrentUserName();
                processcreationdetail.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                processcreationdetail.IsDeleted = false;
                processcreationdetail.Finyeardetailid = objChild.Finyeardetailid;
                _processCreationDetailRepository.Update(processcreationdetail);
                _processCreationDetailRepository.Save();
            }

            baseViewModel.Data = (int)updateProcessTask.Id;
            baseViewModel.StatusMessage = _localizer["UpdateSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<List<Processtype>> GetAllProcesstypes()
        {
            return await _processMasterRepository.GetAllProcesstypes();
        }

        private async Task<BaseViewModel> DeleteProcessDetailsById(long ProcessId)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            ProcessMasterViewModel objChild = new ProcessMasterViewModel();
            objChild = _processMasterRepository.GetProcessMasterById(ProcessId);
            if (objChild != null && objChild.lstProcessDetails != null && objChild.lstProcessDetails.Count > 0)
            {
                foreach (ProcessMasterDetailViewModel obj in objChild.lstProcessDetails)
                {
                    Processcreationdetail processcreationdetail = new Processcreationdetail();
                    processcreationdetail.Id = obj.Id;
                    processcreationdetail.Processcreationid = obj.Processcreationid;
                    processcreationdetail.Processdetailname = obj.Processdetailname;
                    processcreationdetail.Startdate = DateTime.SpecifyKind((DateTime)obj.Startdate, DateTimeKind.Utc);
                    processcreationdetail.Starttime = obj.Starttime;
                    processcreationdetail.CustomeStartdate = DateTime.SpecifyKind((DateTime)obj.CustomeStartdate, DateTimeKind.Utc);
                    processcreationdetail.CustomeStarttime = obj.CustomeStarttime;
                    processcreationdetail.IsActive = false;
                    processcreationdetail.Createdby = _signedInUserService.CurrentUserName();
                    processcreationdetail.CreatedOn = DateTime.SpecifyKind((DateTime)obj.Createdon, DateTimeKind.Utc);
                    processcreationdetail.Updatedby = _signedInUserService.CurrentUserName();
                    processcreationdetail.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    processcreationdetail.IsDeleted = true;
                    processcreationdetail.Updatedby = _signedInUserService.CurrentUserName();
                    _processCreationDetailRepository.Update(processcreationdetail);
                }
                await _processCreationDetailRepository.Save();
            }

            baseViewModel.Data = (int)ProcessId;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<JsonArray> GetJobStatus(DateTime fromDate, DateTime toDate, int billingGroupId)
        {
            fromDate = DateTime.SpecifyKind(fromDate, DateTimeKind.Utc);
            toDate = DateTime.SpecifyKind(toDate, DateTimeKind.Utc);
            return await _processMasterRepository.GetJobStatus(fromDate, toDate, billingGroupId);
        }
    }
}
