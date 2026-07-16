using CsvHelper;
using CsvHelper.Configuration;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net;
using System.Text;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class AdminHierarchyService : IAdminHierarchyService
    {
        private readonly ILogger<AdminHierarchyService> _logger;
        private readonly IAdminHierarchyRepository _adminhierarchyrepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IConfiguration _configuration;
        private readonly IHierarchyNomenclatureRepository _hierarchyNomenclatureRepository;
        public AdminHierarchyService(IAdminHierarchyRepository adminHierarchyRepository, ILogger<AdminHierarchyService> logger,
        IStringLocalizer<SharedResource> localizer, ISignedInUserService signedInUserService, IConfiguration configuration, IHierarchyNomenclatureRepository hierarchyNomenclatureRepository)
        {
            _adminhierarchyrepository = adminHierarchyRepository;
            _logger = logger;
            _localizer = localizer;
            _signedInUserService = signedInUserService;
            _configuration = configuration;
            _hierarchyNomenclatureRepository = hierarchyNomenclatureRepository;
        }

        public async Task<AdminHierarchyViewModel> GetAdminHierarchyById(int adminHierarchyId)
        {
            return _adminhierarchyrepository.GetAdminHierarchyById(adminHierarchyId);
        }

        public async Task<IList<AdminHierarchyViewModel>> GetAllAdminHierarchy()
        {
            return await _adminhierarchyrepository.GetAllAdminHierarchy();
        }

        public async Task<BaseViewModel> SaveAdminHierarchy(AdminHierarchyViewModel adminhierarchyviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            //AdminHierarchyViewModel adminHierarchyViewModel = new AdminHierarchyViewModel();
            try
            {
                Adminhierarchy adminHierarchy = new Adminhierarchy();
                int adminHierarchyID = adminhierarchyviewmodel.Adminhierarchyid;
                string hierarchyCode = adminhierarchyviewmodel.Adminhierarchysyscode.ToString();

                // Check if Network Hierarchy SysCode already exists in the database
                int iCount = await _adminhierarchyrepository.CheckAdminHierarchyCodeExistance(adminHierarchyID, hierarchyCode);

                if (iCount > 0)
                {
                    baseViewModel.Data = (int)adminhierarchyviewmodel.Adminhierarchyid;
                    baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.AdminHierarchy.GetDescription().ToString());
                    return baseViewModel;
                }
                else
                {
                    var objAdminHierarchy = _adminhierarchyrepository.GetAdminHierarchyById(adminHierarchyID);

                    adminHierarchy.Adminhierarchyid = adminhierarchyviewmodel.Adminhierarchyid;
                    adminHierarchy.Adminhierarchysyscode = adminhierarchyviewmodel.Adminhierarchysyscode;
                    adminHierarchy.Adminhierarchyshortdesc = adminhierarchyviewmodel.Adminhierarchyshortdesc;
                    adminHierarchy.Adminhierarchylongdesc = adminhierarchyviewmodel.Adminhierarchylongdesc;
                    adminHierarchy.Adminhierarchyaltid = Guid.NewGuid();
                    adminHierarchy.Adminhierarchyparentid = adminhierarchyviewmodel.Adminhierarchyparentid == 0 ? null : adminhierarchyviewmodel.Adminhierarchyparentid;
                    adminHierarchy.Adminhierarchyaddress = adminhierarchyviewmodel.Adminhierarchyaddress;
                    adminHierarchy.AdminhierarchyEmail = adminhierarchyviewmodel.AdminhierarchyEmail;
                    adminHierarchy.Adminhierarchyphoneno = adminhierarchyviewmodel.Adminhierarchyphoneno;
                    adminHierarchy.Hierarchynomenclatureid = adminhierarchyviewmodel.Hierarchynomenclatureid;
                    adminHierarchy.Adminhierarchyorderno = adminhierarchyviewmodel.Adminhierarchyorderno;
                    //adminHierarchy.Createdby = adminhierarchyviewmodel.Createdby;
                    adminHierarchy.Serviceid = adminhierarchyviewmodel.Serviceid == 0 ? 1 : adminhierarchyviewmodel.Serviceid;
                    adminHierarchy.IsActive = true;
                    adminHierarchy.IsDeleted = false;
                    if (adminhierarchyviewmodel.Adminhierarchyid > 0)
                    {
                        //adminHierarchy.CreatedOn = DateTime.SpecifyKind((DateTime)adminhierarchyviewmodel.Createddate, DateTimeKind.Utc);
                        adminHierarchy.CreatedOn = (DateTime)objAdminHierarchy.CreatedOn;
                        adminHierarchy.Createdby = objAdminHierarchy.Createdby;
                        adminHierarchy.Adminhierarchyaltid = objAdminHierarchy.Adminhierarchyaltid;
                        adminHierarchy.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        adminHierarchy.Updatedby = _signedInUserService.CurrentUserName();
                    }
                    else
                    {
                        adminHierarchy.Createdby = _signedInUserService.CurrentUserName();
                    }

                    adminHierarchy.AdminhierarchyContacts = new List<AdminhierarchyContact>();
                    foreach (var ahc in adminhierarchyviewmodel.adminHierarchyContactsVM)
                    {
                        AdminhierarchyContact? contact = null;

                        if (ahc.AdminhierarchyContactId > default(int))
                        {
                            contact = await _adminhierarchyrepository.GetAdminhierarchyContactById(ahc.AdminhierarchyContactId);
                            contact.Updatedby = ahc.Updatedby;
                            contact.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        }
                        else
                        {
                            contact = new()
                            {
                                Createdby = _signedInUserService.CurrentUserName(),
                                CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)
                            };
                        }

                        contact.AdminhierarchyContactId = ahc.AdminhierarchyContactId;
                        contact.Adminhierarchyid = adminHierarchy.Adminhierarchyid;
                        contact.ContactPersonName = ahc.ContactPersonName;
                        contact.ContactPersonPhone = ahc.ContactPersonPhone;
                        contact.ContactPersonEmail = ahc.ContactPersonEmail;
                        contact.ContactPersonDesignation = ahc.ContactPersonDesignation;
                        contact.IsActive = true;
                        contact.IsDeleted = false;

                        adminHierarchy.AdminhierarchyContacts.Add(contact);
                    }


                    if (adminhierarchyviewmodel.Adminhierarchyid > 0)
                        _adminhierarchyrepository.Update(adminHierarchy);
                    else
                        _adminhierarchyrepository.Add(adminHierarchy);

                    await _adminhierarchyrepository.Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            baseViewModel.Data = adminhierarchyviewmodel.Adminhierarchyid;
            if (adminhierarchyviewmodel.Adminhierarchyid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<BaseViewModel> DeleteAdminHierarchy(int adminhierarchyid, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            try
            {
                int iCnt = await _adminhierarchyrepository.CheckAdminHierarchyId(adminhierarchyid);
                if (iCnt > 0)
                {
                    baseViewModel.Data = adminhierarchyid;
                    baseViewModel.StatusMessage = "Data already in use";
                    baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                    return baseViewModel;
                }

                var adminhierarchy = await _adminhierarchyrepository.GetById(adminhierarchyid);
                adminhierarchy.IsActive = false;
                adminhierarchy.IsDeleted = true;

                if (adminhierarchy.AdminhierarchyContacts != null && adminhierarchy.AdminhierarchyContacts.Any())
                {
                    foreach (var item in adminhierarchy.AdminhierarchyContacts)
                    {
                        item.IsActive = false;
                        item.IsDeleted = true;
                    }
                }

                _adminhierarchyrepository.Update(adminhierarchy);

                await _adminhierarchyrepository.Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            baseViewModel.Data = adminhierarchyid;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<AdminHierarchyViewModel>> GetAdminHierarchicalData(string type)
        {
            return _adminhierarchyrepository.GetAdminHierarchicalData(type);
        }

        public async Task<IList<AdminHierarchyViewModel>> GetAllAdminHierarchyForConsumer(int admhieid)
        {
            return _adminhierarchyrepository.GetAllAdminHierarchyForConsumer(admhieid);
        }

        public async Task<List<AdminHierarchyViewModel>> GetAdminHierarchiesAsync(int lookupType, int? parentId)
        {
            return await _adminhierarchyrepository.GetAdminHierarchiesAsync(lookupType, parentId);
        }

        /// <summary>
        /// Implement Current User Admin Hirarchy Data
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<IList<AdminHierarchyUserViewModel>> GetCurrentUserAllAdminHierarchy()
        {
            return await _adminhierarchyrepository.GetCurrentUserAllAdminHierarchy(_signedInUserService.CurrentUserId());
        }

        /// <summary>
        /// method for getting lowest nodes with parent chain
        /// </summary>
        /// <returns></returns>
        public async Task<IList<int>> GetLowestNodeIdsForParentsAsync(IList<int> parentAdminHierarchyIds)
        {
            return await _adminhierarchyrepository.GetLowestNodeIdsForParentsAsync(parentAdminHierarchyIds);
        }

        /// <summary>
        /// method for getting admin hierarchies by nomenclature id
        /// </summary>
        /// <param name="nomenclatureId"></param>
        /// <returns></returns>
        public async Task<IList<AdminHierarchyViewModel>> GetAdminHierarchiesByNomenclatureId(int nomenclatureId)
        {
            return await _adminhierarchyrepository.GetAdminHierarchiesByNomenclatureId(nomenclatureId);
        }

        /// <summary>
        /// method for getting current user's lowest level admin hierarchy
        /// </summary>
        /// <param name="totalLevelNo"></param>
        public async Task<IList<AdminHierarchyUserViewModel>> GetCurrentUserLowestLevelAdminHierarchy(int totalLevelNo)
        {
            return await _adminhierarchyrepository.GetCurrentUserLowestLevelAdminHierarchy(_signedInUserService.CurrentUserId(), totalLevelNo);
        }
        public async Task<List<ConsumerAdminHierarchyViewModel>> GetAdminHierarchyByProcessGroupIdAsync(int processGroupId)
        {
            return await _adminhierarchyrepository.GetAdminHierarchyByProcessGroupIdAsync(processGroupId);
        }


        #region Upload Office Configuration from CSV
        public async Task<(bool Success, string Message)> UploadOfficeConfigurationFromCSV(IFormFile networkConfigurationFile)
        {
            string[] expectedHeaders = [];
            DateTime now = DateTime.UtcNow;

            string? addressHeader = _configuration["Settings:OfficeConfigurationHeader"];
            expectedHeaders = addressHeader != null ? addressHeader.Split(',') : expectedHeaders;

            if (expectedHeaders.Length == default)
            {
                return (false, _localizer["FileHeaderMismatch"]);
            }

            using (var reader = new StreamReader(networkConfigurationFile.OpenReadStream(), Encoding.UTF8))
            using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                TrimOptions = TrimOptions.Trim,
                PrepareHeaderForMatch = args => args.Header.Trim()
            }))
            {
                await csv.ReadAsync();
                csv.ReadHeader();

                var fileHeaders = csv.HeaderRecord?
                    .Select(h => h?.Trim().ToUpper() ?? "")
                    .ToList()
                    ?? [];

                bool isHeaderMatching = expectedHeaders
                    .Select(h => h?.Trim().ToUpper() ?? "")
                    .SequenceEqual(fileHeaders);

                if (!isHeaderMatching)
                {
                    return (false, _localizer["FileHeaderMismatch"]);
                }


                // Load Master Data (ONCE) from Nomenclature and Admin hierarchy
                var hierarchyNomenclatureList = await _hierarchyNomenclatureRepository.GetHierarchyNomenclatureData();
                var newHierarchies = new List<Adminhierarchy>();

                //Read rows of CSV file.
                while (await csv.ReadAsync())
                {
                    var fields = Enumerable.Range(0, expectedHeaders.Length)
                        .Select(i => csv.GetField(i)?.Trim())
                        .ToList();

                    // Allow HO row with empty parent
                    if (fields.Any(i => string.IsNullOrWhiteSpace(i)) && fields[0] != "HO")
                    {
                        return (false, _localizer["FileInvalidRow", csv.Context.Parser.Row]);
                    }


                    string adminHierarchySyscode = csv.GetField(expectedHeaders[0])!;
                    string adminHierarchyShortDesc = csv.GetField(expectedHeaders[1])!;
                    string adminHierarchyLongDesc = csv.GetField(expectedHeaders[2])!;
                    string adminHierarchyParentName = csv.GetField(expectedHeaders[3])!;
                    string adminHierarchyOfficeName = csv.GetField(expectedHeaders[4])!;
                    string adminHierarchyAddress = csv.GetField(expectedHeaders[5])!;
                    string adminHierarchyPhoneNo = csv.GetField(expectedHeaders[6])!;
                    string adminHierarchyEmail = csv.GetField(expectedHeaders[7])!;

                    //Get Service ID by name
                    int ServiceID = _signedInUserService.CurrentServiceId();

                    // Check Office Type exist in nomenclature table
                    var AdminOfficeType = hierarchyNomenclatureList.FirstOrDefault(x =>
                            x.Hierarchynomenclaturetype!.Equals(adminHierarchyOfficeName, StringComparison.OrdinalIgnoreCase));

                    if (AdminOfficeType == null)
                    {
                        // return (false, $"Invalid Office Type at row {csv.Context.Parser.Row}");
                        continue;
                    }

                    // 2 Unique syscode check
                    var existingHierarchies = await _adminhierarchyrepository.GetAdminHierarchicalDataAll();

                    bool adminHierarchySyscodeExists = existingHierarchies.Any(x =>
                        string.Equals(x.Adminhierarchysyscode?.Trim(),
                        adminHierarchySyscode?.Trim(), StringComparison.OrdinalIgnoreCase)
                        && x.IsActive == true && x.IsDeleted == false)

                    || newHierarchies.Any(x =>
                        x.Adminhierarchysyscode == adminHierarchySyscode

                    );

                    /* Check values
                    foreach (var x in existingHierarchies)
                    {
                        Console.WriteLine($"DB:'{x.Adminhierarchysyscode}' CSV:'{adminHierarchySyscode}'");
                    }
                    var row = existingHierarchies.First();
                    Console.WriteLine($"IsActive={row.IsActive}, IsDeleted={row.IsDeleted}");
                    */

                    if (adminHierarchySyscodeExists)
                    {
                        continue;   // skip duplicate row
                    }
                    else
                    {
                        int adminParentId = 0;

                        // Get Parent Id from DB
                        var parentFromDB = existingHierarchies.FirstOrDefault(x =>
                                           string.Equals(x.Adminhierarchysyscode?.Trim(),
                                           adminHierarchyParentName?.Trim(),
                                           StringComparison.OrdinalIgnoreCase)
                                           && x.IsActive == true && x.IsDeleted == false);

                        if (parentFromDB != null && adminHierarchySyscode != "HO")
                        {
                            adminParentId = parentFromDB.Adminhierarchyid;

                            var newAdminHierarchy = new Adminhierarchy
                            {
                                Adminhierarchysyscode = adminHierarchySyscode,
                                Adminhierarchyshortdesc = adminHierarchyShortDesc,
                                Adminhierarchylongdesc = adminHierarchyLongDesc,
                                Adminhierarchyparentid = adminParentId,
                                Hierarchynomenclatureid = AdminOfficeType.Hierarchynomenclatureid,
                                Adminhierarchyaltid = Guid.NewGuid(),
                                Serviceid = ServiceID,
                                Adminhierarchyaddress = adminHierarchyAddress,
                                Adminhierarchyphoneno = adminHierarchyPhoneNo,
                                AdminhierarchyEmail = adminHierarchyEmail,
                                Createdby = _signedInUserService.CurrentUserName()

                            };

                            _adminhierarchyrepository.Add(newAdminHierarchy);
                            await _adminhierarchyrepository.Save();
                        }
                        if (adminHierarchySyscode == "HO")
                        {
                            var newAdminHierarchy = new Adminhierarchy
                            {
                                Adminhierarchysyscode = adminHierarchySyscode,
                                Adminhierarchyshortdesc = adminHierarchyShortDesc,
                                Adminhierarchylongdesc = adminHierarchyLongDesc,
                                Adminhierarchyparentid = adminParentId,
                                Hierarchynomenclatureid = AdminOfficeType.Hierarchynomenclatureid,
                                Adminhierarchyaltid = Guid.NewGuid(),
                                Serviceid = ServiceID,
                                Adminhierarchyaddress = adminHierarchyAddress,
                                Adminhierarchyphoneno = adminHierarchyPhoneNo,
                                AdminhierarchyEmail = adminHierarchyEmail,
                                Createdby = _signedInUserService.CurrentUserName()

                            };

                            _adminhierarchyrepository.Add(newAdminHierarchy);
                            await _adminhierarchyrepository.Save();
                        }


                    }
                }

                /*
                //Bulk Insert
                if (newHierarchies.Any())
                {
                    _networkAdminhierarchyRepository.AddRange(newHierarchies);
                    await _networkAdminhierarchyRepository.Save();
                }
                */
                return (true, _localizer["FileUpload"]);
            }
        }
        


        #endregion
    }
}
