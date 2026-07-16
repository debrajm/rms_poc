using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Security;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Encryptions;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.SecurityService
{
    public class LoginUserService : ILoginUserService
    {
        private readonly ILogger<LoginUserService> _logger;
        private readonly ILoginUserRepository _loginUserRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly ICompanyRepository _companyRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IUserWiseAdminHierarchyRepository _userWiseAdminHierarchyRepository;

        public LoginUserService(ILoginUserRepository loginUserRepository, ILogger<LoginUserService> logger, IUserRoleRepository userRoleRepository, ISignedInUserService signedInUserService,
                                ICompanyRepository companyRepository, IStringLocalizer<SharedResource> localizer, IUserWiseAdminHierarchyRepository userWiseAdminHierarchyRepository)
        {
            _loginUserRepository = loginUserRepository;
            _logger = logger;
            _userRoleRepository = userRoleRepository;
            _signedInUserService = signedInUserService;
            _companyRepository = companyRepository;
            _localizer = localizer;
            _userWiseAdminHierarchyRepository = userWiseAdminHierarchyRepository;
        }

        /// <summary>
        /// method for saving user information
        /// </summary>
        /// <param name="userViewModel"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveUserInfo(UserViewModel userViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            #region Validation Login Information

            var _checkUser = await _loginUserRepository.GetLoginUserByUserName(userViewModel.UserName);
            if (_checkUser != null && _checkUser.UserId > 0)
            {
                baseViewModel.StatusCode = System.Net.HttpStatusCode.BadRequest.ToString();
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.UserName.GetDescription());           //"User Name already exists";
                return baseViewModel;
            }
            #endregion

            int userId = await _loginUserRepository.GetLastUserId() + 1;
            var company = await GetCurrentUserCompanyInfo();
            LoginUser loginUser = new LoginUser()
            {
                UserId = userId,
                UserName = userViewModel.UserName,
                Password = EncryptDecrypt.Encrypt(userViewModel.Password),
                CompanyId = userViewModel.CompanyId,
                FirstName = userViewModel.FirstName,
                LastName = userViewModel.LastName,
                Email = userViewModel.Email,
                MobilePhone = userViewModel.MobilePhone,
                IsSystemUser = false,
                IsActive = true,
                IsForcePasswordReset = false,
                IsSuperAdmin = false,
                LanguageCode = company.LanguageCode
            };

            if (userViewModel.AdminHirarchyId != null && userViewModel.AdminHirarchyId > 0)
            {
                loginUser.UserWiseAdminHierarchies = new List<UserWiseAdminHierarchy>();
                loginUser.UserWiseAdminHierarchies.Add(new UserWiseAdminHierarchy()
                {
                    UserId = userId,
                    AdminHierarchyId = (int)userViewModel.AdminHirarchyId,
                    EffectiveFrom = DateTime.UtcNow,
                    Createdby = _signedInUserService.CurrentUserName(),
                    CreatedOn = DateTime.UtcNow,
                });
            }

            loginUser.UserRoles = new List<UserRole>()
            {
                new UserRole()
                {
                    UserId = userId,
                    RoleId = userViewModel.RoleId
                }
            };

            _loginUserRepository.Add(loginUser);
            await _loginUserRepository.Save();

            baseViewModel.Data = userId;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            return baseViewModel;
        }

        /// <summary>
        /// method for updating user information
        /// </summary>
        /// <param name="userViewModel"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> UpdateUserInfo(UserViewModel userViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            LoginUser loginUser = await _loginUserRepository.GetById(userViewModel.UserId);
            UserRole userRole = await _userRoleRepository.GetByUserIdAsync(userViewModel.UserId);
            if (loginUser == null)
            {
                baseViewModel.StatusCode = System.Net.HttpStatusCode.NotFound.ToString();
                baseViewModel.StatusMessage = string.Format(_localizer["NotFoundFormat"], CheckMasterPageCode.User);
                return baseViewModel;
            }

            loginUser.CompanyId = userViewModel.CompanyId;
            loginUser.FirstName = userViewModel.FirstName;
            loginUser.LastName = userViewModel.LastName;
            loginUser.Email = userViewModel.Email;
            loginUser.MobilePhone = userViewModel.MobilePhone;
            loginUser.IsActive = userViewModel.IsActive;
            loginUser.IsForcePasswordReset = userViewModel.IsForcePasswordReset;

            if (userViewModel.AdminHirarchyId != null && userViewModel.AdminHirarchyId > 0)
            {
                var userWiseAdminHierarchy = await _userWiseAdminHierarchyRepository.GetByUserIdAsync(userViewModel.UserId);
                if (userWiseAdminHierarchy != null && userWiseAdminHierarchy.FirstOrDefault() != null)
                {
                    userWiseAdminHierarchy.FirstOrDefault().AdminHierarchyId = (int)userViewModel.AdminHirarchyId;
                    _userWiseAdminHierarchyRepository.Update(userWiseAdminHierarchy.FirstOrDefault());
                    await _userWiseAdminHierarchyRepository.Save();
                }
                else
                {
                    UserWiseAdminHierarchy newUserWiseAdminHierarchy = new UserWiseAdminHierarchy()
                    {
                        UserId = userViewModel.UserId,
                        AdminHierarchyId = (int)userViewModel.AdminHirarchyId,
                        EffectiveFrom = DateTime.UtcNow,
                        Createdby = _signedInUserService.CurrentUserName(),
                        CreatedOn = DateTime.UtcNow,
                    };
                    _userWiseAdminHierarchyRepository.Add(newUserWiseAdminHierarchy);
                    await _userWiseAdminHierarchyRepository.Save();
                }
            }

            _loginUserRepository.Update(loginUser);
            await _loginUserRepository.Save();

            if (userRole != null)
            {
                userRole.RoleId = userViewModel.RoleId;
                userRole.IsActive = userViewModel.IsActive;
                _userRoleRepository.Update(userRole);
                await _userRoleRepository.Save();
            }

            baseViewModel.Data = userViewModel.UserId;
            baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            return baseViewModel;
        }

        /// <summary>
        /// method for deleting user information
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> DeleteUserInfo(int userId)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            LoginUser loginUser = await _loginUserRepository.GetById(userId);
            UserRole userRole = await _userRoleRepository.GetByUserIdAsync(userId);

            if (loginUser == null)
            {
                baseViewModel.StatusCode = System.Net.HttpStatusCode.NotFound.ToString();
                baseViewModel.StatusMessage = string.Format(_localizer["NotFoundFormat"], CheckMasterPageCode.User);
                return baseViewModel;
            }

            loginUser.IsActive = false;
            loginUser.IsDeleted = true;

            _loginUserRepository.Update(loginUser);

            if (userRole != null)
            {
                userRole.IsActive = false;
                userRole.IsDeleted = true;
            }
            _userRoleRepository.Update(userRole);
            await _loginUserRepository.Save();
            await _loginUserRepository.Save();

            baseViewModel.Data = userId;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            return baseViewModel;
        }

        /// <summary>
        /// method for getting user information by user id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<UserViewModel> GetUserInfo(int userId)
        {
            return await _loginUserRepository.GetUserById(userId);
        }

        /// <summary>
        /// method for getting all user information
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserViewModel>> GetAllUsers(BaseSearchShortParams paramsObj)
        {
            return await _loginUserRepository.GetAllUsers(paramsObj);
        }

        /// <summary>
        /// method for updating user language
        /// </summary>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> UpdateUserLanguage(string languageCode)
        {
            var userId = _signedInUserService.CurrentUserId();
            var loginUser = await _loginUserRepository.GetById(userId);
            if (loginUser != null)
            {
                loginUser.LanguageCode = languageCode;
                _loginUserRepository.Update(loginUser);
                await _loginUserRepository.Save();
                return new BaseViewModel()
                {
                    Data = userId,
                    StatusMessage = _localizer["UpdateSuccess"]
                };
            }
            else
            {
                return new BaseViewModel()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound.ToString(),
                    StatusMessage = string.Format(_localizer["NotFoundFormat"], CheckMasterPageCode.User)
                };
            }
        }

        /// <summary>
        /// method for updating user password
        /// </summary>
        /// <returns></returns>
        public async Task<Company> GetCurrentUserCompanyInfo()
        {
            return await _companyRepository.GetCompany(_signedInUserService.CurrentCompanyId());
        }

        /// <summary>
        /// method for updating user password
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="password"></param>
        /// <param name="isTempPassword"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> UpdateUserPassword(int userId, string password, bool isTempPassword)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            var loginUser = await _loginUserRepository.GetById(userId);
            if (loginUser != null)
            {
                loginUser.Password = EncryptDecrypt.Encrypt(password);
                loginUser.IsForcePasswordReset = isTempPassword;
                _loginUserRepository.Update(loginUser);
                await _loginUserRepository.Save();
                return new BaseViewModel()
                {
                    Data = userId,
                    StatusCode = System.Net.HttpStatusCode.OK.ToString(),
                    StatusMessage = _localizer["UpdateSuccess"]
                };
            }
            else
            {
                return new BaseViewModel()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound.ToString(),
                    StatusMessage = string.Format(_localizer["NotFoundFormat"], CheckMasterPageCode.User)
                };
            }
        }
    }
}