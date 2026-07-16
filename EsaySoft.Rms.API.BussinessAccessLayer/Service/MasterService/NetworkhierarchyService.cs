using CsvHelper;
using CsvHelper.Configuration;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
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
    public class NetworkhierarchyService : INetworkhierarchyService
    {
        private readonly ILogger<NetworkhierarchyService> _logger;
        private readonly INetworkhierarchyRepository _networkAdminhierarchyRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IConfiguration _configuration;
        private readonly INetworkHierarchyNomenclatureRepository _networkHierarchyNomenclatureRepository;
        
        public NetworkhierarchyService(INetworkhierarchyRepository networkAdminhierarchyRepository, ILogger<NetworkhierarchyService> logger, ISignedInUserService signedInUserService,
            IStringLocalizer<SharedResource> localizer, IConfiguration configuration, INetworkHierarchyNomenclatureRepository networkHierarchyNomenclatureRepository)
        {
            _networkAdminhierarchyRepository = networkAdminhierarchyRepository;
            _logger = logger;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
            _configuration = configuration;
            _networkHierarchyNomenclatureRepository = networkHierarchyNomenclatureRepository;            
        }

        public async Task<IList<NetworkAdminhierarchyViewModel>> GetAllNetworkHierarchyForConsumer(int netadmhieid)
        {
            return _networkAdminhierarchyRepository.GetAllNetworkHierarchyForConsumer(netadmhieid);
        }

        public async Task<IList<NetworkAdminhierarchyViewModel>> GetAllNetworkHierarchyData()
        {
            return _networkAdminhierarchyRepository.GetAllNetworkHierarchyData();
        }

        public async Task<BaseViewModel> SaveNetworkHierarchy(NetworkAdminhierarchyViewModel NetworkHierarchyVM)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            NetworkAdminhierarchyViewModel objNetworkHierarchyVM = new NetworkAdminhierarchyViewModel();

            NetworkAdminhierarchy ObjnetworkHierarchy = new();
            int networkHierarchyID = NetworkHierarchyVM.NetworkAdminhierarchyid;

            string networkCode = NetworkHierarchyVM.NetworkAdminhierarchysyscode.ToString();

            // Check if Network Hierarchy SysCode already exists in the database
            int iCount = await _networkAdminhierarchyRepository.CheckNetworkHierarchyCodeExistance(networkHierarchyID, networkCode);

            if (iCount > 0)
            {
                baseViewModel.Data = (int)NetworkHierarchyVM.NetworkAdminhierarchyid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.NetworkHierarchy.GetDescription());
                return baseViewModel;
            }
            else
            {
                if (networkHierarchyID > 0 && networkCode != "HO")
                {
                    //Get unchanged fields from database.
                    objNetworkHierarchyVM = _networkAdminhierarchyRepository.GetNetworkHierarchyById(networkHierarchyID);

                    ObjnetworkHierarchy.NetworkAdminhierarchyid = NetworkHierarchyVM.NetworkAdminhierarchyid;
                    ObjnetworkHierarchy.NetworkAdminhierarchyaltid = objNetworkHierarchyVM.NetworkAdminhierarchyaltid;
                    ObjnetworkHierarchy.NetworkAdminhierarchysyscode = NetworkHierarchyVM.NetworkAdminhierarchysyscode;
                    ObjnetworkHierarchy.NetworkAdminhierarchyshortdesc = NetworkHierarchyVM.NetworkAdminhierarchyshortdesc;
                    ObjnetworkHierarchy.NetworkAdminhierarchylongdesc = NetworkHierarchyVM.NetworkAdminhierarchylongdesc;
                    ObjnetworkHierarchy.NetworkAdminhierarchyparentid = NetworkHierarchyVM.NetworkAdminhierarchyparentid == 0 ? null : NetworkHierarchyVM.NetworkAdminhierarchyparentid;
                    ObjnetworkHierarchy.Serviceid = NetworkHierarchyVM.Serviceid == 0 ? 1 : NetworkHierarchyVM.Serviceid;
                    ObjnetworkHierarchy.NetworkAdminhierarchyorderno = NetworkHierarchyVM.NetworkAdminhierarchyorderno;
                    ObjnetworkHierarchy.NetworkHierarchyid = NetworkHierarchyVM.NetworkHierarchyid;
                    ObjnetworkHierarchy.NetworkAdminhierarchyremark = NetworkHierarchyVM.NetworkAdminhierarchyremark;
                    ObjnetworkHierarchy.IsActive = true;
                    ObjnetworkHierarchy.IsDeleted = false;
                    ObjnetworkHierarchy.CreatedOn = objNetworkHierarchyVM.Createddate;
                    ObjnetworkHierarchy.Createdby = objNetworkHierarchyVM.Createdby;
                    ObjnetworkHierarchy.Updatedby = _signedInUserService.CurrentUserName();
                    ObjnetworkHierarchy.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    _networkAdminhierarchyRepository.Update(ObjnetworkHierarchy);
                }
                else
                {
                    ObjnetworkHierarchy.NetworkAdminhierarchyid = NetworkHierarchyVM.NetworkAdminhierarchyid;
                    ObjnetworkHierarchy.NetworkAdminhierarchyaltid = Guid.NewGuid();
                    ObjnetworkHierarchy.NetworkAdminhierarchysyscode = NetworkHierarchyVM.NetworkAdminhierarchysyscode;
                    ObjnetworkHierarchy.NetworkAdminhierarchyshortdesc = NetworkHierarchyVM.NetworkAdminhierarchyshortdesc;
                    ObjnetworkHierarchy.NetworkAdminhierarchylongdesc = NetworkHierarchyVM.NetworkAdminhierarchylongdesc;
                    ObjnetworkHierarchy.NetworkAdminhierarchyparentid = NetworkHierarchyVM.NetworkAdminhierarchyparentid == 0 ? null : NetworkHierarchyVM.NetworkAdminhierarchyparentid;
                    ObjnetworkHierarchy.Serviceid = NetworkHierarchyVM.Serviceid == 0 ? 1 : NetworkHierarchyVM.Serviceid;
                    ObjnetworkHierarchy.NetworkAdminhierarchyorderno = NetworkHierarchyVM.NetworkAdminhierarchyorderno;
                    ObjnetworkHierarchy.NetworkHierarchyid = NetworkHierarchyVM.NetworkHierarchyid;
                    ObjnetworkHierarchy.NetworkAdminhierarchyremark = NetworkHierarchyVM.NetworkAdminhierarchyremark;
                    ObjnetworkHierarchy.Createdby = _signedInUserService.CurrentUserName();
                    _networkAdminhierarchyRepository.Add(ObjnetworkHierarchy);
                }
                await _networkAdminhierarchyRepository.Save();
            }

            baseViewModel.Data = NetworkHierarchyVM.NetworkAdminhierarchyid;
            if (NetworkHierarchyVM.NetworkAdminhierarchyid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }


        public async Task<BaseViewModel> DeleteNetworkHierarchy(int networkHierarchyID, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            NetworkAdminhierarchyViewModel ObjNetworkhierarchyVM = new NetworkAdminhierarchyViewModel();

            ObjNetworkhierarchyVM = _networkAdminhierarchyRepository.GetNetworkHierarchyById(networkHierarchyID);

            if (ObjNetworkhierarchyVM.NetworkAdminhierarchysyscode != "HO")
            {
                NetworkAdminhierarchy networkHierarchy = new();
                networkHierarchy.NetworkAdminhierarchyid = ObjNetworkhierarchyVM.NetworkAdminhierarchyid;
                networkHierarchy.NetworkAdminhierarchyaltid = ObjNetworkhierarchyVM.NetworkAdminhierarchyaltid;
                networkHierarchy.NetworkAdminhierarchysyscode = ObjNetworkhierarchyVM.NetworkAdminhierarchysyscode;
                networkHierarchy.NetworkAdminhierarchyshortdesc = ObjNetworkhierarchyVM.NetworkAdminhierarchyshortdesc;
                networkHierarchy.NetworkAdminhierarchylongdesc = ObjNetworkhierarchyVM.NetworkAdminhierarchylongdesc;
                networkHierarchy.NetworkAdminhierarchyparentid = ObjNetworkhierarchyVM.NetworkAdminhierarchyparentid;
                networkHierarchy.Serviceid = ObjNetworkhierarchyVM.Serviceid;
                networkHierarchy.NetworkAdminhierarchyorderno = ObjNetworkhierarchyVM.NetworkAdminhierarchyorderno;
                networkHierarchy.NetworkHierarchyid = ObjNetworkhierarchyVM.NetworkHierarchyid;
                networkHierarchy.NetworkAdminhierarchyremark = ObjNetworkhierarchyVM.NetworkAdminhierarchyremark;
                networkHierarchy.Createdby = ObjNetworkhierarchyVM.Createdby;
                networkHierarchy.CreatedOn = ObjNetworkhierarchyVM.Createddate;
                networkHierarchy.Updatedby = _signedInUserService.CurrentUserName();
                networkHierarchy.IsActive = false;
                networkHierarchy.IsDeleted = true;

                _networkAdminhierarchyRepository.Update(networkHierarchy);
            }

            await _networkAdminhierarchyRepository.Save();

            baseViewModel.Data = ObjNetworkhierarchyVM.NetworkAdminhierarchyid;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<NetworkAdminhierarchyViewModel> GetNetworkHierarchyById(int NetworkAdminID)
        {
            return _networkAdminhierarchyRepository.GetNetworkHierarchyById(NetworkAdminID);
        }

        #region Upload Network Configuration
        public async Task<(bool Success, string Message)> UploadNetworkConfigurationFromCSV(IFormFile networkConfigurationFile)
        {
            string[] expectedHeaders = [];
            DateTime now = DateTime.UtcNow;

            string? addressHeader = _configuration["Settings:NetworkConfigurationHeader"];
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
                var NetworkHierarchyNomenclatureList = _networkHierarchyNomenclatureRepository.GetNetworkHierarchyNomenclatureData();
                var newHierarchies = new List<NetworkAdminhierarchy>();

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


                    string networkHierarchySyscode = csv.GetField(expectedHeaders[0])!;
                    string networkHierarchyShortDesc = csv.GetField(expectedHeaders[1])!;
                    string networkHierarchyLongDesc = csv.GetField(expectedHeaders[2])!;
                    string networkHierarchyParentName = csv.GetField(expectedHeaders[3])!;
                    string networkHierarchyOfficeName = csv.GetField(expectedHeaders[4])!;
                    //string serviceName = csv.GetField(expectedHeaders[5])!;

                    //Get Service ID by name
                    int ServiceID = _signedInUserService.CurrentServiceId();

                    // Check Office Type exist in nomenclature table
                    var NetworkOfficeType = NetworkHierarchyNomenclatureList.FirstOrDefault(x =>
                            x.Networkhierarchytype!.Equals(networkHierarchyOfficeName, StringComparison.OrdinalIgnoreCase));

                    if (NetworkOfficeType == null)
                    {
                        // return (false, $"Invalid Office Type at row {csv.Context.Parser.Row}");
                        continue;                                              
                    }

                    // 2 Unique syscode check
                    var existingHierarchies = await _networkAdminhierarchyRepository.GetAllNetworkHierarchyList();

                    bool networkSyscodeExists = existingHierarchies.Any(x =>
                        string.Equals(x.NetworkAdminhierarchysyscode?.Trim(),
                        networkHierarchySyscode?.Trim(), StringComparison.OrdinalIgnoreCase)
                        && x.IsActive == true && x.IsDeleted == false)

                    || newHierarchies.Any(x =>
                        x.NetworkAdminhierarchysyscode == networkHierarchySyscode

                    );

                    //foreach (var x in existingHierarchies)
                    //{
                    //    Console.WriteLine($"DB:'{x.NetworkAdminhierarchysyscode}' CSV:'{networkHierarchySyscode}'");
                    //}
                    //var row = existingHierarchies.First();
                    //Console.WriteLine($"IsActive={row.IsActive}, IsDeleted={row.IsDeleted}");

                    if (networkSyscodeExists)
                    {
                        continue;   // skip duplicate row
                    }
                    else
                    {
                        int networkParentId = 0;

                        // Get Parent Id from DB
                        var parentFromDB = existingHierarchies.FirstOrDefault(x =>
                                           string.Equals(x.NetworkAdminhierarchysyscode?.Trim(),
                                           networkHierarchyParentName?.Trim(),
                                           StringComparison.OrdinalIgnoreCase)
                                           && x.IsActive && !x.IsDeleted);

                        if (parentFromDB != null && networkHierarchySyscode != "HO")
                        {
                            networkParentId = parentFromDB.NetworkAdminhierarchyid;

                            var newNetworkHierarchy = new NetworkAdminhierarchy
                            {
                                NetworkAdminhierarchysyscode = networkHierarchySyscode,
                                NetworkAdminhierarchyshortdesc = networkHierarchyShortDesc,
                                NetworkAdminhierarchylongdesc = networkHierarchyLongDesc,
                                NetworkAdminhierarchyparentid = networkParentId,
                                NetworkHierarchyid = NetworkOfficeType.Networkhierarchyid,
                                NetworkAdminhierarchyaltid = Guid.NewGuid(),
                                Serviceid = ServiceID,
                                Createdby = _signedInUserService.CurrentUserName()

                            };

                            //_networkAdminhierarchyRepository.Add(newHierarchies);
                            _networkAdminhierarchyRepository.Add(newNetworkHierarchy);
                            await _networkAdminhierarchyRepository.Save();
                        }   
                        
                        if(networkHierarchySyscode == "HO")
                        {
                            var newNetworkHierarchy = new NetworkAdminhierarchy
                            {
                                NetworkAdminhierarchysyscode = networkHierarchySyscode,
                                NetworkAdminhierarchyshortdesc = networkHierarchyShortDesc,
                                NetworkAdminhierarchylongdesc = networkHierarchyLongDesc,
                                NetworkAdminhierarchyparentid = networkParentId,
                                NetworkHierarchyid = NetworkOfficeType.Networkhierarchyid,
                                NetworkAdminhierarchyaltid = Guid.NewGuid(),
                                Serviceid = ServiceID,
                                Createdby = _signedInUserService.CurrentUserName()

                            };

                            //_networkAdminhierarchyRepository.Add(newHierarchies);
                            _networkAdminhierarchyRepository.Add(newNetworkHierarchy);
                            await _networkAdminhierarchyRepository.Save();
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
