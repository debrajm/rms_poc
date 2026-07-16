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

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class BillingGroupMappingService : IBillingGroupMappingService
    {
        private IBillingGroupMappingRepository _billingGroupMappingRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public BillingGroupMappingService(IBillingGroupMappingRepository billingGroupMappingRepository, ISignedInUserService signedInUserService
            , IStringLocalizer<SharedResource> localizer)
        {
            _billingGroupMappingRepository = billingGroupMappingRepository;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }

        public async Task<IList<BillingGroupMappingViewModel>> GetAllBillingGroupMapping(BaseSearchShortParams paramsObj)
        {
            return await _billingGroupMappingRepository.GetAllBillingGroupMapping(paramsObj);
        }

        public async Task<BillingGroupMappingViewModel> GetBillingGroupById(int id)
        {
            return await _billingGroupMappingRepository.GetBillingGroupById(id);
        }

        public async Task<BaseViewModel> SaveBillingGroupMapping(List<BillingGroupMappingViewModel> lstbillingviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            #region Data Validation
            int Billinggroupmappingid = 0;
            long BillingGroupID = 0;
            int AdminHierarchyID = 0;
            int ParentAdminHierarchyID = 0;
            int? supplyTypeId = 0;
            var lstbillingviewmodeldata = lstbillingviewmodel.FirstOrDefault();
            if (lstbillingviewmodeldata != null)
            {
                Billinggroupmappingid = Convert.ToInt32(lstbillingviewmodeldata.Billinggroupmappingid);
                BillingGroupID = Convert.ToInt32(lstbillingviewmodeldata.Billinggroupid);
                AdminHierarchyID = Convert.ToInt32(lstbillingviewmodeldata.Adminhierarchyid);
                ParentAdminHierarchyID = Convert.ToInt32(lstbillingviewmodeldata.ParentAdminhierarchyid);
                supplyTypeId = Convert.ToInt32(lstbillingviewmodeldata.Supplytypeid);
            }
            //bool isDuplicateData = false;
            var _existingData = await this.GetBillingGroupById(Billinggroupmappingid);

            #endregion
            int count = await _billingGroupMappingRepository.CheckBillingGroupMappingExists(BillingGroupID, AdminHierarchyID, ParentAdminHierarchyID, Billinggroupmappingid, supplyTypeId);
            if (count > 0)
            {
                baseViewModel.Data = BillingGroupID;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], "Duplicate Record!! Admin Hierarchy and Service Type wise Processing Cycle Mapping");
                return baseViewModel;
            }
            else
            {
                if (lstbillingviewmodel != null && lstbillingviewmodel.Count > 0)
                {
                    foreach (var billingviewmodel in lstbillingviewmodel)
                    {
                        BillingGroupMapping billgrp = new BillingGroupMapping();
                        billgrp.Billinggroupmappingid = billingviewmodel.Billinggroupmappingid;
                        billgrp.Billinggroupid = billingviewmodel.Billinggroupid;
                        billgrp.Adminhierarchyid = billingviewmodel.Adminhierarchyid;
                        billgrp.ParentAdminhierarchyid = billingviewmodel.ParentAdminhierarchyid;
                        billgrp.Supplytypeid = billingviewmodel.Supplytypeid;
                        billgrp.IsActive = true;
                        billgrp.IsDeleted = false;
                        if (billingviewmodel.Billinggroupmappingid > 0)
                        {
                            billgrp.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            billgrp.Createdby = _signedInUserService.CurrentUserName();
                            billgrp.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        }
                        else
                        {
                            billgrp.Createdby = _signedInUserService.CurrentUserName();
                        }
                        if (billingviewmodel.Billinggroupmappingid > 0)
                            _billingGroupMappingRepository.Update(billgrp);
                        else
                            _billingGroupMappingRepository.Add(billgrp);
                    }
                    await _billingGroupMappingRepository.Save();
                }
            }

            baseViewModel.Data = lstbillingviewmodel[0].Billinggroupmappingid;
            if (lstbillingviewmodel[0].Billinggroupmappingid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<BaseViewModel> DeleteBillingGroupMapping(int id, string loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            BillingGroupMappingViewModel obj = await _billingGroupMappingRepository.GetBillingGroupById(id);
            if (obj != null)
            {
                BillingGroupMapping billgrp = new BillingGroupMapping();
                billgrp.Billinggroupmappingid = obj.Billinggroupmappingid;
                billgrp.Billinggroupid = obj.Billinggroupid;
                billgrp.Adminhierarchyid = obj.Adminhierarchyid;
                billgrp.ParentAdminhierarchyid = obj.ParentAdminhierarchyid;
                billgrp.Createdby = _signedInUserService.CurrentUserName();
                billgrp.Supplytypeid = obj.Supplytypeid;
                billgrp.IsActive = false;
                billgrp.IsDeleted = true;
                if (obj.Billinggroupmappingid > 0)
                {
                    billgrp.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    billgrp.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    billgrp.Updatedby = loggedInUser;
                }
                _billingGroupMappingRepository.Update(billgrp);
                await _billingGroupMappingRepository.Save();
            }

            baseViewModel.Data = id;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        /// <summary>
        /// Method to get billing group mapping by admin hierarchy id
        /// </summary>
        /// <param name="adminHierarchyId"></param>
        /// <returns></returns>
        public async Task<IList<BillingGroupMappingViewModel>> GetBillingGroupMappingByAdminHierarchyId(int adminHierarchyId)
        {
            return await _billingGroupMappingRepository.GetBillingGroupMappingByAdminHierarchyId(adminHierarchyId);
        }
    }
}
