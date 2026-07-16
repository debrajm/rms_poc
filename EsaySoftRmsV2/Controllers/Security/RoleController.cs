using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EsaySoft.Rms.API.Controllers.Security
{
    [Route("api/[controller]")]
    [ApiController]

    [Authorize]
    public class RoleController : BaseApiController
    {
        private readonly ILogger<RoleController> _logger;
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService, ILogger<RoleController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _roleService = roleService;
        }

        [HttpGet, Route("GetRoleById")]
        public async Task<IActionResult> GetRoleById(int roleId)
        {
            try
            {
                return Ok(await _roleService.GetByIdAsync(roleId));
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = Enumerable.Empty<Role>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpGet, Route("GetAllRoles")]
        public async Task<IActionResult> GetAllRoles()
        {
            try
            {
                return Ok(await _roleService.GetRolesAllAsync());
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = Enumerable.Empty<List<Role>>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }
    }
}