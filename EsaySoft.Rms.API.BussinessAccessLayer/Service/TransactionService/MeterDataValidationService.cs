using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class MeterDataValidationService : IMeterDataValidationService
    {
        private readonly ILogger<MeterDataValidationService> _logger;
        private readonly IMeterDataValidationRepository _meterDataValidationRepository;
        private readonly IConsumerRepository _consumerRepository;
        private readonly IManualMeterReadingRepository _manualMeterReadingRepository;
        private readonly IManualMeterReadingService _manualMeterReadingService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        protected readonly ISignedInUserService _signedInUserService;

        public MeterDataValidationService(ILogger<MeterDataValidationService> logger, IMeterDataValidationRepository meterDataValidationRepository, IConsumerRepository consumerRepository,
                                            IManualMeterReadingRepository manualMeterReadingRepository, 
                                            IManualMeterReadingService manualMeterReadingService, 
                                            IStringLocalizer<SharedResource> localizer,
                                            ISignedInUserService signedInUserService)
        {
            _logger = logger;
            _meterDataValidationRepository = meterDataValidationRepository;
            _consumerRepository = consumerRepository;
            _manualMeterReadingRepository = manualMeterReadingRepository;
            _manualMeterReadingService = manualMeterReadingService;
            _localizer = localizer;
            _signedInUserService = signedInUserService;
        }

        public async Task<MeterDataValidationViewModel> GetMeterDataForValidation(int adminHierarchyId, int billingGroupId, int billingCycleId, int finyeardetailid, int finyearid)
        {
            return await _meterDataValidationRepository.GetMeterDataForValidation(adminHierarchyId, billingGroupId, billingCycleId, finyeardetailid, finyearid);
        }

        public async Task<MeterDataValidationViewModel> RunMeterDataValidationProcess(MeterDataValidationRunViewModel validationRunViewModel, string utilityNameClaim)
        {
            var _consumerList = await _meterDataValidationRepository.GetConsumerList(validationRunViewModel.AdminHierarchyId, validationRunViewModel.BillingGroupId, validationRunViewModel.BillingCycleId, 
                                                                                        validationRunViewModel.Finyearid, validationRunViewModel.Finyeardetailid);

            if (_consumerList.Any())
            {
                foreach (var consumer in _consumerList)
                {
                    var _meter_reading_info = await _manualMeterReadingRepository.GetMeterreadingAsync(validationRunViewModel.Finyearid, validationRunViewModel.Finyeardetailid, consumer.Meterid);

                    if (_meter_reading_info == null)
                    {
                        #region For No Meter Reading Record, Add Average Meter Reading Data

                        var _lastUnit = consumer.Initialmeterunits;
                        //var _serviceType = _meter_reading_info.Servicetype;
                        var _serviceType = utilityNameClaim;

                        var _reading_data = new ManualMeterReadingViewModel()
                        {
                            MeterReadingId = 0,
                            MeterId = consumer.Meterid,
                            FinyeardetailId = validationRunViewModel.Finyeardetailid,
                            Finyearid = validationRunViewModel.Finyearid,
                            MeterPastReading = _lastUnit,
                            MeterCurrReading = _lastUnit,
                            MeterConsumeUnits = 0,
                            MeterPastReadingDate = DateTime.UtcNow,
                            MeterCurrentReadingdDate = DateTime.UtcNow,
                            MeterReadingProcessDate = DateTime.UtcNow,
                            CreatedBy = 1,
                            CreatedDate = DateTime.UtcNow,
                            UpdatedDate = DateTime.UtcNow,
                            UpdatedBy = 1,
                            IsActive = true,
                            IsDeleted = false,
                            KwhValueActualpwr = 0,
                            PowerFactorRefValue = 0,
                            MeterPhaseType = 1,
                            MeterInitReadingDate = DateTime.UtcNow,
                            Rkvah = 0,
                            Status = "HLK",
                            Mdkva = 0,
                            Reliabilityindex = 0,
                            Validationstatus = (int)MeterValidationTypeEnum.Avarage,
                            Servicetype = _serviceType,
                            Minthresholdlimit = 0,
                            Maxthresholdlimit = 750
                        };
                        await _manualMeterReadingService.SaveManualMeterReadingOld(_reading_data);

                        #endregion
                    }
                    else
                    {
                        var _prev_data = await _manualMeterReadingRepository.GetMeterreadingForPastAsync(validationRunViewModel.Finyearid, validationRunViewModel.Finyeardetailid, consumer.Meterid);
                        if (_meter_reading_info.Validationstatus != (int)MeterValidationTypeEnum.Valid)
                        {
                            if (_prev_data != null)
                            {
                                var _lastReading = _prev_data.OrderByDescending(s => s.Meterreadingyear).ThenByDescending(s => s.Meterreadingmonth).FirstOrDefault();
                                if (_lastReading != null)
                                {
                                    //var _LastUnit = _lastReading.Meterconsumeunits;
                                    var _LastUnit = _lastReading.Metercurrreading;

                                    if (_meter_reading_info.Meterconsumeunits > _LastUnit * 5)
                                        _meter_reading_info.Validationstatus = (int)MeterValidationTypeEnum.Warning;
                                    else if (_meter_reading_info.Minthresholdlimit > _LastUnit || _meter_reading_info.Maxthresholdlimit < _LastUnit)
                                        _meter_reading_info.Validationstatus = (int)MeterValidationTypeEnum.Warning;
                                    else if(_LastUnit > _meter_reading_info.Metercurrreading)
                                        _meter_reading_info.Validationstatus = (int)MeterValidationTypeEnum.Warning;
                                    else
                                        _meter_reading_info.Validationstatus = (int)MeterValidationTypeEnum.Valid;
                                }
                                else
                                    _meter_reading_info.Validationstatus = (int)MeterValidationTypeEnum.Valid;
                            }
                            else
                                _meter_reading_info.Validationstatus = (int)MeterValidationTypeEnum.Valid;
                           
                            _meter_reading_info.UpdatedOn = DateTime.UtcNow;
                            _meter_reading_info.Updatedby = _signedInUserService.CurrentUserName();
                            _manualMeterReadingRepository.Update(_meter_reading_info);
                        }
                    }
                }
                await _manualMeterReadingRepository.Save();
            }



            return await _meterDataValidationRepository.GetMeterDataForValidation(validationRunViewModel.AdminHierarchyId,
                                                                                    validationRunViewModel.BillingGroupId,
                                                                                    validationRunViewModel.BillingCycleId,
                                                                                    validationRunViewModel.Finyeardetailid,
                                                                                    validationRunViewModel.Finyearid);
        }

        public async Task<List<MeterValidateDataViewMode>> GetMeterDataValidationList(int adminHierarchyId, int billingGroupId, int billingCycleId, int month, int year, int validationStatusId)
        {
            return await _meterDataValidationRepository.GetMeterDataValidationList(adminHierarchyId, billingGroupId, billingCycleId, month, year, validationStatusId);
        }

        public async Task<List<MeterValidateDataViewMode>> GetMeterDataValidationList(MeterValidationSearchParam searchParam)
        {
            return await _meterDataValidationRepository.GetMeterDataValidationList(searchParam);
        }

        public async Task<BaseViewModel> SaveMeterValidationData(List<MeterValidateDataViewMode> meterValidateDatas)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            RateSlabViewModel rateslabvm = new RateSlabViewModel();

            if (meterValidateDatas != null && meterValidateDatas.Any())
            {
                foreach (var item in meterValidateDatas)
                {
                    var _meterReading = await _manualMeterReadingRepository.GetMeterreadingById(item.MeterReadingId);
                    if (_meterReading != null)
                    {
                        _meterReading.Metercurrreading = item.CurrentMeterReading;
                        _meterReading.Meterconsumeunits = item.CurrentConsumedUnit;
                        _meterReading.Validationstatus = (int)MeterValidationTypeEnum.Valid;
                        _meterReading.IsAccept = item.IsAccept;
                        _meterReading.IsAssessment = item.IsAssessment;
                        _meterReading.IsModification = item.IsModification;
                        _meterReading.Remarks = item.Remarks;
                        _meterReading.UpdatedOn = DateTime.UtcNow;
                        _meterReading.Updatedby = _signedInUserService.CurrentUserName();
                        _manualMeterReadingRepository.Update(_meterReading);
                    }
                }
                await _manualMeterReadingRepository.Save();
            }
            baseViewModel.Data = meterValidateDatas.FirstOrDefault().MeterReadingId;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<BaseViewModel> ProcessPendingMeterReadingValidation()
        {
            var _pendingData = await _manualMeterReadingRepository.GetPendingMeterReadingData();

            if (_pendingData != null && _pendingData.Any())
            {
                foreach (var item in _pendingData)
                {
                    var _prev_data = await _manualMeterReadingRepository.GetMeterreadingForPastAsync((int)item.Meterreadingyear, (int)item.Meterreadingmonth, item.Meterid);
                    if (_prev_data != null)
                    {
                        var _lastReading = _prev_data.OrderByDescending(s => s.Meterreadingyear).ThenByDescending(s => s.Meterreadingmonth).FirstOrDefault();
                        if (_lastReading != null)
                        {
                            var _LastUnit = _lastReading.Meterconsumeunits;
                            if (item.Meterconsumeunits > _LastUnit * 5)
                            {
                                item.Validationstatus = (int)MeterValidationTypeEnum.Warning;
                                item.ValidationMessage = "High Consumption In the current Month";
                            }
                            else
                                item.Validationstatus = (int)MeterValidationTypeEnum.Valid;
                        }
                        else
                            item.Validationstatus = (int)MeterValidationTypeEnum.Valid;
                    }
                    else
                        item.Validationstatus = (int)MeterValidationTypeEnum.Valid;

                    item.UpdatedOn = DateTime.UtcNow;
                    item.Updatedby = _signedInUserService.CurrentUserName();
                    _manualMeterReadingRepository.Update(item);
                }
                await _manualMeterReadingRepository.Save();
            }


            return new BaseViewModel();
        }
    }
}
