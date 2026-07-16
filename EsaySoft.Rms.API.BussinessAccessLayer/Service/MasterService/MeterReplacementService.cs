using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Net;
using System.Transactions;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class MeterReplacementService : IMeterReplacementService
    {
        public readonly ISignedInUserService _signedInUserService;
        private readonly IConsumerWiseMeterRepository _consumerWiseMeterRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IMeterRepository _meterRepository;
        private readonly IConsumerRepository _consumerRepository;
        private readonly IFinancialYearRepository _financialYearRepository;
        private readonly IMeterReadingRepository _meterReadingRepository;
        private readonly IConsumerSupplyInfoRepository _consumerSupplyInfoRepository;

        public MeterReplacementService(ISignedInUserService signedInUserService, IConsumerWiseMeterRepository consumerWiseMeterRepository, IStringLocalizer<SharedResource> localizer,
                                        IMeterRepository meterRepository, IConsumerRepository consumerRepository, IFinancialYearRepository financialYearRepository,
                                        IMeterReadingRepository meterReadingRepository, IConsumerSupplyInfoRepository consumerSupplyInfoRepository)
        {
            _signedInUserService = signedInUserService;
            _consumerWiseMeterRepository = consumerWiseMeterRepository;
            _localizer = localizer;
            _meterRepository = meterRepository;
            _consumerRepository = consumerRepository;
            _financialYearRepository = financialYearRepository;
            _meterReadingRepository = meterReadingRepository;
            _consumerSupplyInfoRepository = consumerSupplyInfoRepository;
        }

        /// <summary>
        /// Method for getting consumer meter information for meter replacement
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerMeterDataInfoViewModel> GetConsumerMeterInfoByConsumerNo(string consumerNo)
        {
            return await _consumerWiseMeterRepository.GetConsumerMeterInfoByConsumerNo(consumerNo);
        }

        /// <summary>
        /// Method for Saving meter replacement information after successful meter replacement
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveMeterReplacementInfo(MeterReplacementViewModel model)
        {
            BaseViewModel baseViewModel = new();

            using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    await UpdateMeterMasterData(model);
                    await UpdateConsumerWiseMeterData(model);
                    await UpdateConsumerData(model);
                    await InsertMeterReadingData(model);

                    transactionScope.Complete();
                }
                catch
                {
                    throw;
                }
            }
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        #region Private Methods
        /// <summary>
        /// Method for updating meter master data for both old and new meter after successful meter replacement
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UpdateMeterMasterData(MeterReplacementViewModel model)
        {
            var meterData = await _meterRepository.GetById(model.MeterId);
            if (meterData != null)
            {
                meterData.Status = (int)MeterStatus.DEFECTIVE;
                meterData.Updatedby = _signedInUserService.CurrentUserName();
                meterData.UpdatedOn = DateTime.UtcNow;
                _meterRepository.Update(meterData);
            }

            var _newMeterData = await _meterRepository.GetById(model.NewMeterId);
            if (_newMeterData != null)
            {
                _newMeterData.Status = (int)MeterStatus.INSTALLED;
                _newMeterData.TenderNo = model.TenderNo;
                _newMeterData.MeterCategory = model.NewMeterCategoryId;
                _newMeterData.Phase = model.NewMeterPhaseId;
                _newMeterData.InitialMeterUnit = model.NewMeterInitialReading;
                _newMeterData.Updatedby = _signedInUserService.CurrentUserName();
                _newMeterData.UpdatedOn = DateTime.UtcNow;
                _meterRepository.Update(_newMeterData);
            }
            await _meterRepository.Save();
        }

        /// <summary>
        /// Method for updating consumer wise meter data for both old and new meter after successful meter replacement
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UpdateConsumerWiseMeterData(MeterReplacementViewModel model)
        {
            var consumerWiseMeterData = await _consumerWiseMeterRepository.GetById(model.ConsumerWiseMeterId);
            if (consumerWiseMeterData != null)
            {
                consumerWiseMeterData.MeterSealNo = model.OldMeterSerialNo;
                consumerWiseMeterData.MeterBoxSealNo = model.OldMeterBoxSealNo;
                consumerWiseMeterData.MeterTerminalNo = model.OldMeterTerminalSeralNo;
                consumerWiseMeterData.MeterManufacturerYear = model.OldMeterManufacturerYear;
                consumerWiseMeterData.MeterLastUsedDate = DateTime.UtcNow;
                consumerWiseMeterData.IsActiveMeter = false;
                consumerWiseMeterData.Updatedby = _signedInUserService.CurrentUserName();
                consumerWiseMeterData.UpdatedOn = DateTime.UtcNow;
                _consumerWiseMeterRepository.Update(consumerWiseMeterData);
            }

            var _newConsumerWiseMeterData = new ConsumerWiseMeter()
            {
                ConsumerId = model.ConsumerId,
                MeterId = model.NewMeterId,
                MeterNo = model.NewMeterNo,
                ConnectionType = consumerWiseMeterData.ConnectionType,
                Dtno = consumerWiseMeterData.Dtno,
                Poleno = consumerWiseMeterData.Poleno,
                Mruno = consumerWiseMeterData.Mruno,
                Connectionload = consumerWiseMeterData.Connectionload,
                Sanctionload = consumerWiseMeterData.Sanctionload,
                InitialmMeterunits = model.NewMeterInitialReading,
                LastMeterReadingUnit = model.NewMeterInitialReading,
                Phase = consumerWiseMeterData.Phase,
                MF = consumerWiseMeterData.MF,
                CTRatio = consumerWiseMeterData.CTRatio,
                PTRatio = consumerWiseMeterData.PTRatio,
                NetMeter = consumerWiseMeterData.NetMeter,
                MeterInstallDate = model.MeterInstallDate,
                MeterLastUsedDate = DateTime.UtcNow,
                IsActiveMeter = true,
                Remarks = consumerWiseMeterData.Remarks,
                MeterOwnerType = consumerWiseMeterData.MeterOwnerType,
                OrderNo = model.OrderNo,
                OrderDate = DateTime.SpecifyKind(model.OrderDate, DateTimeKind.Utc),
                IsReplacement = true,
                MCODateTime = model.MCODateTime == null ? null : DateTime.SpecifyKind(Convert.ToDateTime(model.MCODateTime), DateTimeKind.Utc),
                ReplacementReadonId = model.MeterReplacementReasonId,
                MeterSealNo = model.NewMeterSerialNo,
                MeterTerminalNo = model.NewMeterTerminalSeralNo,
                MeterBoxSealNo = model.NewMeterBoxSealNo,
                MeterManufacturerYear = model.NewMeterManufacturerYear
            };
            _consumerWiseMeterRepository.Add(_newConsumerWiseMeterData);
            await _consumerWiseMeterRepository.Save();
        }

        /// <summary>
        /// Method for updating consumer master data with new meter number after successful meter replacement
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UpdateConsumerData(MeterReplacementViewModel model)
        {
            var consumerData = await _consumerRepository.GetOnlyConsumers(model.ConsumerId);
            if (consumerData != null)
            {
                consumerData.Meterid = model.NewMeterNo;
                consumerData.Updatedby = _signedInUserService.CurrentUserName();
                consumerData.UpdatedOn = DateTime.UtcNow;
                _consumerRepository.Update(consumerData);
                await _consumerRepository.Save();
            }
        }

        /// <summary>
        /// Method for inserting meter reading data for old meter with status as defective after successful meter replacement
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task InsertMeterReadingData(MeterReplacementViewModel model)
        {
            var financialYearInfo = await _financialYearRepository.GetFinyearDetailByDate(model.OldMeterReadingDate);
            var _lastReading = await _meterReadingRepository.GetLatestMeterReadingByMeterId(model.MeterNo);
            var _consumerSupplyInfo = await _consumerSupplyInfoRepository.GetByConsumerId(model.ConsumerId);
            var readingDate = _lastReading != null ? _lastReading.Metercurrentreadingddate : _consumerSupplyInfo.ServiceStartDate;
            Meterreading meterReading = new();

            meterReading.Meterid = model.MeterNo;
            meterReading.Meterreadingmonth = financialYearInfo.Startdate.Month;
            meterReading.Meterreadingyear = financialYearInfo.Startdate.Year;
            meterReading.cf = 0;
            meterReading.Status = "DEFECTIVE";
            meterReading.Meterpastreading = _lastReading != null ? _lastReading.Metercurrreading : 0;
            meterReading.Metercurrreading = model.OldMeterCurrentReading + (model.OldMeterExtraReading != null ? model.OldMeterExtraReading : 0);
            meterReading.Meterpastreadingdate = DateTime.SpecifyKind(Convert.ToDateTime(readingDate), DateTimeKind.Utc);
            meterReading.Metercurrentreadingddate = DateTime.SpecifyKind(Convert.ToDateTime(model.OldMeterReadingDate), DateTimeKind.Utc);
            meterReading.Meterreadingprocessdate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            meterReading.Meterphasetype = 0;
            meterReading.Reliabilityindex = 0;
            meterReading.Avgmeterreading = 0;
            meterReading.Validationstatus = 0;
            meterReading.ValidationMessage = string.Empty;
            meterReading.IsAccept = false;
            meterReading.IsModification = false;
            meterReading.IsAssessment = false;
            meterReading.ValidationDate = DateTime.UtcNow;
            meterReading.cf = 0;
            meterReading.Minthresholdlimit = 0;
            meterReading.Maxthresholdlimit = 0;
            meterReading.Finyeardetailid = financialYearInfo.Id;
            meterReading.Finyearid = financialYearInfo.Finyearid;
            meterReading.Createdby = _signedInUserService.CurrentUserName();
            meterReading.CreatedOn = DateTime.UtcNow;
            meterReading.IsAccept = true;
            meterReading.IsDeleted = false;
            _meterReadingRepository.Add(meterReading);
            await _meterReadingRepository.Save();
        }
        #endregion
    }
}
