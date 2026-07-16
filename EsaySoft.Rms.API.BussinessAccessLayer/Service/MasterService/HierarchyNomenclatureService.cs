using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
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
using System.Linq.Dynamic.Core;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class HierarchyNomenclatureService : IHierarchyNomenclatureService
    {
        private readonly ILogger<HierarchyNomenclatureService> _logger;
        private readonly IHierarchyNomenclatureRepository _hierarchynomenclaturerepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly EsaysoftRmsContext _context;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public HierarchyNomenclatureService(IHierarchyNomenclatureRepository hierarchyNomenclatureRepository, ILogger<HierarchyNomenclatureService> logger, ISignedInUserService signedInUserService, EsaysoftRmsContext context, IStringLocalizer<SharedResource> localizer)
        {
            _hierarchynomenclaturerepository = hierarchyNomenclatureRepository;
            _logger = logger;
            _signedInUserService = signedInUserService;
            _context = context;
            _localizer = localizer;
        }

        public async Task<BaseViewModel> SaveHierarchyNomenclature(HierarchyNomenclatureViewModel hierarchynomenclatureviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            HierarchyNomenclatureViewModel objHierarchyVM = new HierarchyNomenclatureViewModel();

            Hierarchynomenclature hierarchyNomenclature = new();

            int HierarchyID = hierarchynomenclatureviewmodel.Hierarchynomenclatureid;
            string HierarchyCode = hierarchynomenclatureviewmodel.Hierarchynomenclaturesyscode.ToString();

            // Check if Hierarchy SysCode already exists in the database
            int iCount = await _hierarchynomenclaturerepository.CheckHiererchySysCodeExistance(HierarchyID, HierarchyCode);

            if (iCount > 0)
            {
                baseViewModel.Data = (int)hierarchynomenclatureviewmodel.Hierarchynomenclatureid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.HierarchyNomenclature.GetDescription().ToString());
                return baseViewModel;
            }
            else
            {
                if (HierarchyID > 0)
                {
                    objHierarchyVM = _hierarchynomenclaturerepository.GetHierarchyNomenclatureById(HierarchyID);

                }
                hierarchyNomenclature.Hierarchynomenclatureid = hierarchynomenclatureviewmodel.Hierarchynomenclatureid;
                hierarchyNomenclature.Hierarchynomenclaturesyscode = hierarchynomenclatureviewmodel.Hierarchynomenclaturesyscode;
                hierarchyNomenclature.Hierarchynomenclatureshortdesc = hierarchynomenclatureviewmodel.Hierarchynomenclatureshortdesc;
                hierarchyNomenclature.Hierarchynomenclaturelongdesc = hierarchynomenclatureviewmodel.Hierarchynomenclaturelongdesc;
                hierarchyNomenclature.Serviceid = hierarchynomenclatureviewmodel.Serviceid == 0 ? 1 : hierarchynomenclatureviewmodel.Serviceid;
                hierarchyNomenclature.Hierarchynomenclaturealtid = Guid.NewGuid();
                hierarchyNomenclature.Hierarchynomenclatureparentid = hierarchynomenclatureviewmodel.Hierarchynomenclatureparentid == 0 ? null : hierarchynomenclatureviewmodel.Hierarchynomenclatureparentid;
                hierarchyNomenclature.Hierarchynomenclaturetype = hierarchynomenclatureviewmodel.Hierarchynomenclaturetype;
                hierarchyNomenclature.Hierarchynomenclaturelookupid = hierarchynomenclatureviewmodel.Hierarchynomenclaturelookupid;
                //hierarchyNomenclature.Createdby = hierarchynomenclatureviewmodel.Createdby;
                hierarchyNomenclature.IsActive = true;
                hierarchyNomenclature.IsDeleted = false;

                if (hierarchynomenclatureviewmodel.Hierarchynomenclatureid > 0)
                {
                    hierarchyNomenclature.Createdby = objHierarchyVM.Createdby;
                    hierarchyNomenclature.CreatedOn = (DateTime)objHierarchyVM.CreatedOn;
                    hierarchyNomenclature.Hierarchynomenclaturealtid = objHierarchyVM.Hierarchynomenclaturealtid;
                    hierarchyNomenclature.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    hierarchyNomenclature.Updatedby = _signedInUserService.CurrentUserName();
                    _hierarchynomenclaturerepository.Update(hierarchyNomenclature);
                }
                else
                {
                    hierarchyNomenclature.Createdby = _signedInUserService.CurrentUserName();
                    _hierarchynomenclaturerepository.Add(hierarchyNomenclature);
                }
                _hierarchynomenclaturerepository.Save();
            }

            baseViewModel.Data = hierarchynomenclatureviewmodel.Hierarchynomenclatureid;
            if (hierarchynomenclatureviewmodel.Hierarchynomenclatureid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];  
            else
                baseViewModel.StatusMessage =  _localizer["CreateSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<HierarchyNomenclatureViewModel>> GetAllHierarchyNomenclature(BaseSearchShortParams paramsObj)
        {
            return _hierarchynomenclaturerepository.GetAllHierarchyNomenclature(paramsObj);
        }

        public async Task<HierarchyNomenclatureViewModel> GetHierarchyNomenclatureById(int hierarchyNomenclatureId)
        {
            return _hierarchynomenclaturerepository.GetHierarchyNomenclatureById(hierarchyNomenclatureId);
        }

        public async Task<IList<HierarchyNomenclatureViewModel>> GetHierarchyNomenclatureParentId()
        {
            return _hierarchynomenclaturerepository.GetHierarchyNomenclatureParentId();
        }

        public async Task<IList<Lookup>> BindTypeDropdownWithLookupCategory(string type)
        {
            return _hierarchynomenclaturerepository.BindTypeDropdownWithLookupCategory(type);
        }

        public async Task<BaseViewModel> DeleteHierarchyNomenclature(int HierarchyID, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            HierarchyNomenclatureViewModel ObjNomenclature = new HierarchyNomenclatureViewModel();

            //Check whether ID have child 
            var ObjChildByParentId = _hierarchynomenclaturerepository.GetAllChildByHierarchyId(HierarchyID);

            if (ObjChildByParentId == null || ObjChildByParentId.Count == 0)
            {
                ObjNomenclature = _hierarchynomenclaturerepository.GetHierarchyNomenclatureById(HierarchyID);

                //Check whether ID exist in Hierarchy configuration

                int ConfigurationCount = _context.Adminhierarchies
                                          .Count(ah => ah.Hierarchynomenclatureid == HierarchyID
                                          && ah.IsActive == true && ah.IsDeleted == false);

                if (ObjNomenclature.Hierarchynomenclaturesyscode != "HO" && ConfigurationCount == 0)
                {
                    Hierarchynomenclature Objhierarchynomenclature = new();
                    Objhierarchynomenclature.Hierarchynomenclatureid = ObjNomenclature.Hierarchynomenclatureid;
                    Objhierarchynomenclature.Hierarchynomenclaturealtid = ObjNomenclature.Hierarchynomenclaturealtid;
                    Objhierarchynomenclature.Hierarchynomenclaturesyscode = ObjNomenclature.Hierarchynomenclaturesyscode;
                    Objhierarchynomenclature.Hierarchynomenclatureshortdesc = ObjNomenclature.Hierarchynomenclatureshortdesc;
                    Objhierarchynomenclature.Hierarchynomenclaturelongdesc = ObjNomenclature.Hierarchynomenclaturelongdesc;
                    Objhierarchynomenclature.Hierarchynomenclatureparentid = ObjNomenclature.Hierarchynomenclatureparentid;
                    Objhierarchynomenclature.Serviceid = ObjNomenclature.Serviceid;
                    Objhierarchynomenclature.Hierarchynomenclaturetype = ObjNomenclature.Hierarchynomenclaturetype;
                    Objhierarchynomenclature.Hierarchynomenclaturelookupid = ObjNomenclature.Hierarchynomenclaturelookupid;
                    Objhierarchynomenclature.Createdby = ObjNomenclature.Createdby;
                    Objhierarchynomenclature.CreatedOn = (DateTime)ObjNomenclature.CreatedOn;
                    Objhierarchynomenclature.Updatedby = _signedInUserService.CurrentUserName();
                    Objhierarchynomenclature.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    Objhierarchynomenclature.IsActive = false;
                    Objhierarchynomenclature.IsDeleted = true;

                    _hierarchynomenclaturerepository.Update(Objhierarchynomenclature);

                    await _hierarchynomenclaturerepository.Save();
                }
                else
                {
                    baseViewModel.Data = HierarchyID;
                    baseViewModel.StatusMessage = string.Format(_localizer["Exist"], CheckMasterPageCode.HierarchyConfiguration.GetDescription());
                    baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                    return baseViewModel;
                }


            }
            else
            {
                baseViewModel.Data = HierarchyID;
                baseViewModel.StatusMessage = string.Format(_localizer["DeleteChildFirstMsg"], CheckMasterPageCode.HierarchyConfiguration.GetDescription());        //"Kindly delete the child hierarchy first.";
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                return baseViewModel;
            }

            baseViewModel.Data = HierarchyID;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
