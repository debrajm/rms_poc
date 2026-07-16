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
    public class RebateMasterService : IRebateMasterService
    {
        private readonly ILogger<RebateMasterService> _logger;
        private IRebateMasterRepository _rebateMasterRepository;
        private readonly ISignedInUserService _signedInUserService;
        private IRebateConsumerMappingRepository _rebateConsumerMappingRepository;
        private IRebateTariffMappingRepository _rebateTariffMappingRepository;
        private IRebateSlabRepository _rebateSlabRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public RebateMasterService(IRebateMasterRepository rebateMasterRepository, ILogger<RebateMasterService> logger,
                                    ISignedInUserService signedInUserService, IRebateConsumerMappingRepository rebateConsumerMappingRepository,
                                    IRebateTariffMappingRepository rebateTariffMappingRepository, IRebateSlabRepository rebateSlabRepository,
                                    IStringLocalizer<SharedResource> localizer)
        {
            _logger = logger;
            _rebateMasterRepository = rebateMasterRepository;
            _signedInUserService = signedInUserService;
            _rebateConsumerMappingRepository = rebateConsumerMappingRepository;
            _rebateTariffMappingRepository = rebateTariffMappingRepository;
            _rebateSlabRepository = rebateSlabRepository;
            _localizer = localizer;
        }
        public async Task<BaseViewModel> SaveRebateMaster(List<RebateMasterViewModel> lstrebatemasterviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            RebateMasterViewModel objRebateMasterVM = new RebateMasterViewModel();
            RebateSlabViewModel objRebateSlabVM = new RebateSlabViewModel();

            long lngRebateMasterId = lstrebatemasterviewmodel[0].RebateMasterId;
            string? strRMSysCode = Convert.ToString(lstrebatemasterviewmodel[0].RebateMasterSysCode);

            // Check if RebateMastersyscode already exists in the database
            int iCount = await _rebateMasterRepository.CheckRebateMasterCodeExistance(lngRebateMasterId, strRMSysCode);

            if (iCount > 0)
            {
                baseViewModel.Data = lngRebateMasterId;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], "Rebate master code");
                return baseViewModel;
            }
            else
            {
                //Get unchanged fields from database.
                objRebateMasterVM = await _rebateMasterRepository.GetRebateMasterId(lngRebateMasterId);

                if (lstrebatemasterviewmodel != null && lstrebatemasterviewmodel.Count > 0)
                {
                    foreach (RebateMasterViewModel item in lstrebatemasterviewmodel)
                    {
                        RebateMaster rebateMaster = new RebateMaster();
                        rebateMaster.RebateMasterId = item.RebateMasterId;
                        rebateMaster.RebateMasterAltId = item.RebateMasterAltId;
                        rebateMaster.RebateMasterSysCode = item.RebateMasterSysCode;
                        rebateMaster.RebateMasterShortDesc = item.RebateMasterShortDesc;
                        rebateMaster.RebateMasterLongDesc = item.RebateMasterLongDesc;
                        rebateMaster.RebateType = item.RebateType;
                        rebateMaster.RebateBasedOn = item.RebateBasedOn;
                        rebateMaster.RebateValueType = item.RebateValueType;
                        rebateMaster.RebateCalculationType = item.RebateCalculationType;
                        rebateMaster.PaymentMethodType = item.PaymentMethodType;
                        rebateMaster.RebateValue = item.RebateValue;
                        rebateMaster.RebateConditionValue = item.RebateConditionValue;
                        rebateMaster.IsActive = true;
                        rebateMaster.IsDeleted = false;
                        rebateMaster.Serviceid = item.Serviceid;
                        rebateMaster.Utilityid = item.Utilityid;
                        if (item.RebateMasterId > 0)
                        {
                            rebateMaster.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            rebateMaster.Updatedby = _signedInUserService.CurrentUserName();
                            rebateMaster.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            rebateMaster.Createdby = _signedInUserService.CurrentUserName();
                            rebateMaster.RebateMasterAltId = objRebateMasterVM.RebateMasterAltId;
                        }
                        else
                        {
                            rebateMaster.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            rebateMaster.Createdby = _signedInUserService.CurrentUserName();
                        }

                        if (item.RebateSlabDetailViewModel != null && item.RebateSlabDetailViewModel.Count > 0)
                        {
                            rebateMaster.RebateSlabs = new List<RebateSlab>();
                            //var slabValues  = item.RebateSlabDetailViewModel.DistinctBy(slab => slab.SlabCode).ToList();
                            bool hasDuplicateSlabCode = item.RebateSlabDetailViewModel.GroupBy(x => x.SlabCode)
                                                        .Any(group => group.Count() > 1);

                            if (hasDuplicateSlabCode)
                            {
                                baseViewModel.Data = lngRebateMasterId;
                                baseViewModel.StatusMessage = "Duplicate slab code entered in the list.";
                                return baseViewModel;
                            }
                            else
                            {
                                foreach (var item_dtl in item.RebateSlabDetailViewModel)
                                {

                                    long lngRebateSlabId = item_dtl.RebateSlabId;
                                    string slabCode = item_dtl.SlabCode;

                                    //Check for duplicate rebate slab 
                                    int rateSlabDuplicateCount = await _rebateMasterRepository.CheckRebateSlabCodeExistance(lngRebateMasterId, slabCode);

                                    RebateSlabViewModel objRebateSlabClass = new RebateSlabViewModel();
                                    objRebateSlabClass = await _rebateMasterRepository.GetRebateSlabBySlabId(lngRebateSlabId, lngRebateMasterId);

                                    RebateSlab rebatSlab = new RebateSlab();


                                    if (objRebateSlabClass != null && rateSlabDuplicateCount > 0 || objRebateSlabClass != null && rateSlabDuplicateCount == 0)
                                    {
                                        rebatSlab.RebateSlabId = item_dtl.RebateSlabId;
                                        rebatSlab.RebateId = rebateMaster.RebateMasterId;
                                        rebatSlab.SlabCode = item_dtl.SlabCode;
                                        rebatSlab.SlabName = item_dtl.SlabName;
                                        rebatSlab.SlabValue = item_dtl.SlabValue;
                                        rebatSlab.SlabFrom = item_dtl.SlabFrom;
                                        rebatSlab.SlabUpTo = item_dtl.SlabUpTo;
                                        rebatSlab.SlabCalculationType = item_dtl.SlabCalculationType;
                                        rebatSlab.IsActive = true;
                                        rebatSlab.IsDeleted = false;
                                        rebatSlab.Updatedby = _signedInUserService.CurrentUserName();
                                        rebatSlab.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                        rebatSlab.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                        rebatSlab.Createdby = _signedInUserService.CurrentUserName();
                                    }
                                    else
                                    {

                                        rebatSlab.RebateSlabId = item_dtl.RebateSlabId;
                                        rebatSlab.RebateId = rebateMaster.RebateMasterId;
                                        rebatSlab.SlabCode = item_dtl.SlabCode;
                                        rebatSlab.SlabName = item_dtl.SlabName;
                                        rebatSlab.SlabValue = item_dtl.SlabValue;
                                        rebatSlab.SlabFrom = item_dtl.SlabFrom;
                                        rebatSlab.SlabUpTo = item_dtl.SlabUpTo;
                                        rebatSlab.SlabCalculationType = item_dtl.SlabCalculationType;
                                        rebatSlab.IsActive = true;
                                        rebatSlab.IsDeleted = false;
                                        rebatSlab.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                        rebatSlab.Createdby = _signedInUserService.CurrentUserName();
                                        rebatSlab.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                                        if (objRebateMasterVM != null)
                                        {
                                            objRebateSlabVM = objRebateMasterVM.RebateSlabDetailViewModel.FirstOrDefault(r => r.RebateSlabId == lngRebateSlabId && r.RebateId == lngRebateMasterId);
                                        }
                                    }
                                    rebateMaster.RebateSlabs.Add(rebatSlab);
                                }
                            }
                        }

                        if (item.RebateMasterId > 0)
                            _rebateMasterRepository.Update(rebateMaster);
                        else
                            _rebateMasterRepository.Add(rebateMaster);
                    }
                    await _rebateMasterRepository.Save();
                }
            }

            baseViewModel.Data = lstrebatemasterviewmodel[0].RebateMasterId;
            if (lstrebatemasterviewmodel[0].RebateMasterId > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<RebateMasterViewModel> GetRebateMasterId(long id)
        {
            RebateMasterViewModel rebate = await _rebateMasterRepository.GetRebateMasterId(id);
            if (rebate != null)
            {
                rebate.IsBillGenerated = await _rebateMasterRepository.IsUsedForBilling(id);
            }
            return rebate;
        }

        public async Task<IList<RebateMasterViewModel>> GetAllRebateMaster(BaseSearchShortParams paramsObj)
        {
            return await _rebateMasterRepository.GetAllRebateMaster(paramsObj);
        }

        public async Task<BaseViewModel> DeleteRebateMasterById(long Id)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            var objConsumer = _rebateConsumerMappingRepository.GetRebateConsumerMappingByRebateId(Id);
            if (objConsumer != null && objConsumer.Count > 0)
            {
                baseViewModel.Data = (int)Id;
                baseViewModel.StatusMessage = string.Format(_localizer["RebateMapWith"], "consumer");      // "Rebate is mapped with consumer";
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                return baseViewModel;
            }
            var objTariff = await _rebateTariffMappingRepository.GetRebateTariffMappingByRebateId(Id);
            if (objTariff != null && objTariff.Count > 0)
            {
                baseViewModel.Data = (int)Id;
                baseViewModel.StatusMessage = string.Format(_localizer["RebateMapWith"], "tariff");       //"Rebate is mapped with tariff";
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                return baseViewModel;
            }
            else
            {
                RebateMasterViewModel rebateviewmodel = new RebateMasterViewModel();
                rebateviewmodel = await _rebateMasterRepository.GetRebateMasterId(Id);
                if (rebateviewmodel != null)
                {

                    RebateMaster rebateMaster = new RebateMaster();
                    rebateMaster.RebateMasterId = rebateviewmodel.RebateMasterId;
                    rebateMaster.RebateMasterAltId = rebateviewmodel.RebateMasterAltId;
                    rebateMaster.RebateMasterSysCode = rebateviewmodel.RebateMasterSysCode;
                    rebateMaster.RebateMasterShortDesc = rebateviewmodel.RebateMasterShortDesc;
                    rebateMaster.RebateMasterLongDesc = rebateviewmodel.RebateMasterLongDesc;
                    rebateMaster.RebateType = rebateviewmodel.RebateType;
                    rebateMaster.RebateBasedOn = rebateviewmodel.RebateBasedOn;
                    rebateMaster.RebateValueType = rebateviewmodel.RebateValueType;
                    rebateMaster.RebateCalculationType = rebateviewmodel.RebateCalculationType;
                    rebateMaster.PaymentMethodType = rebateviewmodel.PaymentMethodType;
                    rebateMaster.RebateValue = rebateviewmodel.RebateValue;
                    rebateMaster.Serviceid = rebateviewmodel.Serviceid;
                    rebateMaster.Utilityid = rebateviewmodel.Utilityid;
                    rebateMaster.IsActive = false;
                    rebateMaster.IsDeleted = true;
                    if (rebateviewmodel.RebateMasterId > 0)
                    {
                        rebateMaster.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        rebateMaster.Updatedby = _signedInUserService.CurrentUserName();
                        rebateMaster.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        rebateMaster.Createdby = _signedInUserService.CurrentUserName();
                    }

                    if (rebateviewmodel.RebateSlabDetailViewModel != null && rebateviewmodel.RebateSlabDetailViewModel.Count > 0)
                    {
                        rebateMaster.RebateSlabs = new List<RebateSlab>();
                        foreach (var item_dtl in rebateviewmodel.RebateSlabDetailViewModel)
                        {
                            RebateSlab rebatSlab = new RebateSlab();

                            rebatSlab.RebateSlabId = item_dtl.RebateSlabId;
                            rebatSlab.RebateId = rebateMaster.RebateMasterId;
                            rebatSlab.SlabCode = item_dtl.SlabCode;
                            rebatSlab.SlabName = item_dtl.SlabName;
                            rebatSlab.SlabValue = item_dtl.SlabValue;
                            rebatSlab.SlabFrom = item_dtl.SlabFrom;
                            rebatSlab.SlabUpTo = item_dtl.SlabUpTo;
                            rebatSlab.SlabCalculationType = item_dtl.SlabCalculationType;

                            if (item_dtl.RebateSlabId > 0)
                            {
                                rebatSlab.Updatedby = _signedInUserService.CurrentUserName();
                                rebatSlab.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                rebatSlab.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                rebatSlab.Createdby = _signedInUserService.CurrentUserName();
                            }
                            else
                            {
                                rebatSlab.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                rebatSlab.Createdby = _signedInUserService.CurrentUserName();
                            }
                            rebatSlab.IsDeleted = true;
                            rebatSlab.IsActive = false;
                            rebateMaster.RebateSlabs.Add(rebatSlab);
                        }
                    }

                    if (rebateMaster.RebateMasterId > 0)
                        _rebateMasterRepository.Update(rebateMaster);

                    await _rebateMasterRepository.Save();

                }
            }

            baseViewModel.Data = (int)Id;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<RebateMasterViewModel>> GetRebateByBasedOnId(int basedOnId)
        {
            return await _rebateMasterRepository.GetRebateByBasedOnId(basedOnId);
        }

        public async Task<BaseViewModel> DeleteRebateSlabBySlabID(long RebateSlabId, long RebateMasterId)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            RebateSlabViewModel objRebateSlabClass = new RebateSlabViewModel();

            objRebateSlabClass = await _rebateMasterRepository.GetRebateSlabBySlabId(RebateSlabId, RebateMasterId);

            RebateSlab rebateSlab = new();
            rebateSlab.RebateSlabId = objRebateSlabClass.RebateSlabId;
            rebateSlab.RebateId = objRebateSlabClass.RebateId;
            rebateSlab.SlabCode = objRebateSlabClass.SlabCode;
            rebateSlab.SlabName = objRebateSlabClass.SlabName;
            rebateSlab.SlabFrom = objRebateSlabClass.SlabFrom;
            rebateSlab.SlabUpTo = objRebateSlabClass.SlabUpTo;
            rebateSlab.SlabCalculationType = objRebateSlabClass.SlabCalculationType;
            rebateSlab.SlabValue = objRebateSlabClass.SlabValue;
            rebateSlab.IsActive = false;
            rebateSlab.IsDeleted = true;
            rebateSlab.Createdby = _signedInUserService.CurrentUserName();
            rebateSlab.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            rebateSlab.Updatedby = _signedInUserService.CurrentUserName();

            _rebateSlabRepository.Update(rebateSlab);

            await _rebateSlabRepository.Save();

            baseViewModel.Data = (long)RebateSlabId;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<BaseViewModel> SaveRebate(RebateMasterViewModel rebateViewModel)
        {
            BaseViewModel baseViewModel = new();
            bool isUsedForBilling = false;
            RebateMaster? rebate;
            DateTime now = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

            // Check if RebateMastersyscode already exists in the database
            int iCount = await _rebateMasterRepository.CheckRebateMasterCodeExistance(rebateViewModel.RebateMasterId, rebateViewModel.RebateMasterSysCode);

            if (iCount > 0)
            {
                baseViewModel.Data = default;
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], "Rebate master code");
                return baseViewModel;
            }

            if (rebateViewModel.RebateMasterId > default(long))
            {
                rebate = await _rebateMasterRepository.GetRebateByIdWithSlabs(rebateViewModel.RebateMasterId);
                if (rebate == null)
                {
                    baseViewModel.Data = rebateViewModel.RebateMasterId;
                    baseViewModel.StatusMessage = _localizer["NotFoundFormat", _localizer["Rebate"]];
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }

                isUsedForBilling = await _rebateMasterRepository.IsUsedForBilling(rebateViewModel.RebateMasterId);

                rebate.UpdatedOn = now;
                rebate.Updatedby = _signedInUserService.CurrentUserName();

                _rebateMasterRepository.Update(rebate);
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            }
            else
            {
                rebate = new RebateMaster();

                rebate.CreatedOn = now;
                rebate.Createdby = _signedInUserService.CurrentUserName();
                rebate.IsActive = true;
                rebate.IsDeleted = false;

                _rebateMasterRepository.Add(rebate);
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            }

            rebate.RebateMasterSysCode = rebateViewModel.RebateMasterSysCode;
            rebate.RebateMasterShortDesc = rebateViewModel.RebateMasterShortDesc;
            rebate.RebateMasterLongDesc = rebateViewModel.RebateMasterLongDesc;

            if (!isUsedForBilling)
            {
                rebate.RebateType = rebateViewModel.RebateType;
                rebate.RebateBasedOn = rebateViewModel.RebateBasedOn;
                rebate.RebateValueType = rebateViewModel.RebateValueType;
                rebate.RebateCalculationType = rebateViewModel.RebateCalculationType;
                rebate.PaymentMethodType = rebateViewModel.PaymentMethodType;
                rebate.RebateValue = rebateViewModel.RebateValue;
                rebate.RebateConditionValue = rebateViewModel.RebateConditionValue;
                rebate.Utilityid = rebateViewModel.Utilityid;
                rebate.Serviceid = rebateViewModel.Serviceid;

                if (rebateViewModel.RebateSlabDetailViewModel != null && rebateViewModel.RebateSlabDetailViewModel.Count > 0)
                {
                    if (rebate.RebateSlabs == null)
                    {
                        rebate.RebateSlabs = new List<RebateSlab>();
                    }

                    foreach (RebateSlabViewModel slabVM in rebateViewModel.RebateSlabDetailViewModel)
                    {
                        RebateSlab? slab = null;
                        if (slabVM.RebateSlabId > default(long))
                        {
                            if (rebate.RebateSlabs != null && rebate.RebateSlabs.Count > 0)
                            {
                                slab = rebate.RebateSlabs.FirstOrDefault(s => s.RebateSlabId == slabVM.RebateSlabId);
                            }

                            if (slab == null)
                            {
                                baseViewModel.Data = rebateViewModel.RebateMasterId;
                                baseViewModel.StatusMessage = _localizer["NotFoundFormat", _localizer["RebateSlab"]];
                                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                                return baseViewModel;
                            }

                            slab.UpdatedOn = now;
                            slab.Updatedby = _signedInUserService.CurrentUserName();
                        }
                        else
                        {
                            slab = new RebateSlab();
                            slab.CreatedOn = now;
                            slab.Createdby = _signedInUserService.CurrentUserName();
                            slab.IsActive = true;
                            slab.IsDeleted = false;
                            rebate.RebateSlabs.Add(slab);
                        }

                        slab.RebateId = rebate.RebateMasterId;
                        slab.SlabCode = slabVM.SlabCode;
                        slab.SlabName = slabVM.SlabName;
                        slab.SlabFrom = slabVM.SlabFrom;
                        slab.SlabUpTo = slabVM.SlabUpTo;
                        slab.SlabValue = slabVM.SlabValue;
                        slab.SlabCalculationType = slabVM.SlabCalculationType;
                    }
                }

                if ((rebateViewModel.RebateSlabDetailViewModel == null || rebateViewModel.RebateSlabDetailViewModel.Count == default)
                    && rebate.RebateSlabs != null && rebate.RebateSlabs.Count > default(int))
                {
                    RemoveSlabs(rebate.RebateSlabs.ToList(), now);
                }
                else
                {
                    List<long> slabsInVm = rebateViewModel.RebateSlabDetailViewModel!.Select(s => s.RebateSlabId).ToList();
                    List<RebateSlab>? slabsToRemove = rebate?.RebateSlabs?.Where(s => !slabsInVm.Contains(s.RebateSlabId)).ToList();
                    if (slabsToRemove != null && slabsToRemove.Count > 0)
                    {
                        RemoveSlabs(slabsToRemove, now);
                    }
                }
            }

            await _rebateMasterRepository.Save();
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        private void RemoveSlabs(List<RebateSlab>? slabsToRemove, DateTime now)
        {
            if (slabsToRemove != null && slabsToRemove.Count > default(int))
            {
                foreach (RebateSlab slabToRemove in slabsToRemove)
                {
                    slabToRemove.IsActive = false;
                    slabToRemove.IsDeleted = true;
                    slabToRemove.UpdatedOn = now;
                    slabToRemove.Updatedby = _signedInUserService.CurrentUserName();
                }
            }
        }
    }
}
