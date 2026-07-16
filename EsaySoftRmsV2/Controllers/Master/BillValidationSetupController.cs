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
    public class BillValidationSetupController : BaseApiController
    {
        private readonly IBillValidationSetupService _billValidationSetupService;
        private readonly ILogger<BillValidationSetupController> _logger;

        public BillValidationSetupController(IBillValidationSetupService billValidationSetupService, ILogger<BillValidationSetupController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _billValidationSetupService = billValidationSetupService;
            _logger = logger;
        }

        /// <summary>
        /// Save Bill Setup record
        /// </summary>
        /// <param name="ledgerViewModels"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveBillValidationSetup")]
        public async Task<IActionResult> SaveBillValidationSetup(BillValidationSetupViewModel bstVM)
        {
            return Ok(await _billValidationSetupService.SaveBillValidationSetup(bstVM));
        }
        /// <summary>
        /// Get Ledger By Id
        /// </summary>
        /// <param name="GetLedgerById"></param>
        /// <returns></returns>
        [HttpGet, Route("GetBillValidationById")]
        public async Task<IActionResult> GetBillValidationById(int Id)
        {
            return Ok(await _billValidationSetupService.GetBillValidationById(Id));
        }

        /// <summary>
        /// Get All Billsetup
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllBillValidation")]
        public async Task<IActionResult> GetAllBillValidation(BaseSearchShortParams paramsObj)
        {
            return Ok(await _billValidationSetupService.GetAllBillValidation(paramsObj));
        }
    }
}
