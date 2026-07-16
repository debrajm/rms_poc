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
    public class FinancialYearController : BaseApiController
    {
        private readonly IFinancialYearService _financialyearService;
        private readonly ILogger<FinancialYearController> _logger;

        public FinancialYearController(IFinancialYearService financialyearService, ILogger<FinancialYearController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _financialyearService = financialyearService;
        }
        [HttpPost]
        [Route("SaveFinancialYear")]
        public async Task<IActionResult> SaveFinancialYear(FinancialYearViewModel financialYearViewModel)
        {
            return Ok(await _financialyearService.SaveFinancialYear(financialYearViewModel));
        }

        [HttpGet, Route("GetFinancialYearById")]
        public async Task<IActionResult> GetFinancialYearById(int financialYearid)
        {
            return Ok(await _financialyearService.GetFinancialYearById(financialYearid));
        }

        [HttpPost, Route("GetAllFinancialYear")]
        public async Task<IActionResult> GetAllFinancialYear(BaseSearchShortParams paramsObj)
        {
            return Ok(await _financialyearService.GetAllFinancialYear(paramsObj));
        }

        [HttpPost, Route("DeleteFinancialYear")]
        public async Task<IActionResult> DeleteFinancialYear(int finyearId, int loggedInUser)
        {
            return Ok(await _financialyearService.DeleteFinancialYear(finyearId, loggedInUser));
        }


        [HttpPost, Route("GetAllFinancialYearByBillingGroup")]
        public async Task<IActionResult> GetAllFinancialYearByBillingGroup(long billinggroupid)
        {
            return Ok(await _financialyearService.GetAllFinancialYearByBillingGroup(billinggroupid));
        }

        [HttpGet, Route("GetPendngFinyearMonthsByConsumerNo")]
        public async Task<IActionResult> GetPendngFinyearMonthsByConsumerNo(int yearId, string consumerNo)
        {
            return Ok(await _financialyearService.GetPendngFinyearMonthsByConsumerNo(yearId, consumerNo));
        }

        [HttpGet, Route("GetPendngFinyearMonthsByMeterNo")]
        public async Task<IActionResult> GetPendngFinyearMonthsByMeterNo(int yearId, string meterNo)
        {
            return Ok(await _financialyearService.GetPendngFinyearMonthsByMeterNo(yearId, meterNo));
        }
    }
}
