using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Net;

namespace EsaySoft.Rms.API.Controllers.Security
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoginController : BaseApiController
    {

        private readonly ILogger<LoginController> _logger;
        private readonly IAuthenticationService _authenticationService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public LoginController(ILogger<LoginController> logger, IAuthenticationService authenticationService, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions, IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _authenticationService = authenticationService;
            _httpContextAccessor = httpContextAccessor;
            _localizer = localizer;
        }


        [HttpPost, Route("GetCurrentUserModules")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUserModules()
        {
            try
            {
                var _data = await _authenticationService.GetUserRole();
                UserDetailViewModel userDetailViewModel = new();

                if (_data != null && _data.Role.RoleId == (int)UserRoleTypeEnum.Admin)
                {

                    userDetailViewModel = new()
                    {
                        UserName = "Admin",
                        Role = new List<string>
                        {
                            "Admin", "Cash Collector", "Payment Receiver", "Bill Generator"
                        },
                        Module = new List<ModuleViewModel>()
                        {
                             // Configuration Module
                             new ModuleViewModel
                             {
                                 ModuleName = "Configuration",
                                 ModuleCode = "Configuration",
                                 ModuleDesc = "Revenue Management system options define key processing, configuration, integration and accounting options at the application level, including currency conversion rate types, source document and transaction source extraction start dates, and revenue accounting and thresholds.",
                                 IconName ="fa-gear",
                                 Link = "configuration-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     new SubModuleViewModel
                                     {
                                         SubMenuCode = "Exit_Module",
                                         SubMenu = "Exit Module",
                                         IconName = "fa-power-off",
                                         Link = "exit-module",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     }
                                 }
                             },
                             // MBC Module
                             new ModuleViewModel
                             {
                                 ModuleName = "MBC",
                                 ModuleCode= "MBC",
                                 ModuleDesc = "Utility Billing & Customer Service is designed to assist utilities to manage their revenue, customer satisfaction and business operations in an efficient manner. This is commonly used in industries such as electricity, water and gas supply, where the usage is metered.",
                                 IconName ="fa-file-invoice-dollar",
                                 Link = "mbc-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     // Home
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Home",
                                         SubMenuCode = "Home",
                                         IconName = "fa-home",
                                         Link = "mbc-dashboard",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     //Tariff Management 
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Tariff Management",
                                         SubMenuCode = "Tariff_Management",
                                         IconName = "fa-solid fa-atom",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                            new SubMenuDetail
                                            {
                                                SubMenuName = "Supply Type",
                                                SubMenuCode = "Supply_Type",
                                                IconName = "fa-file-alt",
                                                Link = "supply-type",
                                                SubMenus = new List<SubMenuDetail>(){}
                                            },
                                            new SubMenuDetail
                                            {
                                                SubMenuName = "Ledger",
                                                SubMenuCode = "Ledger",
                                                IconName = "fa-file-alt",
                                                Link = "ledger-master",
                                                SubMenus = new List<SubMenuDetail>(){}
                                            },
                                            new SubMenuDetail
                                            {
                                                SubMenuName = "Tariff Code",
                                                SubMenuCode = "Tariff_Code",
                                                IconName = "fa-file-alt",
                                                Link = "tariff-code",
                                                SubMenus = new List<SubMenuDetail>(){}
                                            },
                                            new SubMenuDetail
                                            {
                                                SubMenuName = "Component Master",
                                                SubMenuCode = "Component_Master",
                                                IconName = "fa-file-alt",
                                                Link = "component-master",
                                                SubMenus = new List<SubMenuDetail>(){}
                                            },
                                            new SubMenuDetail
                                            {
                                                SubMenuName = "Rate Slab Master",
                                                SubMenuCode = "Rate_Slab_Master",
                                                IconName = "fa-file-alt",
                                                Link = "rate-slab-master",
                                                SubMenus = new List<SubMenuDetail>(){}
                                            },
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Rebate Master",
                                                 SubMenuCode = "Rebate_Master",
                                                 IconName = "fa-file-alt",
                                                 Link = "rebate-master",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                            new SubMenuDetail
                                            {
                                                SubMenuName = "TOD Master",
                                                SubMenuCode = "TOD_Master",
                                                IconName = "fa-file-alt",
                                                Link = "tod-master",
                                                SubMenus = new List<SubMenuDetail>(){}
                                            },
                                         }
                                     },
                                     // Organisation Management
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Organisation Management",
                                         SubMenuCode = "Organisation_Management",
                                         IconName = "fa-solid fa-sitemap",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Company Setup",
                                                 SubMenuCode = "Company_Setup",
                                                 IconName = "fa-file-alt",
                                                 Link = "company-setup",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Admin Hierarchy",
                                                 SubMenuCode  = "Admin_Hierarchy",
                                                 IconName = "fa-file-alt",
                                                 Link = "admin-hierarchy-creation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Network Hierarchy",
                                                 SubMenuCode = "Network_Hierarchy",
                                                 IconName = "fa-file-alt",
                                                 Link = "network-hierarchy-creation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Holiday Calendar",
                                                 SubMenuCode = "Holiday_Calendar",
                                                 IconName = "fa-file-alt",
                                                 Link = "holiday-calendar",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Upload Location",
                                                 SubMenuCode = "Upload_Location",
                                                 IconName = "fa-file-alt",
                                                 Link = "upload-location",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Connection Purpose",
                                                 SubMenuCode = "Connection_Purpose",
                                                 IconName = "fa-file-alt",
                                                 Link = "connection-purpose",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             }
                                         }
                                     },
                                     //Billing Operations Management
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Billing Operation",
                                         SubMenuCode = "Billing_Operation",
                                         IconName = "fa-solid fa-money-check",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Processing Group",
                                                 SubMenuCode = "Bill_Processing_Group",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-processing-group-creation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Billing Cycle",
                                                 SubMenuCode = "Billing_Cycle",
                                                 IconName = "fa-file-alt",
                                                 Link = "billing-cycle",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bank Master",
                                                 SubMenuCode = "Bank_Master",
                                                 IconName = "fa-file-alt",
                                                 Link = "bank-master",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Processing Group Mapping",
                                                 SubMenuCode = "Bill_Processing_Group_Mapping",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-processing-group-mapping",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                SubMenuName = "Payment Processing Sequence",
                                                 SubMenuCode = "Payment_Processing_Sequence",
                                                 IconName = "fa-file-alt",
                                                 Link = "payment-processing-sequence",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                         }
                                     },
                                     // Config Menu
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Configuration",
                                         SubMenuCode = "Configuration",
                                         IconName = "fa-sliders",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Tariff Configuration",
                                                 SubMenuCode = "Tariff_Configuration",
                                                 IconName = "fa-file-alt",
                                                 Link = "tariff-configuration",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Tariff Configuration V2",
                                                 SubMenuCode = "Tariff_Configuration_V2",
                                                 IconName = "fa-file-alt",
                                                 Link = "tariff-configuration-v2",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Office Configuration",
                                                 SubMenuCode = "Office_Configuration",
                                                 IconName = "fa-file-alt",
                                                 Link = "office-configuration",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Network Configuration",
                                                 SubMenuCode = "Network_Configuration",
                                                 IconName = "fa-file-alt",
                                                 Link = "network-configuration",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                SubMenuName = "Security Deposit Configuration",
                                                 SubMenuCode = "Security_Deposit_Configuration",
                                                 IconName = "fa-file-alt",
                                                 Link = "security-deposit-configuration",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                SubMenuName = "Consumer No Configuration",
                                                 SubMenuCode = "Consumer_No_Configuration",
                                                 IconName = "fa-file-alt",
                                                 Link = "consumer-no-configuration",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "MBC Calendar",
                                                 SubMenuCode = "MBC_Calendar",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                    new SubMenuDetail
                                                     {
                                                         SubMenuName = "Workflow Configuration",
                                                         SubMenuCode = "Workflow_Configuration",
                                                         IconName = "fa-file-alt",
                                                         Link = "workflow-configuration"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Workflow Activation",
                                                         SubMenuCode = "Workflow_Activation",
                                                         IconName = "fa-file-alt",
                                                         Link = "workflow-activation"
                                                     },
                                                       new SubMenuDetail
                                                     {
                                                         SubMenuName = "Task Calendar",
                                                         SubMenuCode = "Task_Calendar",
                                                         IconName = "fa-file-alt",
                                                         Link = "task-calendar",
                                                         SubMenus = new List<SubMenuDetail>(){}
                                                     }
                                                 }
                                             }
                                         }
                                     },
                                     //Master Creation Menu
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Master Creation",
                                         SubMenuCode = "Master_Creation",
                                          IconName = "fa-user-cog",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Meter Entry",
                                                 SubMenuCode = "Meter_Entry",
                                                 IconName = "fa-file-alt",
                                                 Link = "meter-creation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Meter List",
                                                 SubMenuCode = "Meter_List",
                                                 IconName = "fa-file-alt",
                                                 Link = "meter-list",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Meter Replacement",
                                                 SubMenuCode = "Meter_Replacement",
                                                 IconName = "fa-file-alt",
                                                 Link = "meter-replacement",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Consumer Entry",
                                                 SubMenuCode = "Consumer_Entry",
                                                 IconName = "fa-file-alt",
                                                 Link = "consumer-creation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Consumer List",
                                                 SubMenuCode = "Consumer_List",
                                                 IconName = "fa-file-alt",
                                                 Link = "consumer-list",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             }
                                         }
                                     },
                                     // Meter Reading menu
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Meter Reading",
                                         SubMenuCode = "Meter_Reading",
                                         IconName = "fa-gauge-simple-high",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Manual Entry",
                                                 SubMenuCode = "Manual_Entry",
                                                 IconName = "fa-file-alt",
                                                 Link = "manual-entry",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Reading Validation",
                                                 SubMenuCode = "Reading_Validation",
                                                 IconName = "fa-file-alt",
                                                 Link = "reading-validation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             //new SubMenuDetail
                                             //{
                                             //    SubMenuName = "MDM Data",
                                             //    SubMenuCode = "MDM_Data",
                                             //    IconName = "fa-file-alt",
                                             //    Link = "mdm-data",
                                             //    SubMenus = new List<SubMenuDetail>(){}
                                             //} ,
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Data Entry/Rectify",
                                                 SubMenuCode = "Data_Entry_Rectify",
                                                 IconName = "fa-file-alt",
                                                 Link = "data-entry-rectify",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             }
                                         }
                                     },
                                     // Billing Menu
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Billing",
                                         SubMenuCode = "Billing",
                                         IconName = "fa-file-invoice-dollar",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Manual Bill Generation",
                                                 SubMenuCode = "Manual_Bill_Generation",
                                                 IconName = "fa-file-alt",
                                                 Link = "manual-bill-generation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Processing Status",
                                                 SubMenuCode = "Bill_Processing_Status",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-processing-status",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Cancellation",
                                                 SubMenuCode = "Bill_Cancellation",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-cancellation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Simulator",
                                                 SubMenuCode = "Bill_Simulator",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-simulator",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             }
                                         }
                                     },
                                     // Payment Menu
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Payment Collection",
                                         SubMenuCode = "Payment_Collection",
                                         IconName = "fa-money-check-dollar",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Collection Receipt",
                                                 SubMenuCode = "Collection_Receipt",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Cash Desk",
                                                         SubMenuCode = "Cash_Desk",
                                                         IconName = "fa-file-alt",
                                                         Link = "cash-desk"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Bulk Collection",
                                                         SubMenuCode = "Bulk_Collection",
                                                         IconName = "fa-file-alt",
                                                         Link = "bulk-collection"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Cheque Clear",
                                                         SubMenuCode = "Cheque_Clear",
                                                         IconName = "fa-file-alt",
                                                         Link = "cheque-clear"
                                                     }
                                                 }
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Payment Processing",
                                                 SubMenuCode = "Payment_Processing",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Manual Processing",
                                                         SubMenuCode = "Manual_Processing",
                                                         IconName = "fa-file-alt",
                                                         Link = "manual-processing"
                                                     }
                                                 }
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Payment Cancellation",
                                                 SubMenuCode = "Payment_Cancellation",
                                                 IconName = "fa-file-alt",
                                                 Link = "payment-cancellation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             }
                                         }
                                     },
                                     // Report Menu
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Reports",
                                         SubMenuCode = "Reports_list",
                                         IconName = "fa-chart-column",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Consumer",
                                                 SubMenuCode = "Consumer",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Consumer 360 View",
                                                         SubMenuCode = "Consumer_360_View",
                                                         IconName = "fa-file-alt",
                                                         Link = "consumer-360-view"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Consumer Status Report",
                                                         SubMenuCode = "Consumer_Status_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "consumer-status-report"
                                                     }
                                                 }
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Meter",
                                                 SubMenuCode = "Meter",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Meter Status Report",
                                                         SubMenuCode = "Meter_Status_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "meter-status-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Meter Reading Count Status Report",
                                                         SubMenuCode = "Meter_Reading_Count_Status_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "meter-reading-count-status-report"
                                                     }
                                                 }
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Billing",
                                                 SubMenuCode = "Billing",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Bill Cancellation Summary Report",
                                                         SubMenuCode = "Bill_Cancellation_Summary_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "bill-cancellation-summary-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Bill Status Report",
                                                         SubMenuCode = "Bill_Status_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "bill-status-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                        SubMenuName = "Bill Processing Group Mapping Report",
                                                        SubMenuCode = "Bill_Processing_Group_Mapping_Report",
                                                        IconName = "fa-file-alt",
                                                        Link = "bill-processing-group-mapping-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                        SubMenuName = "Unbilled Report",
                                                        SubMenuCode = "Unbilled_report",
                                                        IconName = "fa-file-alt",
                                                        Link = "unbilled-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                        SubMenuName = "Billing Summary Report",
                                                        SubMenuCode = "Billing_Summary_Report",
                                                        IconName = "fa-file-alt",
                                                        Link = "billing-summary-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                        SubMenuName = "Slab-Wise Consumption Report",
                                                        SubMenuCode = "Slab_Wise_Consumption_Report",
                                                        IconName = "fa-file-alt",
                                                        Link = "slab-wise-consumption-report"
                                                     }
                                                 }
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Collection",
                                                 SubMenuCode = "Collection",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Area Wise Payment Report",
                                                         SubMenuCode = "Area_Wise_Payment_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "area-wise-payment-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Consumer Wise Payment Report",
                                                         SubMenuCode = "Consumer_Wise_Payment_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "consumer-wise-payment-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Payment Mode Report",
                                                         SubMenuCode = "Payment_Mode_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "payment-mode-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Payment Cancellation Summary Report",
                                                         SubMenuCode = "Payment_Cancellation_Summary_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "payment-cancellation-summary-report"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Collection Summary - Billing Head Wise Report",
                                                         SubMenuCode = "Collection_Summary_Billing_Head_Wise_Report",
                                                         IconName = "fa-file-alt",
                                                         Link = "collection-summary-billing-head-wise-report"
                                                     }
                                                 }
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "MIS",
                                                 SubMenuCode = "MIS",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                     new SubMenuDetail
                                                    {
                                                        SubMenuName = "Status Report",
                                                        SubMenuCode = "Status_Report",
                                                        IconName = "fa-file-alt",
                                                        Link = "status-report",
                                                    }
                                                 }
                                             }
                                         }
                                      },
                                     // Security Menu
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Security",
                                         SubMenuCode = "Security",
                                         IconName = "fa-user-shield",
                                         Link = "",
                                          SubMenus = new List<SubMenuDetail>()
                                         {
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Manage User",
                                                 SubMenuCode = "Manage_User",
                                                 IconName = "fa-file-alt",
                                                 Link = "manage-user",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             }
                                         }
                                      },
                                     // Setting Menu
                                     //new SubModuleViewModel
                                     //{
                                     //    SubMenu = "Settings",
                                     //    SubMenuCode = "Settings",
                                     //    IconName = "fa-solid fa-gear",
                                     //    Link = "",
                                     //     SubMenus = new List<SubMenuDetail>()
                                     //    {                                             
                                     //    }
                                     // },
                                     //// Exit Module Menu
                                     //new SubModuleViewModel
                                     //{
                                     //    SubMenu = "Exit Module",
                                     //    SubMenuCode = "Exit_Module",
                                     //    IconName = "fa-power-off",
                                     //    Link = "exit-module",
                                     //    SubMenus = new List<SubMenuDetail>() { }
                                     //}
                                 }
                             },
                             // NCMS Module
                             new ModuleViewModel
                             {
                                 ModuleName = "NCMS",
                                 ModuleCode = "NCMS",
                                 ModuleDesc = "NCMS is a tool that helps businesses manage and analyze customer interactions and data. It can help businesses improve customer relationships and customer lifetime value (CLV). NCMS System integrates practices and technologies to analyze interactions across the customer lifecycle. The aim of NCMS is to enhance business relationships and increase efficiency, all while driving growth.",
                                 IconName ="fa-user-plus",
                                 Link = "ncms-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "New Connection Application",
                                         SubMenuCode = "New_Connection_Application",
                                         IconName = "fa-user-cog",
                                         Link = "new-connection-application",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Application Form",
                                                 SubMenuCode = "Application_Form",
                                                 IconName = "fa-file-alt",
                                                 Link = "application-form",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "System Verification",
                                                 SubMenuCode = "System_Verification",
                                                 IconName = "fa-file-alt",
                                                 Link = "system-verification",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Field Inspection",
                                                 SubMenuCode = "Field_Inspection",
                                                 IconName = "fa-file-alt",
                                                 Link = "field-inspection",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Demand Note",
                                                 SubMenuCode = "Demand_Note",
                                                 IconName = "fa-file-alt",
                                                 Link = "demand-note",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Demand Note Payment",
                                                 SubMenuCode = "Demand_Note_Payment",
                                                 IconName = "fa-file-alt",
                                                 Link = "demand-note-payment",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             }
                                         }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "New Consumer Connection",
                                         IconName = "fa-clipboard-list",
                                         Link = "new-consumer-connection",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Exit Module",
                                         IconName = "fa-power-off",
                                         Link = "exit-module",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     }
                                 }
                             },
                             // Complaint Management Module
                             new ModuleViewModel
                             {
                                 ModuleName = "Complaint Management",
                                 ModuleCode = "Complaint_Management",
                                 ModuleDesc = "Complaint management is the process of handling, managing, responding to, and reporting customer grievances. This process requires a streamlined approach and constant monitoring to ensure faster resolutions.",
                                 IconName ="fa-comments",
                                 Link = "complaint-management-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Complain Registration",
                                         SubMenuCode = "Complain_Registration",
                                         IconName = "fa-user-cog",
                                         Link = "complain-registration",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Complain Status",
                                         SubMenuCode = "Complain_Status",
                                         IconName = "fa-clipboard-list",
                                         Link = "complain-status",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Exit Module",
                                         SubMenuCode = "Exit_Module",
                                         IconName = "fa-power-off",
                                         Link = "exit-module",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     }
                                 }
                             }
                        }
                    };
                }
                else if (_data != null && (_data.Role.RoleId == (int)UserRoleTypeEnum.CashCollector || _data.Role.RoleId == (int)UserRoleTypeEnum.PaymentReceiver))
                {
                    userDetailViewModel = new()
                    {
                        UserName = "Admin",
                        Role = new List<string>
                        {
                            "Cash Collector"
                        },
                        Module =
                        [
                             new ModuleViewModel
                             {
                                 ModuleName = "MBC",
                                 ModuleCode  = "MBC",
                                 ModuleDesc = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
                                 IconName ="fa-file-invoice-dollar",
                                 Link = "mbc-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Payment",
                                         SubMenuCode = "Payment",
                                         IconName = "fa-money-check-dollar",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Payment Collection",
                                                 SubMenuCode = "Payment_Collection",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Cash Desk",
                                                         SubMenuCode = "Cash_Desk",
                                                         IconName = "fa-file-alt",
                                                         Link = "cash-desk"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Money Receipt Print",
                                                         SubMenuCode = "Money_Receipt_Print",
                                                         IconName = "fa-file-alt",
                                                         Link = "money-receipt-print"
                                                     }
                                                 }
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Payment Processing",
                                                 SubMenuCode = "Payment_Processing",
                                                 IconName = "fa-file-alt",
                                                 Link = "",
                                                 SubMenus = new List<SubMenuDetail>()
                                                 {
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Manual Reconciliation",
                                                         SubMenuCode = "Manual_Reconciliation",
                                                         IconName = "fa-file-alt",
                                                         Link = "manual-reconciliation"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Bank Reconciliation",
                                                         SubMenuCode = "Bank_Reconciliation",
                                                         IconName = "fa-file-alt",
                                                         Link = "bank-reconciliation"
                                                     },
                                                     new SubMenuDetail
                                                     {
                                                         SubMenuName = "Reports",
                                                         SubMenuCode = "Reports",
                                                         IconName = "fa-file-alt",
                                                         Link = "payment-reports"
                                                     }
                                                 }
                                             }
                                         }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Exit Module",
                                         SubMenuCode = "Exit_Module",
                                         IconName = "fa-power-off",
                                         Link = "exit-module",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     }
                                 }
                             }
                        ]
                    };
                }
                else if (_data != null && (_data.Role.RoleId == (int)UserRoleTypeEnum.BillGenerator || _data.Role.RoleId == (int)UserRoleTypeEnum.MeterReader))
                {
                    userDetailViewModel = new()
                    {
                        UserName = "Admin",
                        Role = new List<string>
                        {
                            "Bill Processor"
                        },
                        Module = new List<ModuleViewModel>()
                        {
                             new ModuleViewModel
                             {
                                 ModuleName = "MBC",
                                 ModuleCode = "MBC",
                                 ModuleDesc = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
                                 IconName ="fa-file-invoice-dollar",
                                 Link = "mbc-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Billing",
                                         SubMenuCode = "Billing",
                                         IconName = "fa-file-invoice-dollar",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Manual Bill Generation",
                                                 SubMenuCode = "Manual_Bill_Generation",
                                                 IconName = "fa-file-alt",
                                                 Link = "manual-bill-generation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Processing Status",
                                                 SubMenuCode = "Bill_Processing_Status",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-processing-status",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Validation",
                                                 SubMenuCode = "Bill_Validation",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-validation",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Print",
                                                 SubMenuCode = "Bill_Print",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-print",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Print Status",
                                                 SubMenuCode = "Bill_Print_Status",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-print-status",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Print Schedular",
                                                 SubMenuCode = "Bill_Print_Schedular",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-print-schedular",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Processing Schedular",
                                                 SubMenuCode = "Bill_Processing_Schedular",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-processing-schedular",
                                                 SubMenus = new List<SubMenuDetail>(){}
                                             }
                                         }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Exit Module",
                                         SubMenuCode = "Exit_Module",
                                         IconName = "fa-power-off",
                                         Link = "exit-module",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     }
                                 }
                             }
                        }
                    };
                }
                else if (_data != null && _data.Role.RoleId == (int)UserRoleTypeEnum.BillGenerator)
                {
                    userDetailViewModel = new()
                    {
                        UserName = "Admin",
                        Role = new List<string>
                        {
                            "Bill Generator"
                        },
                        Module = new List<ModuleViewModel>()
                        {
                             new ModuleViewModel
                             {
                                 ModuleName = "Configuration",
                                 ModuleCode = "Configuration",
                                 ModuleDesc = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
                                 IconName ="configuration.png",
                                 Link = "configuration-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Component Creation",
                                         SubMenuCode = "Component_Creation",
                                         IconName = "fa-user-cog",
                                         Link = "component-creation",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Tariff Creation",
                                         SubMenuCode = "Tariff_Creation",
                                         IconName = "fa-file-alt",
                                         Link = "tariff-creation",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Rate Slab Creation",
                                         SubMenuCode = "Rate_Slab_Creation",
                                         IconName = "fa-clipboard-list",
                                         Link = "rate-slab-creation",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Tariff Configuration",
                                         SubMenuCode = "Tariff_Configuration",
                                         IconName = "fa-file-alt",
                                         Link = "tariff-configuration",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Exit Module",
                                         SubMenuCode = "Exit_Module",
                                         IconName = "fa-power-off",
                                         Link = "exit-module",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     }
                                 }
                             },
                             new ModuleViewModel
                             {
                                 ModuleName = "MBC",
                                 ModuleCode = "MBC",
                                 ModuleDesc = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
                                 IconName ="mbc.png",
                                 Link = "mbc-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Meter reading",
                                         SubMenuCode = "Meter_reading",
                                         IconName = "fa-user-cog",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "MDM Data",
                                                 SubMenuCode = "MDM_Data",
                                                 IconName = "fa-file-alt",
                                                 Link = "mdm-data"
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Manual Meter Reading Entry",
                                                 SubMenuCode = "Manual_Meter_Reading_Entry",
                                                 IconName = "fa-file-alt",
                                                 Link = "manual-meter-reading-entry"
                                             }
                                         }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Billing",
                                         SubMenuCode = "Billing",
                                         IconName = "fa-clipboard-list",
                                         Link = "",
                                         SubMenus = new List<SubMenuDetail>()
                                         {
                                            new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Generation",
                                                 SubMenuCode = "Bill_Generation",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-generation"
                                             },
                                             new SubMenuDetail
                                             {
                                                 SubMenuName = "Bill Processing",
                                                 SubMenuCode = "Bill_Processing",
                                                 IconName = "fa-file-alt",
                                                 Link = "bill-processing"
                                             }
                                         }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Exit Module",
                                         SubMenuCode = "Exit_Module",
                                         IconName = "fa-power-off",
                                         Link = "exit-module",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     }
                                 }
                             },
                             new ModuleViewModel
                             {
                                 ModuleName = "NCMS",
                                 ModuleCode = "NCMS",
                                 ModuleDesc = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
                                 IconName ="ncms.png",
                                 Link = "ncms-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "New Connection Application",
                                         SubMenuCode = "New_Connection_Application",
                                         IconName = "fa-user-cog",
                                         Link = "new-connection-application",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "New Consumer Connection",
                                         SubMenuCode = "New_Consumer_Connection",
                                         IconName = "fa-clipboard-list",
                                         Link = "new-consumer-connection",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Exit Module",
                                         SubMenuCode = "Exit_Module",
                                         IconName = "fa-power-off",
                                         Link = "exit-module",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     }
                                 }
                             },
                             new ModuleViewModel
                             {
                                 ModuleName = "Complaint Management",
                                 ModuleCode = "Complaint_Management",
                                 ModuleDesc = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
                                 IconName ="complaint.png",
                                 Link = "complaint-management-dashboard",
                                 SubMenus = new List<SubModuleViewModel>()
                                 {
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Complain Registration",
                                         SubMenuCode = "Complain_Registration",
                                         IconName = "fa-user-cog",
                                         Link = "complain-registration",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Complain Sttus",
                                         SubMenuCode = "Complain_Sttus",
                                         IconName = "fa-clipboard-list",
                                         Link = "complain-sttus",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     },
                                     new SubModuleViewModel
                                     {
                                         SubMenu = "Exit Module",
                                         SubMenuCode = "Exit_Module",
                                         IconName = "fa-power-off",
                                         Link = "exit-module",
                                         SubMenus = new List<SubMenuDetail>() { }
                                     }
                                 }
                             }
                        }
                    };
                }
                else
                {
                    return BadRequest(new
                    {
                        Data = Enumerable.Empty<UserDetailViewModel>(),
                        StatusCode = HttpStatusCode.BadRequest,
                        StatusMessage = _localizer["InvalidCredentials"]
                    });
                }
                return Ok(userDetailViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetModulesByUser");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<UserDetailViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }


        [HttpPost, Route("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
        {
            try
            {
                var newToken = await _authenticationService.RefreshToken(refreshToken);

                return Ok(newToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RefreshToken");
                return Unauthorized(new
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                    StatusMessage = ex.Message
                });
            }
        }
    }

}