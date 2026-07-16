using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.Repository.IRepository.Security;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.Service.MasterService;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.SecurityService
{
    public class RoleService : IRoleService
    {
        private readonly ILogger<AdminHierarchyService> _logger;
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository, ILogger<AdminHierarchyService> logger)
        {
            _logger = logger;
            _roleRepository = roleRepository;
        }

        public async Task<Role> GetByIdAsync(int roleId)
        {
            return await _roleRepository.GetByIdAsync(roleId);
        }

        public async Task<List<Role>> GetRolesAllAsync()
        {
            return await _roleRepository.GetRolesAllAsync();
        }

    }
}
