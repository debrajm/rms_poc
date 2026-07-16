using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class BillingGroupService : IBillingGroupService
    {
        private IBillingGroupRepository _billingGroupRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;


        public BillingGroupService(IBillingGroupRepository billingGroupRepository, ISignedInUserService signedInUserService
            , IStringLocalizer<SharedResource> localizer)
        {
            _billingGroupRepository = billingGroupRepository;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }


        public async Task<List<BillingGroupViewModel>> GetAllBillingGroup(BaseSearchShortParams paramsObj)
        {
            return await _billingGroupRepository.GetAllBillingGroup(paramsObj);
        }

        public async Task<BillingGroupViewModel> GetBillingGroupById(int id)
        {
            return await _billingGroupRepository.GetBillingGroupById(id);
        }

        public async Task<List<BillingCycleViewModel>> GetAllBillingCycle()
        {
            return await _billingGroupRepository.GetAllBillingCycle();
        }

        public async Task<BaseViewModel> SaveBillingGroup(BillingGroupViewModel billingviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            BillingGroupViewModel objBillingGroup = new BillingGroupViewModel();

            Billinggroup billgrp = new Billinggroup();
            long billGroupId = billingviewmodel.Billinggroupid;
            int iCount = await _billingGroupRepository.CheckExistingGroupCode(billingviewmodel.Billinggroupsyscode, billingviewmodel.Billinggroupid);

            if (iCount > 0)
            {
                baseViewModel.Data = (int)billingviewmodel.Billinggroupid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.BillingGroup.GetDescription());
                return baseViewModel;
            }
            else
            {
                if (billGroupId > 0)
                {
                    objBillingGroup = await _billingGroupRepository.GetBillingGroupById(Convert.ToInt32(billGroupId));

                    billgrp.Billinggroupid = billingviewmodel.Billinggroupid;
                    billgrp.Billinggroupsyscode = billingviewmodel.Billinggroupsyscode;
                    billgrp.Billinggroupshortdesc = billingviewmodel.Billinggroupshortdesc;
                    billgrp.Billinggrouplongdesc = billingviewmodel.Billinggrouplongdesc;
                    billgrp.Billinggroupaltid = (Guid)objBillingGroup.Billinggroupaltid;
                    billgrp.IsActive = true;
                    billgrp.IsDeleted = false;
                    billgrp.Serviceid = billingviewmodel.Serviceid == 0 ? 1 : billingviewmodel.Serviceid;
                    billgrp.Createdby = objBillingGroup.Createdby;
                    billgrp.CreatedOn = (DateTime)objBillingGroup.CreatedOn;
                    billgrp.Updatedby = _signedInUserService.CurrentUserName();
                    billgrp.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    _billingGroupRepository.Update(billgrp);
                }

                else
                {
                    billgrp.Billinggroupid = billingviewmodel.Billinggroupid;
                    billgrp.Billinggroupsyscode = billingviewmodel.Billinggroupsyscode;
                    billgrp.Billinggroupshortdesc = billingviewmodel.Billinggroupshortdesc;
                    billgrp.Billinggrouplongdesc = billingviewmodel.Billinggrouplongdesc;
                    billgrp.Billinggroupaltid = Guid.NewGuid();
                    billgrp.IsActive = true;
                    billgrp.IsDeleted = false;
                    billgrp.Serviceid = billingviewmodel.Serviceid == 0 ? 1 : billingviewmodel.Serviceid;
                    billgrp.Createdby = _signedInUserService.CurrentUserName();
                    _billingGroupRepository.Add(billgrp);
                }
                await _billingGroupRepository.Save();
            }

            baseViewModel.Data = billingviewmodel.Billinggroupid;
            if (billingviewmodel.Billinggroupid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;

        }

        public async Task<BaseViewModel> DeleteBillingGroup(long billingGroupId, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            BillingGroupViewModel ObjBillingGroup = new BillingGroupViewModel();

            int bgCount = await _billingGroupRepository.BillingGroupCountInGroupMapping(billingGroupId);
            if (bgCount > 0)
            {
                baseViewModel.Data = ObjBillingGroup.Billinggroupid;
                baseViewModel.StatusMessage = "Billing Group already in use";
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                return baseViewModel;
            }
            else
            {
                ObjBillingGroup = await _billingGroupRepository.GetBillingGroupById(Convert.ToInt32(billingGroupId));

                Billinggroup billingGroup = new();
                billingGroup.Billinggroupid = ObjBillingGroup.Billinggroupid;
                billingGroup.Billinggroupaltid = (Guid)ObjBillingGroup.Billinggroupaltid;
                billingGroup.Billinggroupsyscode = ObjBillingGroup.Billinggroupsyscode;
                billingGroup.Billinggroupshortdesc = ObjBillingGroup.Billinggroupshortdesc;
                billingGroup.Billinggrouplongdesc = ObjBillingGroup.Billinggrouplongdesc;
                billingGroup.Createdby = ObjBillingGroup.Createdby;
                billingGroup.CreatedOn = (DateTime)ObjBillingGroup.CreatedOn;
                billingGroup.Updatedby = _signedInUserService.CurrentUserName();
                billingGroup.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                billingGroup.IsActive = false;
                billingGroup.IsDeleted = true;
                billingGroup.Serviceid = ObjBillingGroup.Serviceid;
                _billingGroupRepository.Update(billingGroup);

                await _billingGroupRepository.Save();
            }

            baseViewModel.Data = ObjBillingGroup.Billinggroupid;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
