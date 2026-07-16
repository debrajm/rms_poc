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
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class RateSlabService : IRateSlabService
    {
        // private readonly ILogger<Rateslab> _logger; // ILogger takes the type of the class as a parameter
        // private readonly IUnitOfWork _unitOfWork;
        private IRateSlabRepository _rateSlabRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public RateSlabService(IRateSlabRepository rateSlabRepository, ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> localizer)
        {
            //_logger = logger;
            _rateSlabRepository = rateSlabRepository;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }

        public async Task<BaseViewModel> SaveRateSlab(RateSlabViewModel rateSlabViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            RateSlabViewModel rateslabvm = new RateSlabViewModel();

            int iCount = await _rateSlabRepository.CheckRateSlabExist(rateSlabViewModel.Rateslabsyscode, rateSlabViewModel.Rateslabid);
            if (iCount > 0)
            {
                baseViewModel.Data = rateSlabViewModel.Rateslabid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.RateSlab.GetDescription().ToString());
                return baseViewModel;
            }

            Rateslab rateslab = new();

            if (rateSlabViewModel.Rateslabid > 0)
            {
                rateslabvm = _rateSlabRepository.GetRateSlabById(rateSlabViewModel.Rateslabid);
                rateslab.Createdby = rateslabvm.Createdby;
                rateslab.CreatedOn = (DateTime)rateslabvm.CreatedOn;
                rateslab.Rateslabaltid = rateslabvm.Rateslabaltid;
                rateslab.Updatedby = _signedInUserService.CurrentUserName();
            }
            else
            {
                rateslab.Rateslabaltid = Guid.NewGuid();
                rateslab.Createdby = _signedInUserService.CurrentUserName();
            }
            rateslab.Rateslabid = rateSlabViewModel.Rateslabid;
            rateslab.Rateslabsyscode = rateSlabViewModel.Rateslabsyscode;
            rateslab.Rateslabshortdesc = rateSlabViewModel.Rateslabshortdesc;
            rateslab.Rateslablongdesc = rateSlabViewModel.Rateslablongdesc;
            rateslab.Rateslabtype = rateSlabViewModel.Rateslabtype;
            rateslab.Startdate = rateSlabViewModel.Startdate;
            rateslab.Enddate = rateSlabViewModel.Enddate;
            rateslab.Serviceid = rateSlabViewModel.Serviceid == 0 ? 1 : rateSlabViewModel.Serviceid;
            rateslab.IsActive = (bool)rateSlabViewModel.IsActive;
            rateslab.Istodapply = rateSlabViewModel.Istodapply;
            rateslab.Uomid = rateSlabViewModel.Uomid;
            rateslab.Uomdesc = rateSlabViewModel.Uomdesc ?? "";
            rateslab.Rateslabtypeperiodid = rateSlabViewModel.RateSlabTypePeriodId;


            if (rateslab.Rateslabid > 0)
                _rateSlabRepository.Update(rateslab);
            else
                _rateSlabRepository.Add(rateslab);
            await _rateSlabRepository.Save();

            baseViewModel.Data = rateSlabViewModel.Rateslabid;
            if (rateSlabViewModel.Rateslabid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<RateSlabViewModel>> GetAllRateSlab(BaseSearchShortParams paramsObj)
        {
            return _rateSlabRepository.GetAllRateSlab(paramsObj);
        }

        public async Task<RateSlabViewModel> GetRateSlabById(int rateSlabId)
        {
            return _rateSlabRepository.GetRateSlabById(rateSlabId);
        }

        public async Task<BaseViewModel> DeleteRateSlab(int rateslabId, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            RateSlabViewModel rateslabviewmodel = new RateSlabViewModel();

            List<RateSlabDetailViewModel> lstRateSlabDetlVM = new List<RateSlabDetailViewModel>();

            lstRateSlabDetlVM = _rateSlabRepository.GetRateSlabDtlRecordsByRateSlabID(rateslabId);
            rateslabviewmodel = _rateSlabRepository.GetRateSlabById(rateslabId);

            Rateslab rateslab = new();

            if (lstRateSlabDetlVM != null && lstRateSlabDetlVM.Count > 0)
            {
                foreach (var item in lstRateSlabDetlVM)
                {
                    Rateslabdetail objRateDetailClass = new Rateslabdetail();
                    objRateDetailClass.Id = item.Rateslabdetailid;
                    objRateDetailClass.RateSlabId = item.Rateslabid;
                    objRateDetailClass.MinUnit = (decimal)item.Minunit;
                    objRateDetailClass.MaxUnit = (decimal)item.Maxunit;
                    objRateDetailClass.StartDate = (DateTime)item.Startdate;
                    objRateDetailClass.EndDate = (DateTime)item.Enddate;
                    objRateDetailClass.UnitPercentage = item.Unitpercentage;
                    objRateDetailClass.UnitPrice = (decimal)item.Unitprice;
                    objRateDetailClass.ValidationValue = item.Validationvalue;
                    objRateDetailClass.ValidationRule = item.Validationrule;
                    objRateDetailClass.ValidationApplied = item.Validationapply;
                    objRateDetailClass.PercentComponentid = item.PercentComponentId > 0 ? item.PercentComponentId : null;
                    objRateDetailClass.CalculationBasis = item.CalculationBasis;
                    objRateDetailClass.IsActive = false;
                    objRateDetailClass.IsDeleted = true;
                    objRateDetailClass.Createdby = item.Createdby;
                    objRateDetailClass.CreatedOn = DateTime.SpecifyKind(item.Createddate, DateTimeKind.Utc);
                    objRateDetailClass.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    objRateDetailClass.Updatedby = _signedInUserService.CurrentUserName();

                    rateslab.Rateslabdetails.Add(objRateDetailClass);
                }
            }

            rateslab.Rateslabid = rateslabId;
            rateslab.Rateslabaltid = rateslabviewmodel.Rateslabaltid;
            rateslab.Rateslabsyscode = rateslabviewmodel.Rateslabsyscode;
            rateslab.Rateslabshortdesc = rateslabviewmodel.Rateslabshortdesc;
            rateslab.Rateslablongdesc = rateslabviewmodel.Rateslablongdesc;
            rateslab.Rateslabtype = rateslabviewmodel.Rateslabtype;
            rateslab.Startdate = rateslabviewmodel.Startdate;
            rateslab.Enddate = rateslabviewmodel.Enddate;
            rateslab.Serviceid = rateslabviewmodel.Serviceid;
            rateslab.Createdby = rateslabviewmodel.Createdby;
            rateslab.CreatedOn = (DateTime)rateslabviewmodel.CreatedOn;
            rateslab.Uomid = rateslabviewmodel.Uomid;
            rateslab.Uomdesc = rateslabviewmodel.Uomdesc;
            rateslab.Rateslabtypeperiodid = rateslabviewmodel.RateSlabTypePeriodId;
            rateslab.IsActive = false;
            rateslab.IsDeleted = true;
            rateslab.Updatedby = _signedInUserService.CurrentUserName();
            _rateSlabRepository.Update(rateslab);

            await _rateSlabRepository.Save();

            baseViewModel.Data = rateslabId;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<RateSlabViewModel>> GetAllRateSlabUntagg(BaseSearchShortParams paramsObj)
        {
            return _rateSlabRepository.GetAllRateSlabUntagg(paramsObj);
        }
    }
}
