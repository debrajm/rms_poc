using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProcessTypeSettingController : BaseApiController
    {
        private readonly IProcessTypeSettingService _processCreationDetailService;
        private readonly ILogger<ProcessTypeSettingController> _logger;
        public ProcessTypeSettingController(IProcessTypeSettingService processCreationDetailService, ILogger<ProcessTypeSettingController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _processCreationDetailService = processCreationDetailService;
            _logger = logger;
        }

        ///// <summary>
        ///// Get List of Process Types
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet, Route("GetAllProcessTypes")]
        //public async Task<IActionResult> GetAllProcessTypes()
        //{
        //   return Ok(await _processCreationDetailService.GetAllProcesstypes());
        //}

        /// <summary>
        /// Get List of Process Settings
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllProcessSettings")]
        public async Task<IActionResult> GetAllProcessSettings()
        {
            return Ok(await _processCreationDetailService.GetProcessSettings());
        }

        /// <summary>
        /// Get List of Process Setting by id
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllProcessSetting")]
        public async Task<IActionResult> GetAllProcessSetting(int id)
        {
            return Ok(await _processCreationDetailService.GetProcesstypesetting(id));
        }

        /// <summary>
        /// Save Process Type record
        /// </summary>
        /// <param name="rateslabViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveProcessSetting")]
        public async Task<IActionResult> SaveProcessSetting(ProcessTypeSettingViewModel model)
        {
            return Ok(await _processCreationDetailService.SaveProcessCreationData(model));
        }

        /// <summary>
        /// Delete Process Type record
        /// </summary>
        /// <param name="rateslabId"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteProcessTypeSetting")]
        public async Task<IActionResult> DeleteProcessTypeSetting(int id, int loggedInUser)
        {
            return Ok(await _processCreationDetailService.DeleteProcesstypesetting(id, loggedInUser));
        }
    }
}
