using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Job;
using EsaySoft.Rms.API.Service.IService.Security;

namespace EsaySoft.Rms.API.Service.Service.JobService
{
    public class IntegrationService : IIntegrationService
    {
        private readonly IConsumerRepository _consumerRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly ICRMSPaymentInfoRepository _paymentInfoRepository;
        private readonly IAPIIntegrationService _apiIntegrationService;
        private readonly APIAuthSettings _apiAuthSettings;
        private readonly IIntegrationAPIDetailRepository _integrationAPIDetailRepository;
        private readonly IPersonRepository _personRepository;
        private readonly IConsumerChangeHistoryRepository _consumerChangeHistoryRepository;
        private readonly IConsumerSupplyInfoRepository _consumerSupplyInfoRepository;
        private readonly IBillingHeaderRepository _billingHeaderRepository;
        private readonly IConsumerConnectionHistoryRepository _consumerConnectionHistory;
        private readonly ITariffCategoryRepository _tariffcategoryRepository;

        public IntegrationService(IConsumerRepository consumerRepository, ISignedInUserService signedInUserService, ICRMSPaymentInfoRepository paymentInfoRepository, IAPIIntegrationService apiIntegrationService,
                                    APIAuthSettings aPIAuthSettings, IIntegrationAPIDetailRepository integrationAPIDetailRepository, IPersonRepository personRepository,
                                    IConsumerChangeHistoryRepository consumerChangeHistoryRepository, IConsumerSupplyInfoRepository consumerSupplyInfoRepository, IBillingHeaderRepository billingHeaderRepository,
                                    IConsumerConnectionHistoryRepository consumerConnectionHistory, ITariffCategoryRepository tariffcategoryRepository)
        {
            _consumerRepository = consumerRepository;
            _signedInUserService = signedInUserService;
            _paymentInfoRepository = paymentInfoRepository;
            _apiIntegrationService = apiIntegrationService;
            _apiAuthSettings = aPIAuthSettings;
            _integrationAPIDetailRepository = integrationAPIDetailRepository;
            _personRepository = personRepository;
            _consumerChangeHistoryRepository = consumerChangeHistoryRepository;
            _consumerSupplyInfoRepository = consumerSupplyInfoRepository;
            _billingHeaderRepository = billingHeaderRepository;
            _consumerConnectionHistory = consumerConnectionHistory;
            _tariffcategoryRepository = tariffcategoryRepository;
        }

        /// <summary>
        /// Method to get consumer address info by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ConsumerAddressDataViewModel> GetConsumerAddressInfoByConsumerNo(string consumerNo)
        {
            return await _consumerRepository.GetConsumerAddressInfoByConsumerNo(consumerNo);
        }

        /// <summary>
        /// Method for Consumer Due Bill Details by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerDueBillDetailsViewModel> GetConsumerDueBillDetails(string consumerNo)
        {
            return await _billingHeaderRepository.GetConsumerDueBillDetails(consumerNo);
        }

        /// <summary>
        /// Method to get consumer info by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerDataViewModel> GetConsumerInfoByConsumerNo(string consumerNo)
        {
            return await _consumerRepository.GetConsumerInfoByConsumerNo(consumerNo);
        }

        /// <summary>
        /// Method to get consumer tariff data by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerTariffDataViewModel> GetConsumerTariffInfoByConsumerNo(string consumerNo)
        {
            return await _consumerSupplyInfoRepository.GetConsumerTariffInfoByConsumerNo(consumerNo);
        }

        /// <summary>
        /// Method to update consumer address correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<long> UpdateConsumerAddressCorrectionData(ConsumerAddressCorrectionViewModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model), "Consumer name correction model cannot be null.");

            var missing = new List<string>();
            if (model.ConsumerId <= 0) missing.Add(nameof(model.ConsumerId));
            if (string.IsNullOrWhiteSpace(model.ConsumerNo)) missing.Add(nameof(model.ConsumerNo));
            if (string.IsNullOrWhiteSpace(model.AddressLine1)) missing.Add(nameof(model.AddressLine1));
            if (string.IsNullOrWhiteSpace(model.Country)) missing.Add(nameof(model.Country));
            if (string.IsNullOrWhiteSpace(model.PostalCode)) missing.Add(nameof(model.PostalCode));
            if (string.IsNullOrWhiteSpace(model.TownVillage)) missing.Add(nameof(model.TownVillage));
            if (string.IsNullOrWhiteSpace(model.District)) missing.Add(nameof(model.District));
            if (string.IsNullOrWhiteSpace(model.State)) missing.Add(nameof(model.State));

            if (missing.Any())
                throw new ArgumentException($"Invalid consumer name correction data. Missing or invalid: {string.Join(", ", missing)}");

            var _consumer = await _consumerRepository.GetOnlyConsumers(model.ConsumerId);
            if (_consumer == null)
                throw new InvalidOperationException($"Consumer with ID {model.ConsumerId} does not exist.");

            var _person = await _personRepository.GetById((long)_consumer.PersonId);

            #region Create Change History Data
            this.SaveConsumerChangeHistory(model, "Address", _person.FullName, model.FullAddress, "Consumer address correction");
            await _consumerChangeHistoryRepository.Save();
            #endregion

            #region Update Person Address
            _person.AddressLine1 = !string.IsNullOrEmpty(model.AddressLine1) ? model.AddressLine1 : _person.AddressLine1;
            _person.AddressLine2 = !string.IsNullOrEmpty(model.AddressLine2) ? model.AddressLine1 : _person.AddressLine2;
            _person.HouseNo = !string.IsNullOrEmpty(model.HouseNo) ? model.AddressLine1 : _person.HouseNo;
            _person.Landmark = !string.IsNullOrEmpty(model.Landmark) ? model.AddressLine1 : _person.Landmark;
            _person.CountryName = !string.IsNullOrEmpty(model.Country) ? model.AddressLine1 : _person.CountryName;
            _person.PostalCode = !string.IsNullOrEmpty(model.PostalCode) ? model.AddressLine1 : _person.PostalCode;
            _person.TownVillage = !string.IsNullOrEmpty(model.TownVillage) ? model.AddressLine1 : _person.TownVillage;
            _person.District = !string.IsNullOrEmpty(model.District) ? model.AddressLine1 : _person.District;
            _person.StateName = !string.IsNullOrEmpty(model.State) ? model.AddressLine1 : _person.StateName;
            _person.CountryId = model.CountryId > 0 ? model.CountryId : _person.CountryId;
            _person.StateId = model.StateId > 0 ? model.StateId : _person.StateId;
            _person.CityId = model.DistrictId > 0 ? model.DistrictId : _person.CityId;
            _person.StreetId = model.TownVillageId > 0 ? model.TownVillageId : _person.StreetId;
            _person.FullAddress = !string.IsNullOrEmpty(model.FullAddress) ? model.AddressLine1 : _person.FullAddress;
            _person.UpdatedOn = DateTime.UtcNow;
            _person.Updatedby = _signedInUserService.CurrentUserName();
            _personRepository.Update(_person);
            await _personRepository.Save();
            #endregion

            return _consumer.Consumerid;
        }

        /// <summary>
        /// Method to update consumer email correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<long> UpdateConsumerEmailCorrectionData(ConsumerEmailCorrectionViewModel model)
        {
            var _consumer = await _consumerRepository.GetOnlyConsumers(model.ConsumerId);
            if (_consumer == null)
                throw new InvalidOperationException($"Consumer with ID {model.ConsumerId} does not exist.");

            var _currentEmail = _consumer.Person.EmailId;

            #region Create Change History Data
            this.SaveConsumerChangeHistory(model, "Email", _currentEmail, model.Email, "Consumer email correction");
            await _consumerChangeHistoryRepository.Save();
            #endregion

            #region Consumer Update
            var _person = await _personRepository.GetById((long)_consumer.PersonId);
            _person.EmailId = model.Email;
            _person.UpdatedOn = DateTime.UtcNow;
            _personRepository.Update(_person);
            await _personRepository.Save();
            #endregion

            return _consumer.Consumerid;
        }

        /// <summary>
        /// Method to update consumer mobile correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<long> UpdateConsumerMobileCorrectionData(ConsumerMobileCorrectionViewModel model)
        {
            var _consumer = await _consumerRepository.GetOnlyConsumers(model.ConsumerId);
            if (_consumer == null)
                throw new InvalidOperationException($"Consumer with ID {model.ConsumerId} does not exist.");

            var _currentMobileNo = _consumer.Person.PhoneNo;

            #region Create Change History Data
            this.SaveConsumerChangeHistory(model, "Mobile No", _currentMobileNo, model.Mobileno, "Consumer mobile number correction");
            await _consumerChangeHistoryRepository.Save();
            #endregion

            #region Consumer Update
            var _person = await _personRepository.GetById((long)_consumer.PersonId);
            _person.MobileNo = model.Mobileno;
            _person.Updatedby = _signedInUserService.CurrentUserName();
            _person.UpdatedOn = DateTime.UtcNow;
            _consumerRepository.Update(_consumer);
            await _personRepository.Save();
            #endregion

            return _consumer.Consumerid;
        }

        /// <summary>
        /// Method to update consumer name correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<long> UpdateConsumerNameCorrectionData(ConsumerNameCorrectionViewModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model), "Consumer name correction model cannot be null.");

            var missing = new List<string>();
            if (model.ConsumerId <= 0) missing.Add(nameof(model.ConsumerId));
            if (string.IsNullOrWhiteSpace(model.ConsumerNo)) missing.Add(nameof(model.ConsumerNo));
            if (string.IsNullOrWhiteSpace(model.FirstName)) missing.Add(nameof(model.FirstName));
            if (string.IsNullOrWhiteSpace(model.FullName)) missing.Add(nameof(model.FullName));

            if (missing.Any())
                throw new ArgumentException($"Invalid consumer name correction data. Missing or invalid: {string.Join(", ", missing)}");

            var _consumer = await _consumerRepository.GetOnlyConsumers(model.ConsumerId);
            if (_consumer == null)
                throw new InvalidOperationException($"Consumer with ID {model.ConsumerId} does not exist.");
            var _currentConsumerName = _consumer.Fullname;

            #region Create Change History Data
            this.SaveConsumerChangeHistory(model, "Full Name", _consumer.Fullname, model.FullName, "Consumer name correction");
            await _consumerChangeHistoryRepository.Save();
            #endregion

            #region Consumer Update
            _consumer.Fullname = model.FullName;
            _consumer.Updatedby = _signedInUserService.CurrentUserName();
            _consumer.UpdatedOn = DateTime.UtcNow;
            _consumerRepository.Update(_consumer);
            await _consumerRepository.Save();

            #endregion

            #region Person Update
            var _person = await _personRepository.GetById((long)_consumer.PersonId);
            _person.FirstName = model.FirstName;
            _person.LastName = model.LastName;
            _person.FullName = model.FullName;
            _person.UpdatedOn = DateTime.UtcNow;
            _person.Updatedby = _signedInUserService.CurrentUserName();
            _personRepository.Update(_person);
            await _personRepository.Save();

            #endregion

            return _consumer.Consumerid;
        }

        /// <summary>
        /// method to update consumer owner correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<long> UpdateConsumerOwnerCorrectionData(ConsumerOwnerCorrectionViewModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model), "Consumer name correction model cannot be null.");

            var missing = new List<string>();
            if (model.ConsumerId <= 0) missing.Add(nameof(model.ConsumerId));
            if (string.IsNullOrWhiteSpace(model.ConsumerNo)) missing.Add(nameof(model.ConsumerNo));
            if (string.IsNullOrWhiteSpace(model.FirstName)) missing.Add(nameof(model.FirstName));

            if (missing.Any())
                throw new ArgumentException($"Invalid consumer name correction data. Missing or invalid: {string.Join(", ", missing)}");

            var _consumer = await _consumerRepository.GetOnlyConsumers(model.ConsumerId);
            if (_consumer == null)
                throw new InvalidOperationException($"Consumer with ID {model.ConsumerId} does not exist.");

            var _person = await _personRepository.GetById((long)_consumer.PersonId);

            #region Create Change History Data
            this.SaveConsumerChangeHistory(model, "Full Name", _consumer.Fullname, model.FullName, "Consumer Owner Change");
            this.SaveConsumerChangeHistory(model, "Mobile No", _consumer.Person.PhoneNo, model.Mobileno, "Consumer Owner Change");
            this.SaveConsumerChangeHistory(model, "Email", _consumer.Person.EmailId, model.Email, "Consumer Owner Change");
            if (!string.IsNullOrEmpty(model.FullAddress))
                this.SaveConsumerChangeHistory(model, "Address", _person.FullName, model.FullAddress, "Consumer Owner Change");
            await _consumerChangeHistoryRepository.Save();
            #endregion

            #region Consumer Update
            _consumer.Fullname = model.FullName;
            _consumer.Updatedby = _signedInUserService.CurrentUserName();
            _consumer.UpdatedOn = DateTime.UtcNow;
            _consumerRepository.Update(_consumer);
            await _consumerRepository.Save();

            _person.GuardianName = model.GuardianName;
            _person.EmailId = model.Email;
            _person.FirstName = model.FirstName;
            _person.LastName = model.LastName;
            _person.FullName = model.FullName;
            _person.EmailId = model.Email;
            _person.AddressLine1 = !string.IsNullOrEmpty(model.AddressLine1) ? model.AddressLine1 : _person.AddressLine1;
            _person.AddressLine2 = !string.IsNullOrEmpty(model.AddressLine2) ? model.AddressLine1 : _person.AddressLine2;
            _person.HouseNo = !string.IsNullOrEmpty(model.HouseNo) ? model.AddressLine1 : _person.HouseNo;
            _person.Landmark = !string.IsNullOrEmpty(model.Landmark) ? model.AddressLine1 : _person.Landmark;
            _person.CountryName = !string.IsNullOrEmpty(model.Country) ? model.AddressLine1 : _person.CountryName;
            _person.PostalCode = !string.IsNullOrEmpty(model.PostalCode) ? model.AddressLine1 : _person.PostalCode;
            _person.TownVillage = !string.IsNullOrEmpty(model.TownVillage) ? model.AddressLine1 : _person.TownVillage;
            _person.District = !string.IsNullOrEmpty(model.District) ? model.AddressLine1 : _person.District;
            _person.StateName = !string.IsNullOrEmpty(model.State) ? model.AddressLine1 : _person.StateName;
            _person.CountryId = model.CountryId > 0 ? model.CountryId : _person.CountryId;
            _person.StateId = model.StateId > 0 ? model.StateId : _person.StateId;
            _person.CityId = model.CityId > 0 ? model.CityId : _person.CityId;
            _person.StreetId = model.StreetId > 0 ? model.StreetId : _person.StreetId;
            _person.FullAddress = !string.IsNullOrEmpty(model.FullAddress) ? model.AddressLine1 : _person.FullAddress;
            _person.UpdatedOn = DateTime.UtcNow;
            _person.Updatedby = _signedInUserService.CurrentUserName();
            _personRepository.Update(_person);
            await _personRepository.Save();
            #endregion

            return _consumer.Consumerid;
        }

        /// <summary>
        /// Method for updating consumer tariff correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<long> UpdateConsumerTariffCorrectionData(ConsumerTariffCorrectionViewModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model), "Consumer name correction model cannot be null.");

            var missing = new List<string>();
            if (model.ConsumerId <= 0) missing.Add(nameof(model.ConsumerId));
            if (model.TariffCategoryId <= 0) missing.Add(nameof(model.TariffCategoryId));
            if (model.LoadTypeId <= 0) missing.Add(nameof(model.LoadTypeId));
            if (string.IsNullOrWhiteSpace(model.ConsumerNo)) missing.Add(nameof(model.ConsumerNo));
            if (string.IsNullOrWhiteSpace(model.TariffCategory)) missing.Add(nameof(model.TariffCategory));

            if (missing.Any())
                throw new ArgumentException($"Invalid consumer name correction data. Missing or invalid: {string.Join(", ", missing)}");

            var _consumer = await _consumerSupplyInfoRepository.GetByConsumerId(model.ConsumerId);
            if (_consumer == null)
                throw new InvalidOperationException($"Consumer with ID {model.ConsumerId} does not exist.");

            #region Create Change History Data
            this.SaveConsumerChangeHistory(model, "Sanctioned Load", _consumer.SanctionedLoad.ToString(), model.SanctionedLoad.ToString(), "Consumer tariff correction");
            this.SaveConsumerChangeHistory(model, "Connected Load", _consumer.ConnectedLoad.ToString(), model.ConnectedLoad.ToString(), "Consumer tariff correction");
            this.SaveConsumerChangeHistory(model, "Contract Demand", _consumer.ContractDemand.ToString(), model.ContractDemand.ToString(), "Consumer tariff correction");
            this.SaveConsumerChangeHistory(model, "Tariff Category", _consumer.Tariff?.TariffCategoryLongDesc, model.TariffCategory, "Consumer tariff correction");
            await _consumerChangeHistoryRepository.Save();
            #endregion

            var _tariffCategory = await _tariffcategoryRepository.GetByIdAsync(model.TariffCategoryId);

            #region Consumer Supply Update
            _consumer.IsActive = false;
            _consumer.Updatedby = _signedInUserService.CurrentUserName();
            _consumer.UpdatedOn = DateTime.UtcNow;
            _consumerSupplyInfoRepository.Update(_consumer);

            var _newConsumerTariff = new ConsumerSupplyInfo()
            {
                ConsumerId = model.ConsumerId,
                TariffId = model.TariffCategoryId,
                ConnectionTypeId = (int)_tariffCategory.SupplyTypeId,
                VoltageLevel = _consumer.VoltageLevel,
                CategoryId = (int)_tariffCategory.CategoryId,
                Classification = _consumer.Classification,
                PaymentTypeId = (int)_tariffCategory.PrepaidPostpaidType,
                ConnectionStatusId = _consumer.ConnectionStatusId,
                MeterLocationid = _consumer.MeterLocationid,
                ConnectedCTRatio = _consumer.ConnectedCTRatio,
                ConnectedPTRatio = _consumer.ConnectedPTRatio,
                ConnectedTo = _consumer.ConnectedTo,
                ServiceStartDate = _consumer.ServiceStartDate,
                TariffApplicableOn = DateTime.UtcNow,
                LoadTypeId = model.LoadTypeId,
                SanctionedLoad = model.SanctionedLoad,
                ConnectedLoad = model.ConnectedLoad,
                ContractDemand = model.ContractDemand,
                IsActive = true,
                Createdby = _signedInUserService.CurrentUserName(),
                CreatedOn = DateTime.UtcNow
            };
            _consumerSupplyInfoRepository.Add(_newConsumerTariff);
            await _consumerSupplyInfoRepository.Save();

            #endregion

            return _consumer.ConsumerId;
        }

        /// <summary>
        /// method to update consumer temporary disconnection data
        /// </summary>
        /// <param name="model"></param>
        /// <param name="connectionStatus"></param>
        public async Task<long> UpdateConsumerConnectionStatusData(ConsumerConnectionStatusViewModel model, int connectionStatus)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model), "Consumer name correction model cannot be null.");

            var missing = new List<string>();
            if (model.ConsumerId <= 0) missing.Add(nameof(model.ConsumerId));
            if (model.FromDate == null) missing.Add(nameof(model.FromDate));
            if (connectionStatus == (int)(int)ConsumerStatusEnum.TemporarilyDisconnected)
                if (model.ToDate == null) missing.Add(nameof(model.ToDate));
            if (string.IsNullOrEmpty(model.Reason)) missing.Add(nameof(model.Reason));

            if (missing.Any())
                throw new ArgumentException($"Invalid consumer name correction data. Missing or invalid: {string.Join(", ", missing)}");

            var _consumer = await _consumerRepository.GetOnlyConsumers(model.ConsumerId);
            if (_consumer == null)
                throw new InvalidOperationException($"Consumer with ID {model.ConsumerId} does not exist.");

            var _crrentStatus = GetConnectionStatus(_consumer.ConsumerStatus);

            #region Create Change History Data
            this.SaveConsumerChangeHistory(model, "Temporary Disconnection", GetConnectionStatus(_consumer.ConsumerStatus), GetConnectionStatus(connectionStatus), model.Reason);
            await _consumerChangeHistoryRepository.Save();
            #endregion

            #region Consumer Update
            if (model.FromDate.Date <= DateTime.UtcNow.Date)
            {
                _consumer.ConsumerStatus = connectionStatus;
                _consumer.StatusChangeDate = DateTime.SpecifyKind(Convert.ToDateTime(model.FromDate), DateTimeKind.Utc);
                _consumer.Updatedby = _signedInUserService.CurrentUserName();
                _consumer.UpdatedOn = DateTime.UtcNow;
                _consumerRepository.Update(_consumer);
                await _consumerRepository.Save();

                var _consumerSupply = await _consumerSupplyInfoRepository.GetByConsumerId(model.ConsumerId);
                _consumerSupply.ConnectionStatusId = connectionStatus;
                _consumerSupply.Updatedby = _signedInUserService.CurrentUserName();
                _consumerSupply.UpdatedOn = DateTime.UtcNow;
                _consumerSupplyInfoRepository.Update(_consumerSupply);
                await _consumerSupplyInfoRepository.Save();
            }

            var _connectionData = await _consumerConnectionHistory.GetLatestConsumerConnectionStatus(model.ConsumerId);
            if (_connectionData != null)
            {
                _connectionData.ToDate = DateTime.SpecifyKind(Convert.ToDateTime(model.FromDate.AddDays(-1)), DateTimeKind.Utc);
                _connectionData.Updatedby = _signedInUserService.CurrentUserName();
                _connectionData.UpdatedOn = DateTime.UtcNow;
                _connectionData.ServiceRequestNo = model.RequestNo;
                _consumerConnectionHistory.Update(_connectionData);
            }

            var _newConnectionHistory = new ConsumerConnectionHistory()
            {
                ConsumerId = model.ConsumerId,
                ConnectionStatusId = connectionStatus,
                FromDate = DateTime.SpecifyKind(Convert.ToDateTime(model.FromDate), DateTimeKind.Utc),
                ToDate = DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc),
                AppliedToDate = connectionStatus == (int)ConsumerStatusEnum.TemporarilyDisconnected ? DateTime.SpecifyKind(Convert.ToDateTime(model.ToDate), DateTimeKind.Utc) : null,
                Remarks = model.Reason,
                ServiceRequestNo = model.RequestNo,
                Createdby = _signedInUserService.CurrentUserName(),
                CreatedOn = DateTime.UtcNow
            };
            _consumerConnectionHistory.Add(_newConnectionHistory);
            await _consumerConnectionHistory.Save();

            #endregion

            return _consumer.Consumerid;
        }

        /// <summary>
        /// Method to update new connection demand status
        /// </summary>
        /// <param name="crmPaymentInfoId"></param>
        /// <returns></returns>
        public async Task<bool> UpdateNewConnectionDemandStatus(long crmPaymentInfoId)
        {
            var _demandInfo = await _paymentInfoRepository.GetNewConnectioNDemandPaymentInfo(crmPaymentInfoId, _signedInUserService.CurrentUserName());

            if (_demandInfo != null)
            {
                var _apiInfo = await _integrationAPIDetailRepository.GetDataByIntegrationCodeAsync(APIIntegrationDataEnum.UPDATE_NEW_CONNECTION_DEMAND_PAYMENT_STATUS.ToString());
                if (_apiInfo != null)
                {
                    var url = _apiAuthSettings.APIUrl + _apiInfo.APIUrl;

                    var raw = await _apiIntegrationService.InvokeAsync(url, _apiInfo.APIType, _demandInfo);
                }
            }

            return false;
        }

        /// <summary>
        /// Method to update service request demand status
        /// </summary>
        /// <param name="crmPaymentInfoId"></param>
        /// <returns></returns>
        public async Task<bool> UpdateServiceRequestDemandStatus(long crmPaymentInfoId)
        {
            var _demandInfo = await _paymentInfoRepository.GetServiceRequestDemandData(crmPaymentInfoId, _signedInUserService.CurrentUserName());

            if (_demandInfo != null)
            {
                var _apiInfo = await _integrationAPIDetailRepository.GetDataByIntegrationCodeAsync(APIIntegrationDataEnum.UPDATE_SERVICE_REQUEST_DEMAND_PAYMENT_STATUS.ToString());
                if (_apiInfo != null)
                {
                    var url = _apiAuthSettings.APIUrl + _apiInfo.APIUrl;

                    var raw = await _apiIntegrationService.InvokeAsync(url, _apiInfo.APIType, _demandInfo);
                }
            }
            return false;
        }

        #region Private Method
        /// <summary>
        /// method to save consumer change history
        /// </summary>
        /// <param name="viewModel"></param>
        /// <param name="fieldName"></param>
        /// <param name="oldValue"></param>
        /// <param name="newValue"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        private void SaveConsumerChangeHistory(ConsumerChangeManagementViewModel viewModel, string fieldName, string oldValue, string newValue, string remarks)
        {
            var consumerChangeHistory = new ConsumerChangeHistory()
            {
                RequestNo = viewModel.RequestNo,
                RequestDate = viewModel.RequestDate,
                ConsumerId = viewModel.ConsumerId,
                PropertyName = fieldName,
                OldValue = oldValue,
                ChangeValue = newValue,
                ChangedBy = viewModel.ChangedBy ?? _signedInUserService.CurrentUserName(),
                ChangedOn = viewModel.ChangedOn ?? DateTime.UtcNow,
                Remarks = remarks,
                Createdby = _signedInUserService.CurrentUserName(),
            };
            _consumerChangeHistoryRepository.Add(consumerChangeHistory);
        }

        /// <summary>
        /// method for getting connection status description
        /// </summary>
        /// <param name="consumerStatus"></param>
        /// <returns></returns>
        private string GetConnectionStatus(int consumerStatus)
        {
            switch (consumerStatus)
            {
                case (int)ConsumerStatusEnum.Active: return "Active";
                case (int)ConsumerStatusEnum.TemporarilyDisconnected: return "Temporarily Disconnected";
                case (int)ConsumerStatusEnum.PermanentlyDisconnected: return "Permanently Disconnected";
            }
            return string.Empty;
        }
        #endregion
    }
}