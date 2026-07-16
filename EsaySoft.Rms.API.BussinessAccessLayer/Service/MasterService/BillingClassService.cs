using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class BillingClassService : IBillingClassService
    {
        private IBillingClassRepository _billingClassRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly ILogger<FinancialYearService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public BillingClassService(IBillingClassRepository billingClassRepository, ISignedInUserService signedInUserService, ILogger<FinancialYearService> logger, 
                                    IStringLocalizer<SharedResource> localizer)
        {
            _billingClassRepository = billingClassRepository;
            _logger = logger;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }
        public async Task<IList<BillingClassViewModel>> GetAllBillingClass(BaseSearchShortParams paramsObj)
        {
            return _billingClassRepository.GetAllBillingClass(paramsObj);
        }

        public async Task<BillingClassViewModel> GetBillingClassById(int billingClassId)
        {
            return _billingClassRepository.GetBillingClassById(billingClassId);
        }

        public async Task<BaseViewModel> SaveBillingClass(BillingClassViewModel billingclassviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            BillingClassViewModel objBillingClassModel = new BillingClassViewModel();

            BillingClass billingClass = new();

            int billingClassId = billingclassviewmodel.Billingclassid;

            // Check if Tariffcategorysyscode already exists in the database
            int iCount = await _billingClassRepository.CheckBillingClassCodeExistance(billingClassId, billingclassviewmodel.Billingclasssyscode);

            if (iCount > 0)
            {
                baseViewModel.Data = (int)billingclassviewmodel.Billingclassid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], "Billing class code");  
                return baseViewModel;
            }
            else
            {
                if (billingClassId > 0)
                {
                    //Get unchanged fields from database.
                    objBillingClassModel = _billingClassRepository.GetBillingClassById(billingClassId);

                    billingClass.Billingclassid = billingclassviewmodel.Billingclassid;
                    billingClass.Billingclassaltid = objBillingClassModel.Billingclassaltid;
                    billingClass.Billingclasssyscode = billingclassviewmodel.Billingclasssyscode;
                    billingClass.Billingclassshortdesc = billingclassviewmodel.Billingclassshortdesc;
                    billingClass.Billingclasslongdesc = billingclassviewmodel.Billingclasslongdesc;
                    billingClass.Supplytypeid = billingclassviewmodel.Supplytypeid == 0 ? 1 : billingclassviewmodel.Supplytypeid;
                    billingClass.IsActive = true;
                    billingClass.IsDeleted = false;
                    billingClass.Serviceid = objBillingClassModel.Serviceid == 0 ? 1 : objBillingClassModel.Serviceid;
                    billingClass.CreatedOn = (DateTime)objBillingClassModel.CreatedOn;
                    billingClass.Createdby = objBillingClassModel.Createdby;
                    //billingClass.CreatedOn = DateTime.SpecifyKind((DateTime)billingclassviewmodel.Createddate, DateTimeKind.Utc);
                    billingClass.Updatedby = _signedInUserService.CurrentUserName();
                    billingClass.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    _billingClassRepository.Update(billingClass);
                }
                else
                {
                    billingClass.Billingclassid = billingclassviewmodel.Billingclassid;
                    billingClass.Billingclassaltid = Guid.NewGuid();
                    billingClass.Billingclasssyscode = billingclassviewmodel.Billingclasssyscode;
                    billingClass.Billingclassshortdesc = billingclassviewmodel.Billingclassshortdesc;
                    billingClass.Billingclasslongdesc = billingclassviewmodel.Billingclasslongdesc;
                    billingClass.Supplytypeid = billingclassviewmodel.Supplytypeid == 0 ? 1 : billingclassviewmodel.Supplytypeid;
                    billingClass.Serviceid = billingclassviewmodel.Serviceid == 0 ? 1 : billingclassviewmodel.Serviceid;
                    billingClass.Createdby = _signedInUserService.CurrentUserName();
                    _billingClassRepository.Add(billingClass);
                }
                await _billingClassRepository.Save();
            }

            baseViewModel.Data = billingclassviewmodel.Billingclassid;
            if (billingclassviewmodel.Billingclassid > 0)
                baseViewModel.StatusMessage =  _localizer["UpdateSuccess"];  
            else
                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
