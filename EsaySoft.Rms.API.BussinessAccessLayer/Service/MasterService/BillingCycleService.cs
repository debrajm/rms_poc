using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class BillingCycleService : IBillingCycleService
    {
        private IBillingCycleRepository _billingCycleRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly ILogger<FinancialYearService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public BillingCycleService(IBillingCycleRepository billingCycleRepository, ISignedInUserService signedInUserService, ILogger<FinancialYearService> logger,
            IStringLocalizer<SharedResource> localizer)
        {
            _billingCycleRepository = billingCycleRepository;
            _logger = logger;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }
        public async Task<BillingCycleVM> GetBillingCycleById(long billingCycleId)
        {
            return _billingCycleRepository.GetBillingCycleById(billingCycleId);
        }

        public async Task<IList<BillingCycleVM>> GetAllBillingCycles(BaseSearchShortParams paramsObj)
        {
            IList<BillingCycleVM> ilistBillingCycles = new List<BillingCycleVM>();
            try
            {
                ilistBillingCycles = await _billingCycleRepository.GetAllBillingCycles(paramsObj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ilistBillingCycles;
        }

        public async Task<BaseViewModel> SaveBillingCycle(BillingCycleVM billingcycleviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            BillingCycleVM objBillingCycleModel = new BillingCycleVM();

            Billingcycle billingCycle = new();
            long BillingCycleId = billingcycleviewmodel.Billingcycleid;

            // Check if Billing Cycle SysCode already exists in the database
            int iCount = await _billingCycleRepository.CheckBillingCycleSysCodeExistance(BillingCycleId, billingcycleviewmodel.Billingcyclesyscode);

            if (iCount > 0)
            {
                baseViewModel.Data = (int)billingcycleviewmodel.Billingcycleid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.BillingCycle.GetDescription().ToString());
                return baseViewModel;
            }
            else
            {
                if (BillingCycleId > 0)
                {
                    //Get unchanged fields from database.
                    objBillingCycleModel = _billingCycleRepository.GetBillingCycleById(BillingCycleId);

                    billingCycle.Billingcycleid = billingcycleviewmodel.Billingcycleid;
                    billingCycle.Billingcyclealtid = objBillingCycleModel.Billingcyclealtid;
                    billingCycle.Billingcyclesyscode = billingcycleviewmodel.Billingcyclesyscode;
                    billingCycle.Billingcycleshortdesc = billingcycleviewmodel.Billingcycleshortdesc;
                    billingCycle.Billingcyclelongdesc = billingcycleviewmodel.Billingcyclelongdesc;
                    billingCycle.Billingcycleinterval = billingcycleviewmodel.Billingcycleinterval;
                    billingCycle.Billingcycletimes = DateTime.SpecifyKind((DateTime)billingcycleviewmodel.Billingcycletimes, DateTimeKind.Unspecified);
                    billingCycle.IsActive = true;
                    billingCycle.IsDeleted = false;
                    billingCycle.CreatedOn = (DateTime) objBillingCycleModel.CreatedOn;
                    billingCycle.Createdby = objBillingCycleModel.Createdby;
                    billingCycle.Updatedby = _signedInUserService.CurrentUserName();
                    billingCycle.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    _billingCycleRepository.Update(billingCycle);
                }
                else
                {
                    billingCycle.Billingcycleid = billingcycleviewmodel.Billingcycleid;
                    billingCycle.Billingcyclealtid = Guid.NewGuid();
                    billingCycle.Billingcyclesyscode = billingcycleviewmodel.Billingcyclesyscode;
                    billingCycle.Billingcycleshortdesc = billingcycleviewmodel.Billingcycleshortdesc;
                    billingCycle.Billingcyclelongdesc = billingcycleviewmodel.Billingcyclelongdesc;
                    billingCycle.Billingcycleinterval = billingcycleviewmodel.Billingcycleinterval;
                    billingCycle.Billingcycletimes = DateTime.SpecifyKind((DateTime)billingcycleviewmodel.Billingcycletimes, DateTimeKind.Unspecified);
                    billingCycle.Createdby = _signedInUserService.CurrentUserName();
                    _billingCycleRepository.Add(billingCycle);
                }
                await _billingCycleRepository.Save();
            }

            baseViewModel.Data = billingcycleviewmodel.Billingcycleid;
            if (billingcycleviewmodel.Billingcycleid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<BaseViewModel> DeleteBillingCycle(long billingCycleID, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            BillingCycleVM ObjBillingCycleviewmodel = new BillingCycleVM();

            ObjBillingCycleviewmodel = _billingCycleRepository.GetBillingCycleById(billingCycleID);

            Billingcycle billingCycle = new();
            billingCycle.Billingcycleid = ObjBillingCycleviewmodel.Billingcycleid;
            billingCycle.Billingcyclealtid = ObjBillingCycleviewmodel.Billingcyclealtid;
            billingCycle.Billingcycleshortdesc = ObjBillingCycleviewmodel.Billingcycleshortdesc;
            billingCycle.Billingcyclelongdesc = ObjBillingCycleviewmodel.Billingcyclelongdesc;
            billingCycle.Billingcyclesyscode = ObjBillingCycleviewmodel.Billingcyclesyscode;
            billingCycle.Billingcycletimes = ObjBillingCycleviewmodel.Billingcycletimes;
            billingCycle.Billingcycleinterval = ObjBillingCycleviewmodel.Billingcycleinterval;
            billingCycle.Createdby = ObjBillingCycleviewmodel.Createdby;
            billingCycle.CreatedOn = (DateTime)ObjBillingCycleviewmodel.CreatedOn;
            billingCycle.IsActive = false;
            billingCycle.IsDeleted = true;
            billingCycle.Updatedby = _signedInUserService.CurrentUserName();
            _billingCycleRepository.Update(billingCycle);

            await _billingCycleRepository.Save();

            baseViewModel.Data = ObjBillingCycleviewmodel.Billingcycleid;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
