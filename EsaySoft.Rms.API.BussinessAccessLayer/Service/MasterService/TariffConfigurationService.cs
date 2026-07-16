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
using System.Transactions;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class TariffConfigurationService : ITariffConfigurationService
    {
        private ITariffConfigurationRepository _tariffConfigurationRepository;
        private ITariffArchivalRepository _tariffArchivalRepository;
        private ITariffCategoryTariffComponentRepository _tariffcategorytariffcomponentRepository;
        private IRateslabDetailRepository _rateslabDetailRepository;
        private ITariffComponentCategoryRateSlabRepository _tariffcomponentCategoryRateSlab;
        private IPaymentprecedenceRepository _paymentprecedenceRepository;
        private ITODSetupDetailRepository _todmeterConfigurationDetailsRepository;
        private IRebateTariffMappingRepository _rebateTariffMappingRepository;
        private ISignedInUserService _signedInUserService;
        private IRebateTariffPlanMappingRepository _rebateTariffPlanMappingRepository;
        private ITariffPlanWiseMinPayAmountRepository _tariffPlanWiseMinPayAmountRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private IPaymentprecedenceRepository _paymentPrecedenceRepository;

        public TariffConfigurationService(ITariffConfigurationRepository tariffConfigurationRepository,
                                           ITariffArchivalRepository tariffArchivalRepository,
                                           ITariffCategoryTariffComponentRepository tariffcategorytariffcomponentRepository,
                                           IRateslabDetailRepository rateslabDetailRepository,
                                           ITariffComponentCategoryRateSlabRepository tariffcomponentCategoryRateSlab,
                                           IPaymentprecedenceRepository paymentprecedenceRepository,
                                           ITODSetupDetailRepository todmeterConfigurationDetailsRepository,
                                           IRebateTariffMappingRepository rebateTariffMappingRepository,
                                           ISignedInUserService signedInUserService,
                                           IRebateTariffPlanMappingRepository rebateTariffPlanMappingRepository,
                                           ITariffPlanWiseMinPayAmountRepository tariffPlanWiseMinPayAmountRepository,
                                           IStringLocalizer<SharedResource> localizer,
                                           IPaymentprecedenceRepository paymentprecedenceRepository1)
        {
            _tariffConfigurationRepository = tariffConfigurationRepository;
            _tariffArchivalRepository = tariffArchivalRepository;
            _tariffcategorytariffcomponentRepository = tariffcategorytariffcomponentRepository;
            _rateslabDetailRepository = rateslabDetailRepository;
            _tariffcomponentCategoryRateSlab = tariffcomponentCategoryRateSlab;
            _tariffcomponentCategoryRateSlab = tariffcomponentCategoryRateSlab;
            _paymentprecedenceRepository = paymentprecedenceRepository;
            _todmeterConfigurationDetailsRepository = todmeterConfigurationDetailsRepository;
            _rebateTariffMappingRepository = rebateTariffMappingRepository;
            _signedInUserService = signedInUserService;
            _rebateTariffPlanMappingRepository = rebateTariffPlanMappingRepository;
            _tariffPlanWiseMinPayAmountRepository = tariffPlanWiseMinPayAmountRepository;
            _localizer = localizer;
            _paymentPrecedenceRepository = paymentprecedenceRepository1;
        }

        #region Previous Implementation Code
        public async Task<BaseViewModel> SaveOldTariffConfiguration(TariffConfigurationOldViewModel tariffConfigurationViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            Tariffarchival tariffarchival = new Tariffarchival();

            tariffarchival.IsActive = true;
            tariffarchival.Startdate = DateTime.SpecifyKind(Convert.ToDateTime(tariffConfigurationViewModel.Startdate), DateTimeKind.Utc); //tariffConfigurationViewModel.TariffConfigStartDate;
            tariffarchival.Enddate = DateTime.SpecifyKind(Convert.ToDateTime(tariffConfigurationViewModel.Enddate), DateTimeKind.Utc); //.TariffConfigStartDate.AddYears(50);
            tariffarchival.Serviceid = tariffConfigurationViewModel.Serviceid;
            if (tariffConfigurationViewModel.TariffArchivalId != null && tariffConfigurationViewModel.TariffArchivalId > 0)
            {
                tariffarchival.Tariffarchivalid = (int)tariffConfigurationViewModel.TariffArchivalId;
                tariffarchival.Tariffararchivalaltid = (Guid)tariffConfigurationViewModel.TariffArarchivalaltId;
                _tariffArchivalRepository.Update(tariffarchival);
            }
            else
            {
                tariffarchival.Tariffararchivalaltid = Guid.NewGuid();
                _tariffArchivalRepository.Add(tariffarchival);
            }

            await _tariffArchivalRepository.Save();

            if (tariffConfigurationViewModel.IsMinimumPaidAmountApplicable == true)
            {
                if (tariffConfigurationViewModel.TariffPlanWiseMinPayAmountId > 0)
                {
                    var _tariffPlanWiseMinPayAmount = await _tariffPlanWiseMinPayAmountRepository.GetTariffPlanWiseMinPayAmountById((long)tariffConfigurationViewModel.TariffPlanWiseMinPayAmountId);
                    if (_tariffPlanWiseMinPayAmount != null)
                    {
                        _tariffPlanWiseMinPayAmount.CalculationType = (int)tariffConfigurationViewModel.CalculationType;
                        _tariffPlanWiseMinPayAmount.Amount = (decimal)tariffConfigurationViewModel.MinimumAmount;
                        _tariffPlanWiseMinPayAmount.IsActive = true;
                        _tariffPlanWiseMinPayAmount.Updatedby = _signedInUserService.CurrentUserName();
                        _tariffPlanWiseMinPayAmount.UpdatedOn = DateTime.UtcNow;
                        _tariffPlanWiseMinPayAmountRepository.Update(_tariffPlanWiseMinPayAmount);
                    }
                }
                else
                {
                    TariffPlanWiseMinPayAmount tariffPlanWiseMinPayAmount = new TariffPlanWiseMinPayAmount();
                    tariffPlanWiseMinPayAmount.TariffCategoryId = tariffConfigurationViewModel.Tariffcategoryid;
                    tariffPlanWiseMinPayAmount.CalculationType = (int)tariffConfigurationViewModel.CalculationType;
                    tariffPlanWiseMinPayAmount.Amount = (decimal)tariffConfigurationViewModel.MinimumAmount;
                    tariffPlanWiseMinPayAmount.IsActive = true;
                    tariffPlanWiseMinPayAmount.Createdby = _signedInUserService.CurrentUserName();
                    tariffPlanWiseMinPayAmount.CreatedOn = DateTime.UtcNow;
                    _tariffPlanWiseMinPayAmountRepository.Add(tariffPlanWiseMinPayAmount);
                }
                await _tariffPlanWiseMinPayAmountRepository.Save();
            }

            if (tariffConfigurationViewModel.lstTariffConfigComponents != null && tariffConfigurationViewModel.lstTariffConfigComponents.Count > 0)
            {
                int i = 0;
                var _paymentPrecedences = await _paymentprecedenceRepository.GetPaymentprecedences(tariffConfigurationViewModel.Tariffcategoryid);

                foreach (var item in tariffConfigurationViewModel.lstTariffConfigComponents)
                {
                    if (item.Id > 0)
                    {
                        var _data = await _tariffcategorytariffcomponentRepository.GetById(item.Id);
                        _data.Tariffcategoryid = tariffConfigurationViewModel.Tariffcategoryid;
                        _data.Tariffcomponentid = item.Tariffcomponentid;
                        _data.Serviceid = item.Serviceid;
                        _data.UpdatedOn = DateTime.SpecifyKind(Convert.ToDateTime(item.Createddate), DateTimeKind.Utc);
                        _data.IsRebateApplicable = item.IsRebateApplicable;
                        _tariffcategorytariffcomponentRepository.Update(_data);
                    }
                    else
                    {
                        Tariffcategorytariffcomponent tariffcategorytariffcomponent = new Tariffcategorytariffcomponent();
                        tariffcategorytariffcomponent.Tariffcategoryid = tariffConfigurationViewModel.Tariffcategoryid;
                        tariffcategorytariffcomponent.Tariffcomponentid = item.Tariffcomponentid;
                        tariffcategorytariffcomponent.Serviceid = item.Serviceid;
                        tariffcategorytariffcomponent.IsRebateApplicable = item.IsRebateApplicable;
                        _tariffcategorytariffcomponentRepository.Add(tariffcategorytariffcomponent);
                    }
                    await _tariffcategorytariffcomponentRepository.Save();

                    Tariffcomponentcategoryrateslab tariffcomponentcategoryslab = new Tariffcomponentcategoryrateslab();
                    tariffcomponentcategoryslab.Tariffcategoryid = tariffConfigurationViewModel.Tariffcategoryid;
                    tariffcomponentcategoryslab.Tariffcomponentid = item.Tariffcomponentid;
                    if (item.RateSlab != null)
                        tariffcomponentcategoryslab.Rateslabid = item.RateSlab.Rateslabid;
                    if (item.TriffcomponentcategoryrateslabId > 0)
                    {
                        tariffcomponentcategoryslab.Tariffcomponentcategoryrateslabid = item.TriffcomponentcategoryrateslabId;
                        tariffcomponentcategoryslab.Createdby = _signedInUserService.CurrentUserName();
                        tariffcomponentcategoryslab.CreatedOn = DateTime.SpecifyKind(Convert.ToDateTime(item.Createddate), DateTimeKind.Utc);
                        _tariffcomponentCategoryRateSlab.Update(tariffcomponentcategoryslab);
                    }
                    else
                    {
                        _tariffcomponentCategoryRateSlab.Add(tariffcomponentcategoryslab);
                    }
                    await _tariffcomponentCategoryRateSlab.Save();

                    var _paymentPrecendence = _paymentPrecedences.Where(s => s.Tariffcomponentid == item.Tariffcomponentid).FirstOrDefault();
                    if (_paymentPrecendence != null && _paymentPrecendence.Paymentprecedenceid > 0)
                        item.PaymentPrecedenceId = _paymentPrecendence.Paymentprecedenceid;

                    if (item.PaymentPrecedenceId == 0)
                    {
                        Paymentprecedence paymentprecedence = new Paymentprecedence();
                        paymentprecedence.Tariffcategoryid = tariffConfigurationViewModel.Tariffcategoryid;
                        paymentprecedence.Tariffcomponentid = item.Tariffcomponentid;
                        i++;
                        paymentprecedence.Precedenceno = i;
                        _paymentprecedenceRepository.Add(paymentprecedence);
                    }
                    await _paymentprecedenceRepository.Save();

                    if (item.RateSlab != null && item.RateSlab.RateSlabDetailViewModels != null && item.RateSlab.RateSlabDetailViewModels.Count > 0)
                    {
                        foreach (var item_rate in item.RateSlab.RateSlabDetailViewModels)
                        {
                            Rateslabdetail rateslabdetail = new Rateslabdetail();

                            rateslabdetail.RateSlabId = item.RateSlab.Rateslabid;
                            rateslabdetail.MinUnit = (decimal)item_rate.Minunit;
                            rateslabdetail.MaxUnit = (decimal)item_rate.Maxunit;
                            rateslabdetail.IsActive = true;
                            rateslabdetail.StartDate = DateTime.SpecifyKind(Convert.ToDateTime(item_rate.Startdate), DateTimeKind.Utc);
                            rateslabdetail.EndDate = DateTime.SpecifyKind(Convert.ToDateTime(item_rate.Enddate), DateTimeKind.Utc);
                            rateslabdetail.PercentComponentid = item_rate.PercentComponentId > 0 ? item_rate.PercentComponentId : null;
                            rateslabdetail.CalculationBasis = item_rate.CalculationBasis;
                            rateslabdetail.ComponentId = item.Tariffcomponentid;
                            //  rateslabdetail.Unittype = item_rate.Unittype;
                            if (item.RateSlab.Rateslabtype == "PX")
                            {
                                rateslabdetail.UnitPercentage = item_rate.Unitpercentage;
                            }
                            else
                            {
                                rateslabdetail.UnitPrice = (decimal)item_rate.Unitprice;
                            }

                            if (item.RateSlab.Rateslabtype == "FA")
                            {
                                if (item_rate.Validationapply == true)
                                {
                                    rateslabdetail.ValidationApplied = item_rate.Validationapply;
                                    rateslabdetail.ValidationRule = item_rate.Validationrule;
                                    rateslabdetail.ValidationValue = item_rate.Validationvalue;
                                }
                                else
                                {
                                    rateslabdetail.ValidationApplied = item_rate.Validationapply;
                                }
                            }
                            if (item_rate.Rateslabdetailid > 0)
                            {
                                rateslabdetail.Id = item_rate.Rateslabdetailid;
                                rateslabdetail.Createdby = item_rate.Createdby;
                                rateslabdetail.CreatedOn = DateTime.SpecifyKind(Convert.ToDateTime(item_rate.Createddate), DateTimeKind.Utc);
                                _rateslabDetailRepository.Update(rateslabdetail);
                            }
                            else
                            {
                                _rateslabDetailRepository.Add(rateslabdetail);
                            }
                            await _rateslabDetailRepository.Save();
                        }
                    }

                    if (item.IsRebateApplicable == true)
                    {
                        if (item.RebateTariffMappingId > 0)
                        {
                            var _rebateInfo = await _rebateTariffMappingRepository.GetById((long)item.RebateTariffMappingId);
                            if (_rebateInfo != null)
                            {
                                _rebateInfo.RebateId = (int)item.RebateId;
                                _rebateInfo.TariffComponentId = item.Tariffcomponentid;
                                _rebateInfo.TariffCategoryId = tariffConfigurationViewModel.Tariffcategoryid;
                                _rebateInfo.RebateStartMonthId = (int)item.RebateStartMonthId;
                                _rebateInfo.RebateEndMonthId = item.RebateEndMonthId;
                                _rebateInfo.IsActive = true;
                                _rebateInfo.Updatedby = _signedInUserService.CurrentUserName();
                                _rebateInfo.UpdatedOn = DateTime.UtcNow;

                                _rebateTariffMappingRepository.Update(_rebateInfo);
                            }
                        }
                        else
                        {
                            RebateTariffMapping rebateTariffMapping = new RebateTariffMapping();
                            rebateTariffMapping.RebateId = (int)item.RebateId;
                            rebateTariffMapping.TariffComponentId = item.Tariffcomponentid;
                            rebateTariffMapping.TariffCategoryId = tariffConfigurationViewModel.Tariffcategoryid;
                            rebateTariffMapping.RebateStartMonthId = (int)item.RebateStartMonthId;
                            rebateTariffMapping.RebateEndMonthId = item.RebateEndMonthId;
                            rebateTariffMapping.IsActive = true;
                            rebateTariffMapping.Createdby = _signedInUserService.CurrentUserName();
                            rebateTariffMapping.CreatedOn = DateTime.UtcNow;
                            _rebateTariffMappingRepository.Add(rebateTariffMapping);
                        }
                        await _rebateTariffMappingRepository.Save();
                    }
                }
            }

            if (tariffConfigurationViewModel.lstRebateTariffPlans != null && tariffConfigurationViewModel.lstRebateTariffPlans.Any())
            {
                bool isDuplicate = tariffConfigurationViewModel.lstRebateTariffPlans
                    .GroupBy(x => (x.RebateId, x.RebateStartMonthId, x.RebateEndMonthId, x.RebateStartYearId, x.RebateEndYearId))
                    .Any(g => g.Count() > 1);

                if (isDuplicate)
                {
                    baseViewModel.Data = 0;
                    baseViewModel.StatusMessage = _localizer["AlreadyExistsFormat", _localizer["Rebate"]];
                    baseViewModel.StatusCode = HttpStatusCode.Conflict.ToString();
                    return baseViewModel;
                }

                int i = 1;
                foreach (var _rabateMapping in tariffConfigurationViewModel.lstRebateTariffPlans)
                {
                    if (_rabateMapping.IsRebateApplicable == true)
                    {
                        var _existingData = await _rebateTariffPlanMappingRepository.GetRebateTariffPlanMappingByTariffPlanId(tariffConfigurationViewModel.Tariffcategoryid);
                        if (_existingData != null && _existingData.Any())
                        {
                            var _data = _existingData.Where(s => s.RebateId == _rabateMapping.RebateId).FirstOrDefault();
                            if (_data != null && _data.RebateTariffPlanMappingId > 0)
                                _rabateMapping.RebateTariffPlanMappingId = _data.RebateTariffPlanMappingId;
                        }
                        if (_rabateMapping.RebateTariffPlanMappingId > 0)
                        {
                            var _rebateInfo = await _rebateTariffPlanMappingRepository.GetById((int)_rabateMapping.RebateTariffPlanMappingId);
                            if (_rebateInfo != null)
                            {
                                _rebateInfo.RebateId = (int)_rabateMapping.RebateId;
                                _rebateInfo.TariffCategoryId = tariffConfigurationViewModel.Tariffcategoryid;
                                _rebateInfo.RebateStartMonthId = (int)_rabateMapping.RebateStartMonthId;
                                _rebateInfo.RebateEndMonthId = _rabateMapping.RebateEndMonthId;
                                _rebateInfo.IsActive = true;
                                _rebateInfo.Createdby = _rebateInfo.Createdby;
                                _rebateInfo.CreatedOn = _rebateInfo.CreatedOn;
                                _rebateInfo.Updatedby = _signedInUserService.CurrentUserName();
                                _rebateInfo.UpdatedOn = DateTime.UtcNow;

                                _rebateTariffPlanMappingRepository.Update(_rebateInfo);
                            }
                        }
                        else
                        {
                            RebateTariffPlanMapping rebateTariffPlanMapping = new RebateTariffPlanMapping();
                            rebateTariffPlanMapping.RebateId = (int)_rabateMapping.RebateId;
                            rebateTariffPlanMapping.TariffCategoryId = tariffConfigurationViewModel.Tariffcategoryid;
                            rebateTariffPlanMapping.RebateStartMonthId = (int)_rabateMapping.RebateStartMonthId;
                            rebateTariffPlanMapping.RebateEndMonthId = _rabateMapping.RebateEndMonthId;
                            rebateTariffPlanMapping.IsActive = true;
                            rebateTariffPlanMapping.Createdby = _signedInUserService.CurrentUserName();
                            rebateTariffPlanMapping.CreatedOn = DateTime.UtcNow;
                            _rebateTariffPlanMappingRepository.Add(rebateTariffPlanMapping);
                        }
                        await _rebateTariffPlanMappingRepository.Save();
                    }
                }

                var _ids = tariffConfigurationViewModel.lstRebateTariffPlans.Where(s => s.RebateTariffPlanMappingId > 0).Select(s => s.RebateTariffPlanMappingId).ToList();

                var _existingRabateData = await _rebateTariffPlanMappingRepository.GetRebateTariffPlanMappingByTariffPlanId(tariffConfigurationViewModel.Tariffcategoryid);

                if (_existingRabateData != null && _existingRabateData.Any())
                {
                    var _data = _existingRabateData.Where(s => !_ids.Contains(s.RebateTariffPlanMappingId)).ToList();
                    if (_data != null && _data.Any())
                    {
                        foreach (var item in _data)
                        {
                            var _rebateInfo = await _rebateTariffPlanMappingRepository.GetById((int)item.RebateTariffPlanMappingId);
                            if (_rebateInfo != null)
                            {
                                _rebateInfo.IsActive = false;
                                _rebateInfo.IsDeleted = true;
                                _rebateInfo.Updatedby = _signedInUserService.CurrentUserName();
                                _rebateInfo.UpdatedOn = DateTime.UtcNow;
                                _rebateTariffPlanMappingRepository.Update(_rebateInfo);
                            }
                        }
                        await _rebateTariffPlanMappingRepository.Save();
                    }
                }
            }

            baseViewModel.Data = 0;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<TariffConfigurationOldViewModel> GetOldTariffConfigurationById(int tariffCat)
        {
            return await _tariffConfigurationRepository.GetTariffConfigurationById(tariffCat);
        }

        #endregion

        #region Tariff Configuration Related Methods
        /// <summary>
        /// Method for getting all tariff configurations with pagination, sorting and filtering
        /// </summary>
        /// <param name="paramObj"></param>
        /// <returns></returns>
        public async Task<(List<TariffConfigurationListViewModel>, int totalCount)> GetAllTariffConfigurations(BaseSearchShortParams paramObj)
        {
            return await _tariffConfigurationRepository.GetAllTariffConfigurations(paramObj);
        }

        /// <summary>
        /// Method for getting tariff category component list
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        public async Task<List<TariffConfigurationComponentViewModel>> GetTariffCategoryComponentList(int tariffCategoryId)
        {
            return await _tariffConfigurationRepository.GetTariffCategoryComponentList(tariffCategoryId);
        }

        /// <summary>
        /// Method for getting pending tariff component list for a tariff category
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        public async Task<List<TariffConfigurationComponentViewModel>> GetPendingTariffComponentList(int tariffCategoryId)
        {
            return await _tariffConfigurationRepository.GetPendingTariffComponentList(tariffCategoryId);
        }

        /// <summary>
        /// Method for getting tariff configuration info by id (for edit scenario)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<TariffConfigurationViewModel> GetTariffConfigurationInfoById(long id)
        {
            return await _tariffConfigurationRepository.GetTariffConfigurationInfoById(id);
        }

        /// <summary>
        /// Method for saving tariff configuration (both new and update)
        /// </summary>
        /// <param name="tariffConfigurationViewModel"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveTariffConfiguration(TariffConfigurationViewModel tariffConfigurationViewModel)
        {
            var baseViewModel = new BaseViewModel();

            var _existingData = await _tariffcategorytariffcomponentRepository.GetById(tariffConfigurationViewModel.Id);
            var tariffWiseRebates = GetRebateTariffPlanMappings(tariffConfigurationViewModel, _existingData);
            var model = GetTariffcategorytariffcomponent(tariffConfigurationViewModel, _existingData);

            using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            { 
                if (model.Id > 0)
                    _tariffcategorytariffcomponentRepository.Update(model);
                else
                    _tariffcategorytariffcomponentRepository.Add(model);
                await _tariffcategorytariffcomponentRepository.Save();
                baseViewModel.Data = model.Id;

                if (tariffWiseRebates.Where(s => s.RebateTariffPlanMappingId > 0).ToList().Any())
                    _rebateTariffPlanMappingRepository.UpdateRange(tariffWiseRebates.Where(s => s.RebateTariffPlanMappingId > 0).ToList());
                else
                    _rebateTariffPlanMappingRepository.AddRange(tariffWiseRebates.Where(s => s.RebateTariffPlanMappingId == 0).ToList());
                await _rebateTariffPlanMappingRepository.Save();

                transactionScope.Complete();
                
            }

            if (model.Id > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();

            return baseViewModel;
        }
        #endregion

        #region Payment Sequence Related Methods
        /// <summary>
        /// Method for getting payment sequence by category id
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        public async Task<List<PaymentPrecedenceViewModel>> GetPaymentSequenceByCategoryId(int tariffCategoryId)
        {
            return await _paymentPrecedenceRepository.GetPaymentSequenceByCategoryId(tariffCategoryId);
        }

        /// <summary>
        /// Method for saving payment precedence
        /// </summary>
        /// <param name="paymentPrecedenceViewModels"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SavePaymentPrecedence(List<PaymentPrecedenceViewModel> paymentPrecedenceViewModels)
        {
            var baseViewModel = new BaseViewModel();
            if (paymentPrecedenceViewModels != null && paymentPrecedenceViewModels.Count > 0)
            {
                foreach (var item in paymentPrecedenceViewModels)
                {
                    var _data = await _paymentPrecedenceRepository.GetById(item.PaymentPrecedenceid);
                    if (_data != null)
                    {
                        _data.Precedenceno = item.PrecedenceOrder;
                        _paymentPrecedenceRepository.Update(_data);
                    }
                }
                await _paymentPrecedenceRepository.Save();
            }
            baseViewModel.Data = 0;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        #endregion

        #region Private methods 
        /// <summary>
        /// Method for Generate Tariff Configuration Models
        /// </summary>
        /// <param name="tariffConfigurationViewModel"></param>
        /// <param name="exisingData"></param>
        /// <returns></returns>
        private Tariffcategorytariffcomponent GetTariffcategorytariffcomponent(TariffConfigurationViewModel tariffConfigurationViewModel, Tariffcategorytariffcomponent? exisingData)
        {
            var model = new Tariffcategorytariffcomponent()
            {
                Id = tariffConfigurationViewModel.Id,
                Tariffcategoryid = tariffConfigurationViewModel.TariffCategoryId,
                Tariffcomponentid = tariffConfigurationViewModel.TariffComponentId,
                Serviceid = _signedInUserService.CurrentServiceId(),
                IsRebateApplicable = tariffConfigurationViewModel.IsRebateApplicable,
                IsActive = true,
                Createdby = tariffConfigurationViewModel.Id > 0 ? exisingData.Createdby : _signedInUserService.CurrentUserName(),
                CreatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.SpecifyKind(Convert.ToDateTime(exisingData.CreatedOn), DateTimeKind.Utc) : DateTime.UtcNow,
                Updatedby = tariffConfigurationViewModel.Id > 0 ? _signedInUserService.CurrentUserName() : null,
                UpdatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.UtcNow : null
            };

            var rateSlab = new Tariffcomponentcategoryrateslab()
            {
                Tariffcomponentcategoryrateslabid = tariffConfigurationViewModel.TariffComponentCategoryRateSlabId,
                Tariffcategoryid = tariffConfigurationViewModel.TariffCategoryId,
                Tariffcomponentid = tariffConfigurationViewModel.TariffComponentId,
                Rateslabid = tariffConfigurationViewModel.RateSlabId,
                TariffCategoryTariffComponentId = tariffConfigurationViewModel.Id,
                IsActive = true,
                Rateslabdetails = new List<Rateslabdetail>(),
                Createdby = tariffConfigurationViewModel.Id > 0 ? exisingData.Createdby : _signedInUserService.CurrentUserName(),
                CreatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.SpecifyKind(Convert.ToDateTime(exisingData.CreatedOn), DateTimeKind.Utc) : DateTime.UtcNow,
                Updatedby = tariffConfigurationViewModel.Id > 0 ? _signedInUserService.CurrentUserName() : null,
                UpdatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.UtcNow : null
            };

            var incomingRateSlabDetailIds = new List<long>();

            if (tariffConfigurationViewModel.SlabData != null && tariffConfigurationViewModel.SlabData.Count > 0)
            {
                foreach (var item in tariffConfigurationViewModel.SlabData)
                {
                    if (item.RateSlabDetail != null && item.RateSlabDetail.Any())
                    {
                        foreach (var rateItem in item.RateSlabDetail)
                        {
                            if (rateItem.Id > 0)
                            {
                                incomingRateSlabDetailIds.Add(rateItem.Id);
                            }

                            rateSlab.Rateslabdetails.Add(new Rateslabdetail()
                            {
                                Id = rateItem.Id,
                                RateSlabId = item.RateSlabId,
                                TariffComponentCategoryRateSlabId = rateSlab.Tariffcomponentcategoryrateslabid,
                                MinUnit = (decimal)rateItem.MinUnit,
                                MaxUnit = (decimal)rateItem.MaxUnit,
                                UnitPrice = (decimal)(tariffConfigurationViewModel.RateSlabType != "PX" ? rateItem.UnitPrice : 0),
                                UnitPercentage = (decimal)(tariffConfigurationViewModel.RateSlabType == "PX" ? rateItem.UnitPrice : 0),
                                CalculationBasis = item.CalculationBasis,
                                ComponentId = item.ComponentId,
                                PercentComponentid = item.PercentComponentid,
                                ValidationApplied = item.ValidationApplied,
                                ValidationRule = item.ValidationRule,
                                ValidationValue = item.ValidationValue,
                                UOMTypeId = rateItem.UOMTypeId,
                                StartDate = DateTime.SpecifyKind(Convert.ToDateTime(item.StartDate), DateTimeKind.Utc),
                                EndDate = DateTime.SpecifyKind(Convert.ToDateTime(item.EndDate), DateTimeKind.Utc),
                                IsActive = true,
                                Createdby = tariffConfigurationViewModel.Id > 0 ? exisingData.Createdby : _signedInUserService.CurrentUserName(),
                                CreatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.SpecifyKind(Convert.ToDateTime(exisingData.CreatedOn), DateTimeKind.Utc) : DateTime.UtcNow,
                                Updatedby = tariffConfigurationViewModel.Id > 0 ? _signedInUserService.CurrentUserName() : null,
                                UpdatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.UtcNow : null
                            });
                        }
                    }
                }
            }

            if (tariffConfigurationViewModel.Id > 0 && exisingData?.Tariffcomponentcategoryrateslabs != null)
            {
                foreach (var existingSlab in exisingData.Tariffcomponentcategoryrateslabs)
                {
                    if (existingSlab.Rateslabdetails != null && existingSlab.Rateslabdetails.Any())
                    {
                        var detailsToRemove = existingSlab.Rateslabdetails
                            .Where(x => x.Id > 0 && !incomingRateSlabDetailIds.Contains(x.Id))
                            .ToList();

                        foreach (var detailToRemove in detailsToRemove)
                        {
                            rateSlab.Rateslabdetails.Add(new Rateslabdetail()
                            {
                                Id = detailToRemove.Id,
                                RateSlabId = detailToRemove.RateSlabId,
                                TariffComponentCategoryRateSlabId = detailToRemove.TariffComponentCategoryRateSlabId,
                                MinUnit = detailToRemove.MinUnit,
                                MaxUnit = detailToRemove.MaxUnit,
                                UnitPrice = detailToRemove.UnitPrice,
                                UnitPercentage = detailToRemove.UnitPercentage,
                                CalculationBasis = detailToRemove.CalculationBasis,
                                ComponentId = detailToRemove.ComponentId,
                                PercentComponentid = detailToRemove.PercentComponentid,
                                ValidationApplied = detailToRemove.ValidationApplied,
                                ValidationRule = detailToRemove.ValidationRule,
                                ValidationValue = detailToRemove.ValidationValue,
                                UOMTypeId = detailToRemove.UOMTypeId,
                                StartDate = detailToRemove.StartDate,
                                EndDate = detailToRemove.EndDate,
                                IsActive = false,
                                IsDeleted = true,
                                Createdby = detailToRemove.Createdby,
                                CreatedOn = detailToRemove.CreatedOn,
                                Updatedby = _signedInUserService.CurrentUserName(),
                                UpdatedOn = DateTime.UtcNow
                            });
                        }
                    }
                }
            }

            model.Tariffcomponentcategoryrateslabs = new List<Tariffcomponentcategoryrateslab>() { rateSlab };

            var paymentPrecedence = new Paymentprecedence()
            {
                Paymentprecedenceid = tariffConfigurationViewModel.PaymentPrecedenceId,
                Tariffcategoryid = tariffConfigurationViewModel.TariffCategoryId,
                Tariffcomponentid = tariffConfigurationViewModel.TariffComponentId,
                Precedenceno = tariffConfigurationViewModel.PrecedenceNo == 0 ? 1 : tariffConfigurationViewModel.PrecedenceNo,
                IsActive = true,
                Createdby = tariffConfigurationViewModel.Id > 0 ? exisingData.Createdby : _signedInUserService.CurrentUserName(),
                CreatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.SpecifyKind(Convert.ToDateTime(exisingData.CreatedOn), DateTimeKind.Utc) : DateTime.UtcNow,
                Updatedby = tariffConfigurationViewModel.Id > 0 ? _signedInUserService.CurrentUserName() : null,
                UpdatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.UtcNow : null
            };
            model.Paymentprecedences = new List<Paymentprecedence>() { paymentPrecedence };

            if (tariffConfigurationViewModel.TariffComponentRebateData != null && tariffConfigurationViewModel.TariffComponentRebateData.Any())
            {
                model.RebateTariffMappings = new List<RebateTariffMapping>();
                foreach (var rebate in tariffConfigurationViewModel.TariffComponentRebateData)
                {
                    if (rebate.RebateId > 0 && rebate.RebateStartMonthId>0 && rebate.RebateEndMonthId>0)
                    {
                        model.RebateTariffMappings.Add(new RebateTariffMapping()
                        {
                            RebateTariffMappingId = rebate.RebateTariffMappingId,
                            RebateId = rebate.RebateId,
                            TariffCategoryTariffComponentId = tariffConfigurationViewModel.Id,
                            TariffCategoryId = tariffConfigurationViewModel.TariffCategoryId,
                            TariffComponentId = tariffConfigurationViewModel.TariffComponentId,
                            RebateStartMonthId = rebate.RebateStartMonthId,
                            RebateEndMonthId = rebate.RebateEndMonthId,
                            IsActive = true,
                            Createdby = tariffConfigurationViewModel.Id > 0 ? exisingData.Createdby : _signedInUserService.CurrentUserName(),
                            CreatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.SpecifyKind(Convert.ToDateTime(exisingData.CreatedOn), DateTimeKind.Utc) : DateTime.UtcNow,
                            Updatedby = tariffConfigurationViewModel.Id > 0 ? _signedInUserService.CurrentUserName() : null,
                            UpdatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.UtcNow : null
                        });
                    }
                }
            }
            return model;
        }

        /// <summary>
        /// Methods for Generate Tariff Wise Rebate Mapping
        /// </summary>
        /// <param name="tariffConfigurationViewModel"></param>
        /// <param name="exisingData"></param>
        /// <returns></returns>
        private List<RebateTariffPlanMapping> GetRebateTariffPlanMappings(TariffConfigurationViewModel tariffConfigurationViewModel, Tariffcategorytariffcomponent? exisingData)
        {
            var tariffWiseRebates = new List<RebateTariffPlanMapping>();
            if (tariffConfigurationViewModel.TariffRebateData != null && tariffConfigurationViewModel.TariffRebateData.Any())
            {
                foreach (var rebate in tariffConfigurationViewModel.TariffRebateData)
                {
                    if (rebate.RebateId > 0 && rebate.RebateStartMonthId > 0 && rebate.RebateEndMonthId > 0)
                    {
                        tariffWiseRebates.Add(new RebateTariffPlanMapping()
                        {
                            RebateTariffPlanMappingId = rebate.RebateTariffPlanMappingId,
                            RebateId = rebate.RebateId,
                            TariffCategoryId = tariffConfigurationViewModel.TariffCategoryId,
                            RebateStartMonthId = rebate.RebateStartMonthId,
                            RebateEndMonthId = rebate.RebateEndMonthId,
                            IsActive = true,
                            Createdby = tariffConfigurationViewModel.Id > 0 ? exisingData.Createdby : _signedInUserService.CurrentUserName(),
                            CreatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.SpecifyKind(Convert.ToDateTime(exisingData.CreatedOn), DateTimeKind.Utc) : DateTime.UtcNow,
                            Updatedby = tariffConfigurationViewModel.Id > 0 ? _signedInUserService.CurrentUserName() : null,
                            UpdatedOn = tariffConfigurationViewModel.Id > 0 ? DateTime.UtcNow : null
                        });
                    }
                }
            }
            return tariffWiseRebates;
        }
        #endregion

    }
}