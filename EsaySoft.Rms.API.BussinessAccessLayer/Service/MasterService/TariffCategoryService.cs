using System.Net;
using System.Text.Json;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class TariffCategoryService : ITariffCategoryService
    {
        private readonly ILogger<FinancialYearService> _logger;
        private ITariffCategoryRepository _tariffcategoryRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public TariffCategoryService(ITariffCategoryRepository tariffcategoryRepository, ISignedInUserService signedInUserService, ILogger<FinancialYearService> logger,
            IStringLocalizer<SharedResource> localizer, IGeneticDataProcessService genericMethodUtility)
        {
            _logger = logger;
            _tariffcategoryRepository = tariffcategoryRepository;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<BaseViewModel> SaveTariff(TariffCategoryViewModel tariffcategoryviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            Tariffcategory tariffCategory = new();
            int tariffCategoryId = tariffcategoryviewmodel.Tariffcategoryid;

            // Check if Tariffcategorysyscode already exists in the database
            int iCount = await _tariffcategoryRepository.CheckTariffCategoryCodeExistance(tariffCategoryId, tariffcategoryviewmodel.Tariffcategorysyscode);

            if (iCount > 0)
            {
                baseViewModel.Data = (int)tariffcategoryviewmodel.Tariffcategoryid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.TariffCategory.GetDescription().ToString());
                return baseViewModel;
            }
            else
            {
                if (tariffCategoryId > 0)
                {
                    // update tariff category
                    var objTCVM = _tariffcategoryRepository.GetTariffCategoryById(tariffCategoryId);

                    tariffCategory.TariffCategoryId = tariffcategoryviewmodel.Tariffcategoryid;
                    tariffCategory.TariffCategoryShortDesc = tariffcategoryviewmodel.Tariffcategoryshortdesc;
                    tariffCategory.TariffCategoryLongDesc = tariffcategoryviewmodel.Tariffcategorylongdesc;
                    tariffCategory.SupplyTypeId = tariffcategoryviewmodel.Supplytypeid == 0 ? 1 : tariffcategoryviewmodel.Supplytypeid;
                    tariffCategory.IsSlab = tariffcategoryviewmodel.Isslab;
                    tariffCategory.TariffCategorySysCode = tariffcategoryviewmodel.Tariffcategorysyscode;
                    tariffCategory.StartDate = tariffcategoryviewmodel.Startdate;
                    tariffCategory.EndDate = tariffcategoryviewmodel.Enddate;
                    tariffCategory.Updatedby = _signedInUserService.CurrentUserName();
                    tariffCategory.IsActive = true;
                    tariffCategory.IsDeleted = false;
                    tariffCategory.Createdby = objTCVM.Createdby;
                    tariffCategory.CreatedOn = (DateTime)objTCVM.CreatedOn;
                    tariffCategory.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    tariffCategory.PowerFactor = tariffcategoryviewmodel.Powerfactor;
                    tariffCategory.LoadType = tariffcategoryviewmodel.Loadtype;
                    tariffCategory.ServiceId = tariffcategoryviewmodel.Serviceid == 0 ? 1 : tariffcategoryviewmodel.Serviceid;
                    tariffCategory.LedgerId = tariffcategoryviewmodel.LedgerId;
                    tariffCategory.PrepaidPostpaidType = tariffcategoryviewmodel.PrepaidPostpaidType;
                    tariffCategory.Noofdays = tariffcategoryviewmodel.Noofdays;
                    tariffCategory.CategoryId = tariffcategoryviewmodel.CategoryId;
                    tariffCategory.DueDateBasis = tariffcategoryviewmodel.DueDayBasis;
                    tariffCategory.DueDay = tariffcategoryviewmodel.DueDay;
                    _tariffcategoryRepository.Update(tariffCategory);
                }
                else
                {
                    // insert tariff category
                    tariffCategory.TariffCategoryId = tariffcategoryviewmodel.Tariffcategoryid;
                    tariffCategory.TariffCategoryShortDesc = tariffcategoryviewmodel.Tariffcategoryshortdesc;
                    tariffCategory.TariffCategoryLongDesc = tariffcategoryviewmodel.Tariffcategorylongdesc;
                    tariffCategory.SupplyTypeId = tariffcategoryviewmodel.Supplytypeid == 0 ? 1 : tariffcategoryviewmodel.Supplytypeid;
                    tariffCategory.IsSlab = tariffcategoryviewmodel.Isslab;
                    tariffCategory.TariffCategorySysCode = tariffcategoryviewmodel.Tariffcategorysyscode;
                    tariffCategory.StartDate = tariffcategoryviewmodel.Startdate;
                    tariffCategory.EndDate = tariffcategoryviewmodel.Enddate;
                    tariffCategory.Createdby = _signedInUserService.CurrentUserName();
                    tariffCategory.IsActive = true;
                    tariffCategory.IsDeleted = false;
                    tariffCategory.PowerFactor = tariffcategoryviewmodel.Powerfactor;
                    tariffCategory.LoadType = tariffcategoryviewmodel.Loadtype;
                    tariffCategory.ServiceId = tariffcategoryviewmodel.Serviceid == 0 ? 1 : tariffcategoryviewmodel.Serviceid;
                    tariffCategory.LedgerId = tariffcategoryviewmodel.LedgerId;
                    tariffCategory.PrepaidPostpaidType = tariffcategoryviewmodel.PrepaidPostpaidType;
                    tariffCategory.Noofdays = tariffcategoryviewmodel.Noofdays;
                    tariffCategory.CategoryId = tariffcategoryviewmodel.CategoryId;
                    tariffCategory.DueDateBasis = tariffcategoryviewmodel.DueDayBasis;
                    tariffCategory.DueDay = tariffcategoryviewmodel.DueDay;
                    _tariffcategoryRepository.Add(tariffCategory);
                }

                await _tariffcategoryRepository.Save();
            }

            baseViewModel.Data = tariffcategoryviewmodel.Tariffcategoryid;
            if (tariffcategoryviewmodel.Tariffcategoryid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<TariffCategoryViewModel>> GetAllTariffCategory(BaseSearchShortParams paramsObj)
        {
            return await _tariffcategoryRepository.GetAllTariffCategory(paramsObj);
        }

        public async Task<TariffCategoryViewModel> GetTariffCategoryById(int tariffCategoryId)
        {
            return _tariffcategoryRepository.GetTariffCategoryById(tariffCategoryId);
        }

        public async Task<BaseViewModel> DeleteTariff(int tariffCategoryId, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            TariffCategoryViewModel tariffcategoryviewmodel = new TariffCategoryViewModel();

            IList<TariffCategoryTariffComponentViewModel> lstTariffCatgTariffCompVM = new List<TariffCategoryTariffComponentViewModel>();
            IList<TariffComponentCategoryRateslabViewModel> lstTariffCatgCompRatesVM = new List<TariffComponentCategoryRateslabViewModel>();
            lstTariffCatgTariffCompVM = await _tariffcategoryRepository.GetRecordsByTariffCategoryId(tariffCategoryId);
            lstTariffCatgCompRatesVM = await _tariffcategoryRepository.GetRatesLabByCategoryID(tariffCategoryId);
            tariffcategoryviewmodel = _tariffcategoryRepository.GetTariffCategoryById(tariffCategoryId);

            Tariffcategory tariffCategory = new();

            //Check child list - TariffCategoryTariffComponent
            if (lstTariffCatgTariffCompVM != null && lstTariffCatgTariffCompVM.Count > 0)
            {
                foreach (var item in lstTariffCatgTariffCompVM)
                {
                    Tariffcategorytariffcomponent tariffCatgTariffComponent = new Tariffcategorytariffcomponent();
                    tariffCatgTariffComponent.Id = item.Id;
                    tariffCatgTariffComponent.Tariffcategoryid = item.Tariffcategoryid;
                    tariffCatgTariffComponent.Tariffcomponentid = item.Tariffcomponentid;
                    tariffCatgTariffComponent.Serviceid = item.Serviceid;
                    tariffCatgTariffComponent.IsActive = false;
                    tariffCatgTariffComponent.IsDeleted = true;
                    tariffCatgTariffComponent.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    tariffCatgTariffComponent.Createdby = _signedInUserService.CurrentUserName();
                    tariffCatgTariffComponent.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    tariffCatgTariffComponent.Updatedby = _signedInUserService.CurrentUserName();

                    tariffCategory.Tariffcategorytariffcomponents.Add(tariffCatgTariffComponent);
                }
            }

            //Check child list - Tariffcomponentcategoryrateslab
            if (lstTariffCatgCompRatesVM != null && lstTariffCatgCompRatesVM.Count > 0)
            {
                foreach (var itemRateLab in lstTariffCatgCompRatesVM)
                {
                    Tariffcomponentcategoryrateslab objRatesLab = new Tariffcomponentcategoryrateslab();
                    objRatesLab.Tariffcomponentcategoryrateslabid = itemRateLab.Tariffcomponentcategoryrateslabid;
                    objRatesLab.Tariffcategoryid = itemRateLab.Tariffcategoryid;
                    objRatesLab.Tariffcomponentid = itemRateLab.Tariffcomponentid;
                    objRatesLab.Rateslabid = itemRateLab.Rateslabid;
                    objRatesLab.IsActive = false;
                    objRatesLab.IsDeleted = true;
                    objRatesLab.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    objRatesLab.Createdby = _signedInUserService.CurrentUserName();
                    objRatesLab.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    objRatesLab.Updatedby = _signedInUserService.CurrentUserName();

                    tariffCategory.Tariffcomponentcategoryrateslabs.Add(objRatesLab);
                }
            }
            tariffCategory.TariffCategoryId = tariffcategoryviewmodel.Tariffcategoryid;
            tariffCategory.TariffCategoryShortDesc = tariffcategoryviewmodel.Tariffcategoryshortdesc;
            tariffCategory.TariffCategoryLongDesc = tariffcategoryviewmodel.Tariffcategorylongdesc;
            tariffCategory.SupplyTypeId = tariffcategoryviewmodel.Supplytypeid;
            tariffCategory.IsSlab = tariffcategoryviewmodel.Isslab;
            tariffCategory.TariffCategorySysCode = tariffcategoryviewmodel.Tariffcategorysyscode;
            tariffCategory.StartDate = tariffcategoryviewmodel.Startdate;
            tariffCategory.EndDate = tariffcategoryviewmodel.Enddate;
            tariffCategory.PowerFactor = tariffcategoryviewmodel.Powerfactor;
            tariffCategory.LoadType = tariffcategoryviewmodel.Loadtype;
            tariffCategory.ServiceId = tariffcategoryviewmodel.Serviceid;
            tariffCategory.IsActive = false;
            tariffCategory.IsDeleted = true;
            tariffCategory.LedgerId = tariffcategoryviewmodel.LedgerId;
            tariffCategory.PrepaidPostpaidType = tariffcategoryviewmodel.PrepaidPostpaidType;
            tariffCategory.Noofdays = tariffcategoryviewmodel.Noofdays;
            tariffCategory.CreatedOn = DateTime.SpecifyKind((DateTime)tariffcategoryviewmodel.CreatedOn, DateTimeKind.Utc);
            tariffCategory.Createdby = tariffcategoryviewmodel.Createdby;
            tariffCategory.Updatedby = _signedInUserService.CurrentUserName();


            _tariffcategoryRepository.Update(tariffCategory);

            await _tariffcategoryRepository.Save();

            baseViewModel.Data = tariffcategoryviewmodel.Tariffcategoryid;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<FileResponse> TariffCategoryExport(string exportType, BaseSearchShortParams paramsObj)
        {
            paramsObj.PageSize = default;
            paramsObj.PageNo = default;

            List<TariffCategoryViewModel> tariffCategories = (await _tariffcategoryRepository.GetAllTariffCategory(paramsObj)).ToList();
            string json = _localizer["ExportTariffHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.Equals(ExportType.Excel.ToString()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(tariffCategories, _localizer["TariffCategory"], dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["TariffCategory"],
                    ContentType = _localizer["ContentTypeExcel"],
                    Extension = _localizer["ExtensionExcel"]
                };
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(tariffCategories, dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["TariffCategory"],
                    ContentType = _localizer["ContentTypeCsv"],
                    Extension = _localizer["ExtensionCsv"],
                };
            }
        }

        public async Task<IList<TariffCategoryViewModel>> GetAllTariffCategories()
        {
            return await _tariffcategoryRepository.GetAllTariffCategories();
        }
    }
}
