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
    public class SupplyTypeService : ISupplyTypeService
    {
        private readonly ILogger<SupplyTypeService> _logger;
        private readonly ISupplyTypeRepository _supplytyperepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public SupplyTypeService(ILogger<SupplyTypeService> logger, ISupplyTypeRepository supplytyperepository, ISignedInUserService signedInUserService,
            IStringLocalizer<SharedResource> localizer)
        {
            _logger = logger;
            _supplytyperepository = supplytyperepository;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }

        public async Task<IList<SupplyTypeViewModel>> GetAllSupplyType(BaseSearchShortParams paramsObj)
        {
            return _supplytyperepository.GetAllSupplyType(paramsObj);
        }

        public async Task<SupplyTypeViewModel> GetDetailsSupplyTypeById(int supplyTypeid)
        {
            return _supplytyperepository.GetDetailsSupplyTypeById(supplyTypeid);
        }

        public async Task<IList<SupplyTypeViewModel>> GetAllSupplyTypes()
        {
            return await _supplytyperepository.GetAllSupplyTypes();
        }


        public async Task<BaseViewModel> SaveSupplyType(SupplyTypeViewModel supplyTypeVM)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            SupplyTypeViewModel objSupplyTypeModel = new SupplyTypeViewModel();

            Supplytype supplytypes = new();
            int SupplyTypeID = supplyTypeVM.Supplytypeid;

            // Check if Supply type code already exists in the database
            int iCount = await _supplytyperepository.CheckSupplyTypeCodeExistence(SupplyTypeID, supplyTypeVM.Supplytypesyscode);

            if (iCount > 0)
            {
                baseViewModel.Data = (int)supplyTypeVM.Supplytypeid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.SupplyType.GetDescription().ToString());
                return baseViewModel;
            }
            else
            {
                if (SupplyTypeID > 0)
                {
                    //Get unchanged fields from database.
                    objSupplyTypeModel = _supplytyperepository.GetDetailsSupplyTypeById(SupplyTypeID);

                    supplytypes.Supplytypeid = supplyTypeVM.Supplytypeid;
                    supplytypes.Supplytypealtid = (Guid)objSupplyTypeModel.Supplytypealtid;
                    supplytypes.Supplytypesyscode = supplyTypeVM.Supplytypesyscode;
                    supplytypes.Supplytypeshortdesc = supplyTypeVM.Supplytypeshortdesc;
                    supplytypes.Supplytypelongdesc = supplyTypeVM.Supplytypelongdesc;
                    supplytypes.Serviceid = supplyTypeVM.Serviceid;
                    supplytypes.IsActive = true;
                    supplytypes.IsDeleted = false;
                    supplytypes.CreatedOn = (DateTime)objSupplyTypeModel.CreatedOn;
                    supplytypes.Createdby = objSupplyTypeModel.Createdby;
                    supplytypes.Updatedby = _signedInUserService.CurrentUserName();
                    supplytypes.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    supplytypes.Updatedby = _signedInUserService.CurrentUserName();
                    _supplytyperepository.Update(supplytypes);
                }
                else
                {
                    supplytypes.Supplytypeid = supplyTypeVM.Supplytypeid;
                    supplytypes.Supplytypealtid = Guid.NewGuid();
                    supplytypes.Supplytypesyscode = supplyTypeVM.Supplytypesyscode;
                    supplytypes.Supplytypeshortdesc = supplyTypeVM.Supplytypeshortdesc;
                    supplytypes.Supplytypelongdesc = supplyTypeVM.Supplytypelongdesc;
                    supplytypes.Serviceid = supplyTypeVM.Serviceid;
                    supplytypes.Createdby = _signedInUserService.CurrentUserName();
                    _supplytyperepository.Add(supplytypes);
                }
                await _supplytyperepository.Save();
            }

            baseViewModel.Data = supplyTypeVM.Supplytypeid;
            if (supplyTypeVM.Supplytypeid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<BaseViewModel> DeleteSupplyType(int supplyTypeId, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            SupplyTypeViewModel ObjSupplyTypeviewmodel = new SupplyTypeViewModel();

            ObjSupplyTypeviewmodel = _supplytyperepository.GetDetailsSupplyTypeById(supplyTypeId);

            Supplytype supplytype = new();
            supplytype.Supplytypeid = ObjSupplyTypeviewmodel.Supplytypeid;
            supplytype.Supplytypealtid = (Guid)ObjSupplyTypeviewmodel.Supplytypealtid;
            supplytype.Supplytypeshortdesc = ObjSupplyTypeviewmodel.Supplytypeshortdesc;
            supplytype.Supplytypelongdesc = ObjSupplyTypeviewmodel.Supplytypelongdesc;
            supplytype.Supplytypesyscode = ObjSupplyTypeviewmodel.Supplytypesyscode;
            supplytype.Serviceid = ObjSupplyTypeviewmodel.Serviceid;
            supplytype.Createdby = ObjSupplyTypeviewmodel.Createdby;
            supplytype.CreatedOn = (DateTime) ObjSupplyTypeviewmodel.CreatedOn;
            supplytype.IsActive = false;
            supplytype.IsDeleted = true;
            supplytype.Serviceid = ObjSupplyTypeviewmodel.Serviceid;
            supplytype.Updatedby = _signedInUserService.CurrentUserName();
            _supplytyperepository.Update(supplytype);

            await _supplytyperepository.Save();

            baseViewModel.Data = ObjSupplyTypeviewmodel.Supplytypeid;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
