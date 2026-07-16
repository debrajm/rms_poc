using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class MeterreadingArchivalService : IMeterreadingArchivalService
    {
        private readonly ILogger<MeterreadingArchivalService> _logger;
        private readonly IMeterreadingArchivalRepository _meterreadingArchivalRepository;
        private readonly IManualMeterReadingRepository _manualMeterReadingRepository;
        private readonly IConsumerRepository _consumerRepository;
        private readonly ISignedInUserService _signedInUserService;

        public MeterreadingArchivalService(ILogger<MeterreadingArchivalService> logger, IMeterreadingArchivalRepository meterreadingArchivalRepository,
            IManualMeterReadingRepository manualMeterReadingRepository, IConsumerRepository consumerRepository, ISignedInUserService signedInUserService)
        {
            _logger = logger;
            _meterreadingArchivalRepository = meterreadingArchivalRepository;
            _manualMeterReadingRepository = manualMeterReadingRepository;
            _consumerRepository = consumerRepository;
            _signedInUserService = signedInUserService;

        }
        public async Task<BaseViewModel> SaveMeterreadingArchival(long iConsumerId, int iFinYear, int iFinYearMonth, string sCancelReason, int iCancelReasonId)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            try
            {
                Consumer objCon = await _consumerRepository.GetOnlyConsumers(iConsumerId);
                if (objCon != null)
                {
                    if (objCon.Meterid != string.Empty)
                    {
                        Meterreading objMeterreading = await _manualMeterReadingRepository.GetMeterreadingAsync(iFinYear, iFinYearMonth, objCon.Meterid);

                        MeterreadingArchival objMtrArch = new MeterreadingArchival();

                        objMtrArch.Meterid = objCon.Meterid;
                        objMtrArch.Meterreadingmonth = objMeterreading.Meterreadingmonth;
                        objMtrArch.Meterreadingyear = objMeterreading.Meterreadingyear;
                        objMtrArch.Meterpastreading = objMeterreading.Meterpastreading;
                        objMtrArch.Metercurrreading = objMeterreading.Metercurrreading;
                        objMtrArch.Meterconsumeunits = objMeterreading.Meterconsumeunits;
                        objMtrArch.Meterpastreadingdate = objMeterreading.Metercurrentreadingddate;
                        objMtrArch.Metercurrentreadingddate = objMeterreading.Metercurrentreadingddate;
                        objMtrArch.Meterreadingprocessdate = objMeterreading.Metercurrentreadingddate;
                        objMtrArch.Kwhvalueactualpwr = objMeterreading.Kwhvalueactualpwr;
                        objMtrArch.Kvahvalueapparentpwr = objMeterreading.Kvahvalueapparentpwr;
                        objMtrArch.Powerfactorrefvalue = objMeterreading.Powerfactorrefvalue;
                        objMtrArch.Meterphasetype = objMeterreading.Meterphasetype;
                        objMtrArch.Rkvah = objMeterreading.Rkvah;
                        objMtrArch.Status = objMeterreading.Status;
                        objMtrArch.Mdkva = objMeterreading.Mdkva;
                        objMtrArch.Reliabilityindex = objMeterreading.Reliabilityindex;
                        objMtrArch.Avgmeterreading = objMeterreading.Avgmeterreading;
                        objMtrArch.Mdkw = objMeterreading.Mdkw;
                        objMtrArch.Mdkwts = objMeterreading.Mdkwts;
                        objMtrArch.Mdkvats = objMeterreading.Mdkvats;
                        objMtrArch.Pwrondur = objMeterreading.Pwrondur;
                        objMtrArch.Validationstatus = objMeterreading.Validationstatus;
                        objMtrArch.IsAccept = objMeterreading.IsAccept;
                        objMtrArch.IsModification = objMeterreading.IsModification;
                        objMtrArch.IsAssessment = objMeterreading.IsAssessment;
                        objMtrArch.ValidationDate = objMeterreading.ValidationDate;
                        objMtrArch.Kwhimp1 = objMeterreading.Kwhimp1;
                        objMtrArch.Kwhimp2 = objMeterreading.Kwhimp2;
                        objMtrArch.Kwhimp3 = objMeterreading.Kwhimp3;
                        objMtrArch.Kwhimp4 = objMeterreading.Kwhimp4;
                        objMtrArch.Kwhimp5 = objMeterreading.Kwhimp5;
                        objMtrArch.Kwhimp6 = objMeterreading.Kwhimp6;
                        objMtrArch.Kwhimp7 = objMeterreading.Kwhimp7;
                        objMtrArch.Kwhimp8 = objMeterreading.Kwhimp8;
                        objMtrArch.Prvkvahimp = objMeterreading.Prvkvahimp;
                        objMtrArch.Kvahimp = objMeterreading.Kvahimp;
                        objMtrArch.Kvahimp1 = objMeterreading.Kvahimp1;
                        objMtrArch.Kvahimp2 = objMeterreading.Kvahimp2;
                        objMtrArch.Kvahimp3 = objMeterreading.Kvahimp3;
                        objMtrArch.Kvahimp4 = objMeterreading.Kvahimp4;
                        objMtrArch.Kvahimp5 = objMeterreading.Kvahimp5;
                        objMtrArch.Kvahimp6 = objMeterreading.Kvahimp6;
                        objMtrArch.Kvahimp7 = objMeterreading.Kvahimp7;
                        objMtrArch.Kvahimp8 = objMeterreading.Kvahimp8;
                        objMtrArch.pf = objMeterreading.pf;
                        objMtrArch.cf = objMeterreading.cf;
                        objMtrArch.Servicetype = objMeterreading.Servicetype;
                        objMtrArch.ValidationMessage = objMeterreading.ValidationMessage;
                        objMtrArch.Minthresholdlimit = objMeterreading.Minthresholdlimit;
                        objMtrArch.Maxthresholdlimit = objMeterreading.Maxthresholdlimit;
                        objMtrArch.IsCancelled = true;
                        objMtrArch.CancelledBy = _signedInUserService.CurrentUserId();
                        objMtrArch.CancelReason = sCancelReason;
                        objMtrArch.IsDeleted = objMeterreading.IsDeleted;
                        objMtrArch.Createdby = _signedInUserService.CurrentUserName();
                        objMtrArch.Finyearid = iFinYear;
                        objMtrArch.Finyeardetailid = iFinYearMonth;
                        objMtrArch.CancelReasonId = iCancelReasonId;

                        _meterreadingArchivalRepository.Add(objMtrArch);
                        await _meterreadingArchivalRepository.Save();

                        objMeterreading.Validationstatus = 356;
                        objMeterreading.IsAccept = false;
                        objMeterreading.IsAssessment = false;
                        objMeterreading.Updatedby = _signedInUserService.CurrentUserName();

                        _manualMeterReadingRepository.Update(objMeterreading);
                        await _manualMeterReadingRepository.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return baseViewModel;
        }
    }
}
