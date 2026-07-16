using AutoMapper;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.NCMS;
using EsaySoft.Rms.API.Service.IService.NCMS;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.Service.MasterService;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using static System.Net.Mime.MediaTypeNames;

namespace EsaySoft.Rms.API.Service.Service.NCMS
{
    public class ApplicationService : IApplicationService
    {
        private IApplicationRepository _applicationRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly ILogger<FinancialYearService> _logger;
        private readonly IMapper _mapper;
        private IApplicantRepository _applicantRepository;
        private IApplicantAddressRepository _applicantAddressRepository;
        private IApplicationDocumentRepository _applicationDocumentRepository;
        private IApplicationStatusRepository _applicationStatusRepository;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private IServiceVerificationRepository _serviceVerificationRepository;
        private IFieldInspectionRepository _fieldInspectionRepository;
        private ILookupRepository _lookupRepository;
        private readonly string _fileStoragePath;
        private readonly string _directoryName;
        private IFileProcessService _fileProcessService;
        public ApplicationService(IApplicationRepository applicationRepository, ISignedInUserService signedInUserService,
            ILogger<FinancialYearService> logger, IMapper mapper, IApplicantRepository applicantRepository, IApplicantAddressRepository applicantAddressRepository,
            IApplicationDocumentRepository applicationDocumentRepository, IApplicationStatusRepository applicationStatusRepository, IGeneticDataProcessService genericMethodUtility, IServiceVerificationRepository serviceVerificationRepository,
            IFieldInspectionRepository fieldInspectionRepository, ILookupRepository lookupRepository, IConfiguration configuration, IFileProcessService fileProcessService)
        {
            _applicationRepository = applicationRepository;
            _logger = logger;
            _signedInUserService = signedInUserService;
            _mapper = mapper;
            _applicantRepository = applicantRepository;
            _applicantAddressRepository = applicantAddressRepository;
            _applicationDocumentRepository = applicationDocumentRepository;
            _applicationStatusRepository = applicationStatusRepository;
            _genericMethodUtility = genericMethodUtility;
            _serviceVerificationRepository = serviceVerificationRepository;
            _fieldInspectionRepository = fieldInspectionRepository;
            _lookupRepository = lookupRepository;
            _fileStoragePath = configuration["FileStorage:Path"];
            _directoryName = configuration["FileStorage:Directory2Path"];
            _fileProcessService = fileProcessService;
        }


        public async Task<long> SaveNewApplication(ApplicationViewModel applicationViewModel, ApplicationDocuments applicationDocuments)
        {
            var applicationStatus = EnumApplicationStatus.Application_Create.ToString();
            var status = await _lookupRepository.GetLookupBySyscode(applicationStatus!);
            applicationViewModel.ApplicationStatusId = status.Id;

            long applicantId = await SaveApplicantInfo(applicationViewModel.Applicant);
            (long applicationId, string applicationNumber) = await SaveApplicationInfo(applicationViewModel, applicantId);
            await SaveApplicantAddresses(applicationViewModel.Applicant.ApplicantAddresses, applicantId);
            await SaveApplicationDocuments(applicationId, applicationDocuments, applicationNumber);
            long AplicationStatusId = await SaveApplicationStatus(applicationId, status.Id);

            return applicationId;

        }

        public async Task<long> SaveApplicantInfo(ApplicantViewModel applicantViewModel)
        {
            applicantViewModel.IsActive = true;
            applicantViewModel.IsDeleted = false;
            applicantViewModel.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            var applicant = _mapper.Map<Applicant>(applicantViewModel);

            _applicantRepository.Add(applicant);
            await _applicantRepository.Save();
            return applicant.ApplicantId;
        }

        public async Task<(long applicationId, string applicationNumber)> SaveApplicationInfo(ApplicationViewModel applicationViewModel, long ApplicantId)
        {
            string appNumber = "AZN" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();

            var application = new DataAccessLayer.Models.NCMS.Application
            {
                ApplicantId = ApplicantId,
                ApplicationDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                ApplicationStatusId = applicationViewModel.ApplicationStatusId,
                ApplicationNumber = appNumber ?? string.Empty,
                IsActive = true,
                IsDeleted = false,
                CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                Createdby = _signedInUserService.CurrentUserName(),
                ConnectionTypeId = applicationViewModel.ConnectionTypeId ?? 0,
                LoadTypeId = applicationViewModel.LoadTypeId ?? 0,
                NetMeter = applicationViewModel.NetMeter,
                OfficeSelectionId = applicationViewModel.OfficeSelectionId ?? 0,
                Phase = applicationViewModel.Phase ?? string.Empty,
                PurposeSupplyId = applicationViewModel.PurposeSupplyId ?? 0,
                SupplyTypeId = applicationViewModel.SupplyTypeId ?? 0,
                TariffCategoryId = applicationViewModel.TariffCategoryId ?? 0,
                ExistingConnectionId = applicationViewModel.ExistingConnectionId ?? string.Empty
            };

            _applicationRepository.Add(application);
            await _applicationRepository.Save();

            return (application.ApplicationId, application.ApplicationNumber);

        }

        public async Task SaveApplicantAddresses(ICollection<ApplicantAddressViewModel> applicantAddressViewModels, long ApplicantId)
        {
            foreach (var item in applicantAddressViewModels)
            {
                item.ApplicantId = ApplicantId;
                item.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                item.IsDeleted = false;
                item.IsActive = true;
            }
            var applicantAddress = _mapper.Map<List<ApplicantAddress>>(applicantAddressViewModels);

            _applicantAddressRepository.AddRange(applicantAddress);
            await _applicantAddressRepository.Save();
        }

        public async Task SaveApplicationDocuments(long applicationId, ApplicationDocuments documents, string applicationNumber)
        {
            List<ApplicationDocumentViewModel> applicationDocumentViewModel = new List<ApplicationDocumentViewModel>();

            string DirectoryPath = Path.Combine(_fileStoragePath, _directoryName, applicationNumber);

            if (documents.Documents != null && documents.Documents.Count > 0)
            {

                foreach (var document in documents.Documents)
                {

                    var result = await _fileProcessService.SaveFileAsync(document, DirectoryPath);
                    if (result != null && result.Success)
                    {
                        var DocumentDetail = new ApplicationDocumentViewModel
                        {
                            ApplicationId = applicationId,
                            DocumentName = result.FileName,
                            DocumentSize = document.Length,
                            UploadedDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                            DocumentPath = result.SavedPath,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)

                        };
                        applicationDocumentViewModel.Add(DocumentDetail);
                    }
                }
            }

            var applicantDocuments = _mapper.Map<List<ApplicationDocument>>(applicationDocumentViewModel);

            _applicationDocumentRepository.AddRange(applicantDocuments);
            await _applicationDocumentRepository.Save();
        }

        public async Task<long> SaveApplicationStatus(long ApplicationId, int StatusId)
        {
            var ApplicationStatus = new ApplicationStatus
            {
                ApplicationId = ApplicationId,
                StatusId = StatusId,
                Remarks = "Record Created",
                CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                Createdby = _signedInUserService.CurrentUserName()

            };

            _applicationStatusRepository.Add(ApplicationStatus);
            await _applicationStatusRepository.Save();

            return ApplicationStatus.ApplicationStatusId;
        }

        public async Task<IList<LookupViewModel>> GetLookupByLookupCategory(string type)
        {
            var lookupList = await _applicationRepository.GetLookupByLookupCategory(type);
            var result = _mapper.Map<IList<LookupViewModel>>(lookupList);
            return result;
        }

        public async Task<IList<string>> GetNearestConsumerId(string? consumerid)
        {
            return await _applicationRepository.GetNearestConsumerId(consumerid);
        }

        public async Task<IList<CountryViewModel>> GetCountryNames(string? countryText)
        {
            var countryList = await _applicationRepository.GetCountryNames(countryText);
            var result = _mapper.Map<IList<CountryViewModel>>(countryList);
            return result;
        }

        public async Task<IList<StateViewModel>> GetStatesNames(string? StateText, int countryId)
        {
            var stateList = await _applicationRepository.GetStatesNames(StateText, countryId);
            var result = _mapper.Map<IList<StateViewModel>>(stateList);
            return result;
        }

        public async Task<IList<CityViewModel>> GetCityNames(string? CityText, int stateId)
        {
            var cityList = await _applicationRepository.GetCityNames(CityText, stateId);
            var result = _mapper.Map<IList<CityViewModel>>(cityList);
            return result;
        }

        public async Task<IList<StreetViewModel>> GetStreetNames(string? StreetText, int cityId)
        {
            var streetList = await _applicationRepository.GetStreetNames(StreetText, cityId);
            var result = _mapper.Map<IList<StreetViewModel>>(streetList);
            return result;
        }

        public async Task<IList<AdminHierarchyViewModel>> GetOfficeSelectionByConsumerId(long ConsumerId)
        {
            var list = await _applicationRepository.GetOfficeSelectionByConsumerId(ConsumerId);
            var result = _mapper.Map<IList<AdminHierarchyViewModel>>(list);
            return result;
        }

        public async Task<int> ApplicationStatusChange(ApplicationStatusViewModel applicationStatusViewModel)
        {
            var ApplicationStatus = new ApplicationStatus
            {
                ApplicationId = applicationStatusViewModel.ApplicationId,
                CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                StatusId = (int)(applicationStatusViewModel.StatusId),
                Remarks = applicationStatusViewModel.Remarks ?? string.Empty

            };
            _applicationStatusRepository.Add(ApplicationStatus);
            await _applicationStatusRepository.Save();

            return ApplicationStatus.ApplicationStatusId;
        }
        public async Task<(IList<ApplicationViewModelv1>, int count)> GetApplications(BaseSearchShortParams paramsObj, string? applicationStatus = null)
        {
            applicationStatus = applicationStatus == null ? EnumApplicationStatus.Application_Create.ToString() : applicationStatus;
            var status = await _lookupRepository.GetLookupBySyscode(applicationStatus!);
            var data = await _applicationRepository.GetApplications(paramsObj, status.Id);
            var result = _mapper.Map<List<ApplicationViewModelv1>>(data.Item1);
            return (result, data.count);
        }

        public async Task<IList<ApplicationViewModel>> GetApplicationByApplicationId(int applicationId)
        {
            var data = await _applicationRepository.GetApplicationByApplicationId(applicationId);
            var result = _mapper.Map<List<ApplicationViewModel>>(data);
            return result;
        }


        public async Task<long> ServiceVerificationStatusChange(ApplicationStatusViewModel applicationStatusViewModel)
        {
            // Insert record in ApplicationStatus Table             
            int ApplicationStatusId = await ApplicationStatusChange(applicationStatusViewModel);

            //Update records in Application table
            string ApplicationNumber = await UpdateApplicationStatus(applicationStatusViewModel.ApplicationId, applicationStatusViewModel.StatusId);

            //Insert record in the Service Verification Table
            var ServiceVerification = new ServiceVerification
            {
                ApplicationId = applicationStatusViewModel.ApplicationId,
                ActionBy = _signedInUserService.CurrentUserFullName(),
                ActionDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                StatusId = (int)(applicationStatusViewModel.StatusId),
                Remarks = applicationStatusViewModel.Remarks ?? string.Empty

            };
            _serviceVerificationRepository.Add(ServiceVerification);
            await _serviceVerificationRepository.Save();

            return ServiceVerification.ServiceVerificationId;

        }

        public async Task<long> FieldInspectionStatusChange(ApplicationStatusViewModelV2 applicationStatusViewModelV2)
        {
            string extension = string.Empty;
            int StatusId = applicationStatusViewModelV2.StatusId;
            List<ApplicationDocumentViewModel> applicationDocumentViewModel = new List<ApplicationDocumentViewModel>();
            var DocumentIds = new List<long>();

            // Insert record in ApplicationStatus Table
            int ApplicationStatusId = await ApplicationStatusChange(applicationStatusViewModelV2);

            //Update records in Application table
            string ApplicationNumber = await UpdateApplicationStatus(applicationStatusViewModelV2.ApplicationId, StatusId);

            //Insert record in document table and Copy the file in the specified folder
            if (applicationStatusViewModelV2.Documents != null && applicationStatusViewModelV2.Documents.Count > 0)
            {
                string DirectoryPath = Path.Combine(_fileStoragePath, _directoryName, ApplicationNumber);

                foreach (var item in applicationStatusViewModelV2.Documents)
                {
                    FileSaveResult fileSaveResult = await _fileProcessService.SaveFileAsync(item, DirectoryPath);

                    var DocumentDetail = new ApplicationDocumentViewModel
                    {
                        ApplicationId = applicationStatusViewModelV2.ApplicationId,
                        DocumentName = fileSaveResult.FileName,
                        DocumentSize = item.Length,
                        UploadedDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                        DocumentPath = fileSaveResult.SavedPath
                    };

                    applicationDocumentViewModel.Add(DocumentDetail);
                }

                var applicantionDocuments = _mapper.Map<List<ApplicationDocument>>(applicationDocumentViewModel);

                _applicationDocumentRepository.AddRange(applicantionDocuments);
                await _applicationDocumentRepository.Save();

                DocumentIds = applicantionDocuments.Select(x => x.DocumentId).ToList();

            }

            // Insert record in Field Inspection Table
            var FieldInspection = new FieldInspection
            {
                ApplicationId = applicationStatusViewModelV2.ApplicationId,
                ActionBy = _signedInUserService.CurrentUserFullName(),
                ActionDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                StatusId = (int)(applicationStatusViewModelV2.StatusId),
                Remarks = applicationStatusViewModelV2.Remarks ?? string.Empty,
                DocumentId1 = DocumentIds.Count > 0 && DocumentIds[0] > 0 ? DocumentIds[0] : null,
                DocumentId2 = DocumentIds.Count > 1 && DocumentIds[1] > 0 ? DocumentIds[1] : null,
                DocumentId3 = DocumentIds.Count > 2 && DocumentIds[2] > 0 ? DocumentIds[2] : null,
                DocumentId4 = DocumentIds.Count > 3 && DocumentIds[3] > 0 ? DocumentIds[3] : null,
                DocumentId5 = DocumentIds.Count > 4 && DocumentIds[4] > 0 ? DocumentIds[4] : null
            };
            _fieldInspectionRepository.Add(FieldInspection);
            await _fieldInspectionRepository.Save();

            return FieldInspection.FieldInspecionId;

        }

        private async Task<string> UpdateApplicationStatus(long ApplicationId, int StatusId)
        {
            //Update records in Application table
            var ApplicationDetails = await _applicationRepository.GetApplicationByApplicationIdV2(ApplicationId);
            if (ApplicationDetails != null)
            {
                ApplicationDetails.ApplicationStatusId = StatusId;         //ApplicationStatusId;
            }
            _applicationRepository.Update(ApplicationDetails);
            await _applicationRepository.Save();
            return ApplicationDetails.ApplicationNumber;
        }


    }
}
