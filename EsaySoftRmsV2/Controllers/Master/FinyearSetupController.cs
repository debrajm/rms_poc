using EsaySoft.Rms.API.DataAccessLayer.Arguments;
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
    public class FinyearSetupController : BaseApiController
    {
        private readonly IFinyearSetupService _finyearSetupService;
        private readonly ILogger<FinyearSetupController> _logger;

        public FinyearSetupController(IFinyearSetupService finyearSetupService, ILogger<FinyearSetupController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _finyearSetupService = finyearSetupService;
        }

        [HttpPost]
        [Route("SaveFinyearSetup")]
        public async Task<IActionResult> SaveFinyearSetup(FinyearSetupViewModel finyearSetupViewModels)
        {
            return Ok(await _finyearSetupService.SaveFinyearSetup(finyearSetupViewModels));
        }

        [HttpGet, Route("GetFinyearSetupById")]
        public async Task<IActionResult> GetFinyearSetupById(int finyearSetupId)
        {
            return Ok(await _finyearSetupService.GetFinyearSetupById(finyearSetupId));
        }

        [HttpPost, Route("GetAllFinyearSetup")]
        public async Task<IActionResult> GetAllFinyearSetup(BaseSearchShortParams paramsObj)
        {
            return Ok(await _finyearSetupService.GetAllFinyearSetup(paramsObj));
        }

        [HttpPost, Route("DeleteFinyearSetup")]
        public async Task<IActionResult> DeleteFinyearSetup(int finyearSetupId, int loggedInUser)
        {
            return Ok(await _finyearSetupService.DeleteFinyearSetup(finyearSetupId, loggedInUser));
        }
    }
}
