using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.DataAccessLayer.Database
{
    public static class DefaultDataInitializer
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Company>().HasData(
                new Company { CompanyId = 1, CompanySysCode = "Azeri", CompanyName = "Azeri", CompanyAddress1 = "Baku", CompanyCity = "Baku", IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), DateFormat = "YYYY/MM/DD" });

            modelBuilder.Entity<Utility>().HasData(
               new Utility() { Utilityid = 1, Utilitysyscode = "Gas", Utilityshortdesc = "Gas", Utilitylongdesc = "Gas", IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
               new Utility() { Utilityid = 2, Utilitysyscode = "Electricity", Utilityshortdesc = "Electricity", Utilitylongdesc = "Electricity", IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
               new Utility() { Utilityid = 3, Utilitysyscode = "Water", Utilityshortdesc = "Water", Utilitylongdesc = "Water", IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Service>().HasData(
               new Service() { Serviceid = 1, Servicealtid = new Guid("28bee5c7-fbd3-409d-bb94-bca767a4b57a"), Servicesyscode = "AZERI-GAS", Serviceshortdesc = "AZERI-GAS", Servicelongdesc = "AZERI-GAS", Companyid = 1, Utilityid = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Lookup>().HasData(
                new Lookup { Id = 101, Syscode = "FL", Shortdescription = "FL", Longdescription = "Flate Rate", Lookupcategory = "RATE_SLAB_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 102, Syscode = "VR", Shortdescription = "VR", Longdescription = "Variable Rate", Lookupcategory = "RATE_SLAB_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 103, Syscode = "FX", Shortdescription = "FX", Longdescription = "Fixed Rate", Lookupcategory = "RATE_SLAB_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 104, Syscode = "FA", Shortdescription = "FA", Longdescription = "Additional Fixed Rate", Lookupcategory = "RATE_SLAB_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                new Lookup { Id = 105, Syscode = "SVR", Shortdescription = "SVR", Longdescription = "Slab Variable Rate", Lookupcategory = "RATE_SLAB_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false, UtilityType = "ENERGY" },
                new Lookup { Id = 106, Syscode = "PX", Shortdescription = "PX", Longdescription = "Percentage", Lookupcategory = "RATE_SLAB_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },
                new Lookup { Id = 107, Syscode = "MD", Shortdescription = "MD", Longdescription = "Maximum Demand", Lookupcategory = "RATE_SLAB_TYPE", Lookupvalue = null, Sortorder = 7, Parentid = null, Isdelete = false, UtilityType = "ENERGY" },

                new Lookup { Id = 201, Syscode = "01", Shortdescription = "JAN", Longdescription = "January", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 202, Syscode = "02", Shortdescription = "FEB", Longdescription = "February", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 203, Syscode = "03", Shortdescription = "MAR", Longdescription = "March", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 204, Syscode = "04", Shortdescription = "APR", Longdescription = "April", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                new Lookup { Id = 205, Syscode = "05", Shortdescription = "MAY", Longdescription = "May", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                new Lookup { Id = 206, Syscode = "06", Shortdescription = "JUN", Longdescription = "June", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },
                new Lookup { Id = 207, Syscode = "07", Shortdescription = "JUL", Longdescription = "July", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 7, Parentid = null, Isdelete = false },
                new Lookup { Id = 208, Syscode = "08", Shortdescription = "AUG", Longdescription = "August", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 209, Syscode = "09", Shortdescription = "SEP", Longdescription = "September", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 9, Parentid = null, Isdelete = false },
                new Lookup { Id = 210, Syscode = "10", Shortdescription = "OCT", Longdescription = "October", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 10, Parentid = null, Isdelete = false },
                new Lookup { Id = 211, Syscode = "11", Shortdescription = "NOV", Longdescription = "November", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 11, Parentid = null, Isdelete = false },
                new Lookup { Id = 212, Syscode = "12", Shortdescription = "DEC", Longdescription = "December", Lookupcategory = "MONTH_TYPE", Lookupvalue = null, Sortorder = 12, Parentid = null, Isdelete = false },

                new Lookup { Id = 221, Syscode = "INCORRECTMTRREADING", Shortdescription = "Incorrect meter reading", Longdescription = "Incorrect meter reading", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false }, new Lookup { Id = 222, Syscode = "INCORRECTBILLDATE", Shortdescription = "Incorrect bill date", Longdescription = "Incorrect bill date", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 223, Syscode = "INCORRECTBILLPERIOD", Shortdescription = "Incorrect billing period", Longdescription = "Incorrect billing period", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 224, Syscode = "INCORRECTTAX", Shortdescription = "Incorrect tax calculations", Longdescription = "Incorrect tax calculations", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                new Lookup { Id = 225, Syscode = "INCORRECTBILLCAL", Shortdescription = "Incorrect Calculation", Longdescription = "Incorrect Calculation", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                new Lookup { Id = 226, Syscode = "WRONGCURRENCY", Shortdescription = "Wrong currency", Longdescription = "Wrong currency used in the bill", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },
                new Lookup { Id = 227, Syscode = "DUPBILL", Shortdescription = "Duplicate bill", Longdescription = "Duplicate bill", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 7, Parentid = null, Isdelete = false },
                new Lookup { Id = 228, Syscode = "CUSTREQUEST", Shortdescription = "Customer requested", Longdescription = "Customer requested bill cancellation", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 229, Syscode = "INCORRECTCONSUMPTION", Shortdescription = "Incorrect consumption", Longdescription = "Incorrect consumption details", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 9, Parentid = null, Isdelete = false },
                new Lookup { Id = 230, Syscode = "INCORRECTPAYMENTMETHOD", Shortdescription = "Incorrect payment method", Longdescription = "Incorrect payment method details", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 10, Parentid = null, Isdelete = false },
                new Lookup { Id = 231, Syscode = "SYSTEMERROR", Shortdescription = "System error billing", Longdescription = "System error during bill generation", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 11, Parentid = null, Isdelete = false },
                new Lookup { Id = 232, Syscode = "FRAUDTRANSACTION", Shortdescription = "Fraudulent or unauthorized transaction", Longdescription = "Fraudulent or unauthorized transaction detected", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 12, Parentid = null, Isdelete = false },
                new Lookup { Id = 233, Syscode = "BILLGENERATEINAVTIVEACCOUNT", Shortdescription = "Bill generated inactive account", Longdescription = "Bill generated for inactive account", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 13, Parentid = null, Isdelete = false },
                new Lookup { Id = 234, Syscode = "MANUALCANCEL", Shortdescription = "Manual cancellation", Longdescription = "Manual cancellation requested", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 14, Parentid = null, Isdelete = false },
                new Lookup { Id = 235, Syscode = "ERRORLASTBILL", Shortdescription = "Error previous bill", Longdescription = "Error in the previous bill", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 15, Parentid = null, Isdelete = false },
                new Lookup { Id = 236, Syscode = "METERFAULTY", Shortdescription = "Meter Faulty", Longdescription = "Meter Faulty", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 16, Parentid = null, Isdelete = false },
                new Lookup { Id = 237, Syscode = "ERRORBILLSOFTWARE", Shortdescription = "Calculation errors billing software", Longdescription = "Calculation errors in billing software", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 17, Parentid = null, Isdelete = false },
                new Lookup { Id = 238, Syscode = "OTHERS", Shortdescription = "Others", Longdescription = "Others", Lookupcategory = "BILL_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 18, Parentid = null, Isdelete = false },

                new Lookup { Id = 251, Syscode = "PAYMENTWRONGBILL", Shortdescription = "Payment received wrong bill", Longdescription = "Payment received for the wrong bill", Lookupcategory = "PAYMENT_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 252, Syscode = "PAYMENTREVERSESOURCE", Shortdescription = "Payment reversed to source", Longdescription = "Payment reversed to source", Lookupcategory = "PAYMENT_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 253, Syscode = "OTHERS", Shortdescription = "Others", Longdescription = "Others", Lookupcategory = "PAYMENT_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 99, Parentid = null, Isdelete = false },
                new Lookup { Id = 254, Syscode = "CHQBOUNCE", Shortdescription = "Cheque Bounce", Longdescription = "Cheque Bounce", Lookupcategory = "PAYMENT_CANCELLATION_REASONS_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                new Lookup { Id = 301, Syscode = "CASH", Shortdescription = "CASH", Longdescription = "CASH", Lookupcategory = "PAYMENT_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 302, Syscode = "CHEQUE", Shortdescription = "CHEQUE", Longdescription = "CHEQUE", Lookupcategory = "PAYMENT_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 303, Syscode = "CREDIT / DEBIT CARD", Shortdescription = "CREDIT/ DEBIT CARD", Longdescription = "CREDIT/ DEBIT CARD", Lookupcategory = "PAYMENT_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 304, Syscode = "WALLET", Shortdescription = "WALLET", Longdescription = "WALLET", Lookupcategory = "PAYMENT_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                new Lookup { Id = 305, Syscode = "UPI", Shortdescription = "UPI", Longdescription = "UPI", Lookupcategory = "PAYMENT_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                new Lookup { Id = 306, Syscode = "NETBANKING", Shortdescription = "NET BANKING", Longdescription = "NET BANKING", Lookupcategory = "PAYMENT_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = true },

                new Lookup { Id = 320, Syscode = "OK", Shortdescription = "OK", Longdescription = "OK", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 321, Syscode = "RC", Shortdescription = "Round Complete", Longdescription = "Round Complete", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = 320, Isdelete = true },
                new Lookup { Id = 322, Syscode = "HLK", Shortdescription = "House Lock", Longdescription = "House Lock", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 323, Syscode = "RNT", Shortdescription = "Reading Not Taken", Longdescription = "Reading Not Taken", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = 322, Isdelete = true },
                new Lookup { Id = 324, Syscode = "Defective", Shortdescription = "Defective", Longdescription = "Defective", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                new Lookup { Id = 325, Syscode = "MNA", Shortdescription = "Meter Not Available", Longdescription = "Meter Not Available", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = 324, Isdelete = true },
                new Lookup { Id = 326, Syscode = "MTRINACCESS", Shortdescription = "Meter Inaccessible", Longdescription = "Meter Inaccessible", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 7, Parentid = 322, Isdelete = true },
                new Lookup { Id = 327, Syscode = "OKMTR", Shortdescription = "Ok Meter", Longdescription = "Ok Meter", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = 320, Isdelete = true },
                new Lookup { Id = 328, Syscode = "HLK2", Shortdescription = "House Lock", Longdescription = "House Lock", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 9, Parentid = 322, Isdelete = true },
                new Lookup { Id = 329, Syscode = "DEFMTR", Shortdescription = "Defective Meter", Longdescription = "Defective Meter", Lookupcategory = "METER_READING_STATUS_TYPE", Lookupvalue = null, Sortorder = 10, Parentid = 324, Isdelete = true },

                new Lookup { Id = 341, Syscode = "DLMS", Shortdescription = "DLMS", Longdescription = "DLMS", Lookupcategory = "METER_PROTOCOL", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 342, Syscode = "NONDLMS", Shortdescription = "Non-DLMS", Longdescription = "Non-DLMS", Lookupcategory = "METER_PROTOCOL", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                new Lookup { Id = 345, Syscode = "WC", Shortdescription = "WC", Longdescription = "WC", Lookupcategory = "METER_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 346, Syscode = "HT", Shortdescription = "HT", Longdescription = "HT", Lookupcategory = "METER_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 347, Syscode = "LTCT", Shortdescription = "LTCT", Longdescription = "LTCT", Lookupcategory = "METER_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },

                new Lookup { Id = 351, Syscode = "1PH", Shortdescription = "Single Phase", Longdescription = "Single Phase", Lookupcategory = "METER_PHASE_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false, UtilityType = "ENERGY" },
                new Lookup { Id = 352, Syscode = "3PH", Shortdescription = "Three Phase", Longdescription = "Three Phase", Lookupcategory = "METER_PHASE_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false, UtilityType = "ENERGY" },
                new Lookup { Id = 371, Syscode = "High", Shortdescription = "High", Longdescription = "High", Lookupcategory = "METER_PHASE_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false, UtilityType = "GAS" },
                new Lookup { Id = 372, Syscode = "Medium", Shortdescription = "Medium", Longdescription = "Medium", Lookupcategory = "METER_PHASE_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false, UtilityType = "GAS" },
                new Lookup { Id = 373, Syscode = "Low", Shortdescription = "Low", Longdescription = "Low", Lookupcategory = "METER_PHASE_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false, UtilityType = "GAS" },

                new Lookup { Id = 355, Syscode = "VALID", Shortdescription = "Valid", Longdescription = "Valid", Lookupcategory = "METER_VALIDATION_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 356, Syscode = "WARNING", Shortdescription = "Warning", Longdescription = "Warning", Lookupcategory = "METER_VALIDATION_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 357, Syscode = "AVG", Shortdescription = "Avarage", Longdescription = "Avarage", Lookupcategory = "METER_VALIDATION_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 358, Syscode = "PENDING", Shortdescription = "Pending", Longdescription = "Pending", Lookupcategory = "METER_VALIDATION_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                new Lookup { Id = 401, Syscode = "EQ", Shortdescription = "Equal to", Longdescription = "Equal to", Lookupcategory = "CONDITION_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 402, Syscode = "GT", Shortdescription = "Greater than", Longdescription = "Greater than", Lookupcategory = "CONDITION_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 403, Syscode = "LT", Shortdescription = "Less than", Longdescription = "Less than", Lookupcategory = "CONDITION_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 404, Syscode = "GE", Shortdescription = "Greater than Equal to", Longdescription = "Greater than Equal to", Lookupcategory = "CONDITION_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                new Lookup { Id = 405, Syscode = "LE", Shortdescription = "Less than Equal to", Longdescription = "Less than Equal to", Lookupcategory = "CONDITION_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                new Lookup { Id = 406, Syscode = "NE", Shortdescription = "Not Equal to", Longdescription = "Not Equal to", Lookupcategory = "CONDITION_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },

                new Lookup { Id = 425, Syscode = "WE", Shortdescription = "Week End Holiday", Longdescription = "Week End Holiday", Lookupcategory = "HOLIDAY_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = true },
                new Lookup { Id = 426, Syscode = "FH", Shortdescription = "Festive Holiday", Longdescription = "Festive Holiday", Lookupcategory = "HOLIDAY_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 427, Syscode = "NH", Shortdescription = "National Holiday", Longdescription = "National Holiday", Lookupcategory = "HOLIDAY_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                new Lookup { Id = 434, Syscode = "amp", Shortdescription = "amp", Longdescription = "amp", Lookupcategory = "UNIT_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false, UtilityType = "ENERGY" },
                new Lookup { Id = 435, Syscode = "kWh", Shortdescription = "kWh", Longdescription = "kWh", Lookupcategory = "UNIT_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false, UtilityType = "ENERGY" },
                new Lookup { Id = 436, Syscode = "kVA", Shortdescription = "kVA", Longdescription = "kVA", Lookupcategory = "UNIT_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false, UtilityType = "ENERGY" },
                new Lookup { Id = 437, Syscode = "HP", Shortdescription = "HP", Longdescription = "HP", Lookupcategory = "UNIT_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false, UtilityType = "ENERGY" },
                new Lookup { Id = 438, Syscode = "SCM", Shortdescription = "SCM", Longdescription = "SCM", Lookupcategory = "UNIT_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false, UtilityType = "GAS" },
                new Lookup { Id = 439, Syscode = "CDM", Shortdescription = "CDM", Longdescription = "CDM", Lookupcategory = "UNIT_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false, UtilityType = "GAS" },
                new Lookup { Id = 440, Syscode = "BAR", Shortdescription = "BAR", Longdescription = "BAR", Lookupcategory = "UNIT_TYPE", Lookupvalue = null, Sortorder = 7, Parentid = null, Isdelete = false, UtilityType = "GAS" },

                new Lookup { Id = 445, Syscode = "PREPAID", Shortdescription = "Pre Paid", Longdescription = "Pre Paid", Lookupcategory = "METER_BILL_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 446, Syscode = "POSTPAID", Shortdescription = "Post Paid", Longdescription = "Post Paid", Lookupcategory = "METER_BILL_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                new Lookup { Id = 448, Syscode = "INSTALLED", Shortdescription = "INSTALLED", Longdescription = "INSTALLED", Lookupcategory = "METER_STATUS", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 449, Syscode = "AVAILABLE", Shortdescription = "AVAILABLE", Longdescription = "AVAILABLE", Lookupcategory = "METER_STATUS", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 450, Syscode = "DEFECTIVE", Shortdescription = "DEFECTIVE", Longdescription = "DEFECTIVE", Lookupcategory = "METER_STATUS", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                new Lookup { Id = 451, Syscode = "TOD1", Shortdescription = "TOD1", Longdescription = "TOD1", Lookupcategory = "COMPONENT_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 452, Syscode = "TOD2", Shortdescription = "TOD2", Longdescription = "TOD2", Lookupcategory = "COMPONENT_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 453, Syscode = "TOD3", Shortdescription = "TOD3", Longdescription = "TOD3", Lookupcategory = "COMPONENT_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 454, Syscode = "TOD4", Shortdescription = "TOD4", Longdescription = "TOD4", Lookupcategory = "COMPONENT_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                new Lookup { Id = 455, Syscode = "TOD5", Shortdescription = "TOD5", Longdescription = "TOD5", Lookupcategory = "COMPONENT_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                new Lookup { Id = 456, Syscode = "TOD6", Shortdescription = "TOD6", Longdescription = "TOD6", Lookupcategory = "COMPONENT_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },
                new Lookup { Id = 457, Syscode = "TOD7", Shortdescription = "TOD7", Longdescription = "TOD7", Lookupcategory = "COMPONENT_TYPE", Lookupvalue = null, Sortorder = 7, Parentid = null, Isdelete = false },
                new Lookup { Id = 458, Syscode = "TOD8", Shortdescription = "TOD8", Longdescription = "TOD8", Lookupcategory = "COMPONENT_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },

                new Lookup { Id = 461, Syscode = "Textbox", Shortdescription = "Textbox", Longdescription = "Textbox", Lookupcategory = "INPUT_CONTROL_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 462, Syscode = "Dropdown", Shortdescription = "Dropdown", Longdescription = "Dropdown", Lookupcategory = "INPUT_CONTROL_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 463, Syscode = "Checkbox", Shortdescription = "Checkbox", Longdescription = "Checkbox", Lookupcategory = "INPUT_CONTROL_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 464, Syscode = "RadioButton", Shortdescription = "RadioButton", Longdescription = "RadioButton", Lookupcategory = "INPUT_CONTROL_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 465, Syscode = "DatePicker", Shortdescription = "DatePicker", Longdescription = "DatePicker", Lookupcategory = "INPUT_CONTROL_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 466, Syscode = "TimePicker", Shortdescription = "TimePicker", Longdescription = "TimePicker", Lookupcategory = "INPUT_CONTROL_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },

                new Lookup { Id = 481, Syscode = "Int", Shortdescription = "Int", Longdescription = "Int", Lookupcategory = "INPUT_CONTROL_DATATYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 482, Syscode = "Long", Shortdescription = "Long", Longdescription = "Long", Lookupcategory = "INPUT_CONTROL_DATATYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 483, Syscode = "Decimal", Shortdescription = "Decimal", Longdescription = "Decimal", Lookupcategory = "INPUT_CONTROL_DATATYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 484, Syscode = "String", Shortdescription = "String", Longdescription = "String", Lookupcategory = "INPUT_CONTROL_DATATYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 485, Syscode = "Date", Shortdescription = "Date", Longdescription = "Date", Lookupcategory = "INPUT_CONTROL_DATATYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 486, Syscode = "Boolean", Shortdescription = "Boolean", Longdescription = "Boolean", Lookupcategory = "INPUT_CONTROL_DATATYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },

                new Lookup { Id = 501, Syscode = "HO", Shortdescription = "Head Office", Longdescription = "Head Office", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 502, Syscode = "REG", Shortdescription = "Region", Longdescription = "Region", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 503, Syscode = "DIV", Shortdescription = "Division", Longdescription = "Division", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 504, Syscode = "SUBDIV", Shortdescription = "Sub-Division", Longdescription = "Sub-Division", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                new Lookup { Id = 505, Syscode = "LO", Shortdescription = "Local Office", Longdescription = "Local Office", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                new Lookup { Id = 506, Syscode = "JO", Shortdescription = "Junior Office", Longdescription = "Junior Office", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },
                new Lookup { Id = 507, Syscode = "SJO", Shortdescription = "Sub Junior Office", Longdescription = "Sub Junior Office", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 7, Parentid = null, Isdelete = false },
                new Lookup { Id = 508, Syscode = "ZONE", Shortdescription = "Zone", Longdescription = "Zone", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                new Lookup { Id = 509, Syscode = "CIRCLE", Shortdescription = "Circle", Longdescription = "Circle", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 9, Parentid = null, Isdelete = false },
                new Lookup { Id = 510, Syscode = "SECTION", Shortdescription = "Section", Longdescription = "Section", Lookupcategory = "HIERARCHY_TYPE", Lookupvalue = null, Sortorder = 10, Parentid = null, Isdelete = false },

                new Lookup { Id = 521, Syscode = "GPRS", Shortdescription = "GPRS", Longdescription = "GPRS", Lookupcategory = "COMMUNICATION_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                new Lookup { Id = 522, Syscode = "RF", Shortdescription = "RF", Longdescription = "RF", Lookupcategory = "COMMUNICATION_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                new Lookup { Id = 523, Syscode = "NbIoT", Shortdescription = "Nb-IoT", Longdescription = "Nb-IoT", Lookupcategory = "COMMUNICATION_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                new Lookup { Id = 524, Syscode = "LoRA", Shortdescription = "LoRA", Longdescription = "LoRA", Lookupcategory = "COMMUNICATION_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                new Lookup { Id = 525, Syscode = "Manual", Shortdescription = "Manual", Longdescription = "Manual", Lookupcategory = "COMMUNICATION_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                new Lookup { Id = 526, Syscode = "AMR", Shortdescription = "AMR", Longdescription = "AMR", Lookupcategory = "COMMUNICATION_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },

                 new Lookup { Id = 600, Syscode = "HP", Shortdescription = "HP", Longdescription = "HP", Lookupcategory = "CONNECTION_TYPE_GAS", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                 new Lookup { Id = 601, Syscode = "LP", Shortdescription = "LP", Longdescription = "LP", Lookupcategory = "CONNECTION_TYPE_GAS", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                 new Lookup { Id = 610, Syscode = "DOM", Shortdescription = "Domestic", Longdescription = "Domestic", Lookupcategory = "CATEGORY_TYPE_GAS", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false, SpecialCode = "#8884d8" },
                 new Lookup { Id = 611, Syscode = "COM", Shortdescription = "Commecial", Longdescription = "Commecial", Lookupcategory = "CATEGORY_TYPE_GAS", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false, SpecialCode = "#82ca9d" },
                 new Lookup { Id = 612, Syscode = "IND", Shortdescription = "Industrial", Longdescription = "Industrial", Lookupcategory = "CATEGORY_TYPE_GAS", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false, SpecialCode = "#ffc658" },
                 new Lookup { Id = 613, Syscode = "GOV", Shortdescription = "Govt", Longdescription = "Govt", Lookupcategory = "CATEGORY_TYPE_GAS", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false, SpecialCode = "#ff8042" },
                 new Lookup { Id = 614, Syscode = "PUS", Shortdescription = "Pulic Services", Longdescription = "Pulic Services", Lookupcategory = "CATEGORY_TYPE_GAS", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false, SpecialCode = "#cc3333" },

                 new Lookup { Id = 620, Syscode = "High", Shortdescription = "High", Longdescription = "High", Lookupcategory = "CONSUMER_TYPE_GAS", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false, UtilityType = "GAS" },
                 new Lookup { Id = 621, Syscode = "Medium", Shortdescription = "Medium", Longdescription = "Medium", Lookupcategory = "CONSUMER_TYPE_GAS", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false, UtilityType = "GAS" },
                 new Lookup { Id = 622, Syscode = "Low", Shortdescription = "Low", Longdescription = "Low", Lookupcategory = "CONSUMER_TYPE_GAS", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false, UtilityType = "GAS" },

                 new Lookup { Id = 630, Syscode = "AC", Shortdescription = "ACTIVE", Longdescription = "ACTIVE", Lookupcategory = "CONNECTIONSTATUS_TYPE_GAS", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                 new Lookup { Id = 631, Syscode = "TD", Shortdescription = "TD", Longdescription = "TD", Lookupcategory = "CONNECTIONSTATUS_TYPE_GAS", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                 new Lookup { Id = 632, Syscode = "PD", Shortdescription = "PD", Longdescription = "PD", Lookupcategory = "CONNECTIONSTATUS_TYPE_GAS", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                 new Lookup { Id = 640, Syscode = "IN", Shortdescription = "Inside", Longdescription = "Inside", Lookupcategory = "METERLOCATION_TYPE_GAS", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                 new Lookup { Id = 641, Syscode = "OUT", Shortdescription = "Outside", Longdescription = "Outside", Lookupcategory = "METERLOCATION_TYPE_GAS", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                 new Lookup { Id = 651, Syscode = "DAILY", Shortdescription = "Daily", Longdescription = "Daily", Lookupcategory = "PERIOD_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                 new Lookup { Id = 652, Syscode = "WEEKLY", Shortdescription = "Weekly", Longdescription = "Weekly", Lookupcategory = "PERIOD_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                 new Lookup { Id = 653, Syscode = "BIMONTHLY", Shortdescription = "Bi-Monthly", Longdescription = "Bi-Monthly", Lookupcategory = "PERIOD_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                 new Lookup { Id = 654, Syscode = "MONTHLY", Shortdescription = "Monthly", Longdescription = "Monthly", Lookupcategory = "PERIOD_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                 new Lookup { Id = 655, Syscode = "QUARTERLY", Shortdescription = "Quarterly", Longdescription = "Quarterly", Lookupcategory = "PERIOD_TYPE", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                 new Lookup { Id = 656, Syscode = "HALFYEARLY", Shortdescription = "Half-Yearly", Longdescription = "Half-Yearly", Lookupcategory = "PERIOD_TYPE", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },
                 new Lookup { Id = 657, Syscode = "YEARLY", Shortdescription = "Yearly", Longdescription = "Yearly", Lookupcategory = "PERIOD_TYPE", Lookupvalue = null, Sortorder = 7, Parentid = null, Isdelete = false },

                 new Lookup { Id = 681, Syscode = "Urban", Shortdescription = "Urban", Longdescription = "Urban", Lookupcategory = "AREA_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                 new Lookup { Id = 682, Syscode = "Rural", Shortdescription = "Rural", Longdescription = "Rural", Lookupcategory = "AREA_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                 new Lookup { Id = 701, Syscode = "Rebate", Shortdescription = "Rebate", Longdescription = "Rebate", Lookupcategory = "REBATE_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                 new Lookup { Id = 702, Syscode = "Discount", Shortdescription = "Discount", Longdescription = "Discount", Lookupcategory = "REBATE_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                 new Lookup { Id = 703, Syscode = "Subsidy", Shortdescription = "Subsidy", Longdescription = "Subsidy", Lookupcategory = "REBATE_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                 new Lookup { Id = 721, Syscode = "Tarif", Shortdescription = "Tarif Component", Longdescription = "Tarif Component", Lookupcategory = "REBATE_BASED_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                 new Lookup { Id = 722, Syscode = "ConsumerWise", Shortdescription = "Consumer Wise", Longdescription = "Consumer Wise", Lookupcategory = "REBATE_BASED_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                 new Lookup { Id = 723, Syscode = "BillAmount", Shortdescription = "Billing Amount", Longdescription = "Billing Amount", Lookupcategory = "REBATE_BASED_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                 new Lookup { Id = 724, Syscode = "Consumption", Shortdescription = "Consumption", Longdescription = "Consumption", Lookupcategory = "REBATE_BASED_TYPE", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = true },

                  new Lookup { Id = 741, Syscode = "Amount", Shortdescription = "Amount", Longdescription = "Amount", Lookupcategory = "REBATE_VALUE_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 742, Syscode = "Slab", Shortdescription = "Slab", Longdescription = "Slab", Lookupcategory = "REBATE_VALUE_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 743, Syscode = "Months", Shortdescription = "Months", Longdescription = "Months", Lookupcategory = "REBATE_VALUE_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = true },

                  new Lookup { Id = 761, Syscode = "FIXAMT", Shortdescription = "Fixed Amount", Longdescription = "Fixed Amount", Lookupcategory = "REBATE_CALCULATION_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 762, Syscode = "PERC", Shortdescription = "Percentage", Longdescription = "Percentage", Lookupcategory = "REBATE_CALCULATION_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                  new Lookup { Id = 781, Syscode = "REV", Shortdescription = "Revenue", Longdescription = "Revenue", Lookupcategory = "TARIFF_COMPONENT_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 782, Syscode = "TAX", Shortdescription = "Tax", Longdescription = "Tax", Lookupcategory = "TARIFF_COMPONENT_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 783, Syscode = "RBT", Shortdescription = "Rebate", Longdescription = "Rebate", Lookupcategory = "TARIFF_COMPONENT_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                  new Lookup { Id = 791, Syscode = "CC", Shortdescription = "Consumption Charges", Longdescription = "Consumption Charges", Lookupcategory = "TARIFF_PLAN_TAX_BASIS", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 792, Syscode = "CU", Shortdescription = "Consumption Unit", Longdescription = "Consumption Unit", Lookupcategory = "TARIFF_PLAN_TAX_BASIS", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                  new Lookup { Id = 801, Syscode = "FIXAMT", Shortdescription = "Fixed Amount", Longdescription = "Fixed Amount", Lookupcategory = "SECURITY_DEPOSIT_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 802, Syscode = "FORMULA", Shortdescription = "Formula Based", Longdescription = "Formula Based", Lookupcategory = "SECURITY_DEPOSIT_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                  new Lookup { Id = 811, Syscode = "SAVACT", Shortdescription = "Savings Account", Longdescription = "Savings Account", Lookupcategory = "BANK_ACCOUNT_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 812, Syscode = "CURACT", Shortdescription = "Current Account", Longdescription = "Current Account", Lookupcategory = "BANK_ACCOUNT_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                  new Lookup { Id = 821, Syscode = "DDMMYYYY", Shortdescription = "dd/MM/yyyy", Longdescription = "dd/MM/yyyy", Lookupcategory = "DATE_FORMAT", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 822, Syscode = "MMDDYYYY", Shortdescription = "MM/dd/yyyy", Longdescription = "MM/dd/yyyy", Lookupcategory = "DATE_FORMAT", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 823, Syscode = "YYYYMMDD", Shortdescription = "yyyy/MM/dd", Longdescription = "yyyy/MM/dd", Lookupcategory = "DATE_FORMAT", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                  new Lookup { Id = 831, Syscode = "SMM", Shortdescription = "Smart Meter", Longdescription = "Smart Meter", Lookupcategory = "METER_CATEGORY", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 832, Syscode = "CMM", Shortdescription = "Conventional Meter", Longdescription = "Conventional Meter", Lookupcategory = "METER_CATEGORY", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 833, Syscode = "NSMM", Shortdescription = "Non Smart Meter", Longdescription = "Non Smart Meter", Lookupcategory = "METER_CATEGORY", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                  new Lookup { Id = 841, Syscode = "Nigam", Shortdescription = "Nigam / Discom", Longdescription = "Nigam / Discom", Lookupcategory = "METER_OWNER_STATUS", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 842, Syscode = "Consumer", Shortdescription = "Consumer", Longdescription = "Consumer", Lookupcategory = "METER_OWNER_STATUS", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 843, Syscode = "ThirdP", Shortdescription = "Third Party", Longdescription = "Third Party", Lookupcategory = "METER_OWNER_STATUS", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                  new Lookup { Id = 851, Syscode = "Owner", Shortdescription = "Owner", Longdescription = "Owner", Lookupcategory = "APPLICANT_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 852, Syscode = "Tenant", Shortdescription = "Tenant", Longdescription = "Tenant", Lookupcategory = "APPLICANT_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 853, Syscode = "Company", Shortdescription = "Company", Longdescription = "Company", Lookupcategory = "APPLICANT_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },

                  new Lookup { Id = 861, Syscode = "STATEGOVT", Shortdescription = "State Govt.", Longdescription = "State Govt.", Lookupcategory = "GOVT_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 862, Syscode = "CENTGOVT", Shortdescription = "Central Govt.", Longdescription = "Central Govt.", Lookupcategory = "GOVT_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },

                  new Lookup { Id = 871, Syscode = "SAMMON", Shortdescription = "Same Month Last Date", Longdescription = "Same Month Last Date", Lookupcategory = "DUE_DATE_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 872, Syscode = "FIXDATE", Shortdescription = "Fixed Date", Longdescription = "Fixed Date", Lookupcategory = "DUE_DATE_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                  new Lookup { Id = 873, Syscode = "RELDATE", Shortdescription = "Bill Wise Relative Date", Longdescription = "Bill Wise Relative Date", Lookupcategory = "DUE_DATE_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },

                  new Lookup { Id = 881, Syscode = "MTMAL", Shortdescription = "Meter MalFunction", Longdescription = "Meter MalFunction", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 882, Syscode = "DMG", Shortdescription = "Meter Damaged", Longdescription = "Meter Damaged", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 883, Syscode = "BURNt", Shortdescription = "Meter Burnt", Longdescription = "Meter Burnt", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                  new Lookup { Id = 884, Syscode = "MAI", Shortdescription = "Meter Accuracy Issue", Longdescription = "Meter Accuracy Issue", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                  new Lookup { Id = 885, Syscode = "MUP", Shortdescription = "Meter Upgrade", Longdescription = "Meter Upgrade", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                  new Lookup { Id = 886, Syscode = "MEXP", Shortdescription = "Meter Expired", Longdescription = "Meter Expired", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },
                  new Lookup { Id = 887, Syscode = "CR", Shortdescription = "Consumer Request", Longdescription = "Consumer Request", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 7, Parentid = null, Isdelete = false },
                  new Lookup { Id = 888, Syscode = "TTD", Shortdescription = "Theft/Tampering Detected", Longdescription = "Theft/Tampering Detected", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 8, Parentid = null, Isdelete = false },
                  new Lookup { Id = 889, Syscode = "LC", Shortdescription = "Load Change", Longdescription = "Load Change", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 9, Parentid = null, Isdelete = false },
                  new Lookup { Id = 910, Syscode = "OTH", Shortdescription = "Others", Longdescription = "Others", Lookupcategory = "METER_REPLACE_REASON", Lookupvalue = null, Sortorder = 10, Parentid = null, Isdelete = false },

                  new Lookup { Id = 911, Syscode = "Mon", Shortdescription = "Monday", Longdescription = "Monday", Lookupcategory = "WEEK_DAY", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 912, Syscode = "Tue", Shortdescription = "Tuesday", Longdescription = "Tuesday", Lookupcategory = "WEEK_DAY", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 913, Syscode = "Wed", Shortdescription = "Wednesday", Longdescription = "Wednesday", Lookupcategory = "WEEK_DAY", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false },
                  new Lookup { Id = 914, Syscode = "Thu", Shortdescription = "Thursday", Longdescription = "Thursday", Lookupcategory = "WEEK_DAY", Lookupvalue = null, Sortorder = 4, Parentid = null, Isdelete = false },
                  new Lookup { Id = 915, Syscode = "Fri", Shortdescription = "Friday", Longdescription = "Friday", Lookupcategory = "WEEK_DAY", Lookupvalue = null, Sortorder = 5, Parentid = null, Isdelete = false },
                  new Lookup { Id = 916, Syscode = "Sat", Shortdescription = "Saturday", Longdescription = "Saturday", Lookupcategory = "WEEK_DAY", Lookupvalue = null, Sortorder = 6, Parentid = null, Isdelete = false },
                  new Lookup { Id = 917, Syscode = "Sun", Shortdescription = "Sunday", Longdescription = "Sunday", Lookupcategory = "WEEK_DAY", Lookupvalue = null, Sortorder = 7, Parentid = null, Isdelete = false },

                  new Lookup { Id = 921, Syscode = "CHNGOVR", Shortdescription = "Chnage Over", Longdescription = "Chnage Over", Lookupcategory = "CONSUMER_TRANSFER_TYPE", Lookupvalue = null, Sortorder = 1, Parentid = null, Isdelete = false },
                  new Lookup { Id = 922, Syscode = "RCHNGOVR", Shortdescription = "Reverse Chnage Over", Longdescription = "Reverse Chnage Over", Lookupcategory = "CONSUMER_TRANSFER_TYPE", Lookupvalue = null, Sortorder = 2, Parentid = null, Isdelete = false },
                  new Lookup { Id = 924, Syscode = "SWTCHOVR", Shortdescription = "Switch Over", Longdescription = "Switch Over", Lookupcategory = "CONSUMER_TRANSFER_TYPE", Lookupvalue = null, Sortorder = 3, Parentid = null, Isdelete = false }

            );

            //modelBuilder.Entity<Supplytype>().HasData(
            //    new Supplytype { Supplytypeid = 1, Supplytypealtid = new Guid("28bee5c7-fbd3-409d-bb94-bca767a4b54a"), Supplytypesyscode = "LT", Supplytypeshortdesc = "LT", Supplytypelongdesc = "LT Consumer", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
            //    new Supplytype { Supplytypeid = 2, Supplytypealtid = new Guid("8cf02448-943c-4b36-bdd0-91908652b2b1"), Supplytypesyscode = "HT", Supplytypeshortdesc = "HT", Supplytypelongdesc = "HT Consumer", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true }
            //);

            modelBuilder.Entity<Processtype>().HasData(
                new Processtype { Id = 1, Processdescription = "Meter Data Reader", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", ApiName = string.Empty, ApiParameters = string.Empty, ApiType = string.Empty },
                new Processtype { Id = 2, Processdescription = "Monthly Bill Generation", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", ApiName = "/api/GenerateBill/GenerateScheduleConsumerBill", ApiParameters = string.Empty, ApiType = "POST" },
                new Processtype { Id = 3, Processdescription = "Bill Print", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", ApiName = string.Empty, ApiParameters = string.Empty, ApiType = string.Empty },
                new Processtype { Id = 4, Processdescription = "Bill Notification", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", ApiName = string.Empty, ApiParameters = string.Empty, ApiType = string.Empty },
                new Processtype { Id = 5, Processdescription = "Payment Processing", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", ApiName = "/api/PaymentProcessing/ScheduleConsumerPaymentProcessing", ApiParameters = string.Empty, ApiType = "POST" }

                //new Processtype { Id = 2, Processdescription = "Meter Data Validation", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", ApiName = "/api/MeterDataValidation/RunMeterDataValidationProcess", ApiParameters = string.Empty, ApiType = "POST" },
                //new Processtype { Id = 4, Processdescription = "Bill Generation Verification", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", ApiName = string.Empty, ApiParameters = string.Empty, ApiType = string.Empty },
                //new Processtype { Id = 6, Processdescription = "Bill Distribution to Customer", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", ApiName = string.Empty, ApiParameters = string.Empty, ApiType = string.Empty },
                //new Processtype { Id = 8, Processdescription = "Payment Reconcilation", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", ApiName = string.Empty, ApiParameters = string.Empty, ApiType = string.Empty },
             );

            modelBuilder.Entity<LoginUser>().HasData(
                new LoginUser() { UserId = 1, UserName = "superadmin", Password = "L/1OEhT+kgyqWGYkcZrqTogygwSQh9ChIy1TmTkNZAQ=", CompanyId = null, FirstName = "Super Admin", LastName = ".", Email = "admin@testmail.com", MobilePhone = 1234567890, IsActive = true, IsSuperAdmin = true, IsSystemUser = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new LoginUser() { UserId = 2, UserName = "admin", Password = "L/1OEhT+kgyqWGYkcZrqTogygwSQh9ChIy1TmTkNZAQ=", CompanyId = null, FirstName = "Admin", LastName = ".", Email = "admin@testmail.com", MobilePhone = 1234567890, IsActive = true, IsSuperAdmin = false, IsSystemUser = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
             );

            modelBuilder.Entity<UserRole>().HasData(
                new UserRole() { UserRoleId = 1, UserId = 1, RoleId = 1, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new UserRole() { UserRoleId = 2, UserId = 2, RoleId = 2, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<BillValidationType>().HasData(
                new BillValidationType() { Id = 1, ShortCode = "Capping", ShortDescription = "Capping", LongDescription = "Capping", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
                new BillValidationType() { Id = 2, ShortCode = "LowBill", ShortDescription = "Low Bill Value", LongDescription = "Low Bill Value", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
                new BillValidationType() { Id = 3, ShortCode = "HighBill", ShortDescription = "High Bill Value", LongDescription = "High Bill Value", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
                new BillValidationType() { Id = 4, ShortCode = "HouseLock", ShortDescription = "House Lock", LongDescription = "House Lock", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true }
            );

            modelBuilder.Entity<BillValidationTypeDetail>().HasData(
                new BillValidationTypeDetail() { Id = 1, BillValidationTypeId = 1, ShortCode = "Capping", CaptionDescription = "Min", SequenceNo = 1, ControlType = 1, DataType = 1, IsRequired = true, CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
                new BillValidationTypeDetail() { Id = 2, BillValidationTypeId = 1, ShortCode = "Capping", CaptionDescription = "Max", SequenceNo = 2, ControlType = 1, DataType = 1, IsRequired = true, CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
                new BillValidationTypeDetail() { Id = 3, BillValidationTypeId = 2, ShortCode = "LowBill", CaptionDescription = "Months", SequenceNo = 1, ControlType = 1, DataType = 1, IsRequired = true, CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
                new BillValidationTypeDetail() { Id = 4, BillValidationTypeId = 2, ShortCode = "LowBill", CaptionDescription = "Division Comp", SequenceNo = 2, ControlType = 1, DataType = 1, IsRequired = true, CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
                new BillValidationTypeDetail() { Id = 5, BillValidationTypeId = 3, ShortCode = "HighBill", CaptionDescription = "Months", SequenceNo = 1, ControlType = 1, DataType = 1, IsRequired = true, CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
                new BillValidationTypeDetail() { Id = 6, BillValidationTypeId = 3, ShortCode = "HighBill", CaptionDescription = "Division Comp", SequenceNo = 2, ControlType = 1, DataType = 1, IsRequired = true, CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true },
                new BillValidationTypeDetail() { Id = 7, BillValidationTypeId = 4, ShortCode = "HouseLock", CaptionDescription = "Months", SequenceNo = 1, ControlType = 1, DataType = 1, IsRequired = true, CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc), Createdby = "admin", IsActive = true }
            );

            modelBuilder.Entity<Role>().HasData(
                new Role() { RoleId = 1, Code = "SuperAdmin", Description = "Super Admin", RoleType = 1, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Role() { RoleId = 2, Code = "Admin", Description = "Admin", RoleType = 2, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Role() { RoleId = 3, Code = "CashCollector", Description = "Cash Collector", RoleType = 3, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Role() { RoleId = 4, Code = "MeterReader", Description = "Meter Reader", RoleType = 4, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Role() { RoleId = 5, Code = "BillGenerator", Description = "Bill Generator", RoleType = 5, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Role() { RoleId = 6, Code = "PaymentReceiver", Description = "Payment Receiver", RoleType = 6, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Role() { RoleId = 7, Code = "BillProcessor", Description = "Bill Processor", RoleType = 7, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Language>().HasData(
                new Language() { Id = 1, LanguageCode = "EN", LanguageName = "English", IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Language() { Id = 2, LanguageCode = "AZ", LanguageName = "Azari", IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Language() { Id = 3, LanguageCode = "RU", LanguageName = "Russian", IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Language() { Id = 4, LanguageCode = "FR", LanguageName = "French", IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Currency>().HasData(
                new Currency() { CurrencyId = 1, CurrencyCountry = "IND", CurrencyCode = "INR", CurrencyDescription = "Rupees", CurrencySymbol = "₹", SubCurrencyUnit = "Paisa", SubCurrencyValue = 100, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new Currency() { CurrencyId = 2, CurrencyCountry = "AZN", CurrencyCode = "AZN", CurrencyDescription = "Manat", CurrencySymbol = "₼", SubCurrencyUnit = "gapiks.", SubCurrencyValue = 100, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<IntegrationAPIDetail>().HasData(
                new IntegrationAPIDetail() { Id = 1, IntegrationCode = "UPDATE_SERVICE_REQUEST_DEMAND_PAYMENT_STATUS", IntegrationDescription = "Update Service Request Demand Payment Info", APIUrl = "api/ServiceRequest/UpdateServiceRequestDemandStatus", APIType = "POST", APIVersion = "v1", APIParameters = "y", IsActive = true, IsDeleted = false, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new IntegrationAPIDetail() { Id = 2, IntegrationCode = "UPDATE_NEW_CONNECTION_DEMAND_PAYMENT_STATUS", IntegrationDescription = "Update New Connection Demand Payment Info", APIUrl = "api/Integration/UpdateDemandNotePaymentData", APIType = "POST", APIVersion = "v1", APIParameters = "y", IsActive = true, IsDeleted = false, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<ConfigKeyMaster>().HasData(
                new ConfigKeyMaster() { Id = 1, GroupName = "Bill Calculation", GroupSequenceNo = 1, Key = "Bill_Calculation_BaseDay_Buffer", DisplayName = "Bill Base Day Buffer", Description = "Bill Base Day Buffer", ControlTypeId = 461, DataTypeId = 481, SequenceNo = 1, IsRequired = true, IsReadOnly = false, IsActive = true, Createdby = "admin", CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) }
            );
        }
    }
}