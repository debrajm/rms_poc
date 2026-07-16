using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Repository.IRepository.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Encryptions;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.SecurityService
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ILoginUserRepository _loginUserRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly ILogger<AuthenticationService> _logger;
        private readonly ITokenManager _tokenManager;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IFinancialYearService _financialYearService;

        public AuthenticationService(ILoginUserRepository loginUserRepository, ILogger<AuthenticationService> logger, IUserRoleRepository userRoleRepository, ITokenManager tokenManager,
                                    ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> localizer, IFinancialYearService financialYearService)
        {
            _loginUserRepository = loginUserRepository;
            _logger = logger;
            _userRoleRepository = userRoleRepository;
            _tokenManager = tokenManager;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
            _financialYearService = financialYearService;
        }

        /// <summary>
        /// method for validating user login
        /// </summary>
        /// <param name="loginViewModel"></param>
        /// <returns></returns>
        public async Task<ApiResponse<AuthenticateUserViewModel>> ValidateLoginUser(LoginViewModel loginViewModel)
        {
            var _userInfo = await _loginUserRepository.GetLoginUsersByUserName(loginViewModel.UserName);

            var _user = _userInfo.Where(x => x.UserName.ToLower() == loginViewModel.UserName.ToLower() && x.Password == EncryptDecrypt.Encrypt(loginViewModel.Password) && x.IsActive == true)
                                .Select(s => new AuthenticateUserViewModel()
                                {
                                    UserId = s.UserId,
                                    UserName = s.UserName,
                                    CompanyId = s.CompanyId,
                                    FirstName = s.FirstName,
                                    LastName = s.LastName,
                                    Email = s.Email,
                                    MobilePhone = s.MobilePhone,
                                    IsActive = s.IsActive,
                                    RoleId = s.UserRoles.FirstOrDefault().RoleId,
                                    RoleName = s.UserRoles.FirstOrDefault().Role.Description,
                                    CompanyName = s.Company.CompanyName,
                                    ServiceId = s.Company.Services.FirstOrDefault().Serviceid,
                                    ServiceName = s.Company.Services.FirstOrDefault().Servicelongdesc,
                                    UtilityId = s.Company.Services.FirstOrDefault().Utilityid,
                                    UtilityName = s.Company.Services.FirstOrDefault().Utility.Utilityshortdesc,
                                    LanguageCode = s.LanguageCode,
                                    CurrencyCode = s.Company.Currency.CurrencyCode,
                                    CurrencyName = s.Company.Currency.CurrencyDescription,
                                    CurrencySymbol = s.Company.Currency.CurrencySymbol,
                                    CurrencySubUnit = s.Company.Currency.SubCurrencyUnit,
                                    IsForcePasswordChange = s.IsForcePasswordReset,
                                    DateFormat = s.Company.DateFormat
                                }).FirstOrDefault();

            if (_user is null)
            {
                var message = _localizer["InvalidCredential"];
                var errors = new List<string> { _localizer["InvalidUsernameOrPassword"] };
                return ApiResponse<AuthenticateUserViewModel>.ErrorResponse(message, errors, (int)HttpStatusCode.Unauthorized);
            }
            else
            {
                var token = _tokenManager.GenerateJwtToken(_user);
                _user.Token = new JwtToken
                {
                    Token = token.Token,
                    RefreshToken = token.RefreshToken,
                    ExpireDateTime = token.ExpireDateTime
                };

                // Store the refresh token in the database
                await this.UpdateRefreshToken(_user.UserId, token.RefreshToken, token.RefreshTokenExpireTime);
                await CheckFinancialStatus(_user);
                var response = ApiResponse<AuthenticateUserViewModel>.SuccessResponse(_user);
                return response;
            }
        }

        /// <summary>
        /// method for getting user role
        /// </summary>
        /// <returns></returns>
        public async Task<UserRole> GetUserRole()
        {
            var _userRole = await _userRoleRepository.GetByUserIdAsync(this._signedInUserService.CurrentUserId());
            return _userRole;
        }

        /// <summary>
        /// method for getting user role
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        /// <exception cref="UnauthorizedAccessException"></exception>
        public async Task<JwtToken> RefreshToken(string refreshToken)
        {
            // Validate the refresh token
            var user = await _loginUserRepository.GetLoginUserByRefreshToken(refreshToken);
            if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException(_localizer["InvalidOrExpiredToken"]);
            }

            // Generate a new JWT token
            var userViewModel = new AuthenticateUserViewModel
            {
                UserId = user.UserId,
                UserName = user.UserName,
                CompanyId = user.CompanyId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                MobilePhone = user.MobilePhone,
                IsActive = user.IsActive,
                RoleId = user.UserRoles.FirstOrDefault().RoleId,
                RoleName = user.UserRoles.FirstOrDefault().Role.Description,
                CompanyName = user.Company.CompanyName,
                ServiceId = user.Company.Services.FirstOrDefault().Serviceid,
                ServiceName = user.Company.Services.FirstOrDefault().Servicelongdesc,
                UtilityId = user.Company.Services.FirstOrDefault().Utilityid,
                UtilityName = user.Company.Services.FirstOrDefault().Utility.Utilityshortdesc,
                LanguageCode = user.LanguageCode,
                CurrencyCode = user.Company.Currency.CurrencyCode,
                CurrencyName = user.Company.Currency.CurrencyDescription,
                CurrencySymbol = user.Company.Currency.CurrencySymbol,
                CurrencySubUnit = user.Company.Currency.SubCurrencyUnit,
                IsForcePasswordChange = user.IsForcePasswordReset,
            };

            var newToken = _tokenManager.GenerateJwtToken(userViewModel);

            // Update the refresh token in the database
            await this.UpdateRefreshToken(user.UserId, newToken.RefreshToken, newToken.RefreshTokenExpireTime);

            return newToken;
        }

        #region Private Methods

        /// <summary>
        /// Update the refresh token in the database
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="refreshToken"></param>
        /// <param name="refreshTokenExpiryTime"></param>
        /// <returns></returns>
        private async Task UpdateRefreshToken(int userId, string refreshToken, DateTime refreshTokenExpiryTime)
        {
            var user = await _loginUserRepository.GetById(userId);
            if (user != null)
            {
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = refreshTokenExpiryTime;
                _loginUserRepository.Update(user);
                await _loginUserRepository.Save();
            }
        }

        /// <summary>
        /// method to check financial year status
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private async Task CheckFinancialStatus(AuthenticateUserViewModel user)
        {
            var currentDate = DateTime.UtcNow;
            var finyear = await _financialYearService.GetFinyearInfoByDate(currentDate);
            if (finyear != null)
            {
                var _nextYearFirstDate = finyear.Enddate.AddDays(1);
                int _daysPending = (_nextYearFirstDate - currentDate).Days;
                if (_daysPending <= 7)
                {
                    var _nextYear = await _financialYearService.GetFinyearInfoByDate(_nextYearFirstDate);
                    if (_nextYear == null)
                    {
                        var _fiscalyear = new FinancialYearViewModel()
                        {
                            Companyid = (int)user.CompanyId,
                            Serviceid = user.ServiceId,
                            Startdate = _nextYearFirstDate,
                            Enddate = _nextYearFirstDate.AddYears(1).AddDays(-1),
                            Finyearcode = (_nextYearFirstDate.Year == _nextYearFirstDate.AddYears(1).AddDays(-1).Year ? _nextYearFirstDate.Year.ToString() : _nextYearFirstDate.Year.ToString() + "-" + _nextYearFirstDate.AddYears(1).Year.ToString()),
                            Finyearname = (_nextYearFirstDate.Year == _nextYearFirstDate.AddYears(1).AddDays(-1).Year ? _nextYearFirstDate.Year.ToString() : _nextYearFirstDate.Year.ToString() + "-" + _nextYearFirstDate.AddYears(1).Year.ToString()),
                            Createdby = user.UserName,
                        };
                        await _financialYearService.SaveFinancialYear(_fiscalyear);
                    }
                }
            }
        }

        #endregion
    }
}
