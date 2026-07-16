using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class BillValidationSetupService : IBillValidationSetupService
    {
        private readonly ILogger<BillValidationSetupService> _logger;
        private readonly IBillValidationSetupRepository _billValidationSetupRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public BillValidationSetupService(IBillValidationSetupRepository billValidationSetupRepository, ILogger<BillValidationSetupService> logger, IStringLocalizer<SharedResource> localizer)
        {
            _billValidationSetupRepository = billValidationSetupRepository;
            _logger = logger;
            _localizer = localizer;
        }

        public async Task<BaseViewModel> SaveBillValidationSetup(BillValidationSetupViewModel billvalidationViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            BillValidationSetupViewModel billsetupvm = new BillValidationSetupViewModel();

            BillValidationSetup billvalidationsetup = new();

            billvalidationsetup.TariffCategoryId = billvalidationViewModel.TariffCategoryId;
            billvalidationsetup.BillValidationTypeId = billvalidationViewModel.BillValidationTypeId;
            billvalidationsetup.ValidFrom = billvalidationViewModel.ValidFrom;
            billvalidationsetup.ValidTo = billvalidationViewModel.ValidTo;
            billvalidationsetup.Description = billvalidationViewModel.Description;


            billvalidationsetup.BillValidationSetupDetails = new List<BillValidationSetupDetail>();
            if (billvalidationViewModel.BillValidationSetupDetails != null && billvalidationViewModel.BillValidationSetupDetails.Count > 0)
            {
                foreach (var item in billvalidationViewModel.BillValidationSetupDetails)
                {
                    BillValidationSetupDetail objBillvlidationDetail = new BillValidationSetupDetail();

                    objBillvlidationDetail.Value = item.Value;
                    if (billvalidationViewModel.Id == 0)
                        objBillvlidationDetail.BillValidationSetupId = billvalidationsetup.Id;
                    else
                        objBillvlidationDetail.BillValidationSetupId = billvalidationViewModel.Id;
                    objBillvlidationDetail.BillValidationTypeDetailId = item.BillValidationTypeDetailId;
                    objBillvlidationDetail.IsActive = true;
                    billvalidationsetup.BillValidationSetupDetails.Add(objBillvlidationDetail);
                }
            }

            if (billvalidationViewModel.Id > 0)
                _billValidationSetupRepository.Update(billvalidationsetup);
            else
                _billValidationSetupRepository.Add(billvalidationsetup);
            await _billValidationSetupRepository.Save();

            baseViewModel.Data = billvalidationViewModel.Id;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<BillValidationSetupTariffCategory> GetBillValidationById(int Id)
        {
            return _billValidationSetupRepository.GetBillValidationById(Id);
        }

        public async Task<IList<BillValidationSetupTariffCategory>> GetAllBillValidation(BaseSearchShortParams paramsObj)
        {
            return _billValidationSetupRepository.GetAllBillValidation(paramsObj);
        }
    }
}
