using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class PostSinglePhaseMeterReadingService : IPostSinglePhaseMeterReadingService
    {
        private ILogger<PostSinglePhaseMeterReadingService> _logger;
        private IPostSinglePhaseMeterReadingRepository _postspmeterreadingrepository;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public PostSinglePhaseMeterReadingService(ILogger<PostSinglePhaseMeterReadingService> logger, IPostSinglePhaseMeterReadingRepository postspmeterreadingrepository,
                                                    IStringLocalizer<SharedResource> localizer)
        {
            _logger = logger;
            _postspmeterreadingrepository = postspmeterreadingrepository;
            _localizer = localizer;
        }
        public async Task<BaseViewModel> PostSinglePhaseMeterReading(SPMeterReading spMeterreadings)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            try
            {
                var jsonString = JsonConvert.SerializeObject(spMeterreadings);
                var mtrPhase = 1;
                Meterdataparser meterdataparser = new Meterdataparser();
                meterdataparser.Jsondatastring = jsonString;
                meterdataparser.Meterphasetype = mtrPhase;
                meterdataparser.Parsestatus = "Inserted";

                _postspmeterreadingrepository.Add(meterdataparser);
                await _postspmeterreadingrepository.Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            //baseViewModel.Data = (int)tariffcomponentviewmodel.Tariffcomponentid;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            return baseViewModel;
        }

    }
}
