using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.DataAccessLayer.Database
{
    public static class ModuleDataInitializer
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            #region Root Module Data
            //Configuration module menu
            modelBuilder.Entity<Module>().HasData(
                new Module() { ModuleId = 1, ModuleCode = "Configuration", ModuleName = "Configuration", ModuleDesc = "Revenue Management system options define key processing, configuration, integration and accounting options at the application level, including currency conversion rate types, source document and transaction source extraction start dates, and revenue accounting and thresholds.", IconName = "fa-gear", ModuleRoute = "configuration-dashboard", OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            ///MBC Module menu
            modelBuilder.Entity<Module>().HasData(
                new Module() { ModuleId = 2, ModuleCode = "MBC", ModuleName = "MBC", ModuleDesc = "Utility Billing & Customer Service is designed to assist utilities to manage their revenue, customer satisfaction and business operations in an efficient manner. This is commonly used in industries such as electricity, water and gas supply, where the usage is metered.", IconName = "fa-file-invoice-dollar", ModuleRoute = "mbc-dashboard", OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            ///NCMS Module menu
            modelBuilder.Entity<Module>().HasData(
                new Module() { ModuleId = 3, ModuleCode = "NCMS", ModuleName = "NCMS", ModuleDesc = "NCMS is a tool that helps businesses manage and analyze customer interactions and data. It can help businesses improve customer relationships and customer lifetime value (CLV). NCMS System integrates practices and technologies to analyze interactions across the customer lifecycle. The aim of NCMS is to enhance business relationships and increase efficiency, all while driving growth.", IconName = "fa-user-plus", ModuleRoute = "ncms-dashboard", OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            ///Complain Management Module menu
            modelBuilder.Entity<Module>().HasData(
                new Module() { ModuleId = 4, ModuleCode = "Complaint_Management", ModuleName = "Complaint Management", ModuleDesc = "Complaint management is the process of handling, managing, responding to, and reporting customer grievances. This process requires a streamlined approach and constant monitoring to ensure faster resolutions.", IconName = "fa-comments", ModuleRoute = "complaint-management-dashboard", OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );
            #endregion


            #region Sub Module Data
            modelBuilder.Entity<Module>().HasData(
                new Module() { ModuleId = 51, ModuleCode = "Exit_Module", ModuleName = "Exit Module", ModuleDesc = "", IconName = "fa-power-off", ModuleRoute = "exit-module", ParentId = 1, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
                new Module() { ModuleId = 52, ModuleCode = "Master_Data", ModuleName = "Master Data", ModuleDesc = "", IconName = "fa-user-cog", ModuleRoute = "", ParentId = 2, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
               new Module() { ModuleId = 53, ModuleCode = "Master_Config", ModuleName = "Master Config", ModuleDesc = "", IconName = "fa-sliders", ModuleRoute = "", ParentId = 2, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
               new Module() { ModuleId = 54, ModuleCode = "Meter_Reading", ModuleName = "Meter Reading", ModuleDesc = "", IconName = "fa-gauge-simple-high", ModuleRoute = "", ParentId = 2, OrderNo = 3, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
              new Module() { ModuleId = 55, ModuleCode = "Payment", ModuleName = "Payment", ModuleDesc = "", IconName = "fa-money-check-dollar", ModuleRoute = "", ParentId = 2, OrderNo = 4, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
              new Module() { ModuleId = 56, ModuleCode = "Exit_Module", ModuleName = "Exit Module", ModuleDesc = "", IconName = "fa-power-off", ModuleRoute = "exit-module", ParentId = 2, OrderNo = 10, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
              new Module() { ModuleId = 57, ModuleCode = "Billing", ModuleName = "Billing", ModuleDesc = "", IconName = "fa-power-off", ModuleRoute = "exit-module", ParentId = 2, OrderNo = 5, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            //NCMS management sub module
            modelBuilder.Entity<Module>().HasData(
              new Module() { ModuleId = 71, ModuleCode = "New_Connection_Application", ModuleName = "New Connection Application", ModuleDesc = "", IconName = "fa-user-cog", ModuleRoute = "new-connection-application", ParentId = 3, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
              new Module() { ModuleId = 72, ModuleCode = "New_Consumer_Connection", ModuleName = "New Consumer Connection", ModuleDesc = "", IconName = "fa-clipboard-list", ModuleRoute = "new-consumer-connection", ParentId = 3, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
              new Module() { ModuleId = 73, ModuleCode = "Exit_Module", ModuleName = "Exit Module", ModuleDesc = "", IconName = "fa-power-off", ModuleRoute = "exit-module", ParentId = 3, OrderNo = 3, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            //complain management sub module
            modelBuilder.Entity<Module>().HasData(
              new Module() { ModuleId = 91, ModuleCode = "Complain_Registration", ModuleName = "Complain Registration", ModuleDesc = "", IconName = "fa-user-cog", ModuleRoute = "complain-registration", ParentId = 4, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
              new Module() { ModuleId = 92, ModuleCode = "Complain_Status", ModuleName = "Complain Status", ModuleDesc = "", IconName = "fa-clipboard-list", ModuleRoute = "complain-status", ParentId = 4, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Module>().HasData(
              new Module() { ModuleId = 93, ModuleCode = "Exit_Module", ModuleName = "Exit Module", ModuleDesc = "", IconName = "fa-power-off", ModuleRoute = "exit-module", ParentId = 4, OrderNo = 3, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );
            #endregion


            #region Menu Related data
            //menu of module id 52
            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 1, MenuCode = "Tariff_Creation", MenuName = "Tariff Creation", IconName = "fa-file-alt", MenuRoute = "tariff-creation", ModuleId = 52, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 2, MenuCode = "Component_Creation", MenuName = "Component Creation", IconName = "fa-file-alt", MenuRoute = "component-creation", ModuleId = 52, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 3, MenuCode = "Rate_Slab_Creation", MenuName = "Rate Slab Creation", IconName = "fa-file-alt", MenuRoute = "rate-slab-creation", ModuleId = 52, OrderNo = 3, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 4, MenuCode = "Consumer_Entry", MenuName = "Consumer Entry", IconName = "fa-file-alt", MenuRoute = "consumer-creation", ModuleId = 52, OrderNo = 4, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 5, MenuCode = "Meter_Entry", MenuName = "Meter Entry", IconName = "fa-file-alt", MenuRoute = "meter-creation", ModuleId = 52, OrderNo = 5, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 6, MenuCode = "Consumer_List", MenuName = "Consumer_List", IconName = "fa-file-alt", MenuRoute = "consumer-list", ModuleId = 52, OrderNo = 6, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 7, MenuCode = "Meter_List", MenuName = "Meter List", IconName = "fa-file-alt", MenuRoute = "meter-list", ModuleId = 52, OrderNo = 7, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 8, MenuCode = "Admin_Hierarchy", MenuName = "Admin Hierarchy", IconName = "fa-file-alt", MenuRoute = "admin-hierarchy-creation", ModuleId = 52, OrderNo = 8, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 9, MenuCode = "Network_Hierarchy", MenuName = "Network_Hierarchy", IconName = "fa-file-alt", MenuRoute = "network-hierarchy-creation", ModuleId = 52, OrderNo = 9, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 10, MenuCode = "Holiday_Creation", MenuName = "Holiday Creation", IconName = "fa-file-alt", MenuRoute = "holiday-creation", ModuleId = 52, OrderNo = 10, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 11, MenuCode = "Ledger", MenuName = "Ledger", IconName = "fa-file-alt", MenuRoute = "ledger-master", ModuleId = 52, OrderNo = 11, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 12, MenuCode = "Processing_Cycle", MenuName = "Processing Cycle", IconName = "fa -file-alt", MenuRoute = "bill-group-creation", ModuleId = 52, OrderNo = 12, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 13, MenuCode = "Billing_Cycle", MenuName = "Billing Cycle", IconName = "fa-file-alt", MenuRoute = "billing-cycle", ModuleId = 52, OrderNo = 13, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 14, MenuCode = "Rebate_Entry", MenuName = "Rebate Entry", IconName = "fa-file-alt", MenuRoute = "rebate-entry", ModuleId = 52, OrderNo = 14, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 15, MenuCode = "Supply_Type", MenuName = "Supply Type", IconName = "fa-file-alt", MenuRoute = "supply-type", ModuleId = 52, OrderNo = 15, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            //menu of module id 53
            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 31, MenuCode = "Tariff_Configuration", MenuName = "Tariff Configuration", IconName = "fa-file-alt", MenuRoute = "tariff-configuration", ModuleId = 52, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 32, MenuCode = "Office_Configuration", MenuName = "Office Configuration", IconName = "fa-file-alt", MenuRoute = "office-configuration", ModuleId = 53, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 33, MenuCode = "Network_Configuration", MenuName = "Network Configuration", IconName = "fa-file-alt", MenuRoute = "network-configuration", ModuleId = 53, OrderNo = 3, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 34, MenuCode = "Processing_Cycle_Mapping", MenuName = "Processing Cycle Mapping", IconName = "fa-file-alt", MenuRoute = "bill-group-mapping", ModuleId = 53, OrderNo = 4, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 35, MenuCode = "MBC_Calendar", MenuName = "MBC Calendar", IconName = "fa-file-alt", MenuRoute = "mbc-calendar", ModuleId = 53, OrderNo = 5, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 36, MenuCode = "Process_Configuration", MenuName = "Process Configuration", IconName = "fa-file-alt", MenuRoute = "process-configuration", ModuleId = 53, ParentMenuId = 35, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 37, MenuCode = "Process_Master_Activation", MenuName = "Process Master Activation", IconName = "fa-file-alt", MenuRoute = "process-admin", ModuleId = 53, ParentMenuId = 35, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 38, MenuCode = "Task_Calendar", MenuName = "Task_Calendar", IconName = "fa-file-alt", MenuRoute = "task-calendar", ModuleId = 53, ParentMenuId = 35, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            //menu of module id 54
            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 51, MenuCode = "Manual_Meter_Reading_Entry", MenuName = "Manual Meter Reading Entry", IconName = "fa-file-alt", MenuRoute = "manual-meter-reading-entry", ModuleId = 54, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 52, MenuCode = "Meter_Reading_Validation", MenuName = "Meter Reading Validation", IconName = "fa-file-alt", MenuRoute = "meter-reading-validation", ModuleId = 54, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 53, MenuCode = "MDM_Data", MenuName = "MDM Data", IconName = "fa-file-alt", MenuRoute = "mdm-data", ModuleId = 54, OrderNo = 3, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            //menu of module id 55 
            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 71, MenuCode = "Payment_Collection", MenuName = "Payment Collection", IconName = "fa-file-alt", MenuRoute = "", ModuleId = 55, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 72, MenuCode = "Cash_Desk", MenuName = "Cash Desk", IconName = "fa-file-alt", MenuRoute = "cash-desk", ModuleId = 55, ParentMenuId = 71, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 73, MenuCode = "Money_Receipt_Print", MenuName = "Money Receipt Print", IconName = "fa-file-alt", MenuRoute = "money-receipt-print", ModuleId = 55, ParentMenuId = 71, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 81, MenuCode = "Payment_Processing", MenuName = "Payment Processing", IconName = "fa-file-alt", MenuRoute = "", ModuleId = 55, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 82, MenuCode = "Manual_Reconciliation", MenuName = "Manual Reconciliation", IconName = "fa-file-alt", MenuRoute = "manual-reconciliation", ModuleId = 55, ParentMenuId=81, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 83, MenuCode = "Bank_Reconciliation", MenuName = "Bank Reconciliation", IconName = "fa-file-alt", MenuRoute = "bank-reconciliation", ModuleId = 55, ParentMenuId=81, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 84, MenuCode = "Reports", MenuName = "Reports", IconName = "fa-file-alt", MenuRoute = "payment-reports", ModuleId = 55, ParentMenuId=81, OrderNo = 3, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            //menu of module id 57
            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 91, MenuCode = "Manual_Bill_Generation", MenuName = "Manual Bill Generation", IconName = "fa-file-alt", MenuRoute = "manual-bill-generation", ModuleId = 57, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 92, MenuCode = "Bill_Processing_Status", MenuName = "Bill Processing Status", IconName = "fa-file-alt", MenuRoute = "bill-processing-status", ModuleId = 57, OrderNo = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 93, MenuCode = "Bill_Validation", MenuName = "Bill Validation", IconName = "fa-file-alt", MenuRoute = "bill-validation", ModuleId = 57, OrderNo = 3, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 94, MenuCode = "Bill_Print", MenuName = "Bill Print", IconName = "fa-file-alt", MenuRoute = "bill-print", ModuleId = 57, OrderNo = 4, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 95, MenuCode = "Bill_Print_Status", MenuName = "Bill Print Status", IconName = "fa-file-alt", MenuRoute = "bill-print-status", ModuleId = 57, OrderNo = 5, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 96, MenuCode = "Bill_Print_Schedular", MenuName = "Bill Print Schedular", IconName = "fa-file-alt", MenuRoute = "bill-print-schedular", ModuleId = 57, OrderNo = 6, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 97, MenuCode = "Bill_Processing_Schedular", MenuName = "Bill Processing Schedular", IconName = "fa-file-alt", MenuRoute = "bill-processing-schedular", ModuleId = 57, OrderNo = 7, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );


            ////blank menu
            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 98, MenuCode = "Tariff_Creation", MenuName = "Tariff", IconName = "fa-file-alt", MenuRoute = "tariff", ModuleId = 57, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 99, MenuCode = "Tariff_Creation", MenuName = "Tariff", IconName = "fa-file-alt", MenuRoute = "tariff", ModuleId = 57, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 100, MenuCode = "Tariff_Creation", MenuName = "Tariff", IconName = "fa-file-alt", MenuRoute = "tariff", ModuleId = 57, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 101, MenuCode = "Tariff_Creation", MenuName = "Tariff", IconName = "fa-file-alt", MenuRoute = "tariff", ModuleId = 57, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu() { MenuId = 102, MenuCode = "Tariff_Creation", MenuName = "Tariff", IconName = "fa-file-alt", MenuRoute = "tariff", ModuleId = 57, OrderNo = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );


            #endregion

        }
    }
}
