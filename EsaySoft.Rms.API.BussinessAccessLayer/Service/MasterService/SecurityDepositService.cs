using AutoMapper;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class SecurityDepositService : ISecurityDepositService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly ISecurityDepositRepository _securityDepositRepository;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public SecurityDepositService(ISignedInUserService signedInUserService, ISecurityDepositRepository securityDepositRepository, IMapper mapper, IStringLocalizer<SharedResource> localizer)
        {
            _signedInUserService = signedInUserService;
            _securityDepositRepository = securityDepositRepository;
            _mapper = mapper;
            _localizer = localizer;
        }

        /// <summary>
        /// Method for Delete Security Deposit by Id
        /// </summary>
        /// <param name="securityDepositId"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> DeleteSecurityDeposit(int securityDepositId)
        {
            BaseViewModel baseViewModel = new();
            var securityDeposit = await _securityDepositRepository.GetById(securityDepositId);
            if (securityDeposit == null)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.NotFound.ToString();
                return baseViewModel;
            }
            securityDeposit.IsActive = false;
            securityDeposit.IsDeleted = true;
            securityDeposit.Updatedby = _signedInUserService.CurrentUserName();
            securityDeposit.UpdatedOn = DateTime.UtcNow;
            _securityDepositRepository.Update(securityDeposit);
            await _securityDepositRepository.Save();
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        /// <summary>
        /// Method for Return Security Deposit by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<SecurityDepositViewModel> GetSecurityDepositById(int id)
        {
            return await _securityDepositRepository.GetSecurityDepositById(id);
        }

        /// <summary>
        /// Method for Return Sercurity Deposit Lists
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<SecurityDepositViewModel>, int)> GetSecurityDeposits(BaseSearchShortParams searchParams)
        {
            searchParams.OrderByColumn = "fromDate";
            searchParams.OrderBy = false;
            return await _securityDepositRepository.GetSecurityDeposits(searchParams);
        }

        /// <summary>
        /// Save Security Deposit Info
        /// </summary>
        /// <param name="securityDepositViewModel"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveSecurityDeposit(SecurityDepositViewModel securityDepositViewModel)
        {
            BaseViewModel baseViewModel = await ValidateSecurityDeposit(securityDepositViewModel);
            if (string.IsNullOrEmpty(baseViewModel.StatusMessage) == false)
            {
                return baseViewModel;
            }
            #region Prepare Save Model
            var model = new SecurityDeposit()
            {
                Id = securityDepositViewModel.Id,
                TariffId = securityDepositViewModel.TariffId,
                SupplyTypeId = securityDepositViewModel.SupplyTypeId,
                FromLoad = securityDepositViewModel.FromLoad,
                ToLoad = securityDepositViewModel.ToLoad,
                FromDate = DateTime.SpecifyKind(securityDepositViewModel.FromDate, DateTimeKind.Utc),
                ToDate = securityDepositViewModel.ToDate == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(securityDepositViewModel.ToDate), DateTimeKind.Utc),
                FixedAmount = securityDepositViewModel.FixedAmount,
                LoadFactorRate = securityDepositViewModel.LoadFactorRate,
                MonthCount = securityDepositViewModel.MonthCount,
                Expression = securityDepositViewModel.Expression
            };
            if (model.FixedAmount > 0)
            {
                model.AmountTypeId = (int)SecurityDepositAmountTypeEnum.FIXED_AMOUNT;
                model.MaxSecurityAmount = model.FixedAmount;
                model.IsActive = true;
            }
            else
            {
                model.AmountTypeId = (int)SecurityDepositAmountTypeEnum.EXPRESSION;
                model.FixedAmount = 0;
                model.MaxSecurityAmount = 0;
                model.IsActive = true;
            }

            if (securityDepositViewModel.Id > 0)
            {
                var _data = await _securityDepositRepository.GetSecurityDepositById(securityDepositViewModel.Id);
                model.Updatedby = _signedInUserService.CurrentUserName();
                model.UpdatedOn = DateTime.UtcNow;
                model.Createdby = _data.CreatedBy;
                model.CreatedOn = DateTime.SpecifyKind(_data.CreatedOn, DateTimeKind.Utc);
                _securityDepositRepository.Update(model);
            }
            else
            {
                model.CreatedOn = DateTime.UtcNow;
                model.Createdby = _signedInUserService.CurrentUserName();
                _securityDepositRepository.Add(model);
            }
            await _securityDepositRepository.Save();

            #endregion

            baseViewModel.Data = model.Id;
            if (securityDepositViewModel.Id > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        #region Private Method
        /// <summary>
        /// Method for Validate Security Deposit
        /// </summary>
        /// <param name="securityDepositViewModel"></param>
        /// <returns></returns>
        private async Task<BaseViewModel> ValidateSecurityDeposit(SecurityDepositViewModel securityDepositViewModel)
        {
            BaseViewModel baseViewModel = new();
            // Validate ToDate is greater than FromDate if ToDate is provided
            if (securityDepositViewModel.ToDate.HasValue &&
                securityDepositViewModel.ToDate.Value.Date <= securityDepositViewModel.FromDate.Date)
            {
                baseViewModel.StatusMessage = "To Date must be greater than From Date.";
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            // Check if date range overlaps with existing records for the same tariff and supply type
            var hasOverlap = await _securityDepositRepository.HasOverlappingDateRange(securityDepositViewModel.TariffId, securityDepositViewModel.SupplyTypeId,
                                                                                        securityDepositViewModel.FromDate, securityDepositViewModel.ToDate,
                                                                                        securityDepositViewModel.Id > 0 ? securityDepositViewModel.Id : null);

            if (hasOverlap)
            {
                baseViewModel.StatusMessage = "A security deposit with overlapping date range already exists for this tariff and supply type combination.";
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }
            return baseViewModel;
        }

        #endregion
    }
}
