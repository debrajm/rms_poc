using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.NCMS;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using HotChocolate.Authorization;
using Microsoft.AspNetCore.Mvc;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Controllers.Imports;
using Newtonsoft.Json;
//using Microsoft.AspNetCore.Authorization;

namespace EsaySoft.Rms.API.Controllers.NCMS
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ApplicationController : BaseApiController
    {
        private readonly ILogger<ApplicationController> _logger;
        private readonly IApplicationService _applicationService;
        private readonly ILookupService _lookupService;
        public ApplicationController(IApplicationService applicationService, ILogger<ApplicationController> logger, IHttpContextAccessor httpContextAccessor,
            TokenOptions tokenOptions, ILookupService lookupService) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _applicationService = applicationService;
            _lookupService = lookupService;
        }

        /// <summary>
        /// Save New Application
        /// </summary>
        /// <param name="newApplicationVM"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddApplication")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddApplication([FromForm] string data, [FromForm] ApplicationDocuments document)
        {
            var applicationViewModel = JsonConvert.DeserializeObject<ApplicationViewModel>(data);
            long applicationId = await _applicationService.SaveNewApplication(applicationViewModel, document);
            if (applicationId <= default(int))
                return BadRequest(ApiResponse<long>.ErrorResponse("Failed to save the application."));


            var response = ApiResponse<long>.SuccessResponse(applicationId);
            return Ok(response);
        }

        /// <summary>
        /// Bind Type Dropdown
        /// </summary>
        /// <param name="Meter_type"></param>
        /// <returns></returns>
        [HttpGet, Route("GetLookupByLookupCategory")]
        public async Task<IActionResult> GetLookupByLookupCategory(string CategoryType)
        {
            var result = await _applicationService.GetLookupByLookupCategory(CategoryType);
            var response = ApiResponse<IList<LookupViewModel>>.SuccessResponse(result);
            return Ok(response);
        }

        /// <summary>
        /// Get All Applications
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetNearestConsumerId")]
        public async Task<IActionResult> GetNearestConsumerId(string? consumerid)
        {
            var result = await _applicationService.GetNearestConsumerId(consumerid);
            var response = ApiResponse<IList<string>>.SuccessResponse(result);
            return Ok(response);
        }

        /// <summary>
        /// Bind Type Dropdown
        /// </summary>
        /// <param name="CountryText"></param>
        /// <returns></returns>
        [HttpGet, Route("GetCountryNames")]
        public async Task<IActionResult> GetCountryNames(string? CountryText)
        {
            var result = await _applicationService.GetCountryNames(CountryText);
            var response = ApiResponse<IList<CountryViewModel>>.SuccessResponse(result);
            return Ok(response);
        }

        /// <summary>
        /// Bind Type Dropdown
        /// </summary>
        /// <param name="StateText"></param>
        /// <returns></returns>
        [HttpGet, Route("GetStatesNames")]
        public async Task<IActionResult> GetStatesNames(string? StateText, int countryId = 0)
        {
            var result = await _applicationService.GetStatesNames(StateText, countryId);
            var response = ApiResponse<IList<StateViewModel>>.SuccessResponse(result);
            return Ok(response);
        }

        /// <summary>
        /// Get City Names
        /// </summary>
        /// <param name="CityText"></param>
        /// <returns></returns>
        [HttpGet, Route("GetCityNames")]
        public async Task<IActionResult> GetCityNames(string? CityText, int stateId = 0)
        {
            var result = await _applicationService.GetCityNames(CityText, stateId);
            var response = ApiResponse<IList<CityViewModel>>.SuccessResponse(result);
            return Ok(response);
        }

        [HttpGet, Route("GetStreetNames")]
        public async Task<IActionResult> GetStreetNames(string? StreetText, int cityId = 0)
        {
            var result = await _applicationService.GetStreetNames(StreetText, cityId);
            var response = ApiResponse<IList<StreetViewModel>>.SuccessResponse(result);
            return Ok(response);
        }

        /// <summary>
        /// Get Office Seletion by Consumer Id
        /// </summary>
        /// <param name="Consumer Id></param>
        /// <returns></returns>
        [HttpGet, Route("GetOfficeSelectionByConsumerId")]
        public async Task<IActionResult> GetOfficeSelectionByConsumerId(long ConsumerId)
        {
            var result = await _applicationService.GetOfficeSelectionByConsumerId(ConsumerId);
            var response = ApiResponse<IList<AdminHierarchyViewModel>>.SuccessResponse(result);
            return Ok(response);
        }

        [HttpPost, Route("GetApplications")]
        public async Task<IActionResult> GetApplications(BaseSearchShortParams paramsObj)
        {
            var result = await _applicationService.GetApplications(paramsObj, null);
            var response = ApiResponse<IList<ApplicationViewModelv1>>.SuccessResponse(result.Item1, result.count);
            return Ok(response);
        }

        [HttpPost, Route("GetApplicationsByApplicationStatus")]
        public async Task<IActionResult> GetApplicationsByApplicationStatus(BaseSearchShortParams paramsObj, string applicationStatus)
        {
            var result = await _applicationService.GetApplications(paramsObj, applicationStatus);
            var response = ApiResponse<IList<ApplicationViewModelv1>>.SuccessResponse(result.Item1, result.count);
            return Ok(response);
        }

        [HttpPost, Route("GetApplicationsForSystemVerification")]
        public async Task<IActionResult> GetApplicationsForSystemVerification(BaseSearchShortParams paramsObj)
        {
            var applicationStatus = EnumApplicationStatus.Application_Create.ToString();
            var result = await _applicationService.GetApplications(paramsObj, applicationStatus);
            var response = ApiResponse<IList<ApplicationViewModelv1>>.SuccessResponse(result.Item1, result.count);
            return Ok(response);
        }

        [HttpPost, Route("GetApplicationsForFieldInspection")]
        public async Task<IActionResult> GetApplicationsForFieldInspection(BaseSearchShortParams paramsObj)
        {
            var applicationStatus = EnumApplicationStatus.System_Verification_Accept.ToString();
            var result = await _applicationService.GetApplications(paramsObj, applicationStatus);
            var response = ApiResponse<IList<ApplicationViewModelv1>>.SuccessResponse(result.Item1, result.count);
            return Ok(response);
        }


        [HttpGet, Route("GetApplicationByApplicationId")]
        public async Task<IActionResult> GetApplicationByApplicationId(int applicationId)
        {
            var result = await _applicationService.GetApplicationByApplicationId(applicationId);
            var response = ApiResponse<IList<ApplicationViewModel>>.SuccessResponse(result);
            return Ok(response);
        }

        [HttpPost, Route("ServiceVerificationStatusChange")]
        public async Task<IActionResult> ServiceVerificationStatusChange(ApplicationStatusViewModel applicationStatusViewModel)
        {
            var result = await _applicationService.ServiceVerificationStatusChange(applicationStatusViewModel);
            var response = ApiResponse<long>.SuccessResponse(result);
            return Ok(response);
        }

        [HttpPost, Route("FieldInspectionStatusChange")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> FieldInspectionStatusChange([FromForm] ApplicationStatusViewModelV2 applicationStatusViewModelV2)
        {
            var result = await _applicationService.FieldInspectionStatusChange(applicationStatusViewModelV2);
            var response = ApiResponse<long>.SuccessResponse(result);
            return Ok(response);
        }

        [HttpGet, Route("GetApplicationStatusByLookupCategory")]
        public async Task<IActionResult> GetApplicationStatusByLookupCategory()
        {
            string LookupCategory = EnumStatusCategory.APPLICATION_STATUS.ToString();
            var result = await _lookupService.GetLookupbyLookupCategory(LookupCategory);
            var response = ApiResponse<IList<LookupViewModelV2>>.SuccessResponse(result);
            return Ok(response);

        }

    }
}
