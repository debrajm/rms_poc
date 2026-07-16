using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp.Metadata.Profiles.Exif;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class TODSetupService : ITODSetupService
    {
        private readonly ILogger<TODSetupService> _logger;
        private readonly ITODSetupRepository _todSetupRepository;
        private readonly ITODSetupDetailRepository _todSetupDetailRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ISignedInUserService _signedInUserService;

        public TODSetupService(ILogger<TODSetupService> logger, ITODSetupRepository todSetupRepository, IStringLocalizer<SharedResource> localizer, ISignedInUserService signedInUserService,
                                ITODSetupDetailRepository todSetupDetailRepository)
        {
            _logger = logger;
            _todSetupRepository = todSetupRepository;
            _localizer = localizer;
            _signedInUserService = signedInUserService;
            _todSetupDetailRepository = todSetupDetailRepository;
        }

        /// <summary>
        /// Method to get all TOD Setup records with pagination and search
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        public async Task<(List<TODSetupDataViewModel>, int)> GetAllTODSetup(BaseSearchShortParams paramsObj)
        {
            return await _todSetupRepository.GetAllTODSetup(paramsObj);
        }

        /// <summary>
        /// Method to get TOD Setup by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<TODSetupViewModel> GetTODSetupById(int id)
        {
            return await _todSetupRepository.GetTODSetupById(id);
        }

        /// <summary>
        /// Method to save or update TOD Setup
        /// </summary>
        /// <param name="todSetupModel"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveTODSetup(TODSetupDataViewModel todSetupModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            if (todSetupModel == null)
            {
                baseViewModel.StatusMessage = _localizer["InvalidData"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            var validationResult = await ValidateTODSetupData(todSetupModel);
            if (validationResult.StatusCode != HttpStatusCode.OK.ToString())
            {
                return validationResult;
            }

            if (todSetupModel.Id > 0)
            {
                var existingData = await _todSetupRepository.GetById(todSetupModel.Id);
                existingData.SequenceNo = todSetupModel.SequenceNo;
                existingData.TODSysCode = todSetupModel.TODSysCode;
                existingData.TODShortDesc = todSetupModel.TODShortDesc;
                existingData.TODLongDesc = todSetupModel.TODLongDesc;
                existingData.Updatedby = _signedInUserService.CurrentUserName();
                _todSetupRepository.Update(existingData);
                await _todSetupRepository.Save();
                baseViewModel.Data = existingData.Id;
            }
            else
            {
                TODSetup todSetup = new TODSetup();
                todSetup.TODSysCode = todSetupModel.TODSysCode ?? string.Empty;
                todSetup.TODShortDesc = todSetupModel.TODShortDesc ?? string.Empty;
                todSetup.TODLongDesc = todSetupModel.TODLongDesc;
                todSetup.SequenceNo = todSetupModel.SequenceNo;
                todSetup.IsActive = true;
                todSetup.IsDeleted = false;
                todSetup.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                todSetup.Createdby = _signedInUserService.CurrentUserName();
                todSetup.TODSetupDetails = new List<TODSetupDetail>();

                var todSetupDetail = new TODSetupDetail
                {
                    TODSetupId = todSetup.Id,
                    EffectiveFrom = DateTime.SpecifyKind(todSetupModel.EffectiveFrom, DateTimeKind.Utc),
                    EffectiveTo = todSetupModel.EffectiveTo.HasValue ? DateTime.SpecifyKind(todSetupModel.EffectiveTo.Value, DateTimeKind.Utc) : DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc),
                    StartTime = todSetupModel.StartTime,
                    EndTime = todSetupModel.EndTime,
                    Duration = todSetupModel.Duration,
                    IsActive = true,
                    IsDeleted = false,
                    Createdby = _signedInUserService.CurrentUserName()
                };
                todSetup.TODSetupDetails.Add(todSetupDetail);
                _todSetupRepository.Add(todSetup);

                await _todSetupRepository.Save();
                baseViewModel.Data = todSetup.Id;
            }
            baseViewModel.StatusMessage = todSetupModel.Id > 0 ? _localizer["UpdateSuccess"] : _localizer["SaveSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();

            return baseViewModel;
        }

        /// <summary>
        /// Method for saving TOD Setup Detail
        /// </summary>
        /// <param name="detailViewModel"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveTODSetupDetail(TODSetupDetailViewModel detailViewModel)
        {
            BaseViewModel baseViewModel = new();
            if (detailViewModel == null)
            {
                baseViewModel.StatusMessage = _localizer["InvalidData"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            var validationResult = await ValidateTODSetupDetailData(detailViewModel);
            if (validationResult.StatusCode != HttpStatusCode.OK.ToString())
            {
                return validationResult;
            }

            var _lastRecord = await _todSetupDetailRepository.GetLatestTODSetupDetail(detailViewModel.TODSetupId);
            if (_lastRecord != null && _lastRecord.Id > 0)
            {
                _lastRecord.EffectiveTo = DateTime.SpecifyKind(detailViewModel.EffectiveFrom.AddDays(-1), DateTimeKind.Utc);
                _lastRecord.Updatedby = _signedInUserService.CurrentUserName();
                _todSetupDetailRepository.Update(_lastRecord);
            }

            var todSetupDetail = new TODSetupDetail()
            {
                TODSetupId = detailViewModel.TODSetupId,
                EffectiveFrom = DateTime.SpecifyKind(detailViewModel.EffectiveFrom, DateTimeKind.Utc),
                EffectiveTo = detailViewModel.EffectiveTo.HasValue ? DateTime.SpecifyKind(detailViewModel.EffectiveTo.Value, DateTimeKind.Utc) : DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc),
                StartTime = detailViewModel.StartTime,
                EndTime = detailViewModel.EndTime,
                Duration = detailViewModel.Duration,
                IsActive = true,
                IsDeleted = false,
                Createdby = _signedInUserService.CurrentUserName()
            };
            _todSetupDetailRepository.Add(todSetupDetail);
            await _todSetupDetailRepository.Save();

            baseViewModel.Data = todSetupDetail.Id;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        #region Private method
        /// <summary>
        /// Method to validate TOD Setup data before save or update
        /// </summary>
        /// <param name="todSetupModel"></param>
        /// <returns></returns>
        private async Task<BaseViewModel> ValidateTODSetupData(TODSetupDataViewModel todSetupModel)
        {
            BaseViewModel baseViewModel = new();

            // 1. Validate duplicate TOD System Code
            var existingTODsByCode = (await _todSetupRepository.GetAll())
                .Where(t => t.TODSysCode.Trim().Equals(todSetupModel.TODSysCode.Trim(), StringComparison.OrdinalIgnoreCase)
                            && t.Id != todSetupModel.Id && !t.IsDeleted).ToList();

            if (existingTODsByCode.Any())
            {
                baseViewModel.StatusMessage = _localizer["TODSysCodeAlreadyExists"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            // 2. Validate duplicate TOD Short Description
            var existingTODsByShortDesc = (await _todSetupRepository.GetAll())
                .Where(t => t.TODShortDesc.Trim().Equals(todSetupModel.TODShortDesc.Trim(), StringComparison.OrdinalIgnoreCase)
                            && t.Id != todSetupModel.Id && !t.IsDeleted).ToList();

            if (existingTODsByShortDesc.Any())
            {
                baseViewModel.StatusMessage = _localizer["TODShortDescAlreadyExists"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            // 3. Validate overlapping date and time ranges (only for new records or when details are provided)
            if (todSetupModel.Id == 0 || (todSetupModel.EffectiveFrom != default && todSetupModel.StartTime.HasValue))
            {
                DateTime effectiveFrom = DateTime.SpecifyKind(todSetupModel.EffectiveFrom, DateTimeKind.Utc);
                DateTime effectiveTo = todSetupModel.EffectiveTo.HasValue
                    ? DateTime.SpecifyKind(todSetupModel.EffectiveTo.Value, DateTimeKind.Utc)
                    : DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc);

                // Get all TOD Setup Details for the same TOD Setup (excluding the current one if updating)
                var allDetails = (await _todSetupDetailRepository.GetAll())
                    .Where(d => d.TODSetupId == todSetupModel.Id && !d.IsDeleted)
                    .ToList();

                foreach (var detail in allDetails)
                {
                    DateTime existingFrom = detail.EffectiveFrom;
                    DateTime existingTo = detail.EffectiveTo ?? DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc);

                    // Check for date range overlap
                    bool dateOverlap = (effectiveFrom <= existingTo) && (effectiveTo >= existingFrom);

                    if (dateOverlap)
                    {
                        // If dates overlap, check for time range overlap
                        if (todSetupModel.StartTime.HasValue && todSetupModel.EndTime.HasValue &&
                            detail.StartTime.HasValue && detail.EndTime.HasValue)
                        {
                            TimeOnly newStartTime = todSetupModel.StartTime.Value;
                            TimeOnly newEndTime = todSetupModel.EndTime.Value;
                            TimeOnly existingStartTime = detail.StartTime.Value;
                            TimeOnly existingEndTime = detail.EndTime.Value;

                            // Check for time range overlap
                            bool timeOverlap = (newStartTime < existingEndTime) && (newEndTime > existingStartTime);

                            if (timeOverlap)
                            {
                                baseViewModel.StatusMessage = _localizer["OverlappingDateTimeRangeExists"];
                                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                                return baseViewModel;
                            }
                        }
                        else
                        {
                            // If time is not specified but dates overlap, consider it as an error
                            baseViewModel.StatusMessage = _localizer["OverlappingDateRangeExists"];
                            baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                            return baseViewModel;
                        }
                    }
                }
            }

            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        /// <summary>
        /// Method for validating TOD Setup Detail data before save
        /// </summary>
        /// <param name="detailViewModel"></param>
        /// <returns></returns>
        private async Task<BaseViewModel> ValidateTODSetupDetailData(TODSetupDetailViewModel detailViewModel)
        {
            BaseViewModel baseViewModel = new();

            // Get all existing details for this TOD Setup
            var existingDetails = (await _todSetupDetailRepository.GetAll())
                .Where(d => d.TODSetupId == detailViewModel.TODSetupId && !d.IsDeleted)
                .OrderByDescending(d => d.EffectiveFrom)
                .ToList();

            // Get the latest record that will be auto-adjusted
            var latestRecord = existingDetails.FirstOrDefault();

            DateTime effectiveFrom = DateTime.SpecifyKind(detailViewModel.EffectiveFrom, DateTimeKind.Utc);
            DateTime effectiveTo = detailViewModel.EffectiveTo.HasValue
                ? DateTime.SpecifyKind(detailViewModel.EffectiveTo.Value, DateTimeKind.Utc)
                : DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc);

            foreach (var detail in existingDetails)
            {
                DateTime existingFrom = detail.EffectiveFrom;
                DateTime existingTo = detail.EffectiveTo ?? DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc);

                // If this is the latest record and the new EffectiveFrom is after it, 
                // adjust the existingTo for validation to one day before the new EffectiveFrom
                if (latestRecord != null && detail.Id == latestRecord.Id && effectiveFrom > existingFrom)
                {
                    existingTo = effectiveFrom.AddDays(-1);
                }

                // Check for date range overlap
                bool dateOverlap = (effectiveFrom <= existingTo) && (effectiveTo >= existingFrom);

                if (dateOverlap)
                {
                    // If dates overlap, check for time range overlap
                    if (detailViewModel.StartTime.HasValue && detailViewModel.EndTime.HasValue &&
                        detail.StartTime.HasValue && detail.EndTime.HasValue)
                    {
                        TimeOnly newStartTime = detailViewModel.StartTime.Value;
                        TimeOnly newEndTime = detailViewModel.EndTime.Value;
                        TimeOnly existingStartTime = detail.StartTime.Value;
                        TimeOnly existingEndTime = detail.EndTime.Value;

                        // Check for time range overlap
                        bool timeOverlap = (newStartTime < existingEndTime) && (newEndTime > existingStartTime);

                        if (timeOverlap)
                        {
                            baseViewModel.StatusMessage = _localizer["OverlappingDateTimeRangeExists"];
                            baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                            return baseViewModel;
                        }
                    }
                    else
                    {
                        baseViewModel.StatusMessage = _localizer["OverlappingDateRangeExists"];
                        baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                        return baseViewModel;
                    }
                }
            }
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
        #endregion
    }
}
