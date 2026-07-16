using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class FinyearSetupService : IFinyearSetupService
    {
        private readonly ILogger<FinyearSetupService> _logger;
        private readonly IFinyearSetupRepository _finyearsetuprepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public FinyearSetupService(IFinyearSetupRepository finyearSetupRepository, ILogger<FinyearSetupService> logger, IStringLocalizer<SharedResource> localizer)
        {
            _finyearsetuprepository = finyearSetupRepository;
            _logger = logger;
            _localizer = localizer;
        }

        public async Task<BaseViewModel> SaveFinyearSetup(FinyearSetupViewModel finyearsetupviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            FinyearSetup finyearsetup = new FinyearSetup();
            int finyearsetupId = finyearsetupviewmodel.Id;
            if (finyearsetupviewmodel.Id > 0)
            {
                // for update records
                FinyearSetupViewModel finyear_setup = _finyearsetuprepository.GetFinyearSetupById(finyearsetupId);

                finyearsetup.Id = finyear_setup.Id;
                finyearsetup.Companyid = finyearsetupviewmodel.Companyid;
                finyearsetup.Serviceid = finyearsetupviewmodel.Serviceid;
                finyearsetup.Startmonth = finyearsetupviewmodel.Startmonth;
                finyearsetup.Endmonth = finyearsetupviewmodel.Endmonth;
                finyearsetup.Createdby = finyear_setup.Createdby;
                finyearsetup.Updatedby = finyearsetupviewmodel.Updatedby;
                finyearsetup.IsActive = true;
                finyearsetup.IsDeleted = false;
                finyearsetup.CreatedOn = DateTime.SpecifyKind((DateTime)finyear_setup.Createddate, DateTimeKind.Utc);
                finyearsetup.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                _finyearsetuprepository.Update(finyearsetup);
            }
            else
            {
                finyearsetup.Companyid = finyearsetupviewmodel.Companyid;
                finyearsetup.Serviceid = finyearsetupviewmodel.Serviceid;
                finyearsetup.Startmonth = finyearsetupviewmodel.Startmonth;
                finyearsetup.Endmonth = finyearsetupviewmodel.Endmonth;
                finyearsetup.Createdby = finyearsetupviewmodel.Createdby;
                finyearsetup.IsActive = true;
                finyearsetup.IsDeleted = false;
                _finyearsetuprepository.Add(finyearsetup);
            }
            await _finyearsetuprepository.Save();

            baseViewModel.Data = (int)finyearsetupviewmodel.Id;
            baseViewModel.StatusMessage =  _localizer["SaveSuccess"];    // "Save Successfull";
            return baseViewModel;
        }

        public async Task<IList<FinyearSetupViewModel>> GetAllFinyearSetup(BaseSearchShortParams paramsObj)
        {
            return _finyearsetuprepository.GetAllFinyearSetup(paramsObj);
        }

        public async Task<FinyearSetupViewModel> GetFinyearSetupById(int finyearSetupId)
        {
            return _finyearsetuprepository.GetFinyearSetupById(finyearSetupId);
        }

        public async Task<BaseViewModel> DeleteFinyearSetup(int finyearSetupid, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            var finyearSetup = await _finyearsetuprepository.GetById(finyearSetupid);
            finyearSetup.IsActive = false;
            finyearSetup.IsDeleted = true;

            _finyearsetuprepository.Update(finyearSetup);

            await _finyearsetuprepository.Save();

            baseViewModel.Data = finyearSetupid;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
