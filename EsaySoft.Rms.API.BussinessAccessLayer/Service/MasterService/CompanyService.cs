using AutoMapper;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IMapper _mapper;
        private readonly ISignedInUserService _signedInUserService;

        public CompanyService(ICompanyRepository companyRepository, IMapper mapper, ISignedInUserService signedInUserService)
        {
            _companyRepository = companyRepository;
            _mapper = mapper;
            _signedInUserService = signedInUserService;
        }

        /// <summary>
        /// Method for get Company by Id
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public async Task<CompanyViewModel> GetCompany(int companyId)
        {
            var result = await _companyRepository.GetCompany(companyId);
            var company = _mapper.Map<CompanyViewModel>(result);
            return company;
        }

        /// <summary>
        /// Method for Get Company by Id with CompanyBank details
        /// </summary>
        /// <returns></returns>
        public async Task<CompanyViewModel> GetCompanyById()
        {
            return await _companyRepository.GetCompanyById(_signedInUserService.CurrentCompanyId());
        }

        /// <summary>
        /// Method for Save Company
        /// </summary>
        /// <param name="model"></param>
        /// <param name="logoFile"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveCompany(CompanyViewModel model, IFormFile? logoFile)
        {
            BaseViewModel baseViewModel = new();

            if (logoFile != null && logoFile.Length > 0)
            {
                // Validate file size (2MB = 2 * 1024 * 1024 bytes)
                const long maxFileSize = 2 * 1024 * 1024;
                if (logoFile.Length > maxFileSize)
                {
                    baseViewModel.StatusMessage = "File size cannot exceed 2 MB.";
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }
                // Validate file extension
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var fileExtension = Path.GetExtension(logoFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    baseViewModel.StatusMessage = "Only .jpg, .jpeg, and .png files are allowed.";
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }

                // Convert to base64
                using (var memoryStream = new MemoryStream())
                {
                    await logoFile.CopyToAsync(memoryStream);
                    var fileBytes = memoryStream.ToArray();
                    model.CompanyLogo = Convert.ToBase64String(fileBytes);
                }
            }
            // Check if it's an update or insert
            if (model.CompanyId > 0)
            {
                var _company = await _companyRepository.GetById(model.CompanyId);
                if (_company != null)
                {
                    _company.CompanyName = model.CompanyName;
                    _company.CompanyAddress1 = model.CompanyAddress1;
                    _company.CompanyAddress2 = model.CompanyAddress2;
                    _company.CompanyCity = model.CompanyCity;
                    _company.CompanyDistrict = model.CompanyDistrict;
                    _company.CompanyState = model.CompanyState;
                    _company.CompanyCountry = model.CompanyCountry;
                    _company.CompanyPincode = model.CompanyPincode;
                    _company.CompanyEmail = model.CompanyEmail;
                    _company.CompanyPhoneNo = model.CompanyPhoneNo;
                    _company.CompanyTollNo = model.CompanyTollNo;
                    _company.CompanyWebsite = model.CompanyWebsite;
                    _company.CompanyLinkedin = model.CompanyLinkedin;
                    _company.CompanyTwitter = model.CompanyTwitter;
                    _company.CompanyHSN = model.CompanyHSN;
                    _company.CompanyGSTN = model.CompanyGSTN;
                    _company.CompanyPAN = model.CompanyPAN;
                    _company.CompanyVAT = model.CompanyVAT;
                    _company.CompanyContactPerson = model.CompanyContactPerson;
                    _company.WeeklyOffDay = model.WeeklyOffDay != null ? (int)model.WeeklyOffDay : (int)_company.WeeklyOffDay;
                    _company.WeeklyOtherOffDay = model.WeeklyOtherOffDay != null ? (int)model.WeeklyOtherOffDay : _company.WeeklyOtherOffDay;
                    if (!string.IsNullOrEmpty(model.CompanyLogo))
                    {
                        _company.CompanyLogo = model.CompanyLogo;
                    }
                    _company.CurrencyId = model.CurrencyId > 0 ? model.CurrencyId : _company.CurrencyId;
                    _company.DateFormat = !string.IsNullOrEmpty(model.DateFormat) ? model.DateFormat : _company.DateFormat;
                    _company.Updatedby = _signedInUserService.CurrentUserName();
                    if (!string.IsNullOrEmpty(model.BankName) && !string.IsNullOrEmpty(model.AccountNo))
                    {
                        if (_company.CompanyBanks != null && _company.CompanyBanks.Any())
                        {
                            _company.CompanyBanks.FirstOrDefault().BankName = model.BankName;
                            _company.CompanyBanks.FirstOrDefault().AccountType = (int)model.AccountType;
                            _company.CompanyBanks.FirstOrDefault().AccountNo = model.AccountNo;
                            _company.CompanyBanks.FirstOrDefault().IFSCCode = model.IFSCCode;
                            _company.CompanyBanks.FirstOrDefault().BranchAddress = model.BranchAddress;
                            _company.CompanyBanks.FirstOrDefault().Updatedby = _signedInUserService.CurrentUserName();
                        }
                        else
                        {
                            _company.CompanyBanks = new List<CompanyBank>();
                            if (!string.IsNullOrEmpty(model.BankName) && !string.IsNullOrEmpty(model.AccountNo))
                            {
                                _company.CompanyBanks.Add(new CompanyBank
                                {
                                    BankName = model.BankName,
                                    AccountType = (int)model.AccountType,
                                    AccountNo = model.AccountNo,
                                    IFSCCode = model.IFSCCode,
                                    BranchAddress = model.BranchAddress,
                                    Createdby = _signedInUserService.CurrentUserName(),
                                    IsActive = true
                                });
                            }
                        }
                    }
                    _companyRepository.Update(_company);
                    await _companyRepository.Save();
                    baseViewModel.Data = _company.CompanyId;
                }
            }
            else
            {
                var company = _mapper.Map<Company>(model);
                company.Createdby = _signedInUserService.CurrentUserName();
                company.IsActive = true;
                company.CompanyBanks = new List<CompanyBank>();
                if (!string.IsNullOrEmpty(model.BankName) && !string.IsNullOrEmpty(model.AccountNo))
                {
                    company.CompanyBanks.Add(new CompanyBank
                    {
                        BankName = model.BankName,
                        AccountType = (int)model.AccountType,
                        AccountNo = model.AccountNo,
                        IFSCCode = model.IFSCCode,
                        BranchAddress = model.BranchAddress,
                        Createdby = _signedInUserService.CurrentUserName(),
                        IsActive = true
                    });
                }
                _companyRepository.Add(company);
                await _companyRepository.Save();
                baseViewModel.Data = company.CompanyId;
            }
            return baseViewModel;
        }
    }
}
