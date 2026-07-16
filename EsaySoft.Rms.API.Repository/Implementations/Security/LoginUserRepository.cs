using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Security;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Security
{
    public class LoginUserRepository : Repository<LoginUser>, ILoginUserRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public LoginUserRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = geneticDataProcessService;
        }

        /// <summary>
        /// Method for Get Last User id
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetLastUserId()
        {
            var _data = await _dbContext.LoginUsers.ToListAsync();
            if (_data != null && _data.Any())
                return await _dbContext.LoginUsers.MaxAsync(x => x.UserId);
            else
                return 0;
        }

        /// <summary>
        /// Method for Get User by Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<LoginUser> GetById(int userId)
        {
            return await _dbContext.LoginUsers.FirstOrDefaultAsync(x => x.UserId == userId);
        }

        /// <summary>
        /// Method for Get User Info By Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<UserViewModel> GetUserById(int userId)
        {
            var data = await _dbContext.LoginUsers.Where(x => x.UserId == userId)
                                    .Select(s => new UserViewModel()
                                    {
                                        UserId = s.UserId,
                                        UserName = s.UserName,
                                        CompanyId = s.CompanyId,
                                        FirstName = s.FirstName,
                                        LastName = s.LastName,
                                        Email = s.Email,
                                        MobilePhone = s.MobilePhone,
                                        IsActive = s.IsActive,
                                        CompanyName = s.Company.CompanyName,
                                        RoleName = s.UserRoles.FirstOrDefault().Role.Description,
                                        RoleId = s.UserRoles.FirstOrDefault().RoleId
                                    }).FirstOrDefaultAsync();

            var _adminHirarchy = await _dbContext.UserWiseAdminHierarchies.Include(x => x.Adminhierarchy).Where(x => x.UserId == userId).ToListAsync();
            if (_adminHirarchy != null && _adminHirarchy.Any())
            {
                data.AdminHirarchyId = _adminHirarchy.FirstOrDefault().AdminHierarchyId;
                data.AdminHirarchyDesc = _adminHirarchy.FirstOrDefault().Adminhierarchy.Adminhierarchylongdesc;
                data.LocationTypeId = _adminHirarchy.FirstOrDefault().Adminhierarchy.Hierarchynomenclatureid;
            }

            return data;
        }

        /// <summary>
        /// Method for Get All User info
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        public async Task<List<UserViewModel>> GetAllUsers(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var userViewModel = await _dbContext.LoginUsers.Include(s => s.Company).Include(s => s.UserRoles).ThenInclude(s => s.Role)
                               .Where(s => s.IsSystemUser == false)
                               .Select(s => new UserViewModel()
                               {
                                   UserId = s.UserId,
                                   UserName = s.UserName,
                                   Password = s.Password,
                                   CompanyId = s.CompanyId,
                                   FirstName = s.FirstName,
                                   LastName = s.LastName,
                                   Email = s.Email,
                                   MobilePhone = s.MobilePhone,
                                   IsActive = s.IsActive,
                                   CompanyName = s.Company.CompanyName,
                                   RoleName = s.UserRoles.FirstOrDefault().Role.Description,
                                   RoleId = s.UserRoles.FirstOrDefault().RoleId
                               }).ToListAsync();

                if (userViewModel != null && userViewModel.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        userViewModel = _genericUtility.FilterListData(userViewModel, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    totalnoRowCnt = userViewModel.Count;
                    userViewModel = _genericUtility.UsePagingSortingInData(userViewModel, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    userViewModel.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
                }
                return userViewModel;
            }
            else
                return null;
        }

        /// <summary>
        /// Method for Get Login User by username
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<LoginUser> GetLoginUserByUserName(string userName)
        {
            return await _dbContext.LoginUsers.FirstOrDefaultAsync(x => x.UserName.ToLower() == userName.ToLower());
        }

        /// <summary>
        /// Method for get list of users by user Name
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<List<LoginUser>> GetLoginUsersByUserName(string userName)
        {
            return await _dbContext.LoginUsers
                                   .Include(s => s.Company).ThenInclude(s => s.Services).ThenInclude(z => z.Utility)
                                   .Include(s => s.Company).ThenInclude(s => s.Currency)
                                   .Include(s => s.UserRoles).ThenInclude(s => s.Role)
                                   .Where(x => x.UserName.ToLower() == userName.ToLower()).ToListAsync();
        }

        /// <summary>
        /// Method for Return User data for User Refresh Token
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        public async Task<LoginUser> GetLoginUserByRefreshToken(string refreshToken)
        {
            return await _dbContext.LoginUsers
                                  .Include(s => s.Company).ThenInclude(s => s.Services).ThenInclude(z => z.Utility)
                                  .Include(s => s.Company).ThenInclude(s => s.Currency)
                                  .Include(s => s.UserRoles).ThenInclude(s => s.Role)
                                 .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);
        }
    }
}
