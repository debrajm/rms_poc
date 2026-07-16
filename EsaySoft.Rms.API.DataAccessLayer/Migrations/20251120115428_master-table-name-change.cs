using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class mastertablenamechange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_pfrule_tariffcategory_tariffcategoryid",
                schema: "master",
                table: "pfrule");

            migrationBuilder.RenameTable(
                name: "todmeterconfigdetail",
                schema: "master",
                newName: "tod_meter_config_detail",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "todmeterconfig",
                schema: "master",
                newName: "tod_meter_config",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariffplanwiseminpayamount",
                schema: "master",
                newName: "tariff_plan_wise_min_payamount",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariffplancomponentwiseminpayamount",
                schema: "master",
                newName: "tariff_plan_component_wise_min_payamount",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariffcomponentcategoryrateslab",
                schema: "master",
                newName: "tariff_component_category_rate_slab",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariffcomponent",
                schema: "master",
                newName: "tariff_component",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariffcategorytariffcomponent",
                schema: "master",
                newName: "tariff_category_tariff_component",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariffcategory",
                schema: "master",
                newName: "tariff_category",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariffarchival",
                schema: "master",
                newName: "tariff_archival",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "supplytype",
                schema: "master",
                newName: "supply_type",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "subdivision",
                schema: "master",
                newName: "sub_division",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebatetariffplanmapping",
                schema: "master",
                newName: "rebate_tariff_plan_mapping",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebatetariffmapping",
                schema: "master",
                newName: "rebate_tariff_mapping",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebateslab",
                schema: "master",
                newName: "rebate_slab",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebatemaster",
                schema: "master",
                newName: "rebate_master",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebateconsumermapping",
                schema: "master",
                newName: "rebate_consumer_mapping",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rateslab",
                schema: "master",
                newName: "rate_slab",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "processtype",
                schema: "master",
                newName: "process_type",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "processingcycle",
                schema: "master",
                newName: "processing_cycle",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "processcreationdetails",
                schema: "master",
                newName: "process_creation_details",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "processcreation",
                schema: "master",
                newName: "process_creation",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "pfrule",
                schema: "master",
                newName: "pf_rule",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "paymentprecedence",
                schema: "master",
                newName: "payment_precedence",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "newconsumerkycdetails",
                schema: "master",
                newName: "new_consumer_kyc_details",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "newconsumer",
                schema: "master",
                newName: "new_consumer",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "networkhierarchynomenclature",
                schema: "master",
                newName: "network_hierarchy_nomenclature",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "networkadminhierarchy",
                schema: "master",
                newName: "network_admin_hierarchy",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "meterimportdump",
                schema: "master",
                newName: "meter_import_dump",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "meterdataparser",
                schema: "job",
                newName: "meter_data_parser",
                newSchema: "job");

            migrationBuilder.RenameTable(
                name: "holidaycalendar",
                schema: "master",
                newName: "holiday_calendar",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "hierarchynomenclature",
                schema: "master",
                newName: "hierarchy_nomenclature",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "finyearsetup",
                schema: "master",
                newName: "finyear_setup",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "financialyeardetail",
                schema: "master",
                newName: "financial_year_detail",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "financialyear",
                schema: "master",
                newName: "financial_year",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "errorloginfos",
                schema: "public",
                newName: "error_log_infos",
                newSchema: "public");

            migrationBuilder.RenameTable(
                name: "consumerwisemeter",
                schema: "master",
                newName: "consumer_wise_meter",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "consumertariffcategorysupplytype",
                schema: "master",
                newName: "consumer_tariff_category_supply_type",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "consumersupplyinfo",
                schema: "master",
                newName: "consumer_supply_info",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "consumermeterinstallationinfo",
                schema: "master",
                newName: "consumer_meter_installation_info",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "consumerimportvalidationinfo",
                schema: "master",
                newName: "consumer_import_validation_info",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "calendaryearmaster",
                schema: "master",
                newName: "calendar_year_master",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billvalidationtypedetail",
                schema: "master",
                newName: "bill_validation_type_detail",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billvalidationtype",
                schema: "master",
                newName: "bill_validation_type",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billvalidationsetupdetail",
                schema: "master",
                newName: "bill_validation_setup_detail",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billvalidationsetup",
                schema: "master",
                newName: "bill_validation_setup",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billinggroupmapping",
                schema: "master",
                newName: "billing_group_mapping",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billinggroup",
                schema: "master",
                newName: "billing_group",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billingcycle",
                schema: "master",
                newName: "billing_cycle",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billingclass",
                schema: "master",
                newName: "billing_class",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "adminhierarchycontact",
                schema: "master",
                newName: "admin_hierarchy_contact",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "adminhierarchy",
                schema: "master",
                newName: "admin_hierarchy",
                newSchema: "master");

            migrationBuilder.RenameColumn(
                name: "utilitysyscode",
                schema: "master",
                table: "utility",
                newName: "utility_syscode");

            migrationBuilder.RenameColumn(
                name: "utilityshortdesc",
                schema: "master",
                table: "utility",
                newName: "utility_short_desc");

            migrationBuilder.RenameColumn(
                name: "utilitylongdesc",
                schema: "master",
                table: "utility",
                newName: "utility_long_desc");

            migrationBuilder.RenameColumn(
                name: "utilityaltid",
                schema: "master",
                table: "utility",
                newName: "utility_altid");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "utility",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "utility",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "utility",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "utility",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "utility",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "utility",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "utilityid",
                schema: "master",
                table: "utility",
                newName: "utility_id");

            migrationBuilder.RenameColumn(
                name: "utilityid",
                schema: "master",
                table: "service",
                newName: "utility_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "service",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "service",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "servicesyscode",
                schema: "master",
                table: "service",
                newName: "service_sys_code");

            migrationBuilder.RenameColumn(
                name: "serviceshortdesc",
                schema: "master",
                table: "service",
                newName: "service_short_desc");

            migrationBuilder.RenameColumn(
                name: "servicelongdesc",
                schema: "master",
                table: "service",
                newName: "service_long_desc");

            migrationBuilder.RenameColumn(
                name: "serviceinstallationdate",
                schema: "master",
                table: "service",
                newName: "service_install_ation_date");

            migrationBuilder.RenameColumn(
                name: "servicecontactpersonphoneno",
                schema: "master",
                table: "service",
                newName: "service_contact_person_phoneno");

            migrationBuilder.RenameColumn(
                name: "servicecontactpersonemail",
                schema: "master",
                table: "service",
                newName: "service_contact_person_email");

            migrationBuilder.RenameColumn(
                name: "servicecontactperson",
                schema: "master",
                table: "service",
                newName: "service_contact_person");

            migrationBuilder.RenameColumn(
                name: "servicealtid",
                schema: "master",
                table: "service",
                newName: "service_altid");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "service",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "service",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "service",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "service",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "companyid",
                schema: "master",
                table: "service",
                newName: "company_id");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "service",
                newName: "service_id");

            migrationBuilder.RenameIndex(
                name: "IX_service_utilityid",
                schema: "master",
                table: "service",
                newName: "IX_service_utility_id");

            migrationBuilder.RenameIndex(
                name: "IX_service_companyid",
                schema: "master",
                table: "service",
                newName: "IX_service_company_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "section",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "section",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "subdivisionid",
                schema: "master",
                table: "section",
                newName: "sub_division_id");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "section",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "sectionsyscode",
                schema: "master",
                table: "section",
                newName: "section_sys_code");

            migrationBuilder.RenameColumn(
                name: "sectionshortdesc",
                schema: "master",
                table: "section",
                newName: "section_short_desc");

            migrationBuilder.RenameColumn(
                name: "sectionlongdesc",
                schema: "master",
                table: "section",
                newName: "section_long_desc");

            migrationBuilder.RenameColumn(
                name: "sectionaltid",
                schema: "master",
                table: "section",
                newName: "section_altid");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "section",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "section",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "divisionid",
                schema: "master",
                table: "section",
                newName: "division_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "section",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "section",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "sectionid",
                schema: "master",
                table: "section",
                newName: "section_id");

            migrationBuilder.RenameIndex(
                name: "IX_section_subdivisionid",
                schema: "master",
                table: "section",
                newName: "IX_section_sub_division_id");

            migrationBuilder.RenameIndex(
                name: "IX_section_divisionid",
                schema: "master",
                table: "section",
                newName: "IX_section_division_id");

            migrationBuilder.RenameColumn(
                name: "validationvalue",
                schema: "master",
                table: "rateslabdetails",
                newName: "validation_value");

            migrationBuilder.RenameColumn(
                name: "validationrule",
                schema: "master",
                table: "rateslabdetails",
                newName: "validation_rule");

            migrationBuilder.RenameColumn(
                name: "validationapplied",
                schema: "master",
                table: "rateslabdetails",
                newName: "validation_applied");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "rateslabdetails",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "rateslabdetails",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "unittype",
                schema: "master",
                table: "rateslabdetails",
                newName: "unit_type");

            migrationBuilder.RenameColumn(
                name: "unitprice",
                schema: "master",
                table: "rateslabdetails",
                newName: "unit_price");

            migrationBuilder.RenameColumn(
                name: "unitpercentage",
                schema: "master",
                table: "rateslabdetails",
                newName: "unit_percentage");

            migrationBuilder.RenameColumn(
                name: "startdate",
                schema: "master",
                table: "rateslabdetails",
                newName: "start_date");

            migrationBuilder.RenameColumn(
                name: "rateslabid",
                schema: "master",
                table: "rateslabdetails",
                newName: "rate_slab_id");

            migrationBuilder.RenameColumn(
                name: "rateslabdesc",
                schema: "master",
                table: "rateslabdetails",
                newName: "rate_slab_desc");

            migrationBuilder.RenameColumn(
                name: "percentcomponentid",
                schema: "master",
                table: "rateslabdetails",
                newName: "percent_component_id");

            migrationBuilder.RenameColumn(
                name: "minunit",
                schema: "master",
                table: "rateslabdetails",
                newName: "min_unit");

            migrationBuilder.RenameColumn(
                name: "maxunit",
                schema: "master",
                table: "rateslabdetails",
                newName: "max_unit");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "rateslabdetails",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "rateslabdetails",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "enddate",
                schema: "master",
                table: "rateslabdetails",
                newName: "end_date");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "rateslabdetails",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "rateslabdetails",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "componentid",
                schema: "master",
                table: "rateslabdetails",
                newName: "component_id");

            migrationBuilder.RenameIndex(
                name: "IX_rateslabdetails_rateslabid",
                schema: "master",
                table: "rateslabdetails",
                newName: "IX_rateslabdetails_rate_slab_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "person",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "person",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "townvillage",
                schema: "master",
                table: "person",
                newName: "town_village");

            migrationBuilder.RenameColumn(
                name: "postalcode",
                schema: "master",
                table: "person",
                newName: "postal_code");

            migrationBuilder.RenameColumn(
                name: "phoneno",
                schema: "master",
                table: "person",
                newName: "phone_no");

            migrationBuilder.RenameColumn(
                name: "mobileno",
                schema: "master",
                table: "person",
                newName: "mobile_no");

            migrationBuilder.RenameColumn(
                name: "lastname",
                schema: "master",
                table: "person",
                newName: "last_name");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "person",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "person",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "fullname",
                schema: "master",
                table: "person",
                newName: "full_name");

            migrationBuilder.RenameColumn(
                name: "fulladdress",
                schema: "master",
                table: "person",
                newName: "full_address");

            migrationBuilder.RenameColumn(
                name: "firstname",
                schema: "master",
                table: "person",
                newName: "first_name");

            migrationBuilder.RenameColumn(
                name: "emailid",
                schema: "master",
                table: "person",
                newName: "email_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "person",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "person",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "alternatemobileno",
                schema: "master",
                table: "person",
                newName: "alternate_mobile_no");

            migrationBuilder.RenameColumn(
                name: "alternateemailid",
                schema: "master",
                table: "person",
                newName: "alternat_eemail_id");

            migrationBuilder.RenameColumn(
                name: "addressline2",
                schema: "master",
                table: "person",
                newName: "address_line2");

            migrationBuilder.RenameColumn(
                name: "addressline1",
                schema: "master",
                table: "person",
                newName: "address_line1");

            migrationBuilder.RenameColumn(
                name: "personid",
                schema: "master",
                table: "person",
                newName: "person_id");

            migrationBuilder.RenameColumn(
                name: "volumevalunit",
                schema: "master",
                table: "meter",
                newName: "volume_val_unit");

            migrationBuilder.RenameColumn(
                name: "volumeval",
                schema: "master",
                table: "meter",
                newName: "volume_val");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "meter",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "meter",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "meter",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "qtvalunit",
                schema: "master",
                table: "meter",
                newName: "qt_valun_it");

            migrationBuilder.RenameColumn(
                name: "qtval",
                schema: "master",
                table: "meter",
                newName: "qt_val");

            migrationBuilder.RenameColumn(
                name: "qminvalunit",
                schema: "master",
                table: "meter",
                newName: "qmin_val_unit");

            migrationBuilder.RenameColumn(
                name: "qminval",
                schema: "master",
                table: "meter",
                newName: "qmin_val");

            migrationBuilder.RenameColumn(
                name: "qmaxvalunit",
                schema: "master",
                table: "meter",
                newName: "qmax_val_unit");

            migrationBuilder.RenameColumn(
                name: "qmaxval",
                schema: "master",
                table: "meter",
                newName: "qmax_val");

            migrationBuilder.RenameColumn(
                name: "pmaxvalunit",
                schema: "master",
                table: "meter",
                newName: "pmax_val_unit");

            migrationBuilder.RenameColumn(
                name: "pmaxval",
                schema: "master",
                table: "meter",
                newName: "pmax_val");

            migrationBuilder.RenameColumn(
                name: "metertype",
                schema: "master",
                table: "meter",
                newName: "meter_type");

            migrationBuilder.RenameColumn(
                name: "metersyscode",
                schema: "master",
                table: "meter",
                newName: "meter_sys_code");

            migrationBuilder.RenameColumn(
                name: "metershortdesc",
                schema: "master",
                table: "meter",
                newName: "meter_short_desc");

            migrationBuilder.RenameColumn(
                name: "meterserialno",
                schema: "master",
                table: "meter",
                newName: "meter_serial_no");

            migrationBuilder.RenameColumn(
                name: "metermanufactureno",
                schema: "master",
                table: "meter",
                newName: "meter_manufacture_no");

            migrationBuilder.RenameColumn(
                name: "metermanufacturename",
                schema: "master",
                table: "meter",
                newName: "meter_manufacture_name");

            migrationBuilder.RenameColumn(
                name: "meterlongdesc",
                schema: "master",
                table: "meter",
                newName: "meter_long_desc");

            migrationBuilder.RenameColumn(
                name: "meterinstallationdate",
                schema: "master",
                table: "meter",
                newName: "meter_installation_date");

            migrationBuilder.RenameColumn(
                name: "meterid",
                schema: "master",
                table: "meter",
                newName: "meter_id");

            migrationBuilder.RenameColumn(
                name: "meteraltid",
                schema: "master",
                table: "meter",
                newName: "meter_alt_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "meter",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "meter",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "initialreading",
                schema: "master",
                table: "meter",
                newName: "initial_reading");

            migrationBuilder.RenameColumn(
                name: "imaxvalunit",
                schema: "master",
                table: "meter",
                newName: "imax_val_unit");

            migrationBuilder.RenameColumn(
                name: "imaxval",
                schema: "master",
                table: "meter",
                newName: "imax_val");

            migrationBuilder.RenameColumn(
                name: "ibvalunit",
                schema: "master",
                table: "meter",
                newName: "ib_valunit");

            migrationBuilder.RenameColumn(
                name: "ibval",
                schema: "master",
                table: "meter",
                newName: "ib_val");

            migrationBuilder.RenameColumn(
                name: "displaydigit",
                schema: "master",
                table: "meter",
                newName: "display_digit");

            migrationBuilder.RenameColumn(
                name: "deviceno",
                schema: "master",
                table: "meter",
                newName: "device_no");

            migrationBuilder.RenameColumn(
                name: "currentrating",
                schema: "master",
                table: "meter",
                newName: "current_rating");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "meter",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "meter",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "communicationtype",
                schema: "master",
                table: "meter",
                newName: "communication_type");

            migrationBuilder.RenameColumn(
                name: "accuracyclass",
                schema: "master",
                table: "meter",
                newName: "accuracy_class");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "ledger",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "ledger",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "ledger",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "ledgersyscode",
                schema: "master",
                table: "ledger",
                newName: "ledger_sys_code");

            migrationBuilder.RenameColumn(
                name: "ledgershortdesc",
                schema: "master",
                table: "ledger",
                newName: "ledger_short_desc");

            migrationBuilder.RenameColumn(
                name: "ledgerparentid",
                schema: "master",
                table: "ledger",
                newName: "ledger_parent_id");

            migrationBuilder.RenameColumn(
                name: "ledgerlongdesc",
                schema: "master",
                table: "ledger",
                newName: "ledger_long_desc");

            migrationBuilder.RenameColumn(
                name: "ledgeraltid",
                schema: "master",
                table: "ledger",
                newName: "ledger_alt_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "ledger",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "ledger",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "ledger",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "ledger",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "Isgeneralledger",
                schema: "master",
                table: "ledger",
                newName: "Is_general_ledger");

            migrationBuilder.RenameColumn(
                name: "ledgerid",
                schema: "master",
                table: "ledger",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "language",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "language",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "languagename",
                schema: "master",
                table: "language",
                newName: "languag_ename");

            migrationBuilder.RenameColumn(
                name: "languagecode",
                schema: "master",
                table: "language",
                newName: "language_code");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "language",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "language",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "language",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "language",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "division",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "division",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "division",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "division",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "division",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "divisionsyscode",
                schema: "master",
                table: "division",
                newName: "division_sys_code");

            migrationBuilder.RenameColumn(
                name: "divisionshortdesc",
                schema: "master",
                table: "division",
                newName: "division_short_desc");

            migrationBuilder.RenameColumn(
                name: "divisionlongdesc",
                schema: "master",
                table: "division",
                newName: "division_long_desc");

            migrationBuilder.RenameColumn(
                name: "divisionaltid",
                schema: "master",
                table: "division",
                newName: "division_alt_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "division",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "division",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "divisionid",
                schema: "master",
                table: "division",
                newName: "division_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "currency",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "currency",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "subcurrencyunit",
                schema: "master",
                table: "currency",
                newName: "sub_currency_unit");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "currency",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "currency",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "currencysymbol",
                schema: "master",
                table: "currency",
                newName: "currency_symbol");

            migrationBuilder.RenameColumn(
                name: "currencydescription",
                schema: "master",
                table: "currency",
                newName: "currency_description");

            migrationBuilder.RenameColumn(
                name: "currencycountry",
                schema: "master",
                table: "currency",
                newName: "currency_country");

            migrationBuilder.RenameColumn(
                name: "currencycode",
                schema: "master",
                table: "currency",
                newName: "currency_code");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "currency",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "currency",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "currencyid",
                schema: "master",
                table: "currency",
                newName: "currency_id");

            migrationBuilder.RenameColumn(
                name: "walkingsequence",
                schema: "master",
                table: "consumer",
                newName: "walking_sequence");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "consumer",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "consumer",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "subdivisionid",
                schema: "master",
                table: "consumer",
                newName: "sub_division_id");

            migrationBuilder.RenameColumn(
                name: "stateid",
                schema: "master",
                table: "consumer",
                newName: "state_id");

            migrationBuilder.RenameColumn(
                name: "sectionid",
                schema: "master",
                table: "consumer",
                newName: "section_id");

            migrationBuilder.RenameColumn(
                name: "sanctionload",
                schema: "master",
                table: "consumer",
                newName: "sanction_load");

            migrationBuilder.RenameColumn(
                name: "prvconsumerid",
                schema: "master",
                table: "consumer",
                newName: "prv_consumer_id");

            migrationBuilder.RenameColumn(
                name: "poleno",
                schema: "master",
                table: "consumer",
                newName: "pole_no");

            migrationBuilder.RenameColumn(
                name: "phoneno",
                schema: "master",
                table: "consumer",
                newName: "phon_eno");

            migrationBuilder.RenameColumn(
                name: "personid",
                schema: "master",
                table: "consumer",
                newName: "person_id");

            migrationBuilder.RenameColumn(
                name: "organizationtype",
                schema: "master",
                table: "consumer",
                newName: "organization_type");

            migrationBuilder.RenameColumn(
                name: "networkhierarchyid",
                schema: "master",
                table: "consumer",
                newName: "network_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "meterid",
                schema: "master",
                table: "consumer",
                newName: "meter_id");

            migrationBuilder.RenameColumn(
                name: "mdmconsumerid",
                schema: "master",
                table: "consumer",
                newName: "mdm_consumer_id");

            migrationBuilder.RenameColumn(
                name: "legacyconsumercode",
                schema: "master",
                table: "consumer",
                newName: "legacy_consumer_code");

            migrationBuilder.RenameColumn(
                name: "lastname",
                schema: "master",
                table: "consumer",
                newName: "last_name");

            migrationBuilder.RenameColumn(
                name: "ispublish",
                schema: "master",
                table: "consumer",
                newName: "is_publish");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "consumer",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "consumer",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "initialmeterunits",
                schema: "master",
                table: "consumer",
                newName: "initial_meter_units");

            migrationBuilder.RenameColumn(
                name: "fullname",
                schema: "master",
                table: "consumer",
                newName: "full_name");

            migrationBuilder.RenameColumn(
                name: "firstname",
                schema: "master",
                table: "consumer",
                newName: "first_name");

            migrationBuilder.RenameColumn(
                name: "dtno",
                schema: "master",
                table: "consumer",
                newName: "dt_no");

            migrationBuilder.RenameColumn(
                name: "divisionid",
                schema: "master",
                table: "consumer",
                newName: "division_id");

            migrationBuilder.RenameColumn(
                name: "districtid",
                schema: "master",
                table: "consumer",
                newName: "district_id");

            migrationBuilder.RenameColumn(
                name: "creditbalence",
                schema: "master",
                table: "consumer",
                newName: "credit_balence");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "consumer",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "consumer",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerpriority",
                schema: "master",
                table: "consumer",
                newName: "consumer_priority");

            migrationBuilder.RenameColumn(
                name: "consumeraltid",
                schema: "master",
                table: "consumer",
                newName: "consumer_alt_id");

            migrationBuilder.RenameColumn(
                name: "connectiontype",
                schema: "master",
                table: "consumer",
                newName: "connection_type");

            migrationBuilder.RenameColumn(
                name: "connectionload",
                schema: "master",
                table: "consumer",
                newName: "connection_load");

            migrationBuilder.RenameColumn(
                name: "billinggroupid",
                schema: "master",
                table: "consumer",
                newName: "billing_group_id");

            migrationBuilder.RenameColumn(
                name: "billingcycleid",
                schema: "master",
                table: "consumer",
                newName: "billing_cycle_id");

            migrationBuilder.RenameColumn(
                name: "billday",
                schema: "master",
                table: "consumer",
                newName: "bill_day");

            migrationBuilder.RenameColumn(
                name: "areatypeid",
                schema: "master",
                table: "consumer",
                newName: "area_type_id");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyid",
                schema: "master",
                table: "consumer",
                newName: "admin_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "accountno",
                schema: "master",
                table: "consumer",
                newName: "account_no");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "master",
                table: "consumer",
                newName: "consumer_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_personid",
                schema: "master",
                table: "consumer",
                newName: "IX_consumer_person_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "company",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "company",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "minpaymentamount",
                schema: "master",
                table: "company",
                newName: "min_payment_amount");

            migrationBuilder.RenameColumn(
                name: "languagecode",
                schema: "master",
                table: "company",
                newName: "language_code");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "company",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isavgbill",
                schema: "master",
                table: "company",
                newName: "is_avg_bill");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "company",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "currencyid",
                schema: "master",
                table: "company",
                newName: "currency_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "company",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "company",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "companywebsite",
                schema: "master",
                table: "company",
                newName: "company_website");

            migrationBuilder.RenameColumn(
                name: "companytan",
                schema: "master",
                table: "company",
                newName: "company_tan");

            migrationBuilder.RenameColumn(
                name: "companysyscode",
                schema: "master",
                table: "company",
                newName: "company_sys_code");

            migrationBuilder.RenameColumn(
                name: "companystateid",
                schema: "master",
                table: "company",
                newName: "company_stateid");

            migrationBuilder.RenameColumn(
                name: "companypincode",
                schema: "master",
                table: "company",
                newName: "company_pincode");

            migrationBuilder.RenameColumn(
                name: "companyphoneno",
                schema: "master",
                table: "company",
                newName: "company_phoneno");

            migrationBuilder.RenameColumn(
                name: "companyname",
                schema: "master",
                table: "company",
                newName: "company_name");

            migrationBuilder.RenameColumn(
                name: "companyemail",
                schema: "master",
                table: "company",
                newName: "company_email");

            migrationBuilder.RenameColumn(
                name: "companydistrictid",
                schema: "master",
                table: "company",
                newName: "company_district_id");

            migrationBuilder.RenameColumn(
                name: "companycontactperson",
                schema: "master",
                table: "company",
                newName: "company_contact_person");

            migrationBuilder.RenameColumn(
                name: "companycity",
                schema: "master",
                table: "company",
                newName: "company_city");

            migrationBuilder.RenameColumn(
                name: "companyaltid",
                schema: "master",
                table: "company",
                newName: "company_alt_id");

            migrationBuilder.RenameColumn(
                name: "companyaddress2",
                schema: "master",
                table: "company",
                newName: "company_address2");

            migrationBuilder.RenameColumn(
                name: "companyaddress1",
                schema: "master",
                table: "company",
                newName: "company_address1");

            migrationBuilder.RenameColumn(
                name: "companyid",
                schema: "master",
                table: "company",
                newName: "company_id");

            migrationBuilder.RenameIndex(
                name: "IX_company_currencyid",
                schema: "master",
                table: "company",
                newName: "IX_company_currency_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "unitprice",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "unit_price");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "componentid",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "component_id");

            migrationBuilder.RenameColumn(
                name: "Todmeterconfigid",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "Tod_meter_configid");

            migrationBuilder.RenameIndex(
                name: "IX_todmeterconfigdetail_Todmeterconfigid",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "IX_tod_meter_config_detail_Tod_meter_configid");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "tod_meter_config",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "tod_meter_config",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "todstarttime",
                schema: "master",
                table: "tod_meter_config",
                newName: "tod_start_time");

            migrationBuilder.RenameColumn(
                name: "todreadingmappingid",
                schema: "master",
                table: "tod_meter_config",
                newName: "tod_reading_mapping_id");

            migrationBuilder.RenameColumn(
                name: "todmeterconfigsyscode",
                schema: "master",
                table: "tod_meter_config",
                newName: "tod_meter_config_syscode");

            migrationBuilder.RenameColumn(
                name: "todmeterconfigshortdesc",
                schema: "master",
                table: "tod_meter_config",
                newName: "tod_meter_config_shortdesc");

            migrationBuilder.RenameColumn(
                name: "todmeterconfiglongdesc",
                schema: "master",
                table: "tod_meter_config",
                newName: "tod_meter_config_longdesc");

            migrationBuilder.RenameColumn(
                name: "todmeterconfigaltid",
                schema: "master",
                table: "tod_meter_config",
                newName: "tod_meter_config_altid");

            migrationBuilder.RenameColumn(
                name: "todendtime",
                schema: "master",
                table: "tod_meter_config",
                newName: "tod_end_time");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "tod_meter_config",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "tod_meter_config",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "tod_meter_config",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "tod_meter_config",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "tod_meter_config",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "todmeterconfigid",
                schema: "master",
                table: "tod_meter_config",
                newName: "tod_meter_config_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "calculationtype",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "calculation_type");

            migrationBuilder.RenameColumn(
                name: "tariffplanwiseminpayamountid",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "tariff_plan_wise_min_payamount_id");

            migrationBuilder.RenameIndex(
                name: "IX_tariffplanwiseminpayamount_tariffcategoryid",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "IX_tariff_plan_wise_min_payamount_tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentid",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "calculationtype",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "calculation_type");

            migrationBuilder.RenameColumn(
                name: "tariffplancomponentwiseminpayamountid",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "tariff_plan_component_wise_min_payamount_id");

            migrationBuilder.RenameIndex(
                name: "IX_tariffplancomponentwiseminpayamount_tariffcomponentid",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "IX_tariff_plan_component_wise_min_payamount_tariff_component_id");

            migrationBuilder.RenameIndex(
                name: "IX_tariffplancomponentwiseminpayamount_tariffcategoryid",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "IX_tariff_plan_component_wise_min_payamount_tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "tariffararchivalaltid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "tariff_ararchival_altid");

            migrationBuilder.RenameColumn(
                name: "rateslabid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "rate_slabid");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentcategoryrateslabid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "tariff_component_category_rate_slab_id");

            migrationBuilder.RenameIndex(
                name: "IX_tariffcomponentcategoryrateslab_tariffcomponentid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "IX_tariff_component_category_rate_slab_tariff_component_id");

            migrationBuilder.RenameIndex(
                name: "IX_tariffcomponentcategoryrateslab_tariffcategoryid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "IX_tariff_component_category_rate_slab_tariff_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_tariffcomponentcategoryrateslab_rateslabid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "IX_tariff_component_category_rate_slab_rate_slabid");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "tariff_component",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "tariff_component",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentsyscode",
                schema: "master",
                table: "tariff_component",
                newName: "tariff_component_syscode");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentshortdesc",
                schema: "master",
                table: "tariff_component",
                newName: "tariff_component_short_desc");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentlongdesc",
                schema: "master",
                table: "tariff_component",
                newName: "tariff_component_long_desc");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentaltid",
                schema: "master",
                table: "tariff_component",
                newName: "tariff_component_altid");

            migrationBuilder.RenameColumn(
                name: "subledgerid",
                schema: "master",
                table: "tariff_component",
                newName: "sub_ledger_id");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "tariff_component",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "ledgerid",
                schema: "master",
                table: "tariff_component",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "istodapply",
                schema: "master",
                table: "tariff_component",
                newName: "is_tod_apply");

            migrationBuilder.RenameColumn(
                name: "isreuired",
                schema: "master",
                table: "tariff_component",
                newName: "is_reuired");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "tariff_component",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "tariff_component",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "tariff_component",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "tariff_component",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentid",
                schema: "master",
                table: "tariff_component",
                newName: "tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentid",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "tariffcategorycomponentdesc",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "tariff_category_component_desc");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isvariable",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "is_variable");

            migrationBuilder.RenameColumn(
                name: "isrebateapplicable",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "is_rebate_applicable");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "created_by");

            migrationBuilder.RenameIndex(
                name: "IX_tariffcategorytariffcomponent_tariffcomponentid",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "IX_tariff_category_tariff_component_tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "tariff_category",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "tariff_category",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcategorysyscode",
                schema: "master",
                table: "tariff_category",
                newName: "tariff_category_syscode");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryshortdesc",
                schema: "master",
                table: "tariff_category",
                newName: "tariff_category_short_desc");

            migrationBuilder.RenameColumn(
                name: "tariffcategorylongdesc",
                schema: "master",
                table: "tariff_category",
                newName: "tariff_category_long_desc");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryaltid",
                schema: "master",
                table: "tariff_category",
                newName: "tariff_category_altid");

            migrationBuilder.RenameColumn(
                name: "supplytypeid",
                schema: "master",
                table: "tariff_category",
                newName: "supply_type_id");

            migrationBuilder.RenameColumn(
                name: "startdate",
                schema: "master",
                table: "tariff_category",
                newName: "start_date");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "tariff_category",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "prepaidpostpaidtype",
                schema: "master",
                table: "tariff_category",
                newName: "prepaid_postpaid_type");

            migrationBuilder.RenameColumn(
                name: "powerfactor",
                schema: "master",
                table: "tariff_category",
                newName: "power_factor");

            migrationBuilder.RenameColumn(
                name: "noofdays",
                schema: "master",
                table: "tariff_category",
                newName: "no_ofdays");

            migrationBuilder.RenameColumn(
                name: "loadtype",
                schema: "master",
                table: "tariff_category",
                newName: "load_type");

            migrationBuilder.RenameColumn(
                name: "loadfactorpercentage",
                schema: "master",
                table: "tariff_category",
                newName: "load_factor_percentage");

            migrationBuilder.RenameColumn(
                name: "ledgerid",
                schema: "master",
                table: "tariff_category",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "isslab",
                schema: "master",
                table: "tariff_category",
                newName: "is_slab");

            migrationBuilder.RenameColumn(
                name: "ispfruleapplied",
                schema: "master",
                table: "tariff_category",
                newName: "is_pfrule_applied");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "tariff_category",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "tariff_category",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "enddate",
                schema: "master",
                table: "tariff_category",
                newName: "end_date");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "tariff_category",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "tariff_category",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "tariff_category",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "tariff_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "tariff_archival",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffararchivalaltid",
                schema: "master",
                table: "tariff_archival",
                newName: "tariff_ararchival_altid");

            migrationBuilder.RenameColumn(
                name: "startdate",
                schema: "master",
                table: "tariff_archival",
                newName: "start_date");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "tariff_archival",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "tariff_archival",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "tariff_archival",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "enddate",
                schema: "master",
                table: "tariff_archival",
                newName: "end_date");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "tariff_archival",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "tariff_archival",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "tariffarchivalid",
                schema: "master",
                table: "tariff_archival",
                newName: "tariff_archival_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "supply_type",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "supply_type",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "supplytypesyscode",
                schema: "master",
                table: "supply_type",
                newName: "supply_type_syscode");

            migrationBuilder.RenameColumn(
                name: "supplytypeshortdesc",
                schema: "master",
                table: "supply_type",
                newName: "supply_type_short_desc");

            migrationBuilder.RenameColumn(
                name: "supplytypelongdesc",
                schema: "master",
                table: "supply_type",
                newName: "supply_type_long_desc");

            migrationBuilder.RenameColumn(
                name: "supplytypealtid",
                schema: "master",
                table: "supply_type",
                newName: "supply_type_altid");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "supply_type",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "supply_type",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "supply_type",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "supply_type",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "supply_type",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "supplytypeid",
                schema: "master",
                table: "supply_type",
                newName: "supply_type_id");

            migrationBuilder.RenameIndex(
                name: "IX_supplytype_serviceid",
                schema: "master",
                table: "supply_type",
                newName: "IX_supply_type_service_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "sub_division",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "sub_division",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "subdivisionsyscode",
                schema: "master",
                table: "sub_division",
                newName: "sub_division_syscode");

            migrationBuilder.RenameColumn(
                name: "subdivisionshortdesc",
                schema: "master",
                table: "sub_division",
                newName: "sub_division_short_desc");

            migrationBuilder.RenameColumn(
                name: "subdivisionlongdesc",
                schema: "master",
                table: "sub_division",
                newName: "sub_division_long_desc");

            migrationBuilder.RenameColumn(
                name: "subdivisionaltid",
                schema: "master",
                table: "sub_division",
                newName: "sub_division_altid");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "sub_division",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "sub_division",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "sub_division",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "divisionid",
                schema: "master",
                table: "sub_division",
                newName: "division_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "sub_division",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "sub_division",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "subdivisionid",
                schema: "master",
                table: "sub_division",
                newName: "sub_division_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "rebatestartmonthid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "rebate_start_monthid");

            migrationBuilder.RenameColumn(
                name: "rebateid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "rebate_id");

            migrationBuilder.RenameColumn(
                name: "rebateendmonthid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "rebate_end_monthid");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "rebatetariffplanmappingid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "rebate_tariff_plan_mapping_id");

            migrationBuilder.RenameIndex(
                name: "IX_rebatetariffplanmapping_tariffcategoryid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "IX_rebate_tariff_plan_mapping_tariff_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_rebatetariffplanmapping_rebatestartmonthid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "IX_rebate_tariff_plan_mapping_rebate_start_monthid");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentid",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "rebatestartmonthid",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "rebate_start_monthid");

            migrationBuilder.RenameColumn(
                name: "rebateid",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "rebate_id");

            migrationBuilder.RenameColumn(
                name: "rebateendmonthid",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "rebate_end_monthid");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "rebatetariffmappingid",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "rebate_tariff_mapping_id");

            migrationBuilder.RenameIndex(
                name: "IX_rebatetariffmapping_tariffcomponentid",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "IX_rebate_tariff_mapping_tariff_component_id");

            migrationBuilder.RenameIndex(
                name: "IX_rebatetariffmapping_tariffcategoryid",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "IX_rebate_tariff_mapping_tariff_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_rebatetariffmapping_rebatestartmonthid",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "IX_rebate_tariff_mapping_rebate_start_monthid");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "rebate_slab",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "rebate_slab",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "slabvalue",
                schema: "master",
                table: "rebate_slab",
                newName: "slab_value");

            migrationBuilder.RenameColumn(
                name: "slabupto",
                schema: "master",
                table: "rebate_slab",
                newName: "slab_upto");

            migrationBuilder.RenameColumn(
                name: "slabname",
                schema: "master",
                table: "rebate_slab",
                newName: "slab_name");

            migrationBuilder.RenameColumn(
                name: "slabfrom",
                schema: "master",
                table: "rebate_slab",
                newName: "slab_from");

            migrationBuilder.RenameColumn(
                name: "slabcode",
                schema: "master",
                table: "rebate_slab",
                newName: "slab_code");

            migrationBuilder.RenameColumn(
                name: "slabcalculationtype",
                schema: "master",
                table: "rebate_slab",
                newName: "slab_calculation_type");

            migrationBuilder.RenameColumn(
                name: "rebateid",
                schema: "master",
                table: "rebate_slab",
                newName: "rebate_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "rebate_slab",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "rebate_slab",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "rebate_slab",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "rebate_slab",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "rebateslabid",
                schema: "master",
                table: "rebate_slab",
                newName: "rebate_slab_id");

            migrationBuilder.RenameIndex(
                name: "IX_rebateslab_rebateid",
                schema: "master",
                table: "rebate_slab",
                newName: "IX_rebate_slab_rebate_id");

            migrationBuilder.RenameColumn(
                name: "utilityid",
                schema: "master",
                table: "rebate_master",
                newName: "utility_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "rebate_master",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "rebate_master",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "rebate_master",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "rebatevaluetype",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_value_type");

            migrationBuilder.RenameColumn(
                name: "rebatevalue",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_value");

            migrationBuilder.RenameColumn(
                name: "rebatetype",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_type");

            migrationBuilder.RenameColumn(
                name: "rebatemastersyscode",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_master_syscode");

            migrationBuilder.RenameColumn(
                name: "rebatemastershortdesc",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_master_shortdesc");

            migrationBuilder.RenameColumn(
                name: "rebatemasterlongdesc",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_master_longdesc");

            migrationBuilder.RenameColumn(
                name: "rebatemasteraltid",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_master_altid");

            migrationBuilder.RenameColumn(
                name: "rebateconditionvalue",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_condition_value");

            migrationBuilder.RenameColumn(
                name: "rebatecalculationtype",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_calculation_type");

            migrationBuilder.RenameColumn(
                name: "rebatebasedon",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_based_on");

            migrationBuilder.RenameColumn(
                name: "paymentmethodtype",
                schema: "master",
                table: "rebate_master",
                newName: "payment_method_type");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "rebate_master",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "rebate_master",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "rebate_master",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "rebate_master",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "rebatemasterid",
                schema: "master",
                table: "rebate_master",
                newName: "rebate_master_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "rebatestartmonthid",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "rebate_startmonth_id");

            migrationBuilder.RenameColumn(
                name: "rebateid",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "rebate_id");

            migrationBuilder.RenameColumn(
                name: "rebateendmonthid",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "rebate_endmonth_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "rebateconsumermappingid",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "rebate_consumer_mapping_id");

            migrationBuilder.RenameIndex(
                name: "IX_rebateconsumermapping_rebatestartmonthid",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "IX_rebate_consumer_mapping_rebate_startmonth_id");

            migrationBuilder.RenameIndex(
                name: "IX_rebateconsumermapping_rebateid",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "IX_rebate_consumer_mapping_rebate_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "rate_slab",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "rate_slab",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "uomid",
                schema: "master",
                table: "rate_slab",
                newName: "uom_id");

            migrationBuilder.RenameColumn(
                name: "startdate",
                schema: "master",
                table: "rate_slab",
                newName: "start_date");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "rate_slab",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "rateslabtypeperiodid",
                schema: "master",
                table: "rate_slab",
                newName: "rate_slab_type_periodid");

            migrationBuilder.RenameColumn(
                name: "rateslabtype",
                schema: "master",
                table: "rate_slab",
                newName: "rate_slab_type");

            migrationBuilder.RenameColumn(
                name: "rateslabsyscode",
                schema: "master",
                table: "rate_slab",
                newName: "rate_slab_sys_code");

            migrationBuilder.RenameColumn(
                name: "rateslabshortdesc",
                schema: "master",
                table: "rate_slab",
                newName: "rate_slab_short_desc");

            migrationBuilder.RenameColumn(
                name: "rateslablongdesc",
                schema: "master",
                table: "rate_slab",
                newName: "rate_slab_long_desc");

            migrationBuilder.RenameColumn(
                name: "rateslabaltid",
                schema: "master",
                table: "rate_slab",
                newName: "rate_slab_altid");

            migrationBuilder.RenameColumn(
                name: "istodapply",
                schema: "master",
                table: "rate_slab",
                newName: "is_tod_apply");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "rate_slab",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "rate_slab",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "enddate",
                schema: "master",
                table: "rate_slab",
                newName: "end_date");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "rate_slab",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "rate_slab",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "rateslabid",
                schema: "master",
                table: "rate_slab",
                newName: "rate_slab_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "process_type",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "process_type",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "processdescription",
                schema: "master",
                table: "process_type",
                newName: "process_description");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "process_type",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "process_type",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "process_type",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "process_type",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "apitype",
                schema: "master",
                table: "process_type",
                newName: "api_type");

            migrationBuilder.RenameColumn(
                name: "apiparameters",
                schema: "master",
                table: "process_type",
                newName: "api_parameters");

            migrationBuilder.RenameColumn(
                name: "apiname",
                schema: "master",
                table: "process_type",
                newName: "api_name");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "processing_cycle",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "processing_cycle",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "processing_cycle",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "readingdateoffset",
                schema: "master",
                table: "processing_cycle",
                newName: "reading_date_offset");

            migrationBuilder.RenameColumn(
                name: "readingcutoffdateoffset",
                schema: "master",
                table: "processing_cycle",
                newName: "reading_cutoff_date_offset");

            migrationBuilder.RenameColumn(
                name: "processingcyclesyscode",
                schema: "master",
                table: "processing_cycle",
                newName: "processing_cycle_sys_code");

            migrationBuilder.RenameColumn(
                name: "processingcycleshortdesc",
                schema: "master",
                table: "processing_cycle",
                newName: "processing_cycle_short_desc");

            migrationBuilder.RenameColumn(
                name: "processingcyclelongdesc",
                schema: "master",
                table: "processing_cycle",
                newName: "processing_cycle_long_desc");

            migrationBuilder.RenameColumn(
                name: "processingcycleid",
                schema: "master",
                table: "processing_cycle",
                newName: "processing_cycle_id");

            migrationBuilder.RenameColumn(
                name: "processingcycledatecutoff",
                schema: "master",
                table: "processing_cycle",
                newName: "processing_cycle_date_cutoff");

            migrationBuilder.RenameColumn(
                name: "processingcycledate",
                schema: "master",
                table: "processing_cycle",
                newName: "processing_cycle_date");

            migrationBuilder.RenameColumn(
                name: "processingcyclealtid",
                schema: "master",
                table: "processing_cycle",
                newName: "processing_cycle_altid");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "processing_cycle",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "processing_cycle",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "processing_cycle",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "processing_cycle",
                newName: "created_by");

            migrationBuilder.RenameIndex(
                name: "IX_processingcycle_serviceid",
                schema: "master",
                table: "processing_cycle",
                newName: "IX_processing_cycle_service_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "process_creation_details",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "process_creation_details",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "starttime",
                schema: "master",
                table: "process_creation_details",
                newName: "start_time");

            migrationBuilder.RenameColumn(
                name: "startdate",
                schema: "master",
                table: "process_creation_details",
                newName: "start_date");

            migrationBuilder.RenameColumn(
                name: "processdetailname",
                schema: "master",
                table: "process_creation_details",
                newName: "process_detail_name");

            migrationBuilder.RenameColumn(
                name: "processcreationid",
                schema: "master",
                table: "process_creation_details",
                newName: "process_creation_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "process_creation_details",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "process_creation_details",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "master",
                table: "process_creation_details",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "process_creation_details",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "process_creation_details",
                newName: "created_by");

            migrationBuilder.RenameIndex(
                name: "IX_processcreationdetails_processcreationid",
                schema: "master",
                table: "process_creation_details",
                newName: "IX_process_creation_details_process_creation_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "process_creation",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "process_creation",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "starttime",
                schema: "master",
                table: "process_creation",
                newName: "start_time");

            migrationBuilder.RenameColumn(
                name: "startdayofmonth",
                schema: "master",
                table: "process_creation",
                newName: "start_day_of_month");

            migrationBuilder.RenameColumn(
                name: "startdayofffset",
                schema: "master",
                table: "process_creation",
                newName: "start_day_offfset");

            migrationBuilder.RenameColumn(
                name: "startday",
                schema: "master",
                table: "process_creation",
                newName: "start_day");

            migrationBuilder.RenameColumn(
                name: "runtillendoffset",
                schema: "master",
                table: "process_creation",
                newName: "run_till_end_offset");

            migrationBuilder.RenameColumn(
                name: "processtypeid",
                schema: "master",
                table: "process_creation",
                newName: "process_type_id");

            migrationBuilder.RenameColumn(
                name: "processname",
                schema: "master",
                table: "process_creation",
                newName: "process_name");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "process_creation",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isautomated",
                schema: "master",
                table: "process_creation",
                newName: "is_automated");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "process_creation",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "master",
                table: "process_creation",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "master",
                table: "process_creation",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "enddayoffset",
                schema: "master",
                table: "process_creation",
                newName: "endday_offset");

            migrationBuilder.RenameColumn(
                name: "cutoffday",
                schema: "master",
                table: "process_creation",
                newName: "cutoff_day");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "process_creation",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "process_creation",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "billgroupid",
                schema: "master",
                table: "process_creation",
                newName: "bill_groupid");

            migrationBuilder.RenameIndex(
                name: "IX_processcreation_processtypeid",
                schema: "master",
                table: "process_creation",
                newName: "IX_process_creation_process_type_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "pf_rule",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "pf_rule",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "pf_rule",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "pfrulesyscode",
                schema: "master",
                table: "pf_rule",
                newName: "pf_rule_sys_code");

            migrationBuilder.RenameColumn(
                name: "pfruleshortdesc",
                schema: "master",
                table: "pf_rule",
                newName: "pf_rule_short_desc");

            migrationBuilder.RenameColumn(
                name: "pfruleminval",
                schema: "master",
                table: "pf_rule",
                newName: "pf_rule_min_val");

            migrationBuilder.RenameColumn(
                name: "pfrulemaxval",
                schema: "master",
                table: "pf_rule",
                newName: "pf_rule_max_val");

            migrationBuilder.RenameColumn(
                name: "pfrulelongdesc",
                schema: "master",
                table: "pf_rule",
                newName: "pf_rule_longdesc");

            migrationBuilder.RenameColumn(
                name: "pfruleflatprice",
                schema: "master",
                table: "pf_rule",
                newName: "pf_rule_flat_price");

            migrationBuilder.RenameColumn(
                name: "pfrulealtid",
                schema: "master",
                table: "pf_rule",
                newName: "pf_rule_alt_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "pf_rule",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "pf_rule",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "pf_rule",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "pf_rule",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "pfruleid",
                schema: "master",
                table: "pf_rule",
                newName: "pf_rule_id");

            migrationBuilder.RenameIndex(
                name: "IX_pfrule_tariffcategoryid",
                schema: "master",
                table: "pf_rule",
                newName: "IX_pf_rule_tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "payment_precedence",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "payment_precedence",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentid",
                schema: "master",
                table: "payment_precedence",
                newName: "tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "payment_precedence",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "precedenceno",
                schema: "master",
                table: "payment_precedence",
                newName: "precedence_no");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "payment_precedence",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "payment_precedence",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "payment_precedence",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "payment_precedence",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "paymentprecedenceid",
                schema: "master",
                table: "payment_precedence",
                newName: "payment_precedence_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentprecedence_tariffcomponentid",
                schema: "master",
                table: "payment_precedence",
                newName: "IX_payment_precedence_tariff_component_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentprecedence_tariffcategoryid",
                schema: "master",
                table: "payment_precedence",
                newName: "IX_payment_precedence_tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumersitetownaltid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_site_town_altid");

            migrationBuilder.RenameColumn(
                name: "consumersitestatealtid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_site_state_altid");

            migrationBuilder.RenameColumn(
                name: "consumersitepincode",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_site_pincode");

            migrationBuilder.RenameColumn(
                name: "consumersitepanchayataltid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_site_panchayat_altid");

            migrationBuilder.RenameColumn(
                name: "consumersitedistrictaltid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_site_district_altid");

            migrationBuilder.RenameColumn(
                name: "consumersiteaddress3",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_site_address3");

            migrationBuilder.RenameColumn(
                name: "consumersiteaddress2",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_site_address2");

            migrationBuilder.RenameColumn(
                name: "consumersiteaddress1",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_site_address1");

            migrationBuilder.RenameColumn(
                name: "consumerpan",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_pan");

            migrationBuilder.RenameColumn(
                name: "consumeroccupation",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_occupation");

            migrationBuilder.RenameColumn(
                name: "consumerlocationtypealtid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_location_type_altid");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "consumerdateofbirth",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_date_of_birth");

            migrationBuilder.RenameColumn(
                name: "consumerbilltownaltid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_bill_town_altid");

            migrationBuilder.RenameColumn(
                name: "consumerbillstatealtid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_bill_state_altid");

            migrationBuilder.RenameColumn(
                name: "consumerbillpincode",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_bill_pincode");

            migrationBuilder.RenameColumn(
                name: "consumerbillpanchayataltid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_bill_panchayat_altid");

            migrationBuilder.RenameColumn(
                name: "consumerbilldistrictaltid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_bill_district_altid");

            migrationBuilder.RenameColumn(
                name: "consumerbilladdress3",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_bill_address3");

            migrationBuilder.RenameColumn(
                name: "consumerbilladdress2",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_bill_address2");

            migrationBuilder.RenameColumn(
                name: "consumerbilladdress1",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_bill_address1");

            migrationBuilder.RenameColumn(
                name: "consumerkycdetailsid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "consumer_kyc_details_id");

            migrationBuilder.RenameIndex(
                name: "IX_newconsumerkycdetails_consumerid",
                schema: "master",
                table: "new_consumer_kyc_details",
                newName: "IX_new_consumer_kyc_details_consumer_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "new_consumer",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "new_consumer",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "new_consumer",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "new_consumer",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "new_consumer",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "new_consumer",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "new_consumer",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumersalutationid",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_salutation_id");

            migrationBuilder.RenameColumn(
                name: "consumerno",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_no");

            migrationBuilder.RenameColumn(
                name: "consumermobile",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_mobile");

            migrationBuilder.RenameColumn(
                name: "consumermiddlename",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_middle_name");

            migrationBuilder.RenameColumn(
                name: "consumerlong",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_long");

            migrationBuilder.RenameColumn(
                name: "consumerlat",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_lat");

            migrationBuilder.RenameColumn(
                name: "consumerlastname",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_last_name");

            migrationBuilder.RenameColumn(
                name: "consumerlandline",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_land_line");

            migrationBuilder.RenameColumn(
                name: "consumerguardianname",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_guardian_name");

            migrationBuilder.RenameColumn(
                name: "consumerfullname",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_full_name");

            migrationBuilder.RenameColumn(
                name: "consumerfirstname",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_first_name");

            migrationBuilder.RenameColumn(
                name: "consumeremail",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_email");

            migrationBuilder.RenameColumn(
                name: "consumeraltid",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_alt_id");

            migrationBuilder.RenameColumn(
                name: "consumeraccountno",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_account_no");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyid",
                schema: "master",
                table: "new_consumer",
                newName: "admin_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "master",
                table: "new_consumer",
                newName: "consumer_id");

            migrationBuilder.RenameIndex(
                name: "IX_newconsumer_serviceid",
                schema: "master",
                table: "new_consumer",
                newName: "IX_new_consumer_service_id");

            migrationBuilder.RenameIndex(
                name: "IX_newconsumer_adminhierarchyid",
                schema: "master",
                table: "new_consumer",
                newName: "IX_new_consumer_admin_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "networkhierarchytype",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "network_hierarchy_type");

            migrationBuilder.RenameColumn(
                name: "networkhierarchysyscode",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "network_hierarchy_sys_code");

            migrationBuilder.RenameColumn(
                name: "networkhierarchyshortdesc",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "network_hierarchy_short_desc");

            migrationBuilder.RenameColumn(
                name: "networkhierarchyparentid",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "network_hierarchy_parent_id");

            migrationBuilder.RenameColumn(
                name: "networkhierarchylookupid",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "network_hierarchy_lookup_id");

            migrationBuilder.RenameColumn(
                name: "networkhierarchylongdesc",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "network_hierarchy_long_desc");

            migrationBuilder.RenameColumn(
                name: "networkhierarchyaltid",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "network_hierarchy_alt_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "networkhierarchyid",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "network_hierarchy_id");

            migrationBuilder.RenameIndex(
                name: "IX_networkhierarchynomenclature_serviceid",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "IX_network_hierarchy_nomenclature_service_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "networkhierarchyid",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "network_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "networkadminhierarchysyscode",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "network_admin_hierarchy_sys_code");

            migrationBuilder.RenameColumn(
                name: "networkadminhierarchyshortdesc",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "network_admin_hierarchy_short_desc");

            migrationBuilder.RenameColumn(
                name: "networkadminhierarchyremark",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "network_admin_hierarchy_remark");

            migrationBuilder.RenameColumn(
                name: "networkadminhierarchyparentid",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "network_admin_hierarchy_parent_id");

            migrationBuilder.RenameColumn(
                name: "networkadminhierarchyorderno",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "network_admin_hierarchy_order_no");

            migrationBuilder.RenameColumn(
                name: "networkadminhierarchylongdesc",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "network_admin_hierarchy_long_desc");

            migrationBuilder.RenameColumn(
                name: "networkadminhierarchyaltid",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "network_admin_hierarchy_alt_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "networkadminhierarchyid",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "network_admin_hierarchy_id");

            migrationBuilder.RenameIndex(
                name: "IX_networkadminhierarchy_serviceid",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "IX_network_admin_hierarchy_service_id");

            migrationBuilder.RenameIndex(
                name: "IX_networkadminhierarchy_networkhierarchyid",
                schema: "master",
                table: "network_admin_hierarchy",
                newName: "IX_network_admin_hierarchy_network_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "validationmessage",
                schema: "master",
                table: "meter_import_dump",
                newName: "validation_message");

            migrationBuilder.RenameColumn(
                name: "utilitytype",
                schema: "master",
                table: "meter_import_dump",
                newName: "utility_type");

            migrationBuilder.RenameColumn(
                name: "makeofmeter",
                schema: "master",
                table: "meter_import_dump",
                newName: "make_of_meter");

            migrationBuilder.RenameColumn(
                name: "isvalidate",
                schema: "master",
                table: "meter_import_dump",
                newName: "is_validate");

            migrationBuilder.RenameColumn(
                name: "isprocess",
                schema: "master",
                table: "meter_import_dump",
                newName: "is_process");

            migrationBuilder.RenameColumn(
                name: "isapprove",
                schema: "master",
                table: "meter_import_dump",
                newName: "is_approve");

            migrationBuilder.RenameColumn(
                name: "initialreading",
                schema: "master",
                table: "meter_import_dump",
                newName: "initial_reading");

            migrationBuilder.RenameColumn(
                name: "displaydigit",
                schema: "master",
                table: "meter_import_dump",
                newName: "display_digit");

            migrationBuilder.RenameColumn(
                name: "currentrating",
                schema: "master",
                table: "meter_import_dump",
                newName: "current_rating");

            migrationBuilder.RenameColumn(
                name: "communicationtype",
                schema: "master",
                table: "meter_import_dump",
                newName: "communication_type");

            migrationBuilder.RenameColumn(
                name: "accuracyclass",
                schema: "master",
                table: "meter_import_dump",
                newName: "accuracy_class");

            migrationBuilder.RenameColumn(
                name: "utilitytype",
                schema: "job",
                table: "meter_data_parser",
                newName: "utility_type");

            migrationBuilder.RenameColumn(
                name: "uploadedat",
                schema: "job",
                table: "meter_data_parser",
                newName: "uploaded_at");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "job",
                table: "meter_data_parser",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "job",
                table: "meter_data_parser",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "totalrecord",
                schema: "job",
                table: "meter_data_parser",
                newName: "total_record");

            migrationBuilder.RenameColumn(
                name: "totalinserted",
                schema: "job",
                table: "meter_data_parser",
                newName: "total_inserted");

            migrationBuilder.RenameColumn(
                name: "parsestatus",
                schema: "job",
                table: "meter_data_parser",
                newName: "parse_status");

            migrationBuilder.RenameColumn(
                name: "originalfilename",
                schema: "job",
                table: "meter_data_parser",
                newName: "original_filename");

            migrationBuilder.RenameColumn(
                name: "meterphasetype",
                schema: "job",
                table: "meter_data_parser",
                newName: "meter_phase_type");

            migrationBuilder.RenameColumn(
                name: "jsondatastring",
                schema: "job",
                table: "meter_data_parser",
                newName: "json_data_string");

            migrationBuilder.RenameColumn(
                name: "ispicked",
                schema: "job",
                table: "meter_data_parser",
                newName: "is_picked");

            migrationBuilder.RenameColumn(
                name: "isparsed",
                schema: "job",
                table: "meter_data_parser",
                newName: "is_parsed");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "job",
                table: "meter_data_parser",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "job",
                table: "meter_data_parser",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "filesize",
                schema: "job",
                table: "meter_data_parser",
                newName: "file_size");

            migrationBuilder.RenameColumn(
                name: "filepath",
                schema: "job",
                table: "meter_data_parser",
                newName: "file_path");

            migrationBuilder.RenameColumn(
                name: "filename",
                schema: "job",
                table: "meter_data_parser",
                newName: "file_name");

            migrationBuilder.RenameColumn(
                name: "faileddatastring",
                schema: "job",
                table: "meter_data_parser",
                newName: "fail_eddata_string");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "job",
                table: "meter_data_parser",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "job",
                table: "meter_data_parser",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "parserid",
                schema: "job",
                table: "meter_data_parser",
                newName: "parser_id");

            migrationBuilder.RenameColumn(
                name: "parseraltid",
                schema: "job",
                table: "meter_data_parser",
                newName: "parser_alt_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "holiday_calendar",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "holiday_calendar",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "holiday_calendar",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "holiday_calendar",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "holiday_calendar",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "holidaycalendaryear",
                schema: "master",
                table: "holiday_calendar",
                newName: "holiday_calendar_year");

            migrationBuilder.RenameColumn(
                name: "holidaycalendartype",
                schema: "master",
                table: "holiday_calendar",
                newName: "holiday_calendar_type");

            migrationBuilder.RenameColumn(
                name: "holidaycalendarsyscode",
                schema: "master",
                table: "holiday_calendar",
                newName: "holiday_calendar_sys_code");

            migrationBuilder.RenameColumn(
                name: "holidaycalendarshortdesc",
                schema: "master",
                table: "holiday_calendar",
                newName: "holiday_calendar_short_desc");

            migrationBuilder.RenameColumn(
                name: "holidaycalendarmonth",
                schema: "master",
                table: "holiday_calendar",
                newName: "holiday_calendar_month");

            migrationBuilder.RenameColumn(
                name: "holidaycalendarlongdesc",
                schema: "master",
                table: "holiday_calendar",
                newName: "holiday_calendar_long_desc");

            migrationBuilder.RenameColumn(
                name: "holidaycalendardate",
                schema: "master",
                table: "holiday_calendar",
                newName: "holiday_calendar_date");

            migrationBuilder.RenameColumn(
                name: "holidaycalendaraltid",
                schema: "master",
                table: "holiday_calendar",
                newName: "holiday_calendar_alt_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "holiday_calendar",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "holiday_calendar",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "holidaycalendarid",
                schema: "master",
                table: "holiday_calendar",
                newName: "holiday_calendar_id");

            migrationBuilder.RenameIndex(
                name: "IX_holidaycalendar_serviceid",
                schema: "master",
                table: "holiday_calendar",
                newName: "IX_holiday_calendar_service_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "hierarchynomenclaturetype",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "hierarchy_nomenclature_type");

            migrationBuilder.RenameColumn(
                name: "hierarchynomenclaturesyscode",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "hierarchy_nomenclature_sys_code");

            migrationBuilder.RenameColumn(
                name: "hierarchynomenclatureshortdesc",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "hierarchy_nomenclature_short_desc");

            migrationBuilder.RenameColumn(
                name: "hierarchynomenclatureparentid",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "hierarchy_nomenclature_parent_id");

            migrationBuilder.RenameColumn(
                name: "hierarchynomenclaturelookupid",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "hierarchy_nomenclature_lookup_id");

            migrationBuilder.RenameColumn(
                name: "hierarchynomenclaturelongdesc",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "hierarchy_nomenclature_long_desc");

            migrationBuilder.RenameColumn(
                name: "hierarchynomenclaturealtid",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "hierarchy_nomenclature_alt_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "hierarchynomenclatureid",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "hierarchy_nomenclature_id");

            migrationBuilder.RenameIndex(
                name: "IX_hierarchynomenclature_serviceid",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "IX_hierarchy_nomenclature_service_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "finyear_setup",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "finyear_setup",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "startmonth",
                schema: "master",
                table: "finyear_setup",
                newName: "start_month");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "finyear_setup",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "finyear_setup",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "finyear_setup",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "endmonth",
                schema: "master",
                table: "finyear_setup",
                newName: "end_month");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "finyear_setup",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "finyear_setup",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "companyid",
                schema: "master",
                table: "finyear_setup",
                newName: "company_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "financial_year_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "financial_year_detail",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "startdate",
                schema: "master",
                table: "financial_year_detail",
                newName: "start_date");

            migrationBuilder.RenameColumn(
                name: "monthno",
                schema: "master",
                table: "financial_year_detail",
                newName: "month_no");

            migrationBuilder.RenameColumn(
                name: "monthname",
                schema: "master",
                table: "financial_year_detail",
                newName: "month_name");

            migrationBuilder.RenameColumn(
                name: "monthcode",
                schema: "master",
                table: "financial_year_detail",
                newName: "month_code");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "financial_year_detail",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "financial_year_detail",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "master",
                table: "financial_year_detail",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "enddate",
                schema: "master",
                table: "financial_year_detail",
                newName: "end_date");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "financial_year_detail",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "financial_year_detail",
                newName: "created_by");

            migrationBuilder.RenameIndex(
                name: "IX_financialyeardetail_finyearid",
                schema: "master",
                table: "financial_year_detail",
                newName: "IX_financial_year_detail_finyear_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "financial_year",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "financial_year",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "startdate",
                schema: "master",
                table: "financial_year",
                newName: "start_date");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "financial_year",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "financial_year",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "financial_year",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyearname",
                schema: "master",
                table: "financial_year",
                newName: "finyear_name");

            migrationBuilder.RenameColumn(
                name: "financialyearaltid",
                schema: "master",
                table: "financial_year",
                newName: "financial_year_alt_id");

            migrationBuilder.RenameColumn(
                name: "enddate",
                schema: "master",
                table: "financial_year",
                newName: "end_date");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "financial_year",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "financial_year",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "companyid",
                schema: "master",
                table: "financial_year",
                newName: "company_id");

            migrationBuilder.RenameColumn(
                name: "userid",
                schema: "public",
                table: "error_log_infos",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "public",
                table: "error_log_infos",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "public",
                table: "error_log_infos",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "propertyname",
                schema: "public",
                table: "error_log_infos",
                newName: "property_name");

            migrationBuilder.RenameColumn(
                name: "processinfo",
                schema: "public",
                table: "error_log_infos",
                newName: "process_info");

            migrationBuilder.RenameColumn(
                name: "logtype",
                schema: "public",
                table: "error_log_infos",
                newName: "log_type");

            migrationBuilder.RenameColumn(
                name: "logtrace",
                schema: "public",
                table: "error_log_infos",
                newName: "log_trace");

            migrationBuilder.RenameColumn(
                name: "logmessage",
                schema: "public",
                table: "error_log_infos",
                newName: "log_message");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "public",
                table: "error_log_infos",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isarchived",
                schema: "public",
                table: "error_log_infos",
                newName: "is_archived");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "public",
                table: "error_log_infos",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "public",
                table: "error_log_infos",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "public",
                table: "error_log_infos",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "applicationname",
                schema: "public",
                table: "error_log_infos",
                newName: "application_name");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "sanctionload",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "sanction_load");

            migrationBuilder.RenameColumn(
                name: "ptratio",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "pt_ratio");

            migrationBuilder.RenameColumn(
                name: "poleno",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "pole_no");

            migrationBuilder.RenameColumn(
                name: "netmeter",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "net_meter");

            migrationBuilder.RenameColumn(
                name: "mruno",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "mru_no");

            migrationBuilder.RenameColumn(
                name: "meterno",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "meter_no");

            migrationBuilder.RenameColumn(
                name: "meterlastuseddate",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "meter_last_used_date");

            migrationBuilder.RenameColumn(
                name: "meterinstalldate",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "meter_install_date");

            migrationBuilder.RenameColumn(
                name: "meterid",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "meter_id");

            migrationBuilder.RenameColumn(
                name: "lastmeterreadingunit",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "last_meter_reading_unit");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactivemeter",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "is_active_meter");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "initialmeterunits",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "initial_meter_units");

            migrationBuilder.RenameColumn(
                name: "dtno",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "dt_no");

            migrationBuilder.RenameColumn(
                name: "ctratio",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "ct_ratio");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "connectiontype",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "connection_type");

            migrationBuilder.RenameColumn(
                name: "connectionload",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "connection_load");

            migrationBuilder.RenameColumn(
                name: "consumerwisemeterid",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "consumer_wise_meter_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumerwisemeter_meterid",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "IX_consumer_wise_meter_meter_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumerwisemeter_consumerid",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "IX_consumer_wise_meter_consumer_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "supplytypeid",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "supply_type_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "billingclassid",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "billing_class_id");

            migrationBuilder.RenameColumn(
                name: "consumertariffcategorysupplytypeid",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "consumer_tariff_category_supply_type_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumertariffcategorysupplytype_tariffcategoryid",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "IX_consumer_tariff_category_supply_type_tariff_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumertariffcategorysupplytype_supplytypeid",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "IX_consumer_tariff_category_supply_type_supply_type_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumertariffcategorysupplytype_consumerid",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "IX_consumer_tariff_category_supply_type_consumer_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumertariffcategorysupplytype_billingclassid",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "IX_consumer_tariff_category_supply_type_billing_class_id");

            migrationBuilder.RenameColumn(
                name: "voltagelevel",
                schema: "master",
                table: "consumer_supply_info",
                newName: "voltage_level");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "consumer_supply_info",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "consumer_supply_info",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "tariff_id");

            migrationBuilder.RenameColumn(
                name: "sanctionedload",
                schema: "master",
                table: "consumer_supply_info",
                newName: "sanctioned_load");

            migrationBuilder.RenameColumn(
                name: "paymenttypeid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "payment_type_id");

            migrationBuilder.RenameColumn(
                name: "meterlocationid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "meter_location_id");

            migrationBuilder.RenameColumn(
                name: "loadtypeid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "load_type_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "consumer_supply_info",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "consumer_supply_info",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "consumer_supply_info",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "consumer_supply_info",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "contractdemand",
                schema: "master",
                table: "consumer_supply_info",
                newName: "contract_demand");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "connectiontypeid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "connection_type_id");

            migrationBuilder.RenameColumn(
                name: "connectionstatusid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "connection_status_id");

            migrationBuilder.RenameColumn(
                name: "connectedto",
                schema: "master",
                table: "consumer_supply_info",
                newName: "connected_to");

            migrationBuilder.RenameColumn(
                name: "connectedptratio",
                schema: "master",
                table: "consumer_supply_info",
                newName: "connected_pt_ratio");

            migrationBuilder.RenameColumn(
                name: "connectedload",
                schema: "master",
                table: "consumer_supply_info",
                newName: "connected_load");

            migrationBuilder.RenameColumn(
                name: "connectedctratio",
                schema: "master",
                table: "consumer_supply_info",
                newName: "connected_ct_ratio");

            migrationBuilder.RenameColumn(
                name: "categoryid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "category_id");

            migrationBuilder.RenameColumn(
                name: "consumersupplyinfoid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "consumer_supply_info_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumersupplyinfo_consumerid",
                schema: "master",
                table: "consumer_supply_info",
                newName: "IX_consumer_supply_info_consumer_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "townvillage",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "town_village");

            migrationBuilder.RenameColumn(
                name: "postalcode",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "postal_code");

            migrationBuilder.RenameColumn(
                name: "meterid",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "meter_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "fulladdress",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "full_address");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "addressline2",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "address_line2");

            migrationBuilder.RenameColumn(
                name: "addressline1",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "address_line1");

            migrationBuilder.RenameColumn(
                name: "consumermeterinstallationinfoid",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "consumer_meter_installation_info_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumermeterinstallationinfo_meterid",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "IX_consumer_meter_installation_info_meter_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumermeterinstallationinfo_consumerid",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "IX_consumer_meter_installation_info_consumer_id");

            migrationBuilder.RenameColumn(
                name: "validationtype",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "validation_type");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "propertyname",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "property_name");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerimportdumpid",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "consumer_import_dump_id");

            migrationBuilder.RenameColumn(
                name: "consumerimportvalidationinfoid",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "consumer_import_validation_info_id");

            migrationBuilder.RenameIndex(
                name: "IX_consumerimportvalidationinfo_consumerimportdumpid",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "IX_consumer_import_validation_info_consumer_import_dump_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "calendar_year_master",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "calendar_year_master",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "startmonth",
                schema: "master",
                table: "calendar_year_master",
                newName: "start_month");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "calendar_year_master",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "calendar_year_master",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "endmonth",
                schema: "master",
                table: "calendar_year_master",
                newName: "end_month");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "calendar_year_master",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "calendar_year_master",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "calendaryeardescription",
                schema: "master",
                table: "calendar_year_master",
                newName: "calendar_year_description");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "shortcode",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "short_code");

            migrationBuilder.RenameColumn(
                name: "sequenceno",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "sequence_no");

            migrationBuilder.RenameColumn(
                name: "isrequired",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "is_required");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "datatype",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "data_type");

            migrationBuilder.RenameColumn(
                name: "datasource",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "data_source");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "controltype",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "control_type");

            migrationBuilder.RenameColumn(
                name: "captiondescription",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "caption_description");

            migrationBuilder.RenameColumn(
                name: "billvalidationtypeid",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "bill_validation_type_id");

            migrationBuilder.RenameIndex(
                name: "IX_billvalidationtypedetail_billvalidationtypeid",
                schema: "master",
                table: "bill_validation_type_detail",
                newName: "IX_bill_validation_type_detail_bill_validation_type_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "bill_validation_type",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "bill_validation_type",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "shortdescription",
                schema: "master",
                table: "bill_validation_type",
                newName: "short_description");

            migrationBuilder.RenameColumn(
                name: "shortcode",
                schema: "master",
                table: "bill_validation_type",
                newName: "short_code");

            migrationBuilder.RenameColumn(
                name: "longdescription",
                schema: "master",
                table: "bill_validation_type",
                newName: "long_description");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "bill_validation_type",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "bill_validation_type",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "bill_validation_type",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "bill_validation_type",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "billvalidationtypedetailid",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "bill_validation_type_detail_id");

            migrationBuilder.RenameColumn(
                name: "billvalidationsetupid",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "bill_validation_setup_id");

            migrationBuilder.RenameIndex(
                name: "IX_billvalidationsetupdetail_billvalidationtypedetailid",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "IX_bill_validation_setup_detail_bill_validation_type_detail_id");

            migrationBuilder.RenameIndex(
                name: "IX_billvalidationsetupdetail_billvalidationsetupid",
                schema: "master",
                table: "bill_validation_setup_detail",
                newName: "IX_bill_validation_setup_detail_bill_validation_setup_id");

            migrationBuilder.RenameColumn(
                name: "validto",
                schema: "master",
                table: "bill_validation_setup",
                newName: "valid_to");

            migrationBuilder.RenameColumn(
                name: "validfrom",
                schema: "master",
                table: "bill_validation_setup",
                newName: "valid_from");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "bill_validation_setup",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "bill_validation_setup",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "master",
                table: "bill_validation_setup",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "bill_validation_setup",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "bill_validation_setup",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "bill_validation_setup",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "bill_validation_setup",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "billvalidationtypeid",
                schema: "master",
                table: "bill_validation_setup",
                newName: "bill_validation_type_id");

            migrationBuilder.RenameIndex(
                name: "IX_billvalidationsetup_tariffcategoryid",
                schema: "master",
                table: "bill_validation_setup",
                newName: "IX_bill_validation_setup_tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "billing_group_mapping",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "billing_group_mapping",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "parentadminhierarchyid",
                schema: "master",
                table: "billing_group_mapping",
                newName: "parent_admin_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "billing_group_mapping",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "billing_group_mapping",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "billing_group_mapping",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "billing_group_mapping",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "billinggroupid",
                schema: "master",
                table: "billing_group_mapping",
                newName: "billing_group_id");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyid",
                schema: "master",
                table: "billing_group_mapping",
                newName: "admin_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "billinggroupmappingid",
                schema: "master",
                table: "billing_group_mapping",
                newName: "billing_group_mapping_id");

            migrationBuilder.RenameIndex(
                name: "IX_billinggroupmapping_parentadminhierarchyid",
                schema: "master",
                table: "billing_group_mapping",
                newName: "IX_billing_group_mapping_parent_admin_hierarchy_id");

            migrationBuilder.RenameIndex(
                name: "IX_billinggroupmapping_billinggroupid",
                schema: "master",
                table: "billing_group_mapping",
                newName: "IX_billing_group_mapping_billing_group_id");

            migrationBuilder.RenameIndex(
                name: "IX_billinggroupmapping_adminhierarchyid",
                schema: "master",
                table: "billing_group_mapping",
                newName: "IX_billing_group_mapping_admin_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "billing_group",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "billing_group",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "billing_group",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "billing_group",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "billing_group",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "billing_group",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "billing_group",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "billinggroupsyscode",
                schema: "master",
                table: "billing_group",
                newName: "billing_group_sys_code");

            migrationBuilder.RenameColumn(
                name: "billinggroupshortdesc",
                schema: "master",
                table: "billing_group",
                newName: "billing_group_short_desc");

            migrationBuilder.RenameColumn(
                name: "billinggrouplongdesc",
                schema: "master",
                table: "billing_group",
                newName: "billing_group_long_desc");

            migrationBuilder.RenameColumn(
                name: "billinggroupaltid",
                schema: "master",
                table: "billing_group",
                newName: "billing_group_alt_id");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyaltid",
                schema: "master",
                table: "billing_group",
                newName: "admin_hierarchy_alt_id");

            migrationBuilder.RenameColumn(
                name: "billinggroupid",
                schema: "master",
                table: "billing_group",
                newName: "billing_group_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "billing_cycle",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "billing_cycle",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "billing_cycle",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "billing_cycle",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "billing_cycle",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "billing_cycle",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "billingcycletimes",
                schema: "master",
                table: "billing_cycle",
                newName: "billing_cycle_times");

            migrationBuilder.RenameColumn(
                name: "billingcyclesyscode",
                schema: "master",
                table: "billing_cycle",
                newName: "billing_cycle_sys_code");

            migrationBuilder.RenameColumn(
                name: "billingcycleshortdesc",
                schema: "master",
                table: "billing_cycle",
                newName: "billing_cycle_short_desc");

            migrationBuilder.RenameColumn(
                name: "billingcyclelongdesc",
                schema: "master",
                table: "billing_cycle",
                newName: "billing_cycle_long_desc");

            migrationBuilder.RenameColumn(
                name: "billingcycleinterval",
                schema: "master",
                table: "billing_cycle",
                newName: "billing_cycle_interval");

            migrationBuilder.RenameColumn(
                name: "billingcyclealtid",
                schema: "master",
                table: "billing_cycle",
                newName: "billing_cycle_alt_id");

            migrationBuilder.RenameColumn(
                name: "billingcycleid",
                schema: "master",
                table: "billing_cycle",
                newName: "billing_cycle_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "billing_class",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "billing_class",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "supplytypeid",
                schema: "master",
                table: "billing_class",
                newName: "supply_type_id");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "billing_class",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "billing_class",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "billing_class",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "billing_class",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "billing_class",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "billingclasssyscode",
                schema: "master",
                table: "billing_class",
                newName: "billing_class_sys_code");

            migrationBuilder.RenameColumn(
                name: "billingclassshortdesc",
                schema: "master",
                table: "billing_class",
                newName: "billing_class_short_desc");

            migrationBuilder.RenameColumn(
                name: "billingclasslongdesc",
                schema: "master",
                table: "billing_class",
                newName: "billing_class_long_desc");

            migrationBuilder.RenameColumn(
                name: "billingclassaltid",
                schema: "master",
                table: "billing_class",
                newName: "billing_class_alt_id");

            migrationBuilder.RenameColumn(
                name: "billingclassid",
                schema: "master",
                table: "billing_class",
                newName: "billing_class_id");

            migrationBuilder.RenameIndex(
                name: "IX_billingclass_serviceid",
                schema: "master",
                table: "billing_class",
                newName: "IX_billing_class_service_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "contactpersonphone",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "contact_person_phone");

            migrationBuilder.RenameColumn(
                name: "contactpersonname",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "contact_person_name");

            migrationBuilder.RenameColumn(
                name: "contactpersonemail",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "contact_person_email");

            migrationBuilder.RenameColumn(
                name: "contactpersondesignation",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "contact_person_designation");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyid",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "admin_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "adminhierarchycontactid",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "admin_hierarchy_contact_id");

            migrationBuilder.RenameIndex(
                name: "IX_adminhierarchycontact_adminhierarchyid",
                schema: "master",
                table: "admin_hierarchy_contact",
                newName: "IX_admin_hierarchy_contact_admin_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "admin_hierarchy",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "admin_hierarchy",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                schema: "master",
                table: "admin_hierarchy",
                newName: "service_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "admin_hierarchy",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "admin_hierarchy",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "hierarchynomenclatureid",
                schema: "master",
                table: "admin_hierarchy",
                newName: "hierarchy_nomenclature_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "admin_hierarchy",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "admin_hierarchy",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "adminhierarchysyscode",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_syscode");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyshortdesc",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_short_desc");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyphoneno",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_phone_no");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyparentid",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_parent_id");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyorderno",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_order_no");

            migrationBuilder.RenameColumn(
                name: "adminhierarchylongdesc",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_long_desc");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyemail",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_email");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyaltid",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_alt_id");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyaddress",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_address");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyid",
                schema: "master",
                table: "admin_hierarchy",
                newName: "admin_hierarchy_id");

            migrationBuilder.RenameIndex(
                name: "IX_adminhierarchy_serviceid",
                schema: "master",
                table: "admin_hierarchy",
                newName: "IX_admin_hierarchy_service_id");

            migrationBuilder.RenameIndex(
                name: "IX_adminhierarchy_hierarchynomenclatureid",
                schema: "master",
                table: "admin_hierarchy",
                newName: "IX_admin_hierarchy_hierarchy_nomenclature_id");

            migrationBuilder.AlterColumn<string>(
                name: "date_format",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true,
                defaultValue: "yyyy/MM/dd",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldDefaultValue: "YYYY/MM/DD");

            migrationBuilder.AddForeignKey(
                name: "FK_pf_rule_tariff_category_tariff_category_id",
                schema: "master",
                table: "pf_rule",
                column: "tariff_category_id",
                principalSchema: "master",
                principalTable: "tariff_category",
                principalColumn: "tariff_category_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_pf_rule_tariff_category_tariff_category_id",
                schema: "master",
                table: "pf_rule");

            migrationBuilder.RenameTable(
                name: "tod_meter_config_detail",
                schema: "master",
                newName: "todmeterconfigdetail",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tod_meter_config",
                schema: "master",
                newName: "todmeterconfig",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariff_plan_wise_min_payamount",
                schema: "master",
                newName: "tariffplanwiseminpayamount",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariff_plan_component_wise_min_payamount",
                schema: "master",
                newName: "tariffplancomponentwiseminpayamount",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariff_component_category_rate_slab",
                schema: "master",
                newName: "tariffcomponentcategoryrateslab",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariff_component",
                schema: "master",
                newName: "tariffcomponent",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariff_category_tariff_component",
                schema: "master",
                newName: "tariffcategorytariffcomponent",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariff_category",
                schema: "master",
                newName: "tariffcategory",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "tariff_archival",
                schema: "master",
                newName: "tariffarchival",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "supply_type",
                schema: "master",
                newName: "supplytype",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "sub_division",
                schema: "master",
                newName: "subdivision",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebate_tariff_plan_mapping",
                schema: "master",
                newName: "rebatetariffplanmapping",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebate_tariff_mapping",
                schema: "master",
                newName: "rebatetariffmapping",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebate_slab",
                schema: "master",
                newName: "rebateslab",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebate_master",
                schema: "master",
                newName: "rebatemaster",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rebate_consumer_mapping",
                schema: "master",
                newName: "rebateconsumermapping",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "rate_slab",
                schema: "master",
                newName: "rateslab",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "processing_cycle",
                schema: "master",
                newName: "processingcycle",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "process_type",
                schema: "master",
                newName: "processtype",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "process_creation_details",
                schema: "master",
                newName: "processcreationdetails",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "process_creation",
                schema: "master",
                newName: "processcreation",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "pf_rule",
                schema: "master",
                newName: "pfrule",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "payment_precedence",
                schema: "master",
                newName: "paymentprecedence",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "new_consumer_kyc_details",
                schema: "master",
                newName: "newconsumerkycdetails",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "new_consumer",
                schema: "master",
                newName: "newconsumer",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "network_hierarchy_nomenclature",
                schema: "master",
                newName: "networkhierarchynomenclature",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "network_admin_hierarchy",
                schema: "master",
                newName: "networkadminhierarchy",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "meter_import_dump",
                schema: "master",
                newName: "meterimportdump",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "meter_data_parser",
                schema: "job",
                newName: "meterdataparser",
                newSchema: "job");

            migrationBuilder.RenameTable(
                name: "holiday_calendar",
                schema: "master",
                newName: "holidaycalendar",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "hierarchy_nomenclature",
                schema: "master",
                newName: "hierarchynomenclature",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "finyear_setup",
                schema: "master",
                newName: "finyearsetup",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "financial_year_detail",
                schema: "master",
                newName: "financialyeardetail",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "financial_year",
                schema: "master",
                newName: "financialyear",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "error_log_infos",
                schema: "public",
                newName: "errorloginfos",
                newSchema: "public");

            migrationBuilder.RenameTable(
                name: "consumer_wise_meter",
                schema: "master",
                newName: "consumerwisemeter",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "consumer_tariff_category_supply_type",
                schema: "master",
                newName: "consumertariffcategorysupplytype",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "consumer_supply_info",
                schema: "master",
                newName: "consumersupplyinfo",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "consumer_meter_installation_info",
                schema: "master",
                newName: "consumermeterinstallationinfo",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "consumer_import_validation_info",
                schema: "master",
                newName: "consumerimportvalidationinfo",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "calendar_year_master",
                schema: "master",
                newName: "calendaryearmaster",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billing_group_mapping",
                schema: "master",
                newName: "billinggroupmapping",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billing_group",
                schema: "master",
                newName: "billinggroup",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billing_cycle",
                schema: "master",
                newName: "billingcycle",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "billing_class",
                schema: "master",
                newName: "billingclass",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "bill_validation_type_detail",
                schema: "master",
                newName: "billvalidationtypedetail",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "bill_validation_type",
                schema: "master",
                newName: "billvalidationtype",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "bill_validation_setup_detail",
                schema: "master",
                newName: "billvalidationsetupdetail",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "bill_validation_setup",
                schema: "master",
                newName: "billvalidationsetup",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "admin_hierarchy_contact",
                schema: "master",
                newName: "adminhierarchycontact",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "admin_hierarchy",
                schema: "master",
                newName: "adminhierarchy",
                newSchema: "master");

            migrationBuilder.RenameColumn(
                name: "utility_syscode",
                schema: "master",
                table: "utility",
                newName: "utilitysyscode");

            migrationBuilder.RenameColumn(
                name: "utility_short_desc",
                schema: "master",
                table: "utility",
                newName: "utilityshortdesc");

            migrationBuilder.RenameColumn(
                name: "utility_long_desc",
                schema: "master",
                table: "utility",
                newName: "utilitylongdesc");

            migrationBuilder.RenameColumn(
                name: "utility_altid",
                schema: "master",
                table: "utility",
                newName: "utilityaltid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "utility",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "utility",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "utility",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "utility",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "utility",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "utility",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "utility_id",
                schema: "master",
                table: "utility",
                newName: "utilityid");

            migrationBuilder.RenameColumn(
                name: "utility_id",
                schema: "master",
                table: "service",
                newName: "utilityid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "service",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "service",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_sys_code",
                schema: "master",
                table: "service",
                newName: "servicesyscode");

            migrationBuilder.RenameColumn(
                name: "service_short_desc",
                schema: "master",
                table: "service",
                newName: "serviceshortdesc");

            migrationBuilder.RenameColumn(
                name: "service_long_desc",
                schema: "master",
                table: "service",
                newName: "servicelongdesc");

            migrationBuilder.RenameColumn(
                name: "service_install_ation_date",
                schema: "master",
                table: "service",
                newName: "serviceinstallationdate");

            migrationBuilder.RenameColumn(
                name: "service_contact_person_phoneno",
                schema: "master",
                table: "service",
                newName: "servicecontactpersonphoneno");

            migrationBuilder.RenameColumn(
                name: "service_contact_person_email",
                schema: "master",
                table: "service",
                newName: "servicecontactpersonemail");

            migrationBuilder.RenameColumn(
                name: "service_contact_person",
                schema: "master",
                table: "service",
                newName: "servicecontactperson");

            migrationBuilder.RenameColumn(
                name: "service_altid",
                schema: "master",
                table: "service",
                newName: "servicealtid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "service",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "service",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "service",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "service",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "company_id",
                schema: "master",
                table: "service",
                newName: "companyid");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "service",
                newName: "serviceid");

            migrationBuilder.RenameIndex(
                name: "IX_service_utility_id",
                schema: "master",
                table: "service",
                newName: "IX_service_utilityid");

            migrationBuilder.RenameIndex(
                name: "IX_service_company_id",
                schema: "master",
                table: "service",
                newName: "IX_service_companyid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "section",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "section",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "sub_division_id",
                schema: "master",
                table: "section",
                newName: "subdivisionid");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "section",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "section_sys_code",
                schema: "master",
                table: "section",
                newName: "sectionsyscode");

            migrationBuilder.RenameColumn(
                name: "section_short_desc",
                schema: "master",
                table: "section",
                newName: "sectionshortdesc");

            migrationBuilder.RenameColumn(
                name: "section_long_desc",
                schema: "master",
                table: "section",
                newName: "sectionlongdesc");

            migrationBuilder.RenameColumn(
                name: "section_altid",
                schema: "master",
                table: "section",
                newName: "sectionaltid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "section",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "section",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "division_id",
                schema: "master",
                table: "section",
                newName: "divisionid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "section",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "section",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "section_id",
                schema: "master",
                table: "section",
                newName: "sectionid");

            migrationBuilder.RenameIndex(
                name: "IX_section_sub_division_id",
                schema: "master",
                table: "section",
                newName: "IX_section_subdivisionid");

            migrationBuilder.RenameIndex(
                name: "IX_section_division_id",
                schema: "master",
                table: "section",
                newName: "IX_section_divisionid");

            migrationBuilder.RenameColumn(
                name: "validation_value",
                schema: "master",
                table: "rateslabdetails",
                newName: "validationvalue");

            migrationBuilder.RenameColumn(
                name: "validation_rule",
                schema: "master",
                table: "rateslabdetails",
                newName: "validationrule");

            migrationBuilder.RenameColumn(
                name: "validation_applied",
                schema: "master",
                table: "rateslabdetails",
                newName: "validationapplied");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rateslabdetails",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "rateslabdetails",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "unit_type",
                schema: "master",
                table: "rateslabdetails",
                newName: "unittype");

            migrationBuilder.RenameColumn(
                name: "unit_price",
                schema: "master",
                table: "rateslabdetails",
                newName: "unitprice");

            migrationBuilder.RenameColumn(
                name: "unit_percentage",
                schema: "master",
                table: "rateslabdetails",
                newName: "unitpercentage");

            migrationBuilder.RenameColumn(
                name: "start_date",
                schema: "master",
                table: "rateslabdetails",
                newName: "startdate");

            migrationBuilder.RenameColumn(
                name: "rate_slab_id",
                schema: "master",
                table: "rateslabdetails",
                newName: "rateslabid");

            migrationBuilder.RenameColumn(
                name: "rate_slab_desc",
                schema: "master",
                table: "rateslabdetails",
                newName: "rateslabdesc");

            migrationBuilder.RenameColumn(
                name: "percent_component_id",
                schema: "master",
                table: "rateslabdetails",
                newName: "percentcomponentid");

            migrationBuilder.RenameColumn(
                name: "min_unit",
                schema: "master",
                table: "rateslabdetails",
                newName: "minunit");

            migrationBuilder.RenameColumn(
                name: "max_unit",
                schema: "master",
                table: "rateslabdetails",
                newName: "maxunit");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "rateslabdetails",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "rateslabdetails",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "end_date",
                schema: "master",
                table: "rateslabdetails",
                newName: "enddate");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "rateslabdetails",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "rateslabdetails",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "component_id",
                schema: "master",
                table: "rateslabdetails",
                newName: "componentid");

            migrationBuilder.RenameIndex(
                name: "IX_rateslabdetails_rate_slab_id",
                schema: "master",
                table: "rateslabdetails",
                newName: "IX_rateslabdetails_rateslabid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "person",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "person",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "town_village",
                schema: "master",
                table: "person",
                newName: "townvillage");

            migrationBuilder.RenameColumn(
                name: "postal_code",
                schema: "master",
                table: "person",
                newName: "postalcode");

            migrationBuilder.RenameColumn(
                name: "phone_no",
                schema: "master",
                table: "person",
                newName: "phoneno");

            migrationBuilder.RenameColumn(
                name: "mobile_no",
                schema: "master",
                table: "person",
                newName: "mobileno");

            migrationBuilder.RenameColumn(
                name: "last_name",
                schema: "master",
                table: "person",
                newName: "lastname");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "person",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "person",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "full_name",
                schema: "master",
                table: "person",
                newName: "fullname");

            migrationBuilder.RenameColumn(
                name: "full_address",
                schema: "master",
                table: "person",
                newName: "fulladdress");

            migrationBuilder.RenameColumn(
                name: "first_name",
                schema: "master",
                table: "person",
                newName: "firstname");

            migrationBuilder.RenameColumn(
                name: "email_id",
                schema: "master",
                table: "person",
                newName: "emailid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "person",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "person",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "alternate_mobile_no",
                schema: "master",
                table: "person",
                newName: "alternatemobileno");

            migrationBuilder.RenameColumn(
                name: "alternat_eemail_id",
                schema: "master",
                table: "person",
                newName: "alternateemailid");

            migrationBuilder.RenameColumn(
                name: "address_line2",
                schema: "master",
                table: "person",
                newName: "addressline2");

            migrationBuilder.RenameColumn(
                name: "address_line1",
                schema: "master",
                table: "person",
                newName: "addressline1");

            migrationBuilder.RenameColumn(
                name: "person_id",
                schema: "master",
                table: "person",
                newName: "personid");

            migrationBuilder.RenameColumn(
                name: "volume_val_unit",
                schema: "master",
                table: "meter",
                newName: "volumevalunit");

            migrationBuilder.RenameColumn(
                name: "volume_val",
                schema: "master",
                table: "meter",
                newName: "volumeval");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "meter",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "meter",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "meter",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "qt_valun_it",
                schema: "master",
                table: "meter",
                newName: "qtvalunit");

            migrationBuilder.RenameColumn(
                name: "qt_val",
                schema: "master",
                table: "meter",
                newName: "qtval");

            migrationBuilder.RenameColumn(
                name: "qmin_val_unit",
                schema: "master",
                table: "meter",
                newName: "qminvalunit");

            migrationBuilder.RenameColumn(
                name: "qmin_val",
                schema: "master",
                table: "meter",
                newName: "qminval");

            migrationBuilder.RenameColumn(
                name: "qmax_val_unit",
                schema: "master",
                table: "meter",
                newName: "qmaxvalunit");

            migrationBuilder.RenameColumn(
                name: "qmax_val",
                schema: "master",
                table: "meter",
                newName: "qmaxval");

            migrationBuilder.RenameColumn(
                name: "pmax_val_unit",
                schema: "master",
                table: "meter",
                newName: "pmaxvalunit");

            migrationBuilder.RenameColumn(
                name: "pmax_val",
                schema: "master",
                table: "meter",
                newName: "pmaxval");

            migrationBuilder.RenameColumn(
                name: "meter_type",
                schema: "master",
                table: "meter",
                newName: "metertype");

            migrationBuilder.RenameColumn(
                name: "meter_sys_code",
                schema: "master",
                table: "meter",
                newName: "metersyscode");

            migrationBuilder.RenameColumn(
                name: "meter_short_desc",
                schema: "master",
                table: "meter",
                newName: "metershortdesc");

            migrationBuilder.RenameColumn(
                name: "meter_serial_no",
                schema: "master",
                table: "meter",
                newName: "meterserialno");

            migrationBuilder.RenameColumn(
                name: "meter_manufacture_no",
                schema: "master",
                table: "meter",
                newName: "metermanufactureno");

            migrationBuilder.RenameColumn(
                name: "meter_manufacture_name",
                schema: "master",
                table: "meter",
                newName: "metermanufacturename");

            migrationBuilder.RenameColumn(
                name: "meter_long_desc",
                schema: "master",
                table: "meter",
                newName: "meterlongdesc");

            migrationBuilder.RenameColumn(
                name: "meter_installation_date",
                schema: "master",
                table: "meter",
                newName: "meterinstallationdate");

            migrationBuilder.RenameColumn(
                name: "meter_id",
                schema: "master",
                table: "meter",
                newName: "meterid");

            migrationBuilder.RenameColumn(
                name: "meter_alt_id",
                schema: "master",
                table: "meter",
                newName: "meteraltid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "meter",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "meter",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "initial_reading",
                schema: "master",
                table: "meter",
                newName: "initialreading");

            migrationBuilder.RenameColumn(
                name: "imax_val_unit",
                schema: "master",
                table: "meter",
                newName: "imaxvalunit");

            migrationBuilder.RenameColumn(
                name: "imax_val",
                schema: "master",
                table: "meter",
                newName: "imaxval");

            migrationBuilder.RenameColumn(
                name: "ib_valunit",
                schema: "master",
                table: "meter",
                newName: "ibvalunit");

            migrationBuilder.RenameColumn(
                name: "ib_val",
                schema: "master",
                table: "meter",
                newName: "ibval");

            migrationBuilder.RenameColumn(
                name: "display_digit",
                schema: "master",
                table: "meter",
                newName: "displaydigit");

            migrationBuilder.RenameColumn(
                name: "device_no",
                schema: "master",
                table: "meter",
                newName: "deviceno");

            migrationBuilder.RenameColumn(
                name: "current_rating",
                schema: "master",
                table: "meter",
                newName: "currentrating");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "meter",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "meter",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "communication_type",
                schema: "master",
                table: "meter",
                newName: "communicationtype");

            migrationBuilder.RenameColumn(
                name: "accuracy_class",
                schema: "master",
                table: "meter",
                newName: "accuracyclass");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "ledger",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "ledger",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "ledger",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "ledger_sys_code",
                schema: "master",
                table: "ledger",
                newName: "ledgersyscode");

            migrationBuilder.RenameColumn(
                name: "ledger_short_desc",
                schema: "master",
                table: "ledger",
                newName: "ledgershortdesc");

            migrationBuilder.RenameColumn(
                name: "ledger_parent_id",
                schema: "master",
                table: "ledger",
                newName: "ledgerparentid");

            migrationBuilder.RenameColumn(
                name: "ledger_long_desc",
                schema: "master",
                table: "ledger",
                newName: "ledgerlongdesc");

            migrationBuilder.RenameColumn(
                name: "ledger_alt_id",
                schema: "master",
                table: "ledger",
                newName: "ledgeraltid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "ledger",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "ledger",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "ledger",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "ledger",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "Is_general_ledger",
                schema: "master",
                table: "ledger",
                newName: "Isgeneralledger");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                schema: "master",
                table: "ledger",
                newName: "ledgerid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "language",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "language",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "language_code",
                schema: "master",
                table: "language",
                newName: "languagecode");

            migrationBuilder.RenameColumn(
                name: "languag_ename",
                schema: "master",
                table: "language",
                newName: "languagename");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "language",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "language",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "language",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "language",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "division",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "division",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "division",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "division",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "division",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "division_sys_code",
                schema: "master",
                table: "division",
                newName: "divisionsyscode");

            migrationBuilder.RenameColumn(
                name: "division_short_desc",
                schema: "master",
                table: "division",
                newName: "divisionshortdesc");

            migrationBuilder.RenameColumn(
                name: "division_long_desc",
                schema: "master",
                table: "division",
                newName: "divisionlongdesc");

            migrationBuilder.RenameColumn(
                name: "division_alt_id",
                schema: "master",
                table: "division",
                newName: "divisionaltid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "division",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "division",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "division_id",
                schema: "master",
                table: "division",
                newName: "divisionid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "currency",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "currency",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "sub_currency_unit",
                schema: "master",
                table: "currency",
                newName: "subcurrencyunit");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "currency",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "currency",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "currency_symbol",
                schema: "master",
                table: "currency",
                newName: "currencysymbol");

            migrationBuilder.RenameColumn(
                name: "currency_description",
                schema: "master",
                table: "currency",
                newName: "currencydescription");

            migrationBuilder.RenameColumn(
                name: "currency_country",
                schema: "master",
                table: "currency",
                newName: "currencycountry");

            migrationBuilder.RenameColumn(
                name: "currency_code",
                schema: "master",
                table: "currency",
                newName: "currencycode");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "currency",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "currency",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "currency_id",
                schema: "master",
                table: "currency",
                newName: "currencyid");

            migrationBuilder.RenameColumn(
                name: "walking_sequence",
                schema: "master",
                table: "consumer",
                newName: "walkingsequence");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "consumer",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "consumer",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "sub_division_id",
                schema: "master",
                table: "consumer",
                newName: "subdivisionid");

            migrationBuilder.RenameColumn(
                name: "state_id",
                schema: "master",
                table: "consumer",
                newName: "stateid");

            migrationBuilder.RenameColumn(
                name: "section_id",
                schema: "master",
                table: "consumer",
                newName: "sectionid");

            migrationBuilder.RenameColumn(
                name: "sanction_load",
                schema: "master",
                table: "consumer",
                newName: "sanctionload");

            migrationBuilder.RenameColumn(
                name: "prv_consumer_id",
                schema: "master",
                table: "consumer",
                newName: "prvconsumerid");

            migrationBuilder.RenameColumn(
                name: "pole_no",
                schema: "master",
                table: "consumer",
                newName: "poleno");

            migrationBuilder.RenameColumn(
                name: "phon_eno",
                schema: "master",
                table: "consumer",
                newName: "phoneno");

            migrationBuilder.RenameColumn(
                name: "person_id",
                schema: "master",
                table: "consumer",
                newName: "personid");

            migrationBuilder.RenameColumn(
                name: "organization_type",
                schema: "master",
                table: "consumer",
                newName: "organizationtype");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_id",
                schema: "master",
                table: "consumer",
                newName: "networkhierarchyid");

            migrationBuilder.RenameColumn(
                name: "meter_id",
                schema: "master",
                table: "consumer",
                newName: "meterid");

            migrationBuilder.RenameColumn(
                name: "mdm_consumer_id",
                schema: "master",
                table: "consumer",
                newName: "mdmconsumerid");

            migrationBuilder.RenameColumn(
                name: "legacy_consumer_code",
                schema: "master",
                table: "consumer",
                newName: "legacyconsumercode");

            migrationBuilder.RenameColumn(
                name: "last_name",
                schema: "master",
                table: "consumer",
                newName: "lastname");

            migrationBuilder.RenameColumn(
                name: "is_publish",
                schema: "master",
                table: "consumer",
                newName: "ispublish");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "consumer",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "consumer",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "initial_meter_units",
                schema: "master",
                table: "consumer",
                newName: "initialmeterunits");

            migrationBuilder.RenameColumn(
                name: "full_name",
                schema: "master",
                table: "consumer",
                newName: "fullname");

            migrationBuilder.RenameColumn(
                name: "first_name",
                schema: "master",
                table: "consumer",
                newName: "firstname");

            migrationBuilder.RenameColumn(
                name: "dt_no",
                schema: "master",
                table: "consumer",
                newName: "dtno");

            migrationBuilder.RenameColumn(
                name: "division_id",
                schema: "master",
                table: "consumer",
                newName: "divisionid");

            migrationBuilder.RenameColumn(
                name: "district_id",
                schema: "master",
                table: "consumer",
                newName: "districtid");

            migrationBuilder.RenameColumn(
                name: "credit_balence",
                schema: "master",
                table: "consumer",
                newName: "creditbalence");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "consumer",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "consumer",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_priority",
                schema: "master",
                table: "consumer",
                newName: "consumerpriority");

            migrationBuilder.RenameColumn(
                name: "consumer_alt_id",
                schema: "master",
                table: "consumer",
                newName: "consumeraltid");

            migrationBuilder.RenameColumn(
                name: "connection_type",
                schema: "master",
                table: "consumer",
                newName: "connectiontype");

            migrationBuilder.RenameColumn(
                name: "connection_load",
                schema: "master",
                table: "consumer",
                newName: "connectionload");

            migrationBuilder.RenameColumn(
                name: "billing_group_id",
                schema: "master",
                table: "consumer",
                newName: "billinggroupid");

            migrationBuilder.RenameColumn(
                name: "billing_cycle_id",
                schema: "master",
                table: "consumer",
                newName: "billingcycleid");

            migrationBuilder.RenameColumn(
                name: "bill_day",
                schema: "master",
                table: "consumer",
                newName: "billday");

            migrationBuilder.RenameColumn(
                name: "area_type_id",
                schema: "master",
                table: "consumer",
                newName: "areatypeid");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_id",
                schema: "master",
                table: "consumer",
                newName: "adminhierarchyid");

            migrationBuilder.RenameColumn(
                name: "account_no",
                schema: "master",
                table: "consumer",
                newName: "accountno");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "master",
                table: "consumer",
                newName: "consumerid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_person_id",
                schema: "master",
                table: "consumer",
                newName: "IX_consumer_personid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "company",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "company",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "min_payment_amount",
                schema: "master",
                table: "company",
                newName: "minpaymentamount");

            migrationBuilder.RenameColumn(
                name: "language_code",
                schema: "master",
                table: "company",
                newName: "languagecode");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "company",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_avg_bill",
                schema: "master",
                table: "company",
                newName: "isavgbill");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "company",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "currency_id",
                schema: "master",
                table: "company",
                newName: "currencyid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "company",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "company",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "company_website",
                schema: "master",
                table: "company",
                newName: "companywebsite");

            migrationBuilder.RenameColumn(
                name: "company_tan",
                schema: "master",
                table: "company",
                newName: "companytan");

            migrationBuilder.RenameColumn(
                name: "company_sys_code",
                schema: "master",
                table: "company",
                newName: "companysyscode");

            migrationBuilder.RenameColumn(
                name: "company_stateid",
                schema: "master",
                table: "company",
                newName: "companystateid");

            migrationBuilder.RenameColumn(
                name: "company_pincode",
                schema: "master",
                table: "company",
                newName: "companypincode");

            migrationBuilder.RenameColumn(
                name: "company_phoneno",
                schema: "master",
                table: "company",
                newName: "companyphoneno");

            migrationBuilder.RenameColumn(
                name: "company_name",
                schema: "master",
                table: "company",
                newName: "companyname");

            migrationBuilder.RenameColumn(
                name: "company_email",
                schema: "master",
                table: "company",
                newName: "companyemail");

            migrationBuilder.RenameColumn(
                name: "company_district_id",
                schema: "master",
                table: "company",
                newName: "companydistrictid");

            migrationBuilder.RenameColumn(
                name: "company_contact_person",
                schema: "master",
                table: "company",
                newName: "companycontactperson");

            migrationBuilder.RenameColumn(
                name: "company_city",
                schema: "master",
                table: "company",
                newName: "companycity");

            migrationBuilder.RenameColumn(
                name: "company_alt_id",
                schema: "master",
                table: "company",
                newName: "companyaltid");

            migrationBuilder.RenameColumn(
                name: "company_address2",
                schema: "master",
                table: "company",
                newName: "companyaddress2");

            migrationBuilder.RenameColumn(
                name: "company_address1",
                schema: "master",
                table: "company",
                newName: "companyaddress1");

            migrationBuilder.RenameColumn(
                name: "company_id",
                schema: "master",
                table: "company",
                newName: "companyid");

            migrationBuilder.RenameIndex(
                name: "IX_company_currency_id",
                schema: "master",
                table: "company",
                newName: "IX_company_currencyid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "unit_price",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "unitprice");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "component_id",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "componentid");

            migrationBuilder.RenameColumn(
                name: "Tod_meter_configid",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "Todmeterconfigid");

            migrationBuilder.RenameIndex(
                name: "IX_tod_meter_config_detail_Tod_meter_configid",
                schema: "master",
                table: "todmeterconfigdetail",
                newName: "IX_todmeterconfigdetail_Todmeterconfigid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "todmeterconfig",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "todmeterconfig",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tod_start_time",
                schema: "master",
                table: "todmeterconfig",
                newName: "todstarttime");

            migrationBuilder.RenameColumn(
                name: "tod_reading_mapping_id",
                schema: "master",
                table: "todmeterconfig",
                newName: "todreadingmappingid");

            migrationBuilder.RenameColumn(
                name: "tod_meter_config_syscode",
                schema: "master",
                table: "todmeterconfig",
                newName: "todmeterconfigsyscode");

            migrationBuilder.RenameColumn(
                name: "tod_meter_config_shortdesc",
                schema: "master",
                table: "todmeterconfig",
                newName: "todmeterconfigshortdesc");

            migrationBuilder.RenameColumn(
                name: "tod_meter_config_longdesc",
                schema: "master",
                table: "todmeterconfig",
                newName: "todmeterconfiglongdesc");

            migrationBuilder.RenameColumn(
                name: "tod_meter_config_altid",
                schema: "master",
                table: "todmeterconfig",
                newName: "todmeterconfigaltid");

            migrationBuilder.RenameColumn(
                name: "tod_end_time",
                schema: "master",
                table: "todmeterconfig",
                newName: "todendtime");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "todmeterconfig",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "todmeterconfig",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "todmeterconfig",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "todmeterconfig",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "todmeterconfig",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "tod_meter_config_id",
                schema: "master",
                table: "todmeterconfig",
                newName: "todmeterconfigid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "calculation_type",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "calculationtype");

            migrationBuilder.RenameColumn(
                name: "tariff_plan_wise_min_payamount_id",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "tariffplanwiseminpayamountid");

            migrationBuilder.RenameIndex(
                name: "IX_tariff_plan_wise_min_payamount_tariff_category_id",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                newName: "IX_tariffplanwiseminpayamount_tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_component_id",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "calculation_type",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "calculationtype");

            migrationBuilder.RenameColumn(
                name: "tariff_plan_component_wise_min_payamount_id",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "tariffplancomponentwiseminpayamountid");

            migrationBuilder.RenameIndex(
                name: "IX_tariff_plan_component_wise_min_payamount_tariff_component_id",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "IX_tariffplancomponentwiseminpayamount_tariffcomponentid");

            migrationBuilder.RenameIndex(
                name: "IX_tariff_plan_component_wise_min_payamount_tariff_category_id",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                newName: "IX_tariffplancomponentwiseminpayamount_tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_component_id",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "tariff_ararchival_altid",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "tariffararchivalaltid");

            migrationBuilder.RenameColumn(
                name: "rate_slabid",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "rateslabid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "tariff_component_category_rate_slab_id",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "tariffcomponentcategoryrateslabid");

            migrationBuilder.RenameIndex(
                name: "IX_tariff_component_category_rate_slab_tariff_component_id",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "IX_tariffcomponentcategoryrateslab_tariffcomponentid");

            migrationBuilder.RenameIndex(
                name: "IX_tariff_component_category_rate_slab_tariff_category_id",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "IX_tariffcomponentcategoryrateslab_tariffcategoryid");

            migrationBuilder.RenameIndex(
                name: "IX_tariff_component_category_rate_slab_rate_slabid",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                newName: "IX_tariffcomponentcategoryrateslab_rateslabid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariffcomponent",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "tariffcomponent",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_component_syscode",
                schema: "master",
                table: "tariffcomponent",
                newName: "tariffcomponentsyscode");

            migrationBuilder.RenameColumn(
                name: "tariff_component_short_desc",
                schema: "master",
                table: "tariffcomponent",
                newName: "tariffcomponentshortdesc");

            migrationBuilder.RenameColumn(
                name: "tariff_component_long_desc",
                schema: "master",
                table: "tariffcomponent",
                newName: "tariffcomponentlongdesc");

            migrationBuilder.RenameColumn(
                name: "tariff_component_altid",
                schema: "master",
                table: "tariffcomponent",
                newName: "tariffcomponentaltid");

            migrationBuilder.RenameColumn(
                name: "sub_ledger_id",
                schema: "master",
                table: "tariffcomponent",
                newName: "subledgerid");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "tariffcomponent",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                schema: "master",
                table: "tariffcomponent",
                newName: "ledgerid");

            migrationBuilder.RenameColumn(
                name: "is_tod_apply",
                schema: "master",
                table: "tariffcomponent",
                newName: "istodapply");

            migrationBuilder.RenameColumn(
                name: "is_reuired",
                schema: "master",
                table: "tariffcomponent",
                newName: "isreuired");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "tariffcomponent",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "tariffcomponent",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "tariffcomponent",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "tariffcomponent",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "tariff_component_id",
                schema: "master",
                table: "tariffcomponent",
                newName: "tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_component_id",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "tariff_category_component_desc",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "tariffcategorycomponentdesc");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_variable",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "isvariable");

            migrationBuilder.RenameColumn(
                name: "is_rebate_applicable",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "isrebateapplicable");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "createdby");

            migrationBuilder.RenameIndex(
                name: "IX_tariff_category_tariff_component_tariff_component_id",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                newName: "IX_tariffcategorytariffcomponent_tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariffcategory",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "tariffcategory",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_category_syscode",
                schema: "master",
                table: "tariffcategory",
                newName: "tariffcategorysyscode");

            migrationBuilder.RenameColumn(
                name: "tariff_category_short_desc",
                schema: "master",
                table: "tariffcategory",
                newName: "tariffcategoryshortdesc");

            migrationBuilder.RenameColumn(
                name: "tariff_category_long_desc",
                schema: "master",
                table: "tariffcategory",
                newName: "tariffcategorylongdesc");

            migrationBuilder.RenameColumn(
                name: "tariff_category_altid",
                schema: "master",
                table: "tariffcategory",
                newName: "tariffcategoryaltid");

            migrationBuilder.RenameColumn(
                name: "supply_type_id",
                schema: "master",
                table: "tariffcategory",
                newName: "supplytypeid");

            migrationBuilder.RenameColumn(
                name: "start_date",
                schema: "master",
                table: "tariffcategory",
                newName: "startdate");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "tariffcategory",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "prepaid_postpaid_type",
                schema: "master",
                table: "tariffcategory",
                newName: "prepaidpostpaidtype");

            migrationBuilder.RenameColumn(
                name: "power_factor",
                schema: "master",
                table: "tariffcategory",
                newName: "powerfactor");

            migrationBuilder.RenameColumn(
                name: "no_ofdays",
                schema: "master",
                table: "tariffcategory",
                newName: "noofdays");

            migrationBuilder.RenameColumn(
                name: "load_type",
                schema: "master",
                table: "tariffcategory",
                newName: "loadtype");

            migrationBuilder.RenameColumn(
                name: "load_factor_percentage",
                schema: "master",
                table: "tariffcategory",
                newName: "loadfactorpercentage");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                schema: "master",
                table: "tariffcategory",
                newName: "ledgerid");

            migrationBuilder.RenameColumn(
                name: "is_slab",
                schema: "master",
                table: "tariffcategory",
                newName: "isslab");

            migrationBuilder.RenameColumn(
                name: "is_pfrule_applied",
                schema: "master",
                table: "tariffcategory",
                newName: "ispfruleapplied");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "tariffcategory",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "tariffcategory",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "end_date",
                schema: "master",
                table: "tariffcategory",
                newName: "enddate");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "tariffcategory",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "tariffcategory",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "tariffcategory",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariffarchival",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "tariffarchival",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_ararchival_altid",
                schema: "master",
                table: "tariffarchival",
                newName: "tariffararchivalaltid");

            migrationBuilder.RenameColumn(
                name: "start_date",
                schema: "master",
                table: "tariffarchival",
                newName: "startdate");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "tariffarchival",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "tariffarchival",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "tariffarchival",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "end_date",
                schema: "master",
                table: "tariffarchival",
                newName: "enddate");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "tariffarchival",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "tariffarchival",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "tariff_archival_id",
                schema: "master",
                table: "tariffarchival",
                newName: "tariffarchivalid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "supplytype",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "supplytype",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "supply_type_syscode",
                schema: "master",
                table: "supplytype",
                newName: "supplytypesyscode");

            migrationBuilder.RenameColumn(
                name: "supply_type_short_desc",
                schema: "master",
                table: "supplytype",
                newName: "supplytypeshortdesc");

            migrationBuilder.RenameColumn(
                name: "supply_type_long_desc",
                schema: "master",
                table: "supplytype",
                newName: "supplytypelongdesc");

            migrationBuilder.RenameColumn(
                name: "supply_type_altid",
                schema: "master",
                table: "supplytype",
                newName: "supplytypealtid");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "supplytype",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "supplytype",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "supplytype",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "supplytype",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "supplytype",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "supply_type_id",
                schema: "master",
                table: "supplytype",
                newName: "supplytypeid");

            migrationBuilder.RenameIndex(
                name: "IX_supply_type_service_id",
                schema: "master",
                table: "supplytype",
                newName: "IX_supplytype_serviceid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "subdivision",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "subdivision",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "sub_division_syscode",
                schema: "master",
                table: "subdivision",
                newName: "subdivisionsyscode");

            migrationBuilder.RenameColumn(
                name: "sub_division_short_desc",
                schema: "master",
                table: "subdivision",
                newName: "subdivisionshortdesc");

            migrationBuilder.RenameColumn(
                name: "sub_division_long_desc",
                schema: "master",
                table: "subdivision",
                newName: "subdivisionlongdesc");

            migrationBuilder.RenameColumn(
                name: "sub_division_altid",
                schema: "master",
                table: "subdivision",
                newName: "subdivisionaltid");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "subdivision",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "subdivision",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "subdivision",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "division_id",
                schema: "master",
                table: "subdivision",
                newName: "divisionid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "subdivision",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "subdivision",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "sub_division_id",
                schema: "master",
                table: "subdivision",
                newName: "subdivisionid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "rebate_start_monthid",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "rebatestartmonthid");

            migrationBuilder.RenameColumn(
                name: "rebate_id",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "rebateid");

            migrationBuilder.RenameColumn(
                name: "rebate_end_monthid",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "rebateendmonthid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "rebate_tariff_plan_mapping_id",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "rebatetariffplanmappingid");

            migrationBuilder.RenameIndex(
                name: "IX_rebate_tariff_plan_mapping_tariff_category_id",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "IX_rebatetariffplanmapping_tariffcategoryid");

            migrationBuilder.RenameIndex(
                name: "IX_rebate_tariff_plan_mapping_rebate_start_monthid",
                schema: "master",
                table: "rebatetariffplanmapping",
                newName: "IX_rebatetariffplanmapping_rebatestartmonthid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_component_id",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "rebate_start_monthid",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "rebatestartmonthid");

            migrationBuilder.RenameColumn(
                name: "rebate_id",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "rebateid");

            migrationBuilder.RenameColumn(
                name: "rebate_end_monthid",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "rebateendmonthid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "rebate_tariff_mapping_id",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "rebatetariffmappingid");

            migrationBuilder.RenameIndex(
                name: "IX_rebate_tariff_mapping_tariff_component_id",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "IX_rebatetariffmapping_tariffcomponentid");

            migrationBuilder.RenameIndex(
                name: "IX_rebate_tariff_mapping_tariff_category_id",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "IX_rebatetariffmapping_tariffcategoryid");

            migrationBuilder.RenameIndex(
                name: "IX_rebate_tariff_mapping_rebate_start_monthid",
                schema: "master",
                table: "rebatetariffmapping",
                newName: "IX_rebatetariffmapping_rebatestartmonthid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebateslab",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "rebateslab",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "slab_value",
                schema: "master",
                table: "rebateslab",
                newName: "slabvalue");

            migrationBuilder.RenameColumn(
                name: "slab_upto",
                schema: "master",
                table: "rebateslab",
                newName: "slabupto");

            migrationBuilder.RenameColumn(
                name: "slab_name",
                schema: "master",
                table: "rebateslab",
                newName: "slabname");

            migrationBuilder.RenameColumn(
                name: "slab_from",
                schema: "master",
                table: "rebateslab",
                newName: "slabfrom");

            migrationBuilder.RenameColumn(
                name: "slab_code",
                schema: "master",
                table: "rebateslab",
                newName: "slabcode");

            migrationBuilder.RenameColumn(
                name: "slab_calculation_type",
                schema: "master",
                table: "rebateslab",
                newName: "slabcalculationtype");

            migrationBuilder.RenameColumn(
                name: "rebate_id",
                schema: "master",
                table: "rebateslab",
                newName: "rebateid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "rebateslab",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "rebateslab",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "rebateslab",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "rebateslab",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "rebate_slab_id",
                schema: "master",
                table: "rebateslab",
                newName: "rebateslabid");

            migrationBuilder.RenameIndex(
                name: "IX_rebate_slab_rebate_id",
                schema: "master",
                table: "rebateslab",
                newName: "IX_rebateslab_rebateid");

            migrationBuilder.RenameColumn(
                name: "utility_id",
                schema: "master",
                table: "rebatemaster",
                newName: "utilityid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebatemaster",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "rebatemaster",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "rebatemaster",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "rebate_value_type",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatevaluetype");

            migrationBuilder.RenameColumn(
                name: "rebate_value",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatevalue");

            migrationBuilder.RenameColumn(
                name: "rebate_type",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatetype");

            migrationBuilder.RenameColumn(
                name: "rebate_master_syscode",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatemastersyscode");

            migrationBuilder.RenameColumn(
                name: "rebate_master_shortdesc",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatemastershortdesc");

            migrationBuilder.RenameColumn(
                name: "rebate_master_longdesc",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatemasterlongdesc");

            migrationBuilder.RenameColumn(
                name: "rebate_master_altid",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatemasteraltid");

            migrationBuilder.RenameColumn(
                name: "rebate_condition_value",
                schema: "master",
                table: "rebatemaster",
                newName: "rebateconditionvalue");

            migrationBuilder.RenameColumn(
                name: "rebate_calculation_type",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatecalculationtype");

            migrationBuilder.RenameColumn(
                name: "rebate_based_on",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatebasedon");

            migrationBuilder.RenameColumn(
                name: "payment_method_type",
                schema: "master",
                table: "rebatemaster",
                newName: "paymentmethodtype");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "rebatemaster",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "rebatemaster",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "rebatemaster",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "rebatemaster",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "rebate_master_id",
                schema: "master",
                table: "rebatemaster",
                newName: "rebatemasterid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "rebate_startmonth_id",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "rebatestartmonthid");

            migrationBuilder.RenameColumn(
                name: "rebate_id",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "rebateid");

            migrationBuilder.RenameColumn(
                name: "rebate_endmonth_id",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "rebateendmonthid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "rebate_consumer_mapping_id",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "rebateconsumermappingid");

            migrationBuilder.RenameIndex(
                name: "IX_rebate_consumer_mapping_rebate_startmonth_id",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "IX_rebateconsumermapping_rebatestartmonthid");

            migrationBuilder.RenameIndex(
                name: "IX_rebate_consumer_mapping_rebate_id",
                schema: "master",
                table: "rebateconsumermapping",
                newName: "IX_rebateconsumermapping_rebateid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rateslab",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "rateslab",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "uom_id",
                schema: "master",
                table: "rateslab",
                newName: "uomid");

            migrationBuilder.RenameColumn(
                name: "start_date",
                schema: "master",
                table: "rateslab",
                newName: "startdate");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "rateslab",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "rate_slab_type_periodid",
                schema: "master",
                table: "rateslab",
                newName: "rateslabtypeperiodid");

            migrationBuilder.RenameColumn(
                name: "rate_slab_type",
                schema: "master",
                table: "rateslab",
                newName: "rateslabtype");

            migrationBuilder.RenameColumn(
                name: "rate_slab_sys_code",
                schema: "master",
                table: "rateslab",
                newName: "rateslabsyscode");

            migrationBuilder.RenameColumn(
                name: "rate_slab_short_desc",
                schema: "master",
                table: "rateslab",
                newName: "rateslabshortdesc");

            migrationBuilder.RenameColumn(
                name: "rate_slab_long_desc",
                schema: "master",
                table: "rateslab",
                newName: "rateslablongdesc");

            migrationBuilder.RenameColumn(
                name: "rate_slab_altid",
                schema: "master",
                table: "rateslab",
                newName: "rateslabaltid");

            migrationBuilder.RenameColumn(
                name: "is_tod_apply",
                schema: "master",
                table: "rateslab",
                newName: "istodapply");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "rateslab",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "rateslab",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "end_date",
                schema: "master",
                table: "rateslab",
                newName: "enddate");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "rateslab",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "rateslab",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "rate_slab_id",
                schema: "master",
                table: "rateslab",
                newName: "rateslabid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "processingcycle",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "processingcycle",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "processingcycle",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "reading_date_offset",
                schema: "master",
                table: "processingcycle",
                newName: "readingdateoffset");

            migrationBuilder.RenameColumn(
                name: "reading_cutoff_date_offset",
                schema: "master",
                table: "processingcycle",
                newName: "readingcutoffdateoffset");

            migrationBuilder.RenameColumn(
                name: "processing_cycle_sys_code",
                schema: "master",
                table: "processingcycle",
                newName: "processingcyclesyscode");

            migrationBuilder.RenameColumn(
                name: "processing_cycle_short_desc",
                schema: "master",
                table: "processingcycle",
                newName: "processingcycleshortdesc");

            migrationBuilder.RenameColumn(
                name: "processing_cycle_long_desc",
                schema: "master",
                table: "processingcycle",
                newName: "processingcyclelongdesc");

            migrationBuilder.RenameColumn(
                name: "processing_cycle_id",
                schema: "master",
                table: "processingcycle",
                newName: "processingcycleid");

            migrationBuilder.RenameColumn(
                name: "processing_cycle_date_cutoff",
                schema: "master",
                table: "processingcycle",
                newName: "processingcycledatecutoff");

            migrationBuilder.RenameColumn(
                name: "processing_cycle_date",
                schema: "master",
                table: "processingcycle",
                newName: "processingcycledate");

            migrationBuilder.RenameColumn(
                name: "processing_cycle_altid",
                schema: "master",
                table: "processingcycle",
                newName: "processingcyclealtid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "processingcycle",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "processingcycle",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "processingcycle",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "processingcycle",
                newName: "createdby");

            migrationBuilder.RenameIndex(
                name: "IX_processing_cycle_service_id",
                schema: "master",
                table: "processingcycle",
                newName: "IX_processingcycle_serviceid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "processtype",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "processtype",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "process_description",
                schema: "master",
                table: "processtype",
                newName: "processdescription");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "processtype",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "processtype",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "processtype",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "processtype",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "api_type",
                schema: "master",
                table: "processtype",
                newName: "apitype");

            migrationBuilder.RenameColumn(
                name: "api_parameters",
                schema: "master",
                table: "processtype",
                newName: "apiparameters");

            migrationBuilder.RenameColumn(
                name: "api_name",
                schema: "master",
                table: "processtype",
                newName: "apiname");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "processcreationdetails",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "processcreationdetails",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "start_time",
                schema: "master",
                table: "processcreationdetails",
                newName: "starttime");

            migrationBuilder.RenameColumn(
                name: "start_date",
                schema: "master",
                table: "processcreationdetails",
                newName: "startdate");

            migrationBuilder.RenameColumn(
                name: "process_detail_name",
                schema: "master",
                table: "processcreationdetails",
                newName: "processdetailname");

            migrationBuilder.RenameColumn(
                name: "process_creation_id",
                schema: "master",
                table: "processcreationdetails",
                newName: "processcreationid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "processcreationdetails",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "processcreationdetails",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "master",
                table: "processcreationdetails",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "processcreationdetails",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "processcreationdetails",
                newName: "createdby");

            migrationBuilder.RenameIndex(
                name: "IX_process_creation_details_process_creation_id",
                schema: "master",
                table: "processcreationdetails",
                newName: "IX_processcreationdetails_processcreationid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "processcreation",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "processcreation",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "start_time",
                schema: "master",
                table: "processcreation",
                newName: "starttime");

            migrationBuilder.RenameColumn(
                name: "start_day_offfset",
                schema: "master",
                table: "processcreation",
                newName: "startdayofffset");

            migrationBuilder.RenameColumn(
                name: "start_day_of_month",
                schema: "master",
                table: "processcreation",
                newName: "startdayofmonth");

            migrationBuilder.RenameColumn(
                name: "start_day",
                schema: "master",
                table: "processcreation",
                newName: "startday");

            migrationBuilder.RenameColumn(
                name: "run_till_end_offset",
                schema: "master",
                table: "processcreation",
                newName: "runtillendoffset");

            migrationBuilder.RenameColumn(
                name: "process_type_id",
                schema: "master",
                table: "processcreation",
                newName: "processtypeid");

            migrationBuilder.RenameColumn(
                name: "process_name",
                schema: "master",
                table: "processcreation",
                newName: "processname");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "processcreation",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_automated",
                schema: "master",
                table: "processcreation",
                newName: "isautomated");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "processcreation",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "master",
                table: "processcreation",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "master",
                table: "processcreation",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "endday_offset",
                schema: "master",
                table: "processcreation",
                newName: "enddayoffset");

            migrationBuilder.RenameColumn(
                name: "cutoff_day",
                schema: "master",
                table: "processcreation",
                newName: "cutoffday");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "processcreation",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "processcreation",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "bill_groupid",
                schema: "master",
                table: "processcreation",
                newName: "billgroupid");

            migrationBuilder.RenameIndex(
                name: "IX_process_creation_process_type_id",
                schema: "master",
                table: "processcreation",
                newName: "IX_processcreation_processtypeid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "pfrule",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "pfrule",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "pfrule",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "pf_rule_sys_code",
                schema: "master",
                table: "pfrule",
                newName: "pfrulesyscode");

            migrationBuilder.RenameColumn(
                name: "pf_rule_short_desc",
                schema: "master",
                table: "pfrule",
                newName: "pfruleshortdesc");

            migrationBuilder.RenameColumn(
                name: "pf_rule_min_val",
                schema: "master",
                table: "pfrule",
                newName: "pfruleminval");

            migrationBuilder.RenameColumn(
                name: "pf_rule_max_val",
                schema: "master",
                table: "pfrule",
                newName: "pfrulemaxval");

            migrationBuilder.RenameColumn(
                name: "pf_rule_longdesc",
                schema: "master",
                table: "pfrule",
                newName: "pfrulelongdesc");

            migrationBuilder.RenameColumn(
                name: "pf_rule_flat_price",
                schema: "master",
                table: "pfrule",
                newName: "pfruleflatprice");

            migrationBuilder.RenameColumn(
                name: "pf_rule_alt_id",
                schema: "master",
                table: "pfrule",
                newName: "pfrulealtid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "pfrule",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "pfrule",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "pfrule",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "pfrule",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "pf_rule_id",
                schema: "master",
                table: "pfrule",
                newName: "pfruleid");

            migrationBuilder.RenameIndex(
                name: "IX_pf_rule_tariff_category_id",
                schema: "master",
                table: "pfrule",
                newName: "IX_pfrule_tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "paymentprecedence",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "paymentprecedence",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_component_id",
                schema: "master",
                table: "paymentprecedence",
                newName: "tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "paymentprecedence",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "precedence_no",
                schema: "master",
                table: "paymentprecedence",
                newName: "precedenceno");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "paymentprecedence",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "paymentprecedence",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "paymentprecedence",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "paymentprecedence",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "payment_precedence_id",
                schema: "master",
                table: "paymentprecedence",
                newName: "paymentprecedenceid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_precedence_tariff_component_id",
                schema: "master",
                table: "paymentprecedence",
                newName: "IX_paymentprecedence_tariffcomponentid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_precedence_tariff_category_id",
                schema: "master",
                table: "paymentprecedence",
                newName: "IX_paymentprecedence_tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_site_town_altid",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumersitetownaltid");

            migrationBuilder.RenameColumn(
                name: "consumer_site_state_altid",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumersitestatealtid");

            migrationBuilder.RenameColumn(
                name: "consumer_site_pincode",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumersitepincode");

            migrationBuilder.RenameColumn(
                name: "consumer_site_panchayat_altid",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumersitepanchayataltid");

            migrationBuilder.RenameColumn(
                name: "consumer_site_district_altid",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumersitedistrictaltid");

            migrationBuilder.RenameColumn(
                name: "consumer_site_address3",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumersiteaddress3");

            migrationBuilder.RenameColumn(
                name: "consumer_site_address2",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumersiteaddress2");

            migrationBuilder.RenameColumn(
                name: "consumer_site_address1",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumersiteaddress1");

            migrationBuilder.RenameColumn(
                name: "consumer_pan",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerpan");

            migrationBuilder.RenameColumn(
                name: "consumer_occupation",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumeroccupation");

            migrationBuilder.RenameColumn(
                name: "consumer_location_type_altid",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerlocationtypealtid");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "consumer_date_of_birth",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerdateofbirth");

            migrationBuilder.RenameColumn(
                name: "consumer_bill_town_altid",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerbilltownaltid");

            migrationBuilder.RenameColumn(
                name: "consumer_bill_state_altid",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerbillstatealtid");

            migrationBuilder.RenameColumn(
                name: "consumer_bill_pincode",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerbillpincode");

            migrationBuilder.RenameColumn(
                name: "consumer_bill_panchayat_altid",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerbillpanchayataltid");

            migrationBuilder.RenameColumn(
                name: "consumer_bill_district_altid",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerbilldistrictaltid");

            migrationBuilder.RenameColumn(
                name: "consumer_bill_address3",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerbilladdress3");

            migrationBuilder.RenameColumn(
                name: "consumer_bill_address2",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerbilladdress2");

            migrationBuilder.RenameColumn(
                name: "consumer_bill_address1",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerbilladdress1");

            migrationBuilder.RenameColumn(
                name: "consumer_kyc_details_id",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "consumerkycdetailsid");

            migrationBuilder.RenameIndex(
                name: "IX_new_consumer_kyc_details_consumer_id",
                schema: "master",
                table: "newconsumerkycdetails",
                newName: "IX_newconsumerkycdetails_consumerid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "newconsumer",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "newconsumer",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "newconsumer",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "newconsumer",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "newconsumer",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "newconsumer",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "newconsumer",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_salutation_id",
                schema: "master",
                table: "newconsumer",
                newName: "consumersalutationid");

            migrationBuilder.RenameColumn(
                name: "consumer_no",
                schema: "master",
                table: "newconsumer",
                newName: "consumerno");

            migrationBuilder.RenameColumn(
                name: "consumer_mobile",
                schema: "master",
                table: "newconsumer",
                newName: "consumermobile");

            migrationBuilder.RenameColumn(
                name: "consumer_middle_name",
                schema: "master",
                table: "newconsumer",
                newName: "consumermiddlename");

            migrationBuilder.RenameColumn(
                name: "consumer_long",
                schema: "master",
                table: "newconsumer",
                newName: "consumerlong");

            migrationBuilder.RenameColumn(
                name: "consumer_lat",
                schema: "master",
                table: "newconsumer",
                newName: "consumerlat");

            migrationBuilder.RenameColumn(
                name: "consumer_last_name",
                schema: "master",
                table: "newconsumer",
                newName: "consumerlastname");

            migrationBuilder.RenameColumn(
                name: "consumer_land_line",
                schema: "master",
                table: "newconsumer",
                newName: "consumerlandline");

            migrationBuilder.RenameColumn(
                name: "consumer_guardian_name",
                schema: "master",
                table: "newconsumer",
                newName: "consumerguardianname");

            migrationBuilder.RenameColumn(
                name: "consumer_full_name",
                schema: "master",
                table: "newconsumer",
                newName: "consumerfullname");

            migrationBuilder.RenameColumn(
                name: "consumer_first_name",
                schema: "master",
                table: "newconsumer",
                newName: "consumerfirstname");

            migrationBuilder.RenameColumn(
                name: "consumer_email",
                schema: "master",
                table: "newconsumer",
                newName: "consumeremail");

            migrationBuilder.RenameColumn(
                name: "consumer_alt_id",
                schema: "master",
                table: "newconsumer",
                newName: "consumeraltid");

            migrationBuilder.RenameColumn(
                name: "consumer_account_no",
                schema: "master",
                table: "newconsumer",
                newName: "consumeraccountno");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_id",
                schema: "master",
                table: "newconsumer",
                newName: "adminhierarchyid");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "master",
                table: "newconsumer",
                newName: "consumerid");

            migrationBuilder.RenameIndex(
                name: "IX_new_consumer_service_id",
                schema: "master",
                table: "newconsumer",
                newName: "IX_newconsumer_serviceid");

            migrationBuilder.RenameIndex(
                name: "IX_new_consumer_admin_hierarchy_id",
                schema: "master",
                table: "newconsumer",
                newName: "IX_newconsumer_adminhierarchyid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_type",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "networkhierarchytype");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_sys_code",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "networkhierarchysyscode");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_short_desc",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "networkhierarchyshortdesc");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_parent_id",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "networkhierarchyparentid");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_lookup_id",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "networkhierarchylookupid");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_long_desc",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "networkhierarchylongdesc");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_alt_id",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "networkhierarchyaltid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_id",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "networkhierarchyid");

            migrationBuilder.RenameIndex(
                name: "IX_network_hierarchy_nomenclature_service_id",
                schema: "master",
                table: "networkhierarchynomenclature",
                newName: "IX_networkhierarchynomenclature_serviceid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "network_hierarchy_id",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "networkhierarchyid");

            migrationBuilder.RenameColumn(
                name: "network_admin_hierarchy_sys_code",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "networkadminhierarchysyscode");

            migrationBuilder.RenameColumn(
                name: "network_admin_hierarchy_short_desc",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "networkadminhierarchyshortdesc");

            migrationBuilder.RenameColumn(
                name: "network_admin_hierarchy_remark",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "networkadminhierarchyremark");

            migrationBuilder.RenameColumn(
                name: "network_admin_hierarchy_parent_id",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "networkadminhierarchyparentid");

            migrationBuilder.RenameColumn(
                name: "network_admin_hierarchy_order_no",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "networkadminhierarchyorderno");

            migrationBuilder.RenameColumn(
                name: "network_admin_hierarchy_long_desc",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "networkadminhierarchylongdesc");

            migrationBuilder.RenameColumn(
                name: "network_admin_hierarchy_alt_id",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "networkadminhierarchyaltid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "network_admin_hierarchy_id",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "networkadminhierarchyid");

            migrationBuilder.RenameIndex(
                name: "IX_network_admin_hierarchy_service_id",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "IX_networkadminhierarchy_serviceid");

            migrationBuilder.RenameIndex(
                name: "IX_network_admin_hierarchy_network_hierarchy_id",
                schema: "master",
                table: "networkadminhierarchy",
                newName: "IX_networkadminhierarchy_networkhierarchyid");

            migrationBuilder.RenameColumn(
                name: "validation_message",
                schema: "master",
                table: "meterimportdump",
                newName: "validationmessage");

            migrationBuilder.RenameColumn(
                name: "utility_type",
                schema: "master",
                table: "meterimportdump",
                newName: "utilitytype");

            migrationBuilder.RenameColumn(
                name: "make_of_meter",
                schema: "master",
                table: "meterimportdump",
                newName: "makeofmeter");

            migrationBuilder.RenameColumn(
                name: "is_validate",
                schema: "master",
                table: "meterimportdump",
                newName: "isvalidate");

            migrationBuilder.RenameColumn(
                name: "is_process",
                schema: "master",
                table: "meterimportdump",
                newName: "isprocess");

            migrationBuilder.RenameColumn(
                name: "is_approve",
                schema: "master",
                table: "meterimportdump",
                newName: "isapprove");

            migrationBuilder.RenameColumn(
                name: "initial_reading",
                schema: "master",
                table: "meterimportdump",
                newName: "initialreading");

            migrationBuilder.RenameColumn(
                name: "display_digit",
                schema: "master",
                table: "meterimportdump",
                newName: "displaydigit");

            migrationBuilder.RenameColumn(
                name: "current_rating",
                schema: "master",
                table: "meterimportdump",
                newName: "currentrating");

            migrationBuilder.RenameColumn(
                name: "communication_type",
                schema: "master",
                table: "meterimportdump",
                newName: "communicationtype");

            migrationBuilder.RenameColumn(
                name: "accuracy_class",
                schema: "master",
                table: "meterimportdump",
                newName: "accuracyclass");

            migrationBuilder.RenameColumn(
                name: "utility_type",
                schema: "job",
                table: "meterdataparser",
                newName: "utilitytype");

            migrationBuilder.RenameColumn(
                name: "uploaded_at",
                schema: "job",
                table: "meterdataparser",
                newName: "uploadedat");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "job",
                table: "meterdataparser",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "job",
                table: "meterdataparser",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "total_record",
                schema: "job",
                table: "meterdataparser",
                newName: "totalrecord");

            migrationBuilder.RenameColumn(
                name: "total_inserted",
                schema: "job",
                table: "meterdataparser",
                newName: "totalinserted");

            migrationBuilder.RenameColumn(
                name: "parse_status",
                schema: "job",
                table: "meterdataparser",
                newName: "parsestatus");

            migrationBuilder.RenameColumn(
                name: "original_filename",
                schema: "job",
                table: "meterdataparser",
                newName: "originalfilename");

            migrationBuilder.RenameColumn(
                name: "meter_phase_type",
                schema: "job",
                table: "meterdataparser",
                newName: "meterphasetype");

            migrationBuilder.RenameColumn(
                name: "json_data_string",
                schema: "job",
                table: "meterdataparser",
                newName: "jsondatastring");

            migrationBuilder.RenameColumn(
                name: "is_picked",
                schema: "job",
                table: "meterdataparser",
                newName: "ispicked");

            migrationBuilder.RenameColumn(
                name: "is_parsed",
                schema: "job",
                table: "meterdataparser",
                newName: "isparsed");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "job",
                table: "meterdataparser",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "job",
                table: "meterdataparser",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "file_size",
                schema: "job",
                table: "meterdataparser",
                newName: "filesize");

            migrationBuilder.RenameColumn(
                name: "file_path",
                schema: "job",
                table: "meterdataparser",
                newName: "filepath");

            migrationBuilder.RenameColumn(
                name: "file_name",
                schema: "job",
                table: "meterdataparser",
                newName: "filename");

            migrationBuilder.RenameColumn(
                name: "fail_eddata_string",
                schema: "job",
                table: "meterdataparser",
                newName: "faileddatastring");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "job",
                table: "meterdataparser",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "job",
                table: "meterdataparser",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "parser_id",
                schema: "job",
                table: "meterdataparser",
                newName: "parserid");

            migrationBuilder.RenameColumn(
                name: "parser_alt_id",
                schema: "job",
                table: "meterdataparser",
                newName: "parseraltid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "holidaycalendar",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "holidaycalendar",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "holidaycalendar",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "holidaycalendar",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "holidaycalendar",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "holiday_calendar_year",
                schema: "master",
                table: "holidaycalendar",
                newName: "holidaycalendaryear");

            migrationBuilder.RenameColumn(
                name: "holiday_calendar_type",
                schema: "master",
                table: "holidaycalendar",
                newName: "holidaycalendartype");

            migrationBuilder.RenameColumn(
                name: "holiday_calendar_sys_code",
                schema: "master",
                table: "holidaycalendar",
                newName: "holidaycalendarsyscode");

            migrationBuilder.RenameColumn(
                name: "holiday_calendar_short_desc",
                schema: "master",
                table: "holidaycalendar",
                newName: "holidaycalendarshortdesc");

            migrationBuilder.RenameColumn(
                name: "holiday_calendar_month",
                schema: "master",
                table: "holidaycalendar",
                newName: "holidaycalendarmonth");

            migrationBuilder.RenameColumn(
                name: "holiday_calendar_long_desc",
                schema: "master",
                table: "holidaycalendar",
                newName: "holidaycalendarlongdesc");

            migrationBuilder.RenameColumn(
                name: "holiday_calendar_date",
                schema: "master",
                table: "holidaycalendar",
                newName: "holidaycalendardate");

            migrationBuilder.RenameColumn(
                name: "holiday_calendar_alt_id",
                schema: "master",
                table: "holidaycalendar",
                newName: "holidaycalendaraltid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "holidaycalendar",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "holidaycalendar",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "holiday_calendar_id",
                schema: "master",
                table: "holidaycalendar",
                newName: "holidaycalendarid");

            migrationBuilder.RenameIndex(
                name: "IX_holiday_calendar_service_id",
                schema: "master",
                table: "holidaycalendar",
                newName: "IX_holidaycalendar_serviceid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "hierarchy_nomenclature_type",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "hierarchynomenclaturetype");

            migrationBuilder.RenameColumn(
                name: "hierarchy_nomenclature_sys_code",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "hierarchynomenclaturesyscode");

            migrationBuilder.RenameColumn(
                name: "hierarchy_nomenclature_short_desc",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "hierarchynomenclatureshortdesc");

            migrationBuilder.RenameColumn(
                name: "hierarchy_nomenclature_parent_id",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "hierarchynomenclatureparentid");

            migrationBuilder.RenameColumn(
                name: "hierarchy_nomenclature_lookup_id",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "hierarchynomenclaturelookupid");

            migrationBuilder.RenameColumn(
                name: "hierarchy_nomenclature_long_desc",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "hierarchynomenclaturelongdesc");

            migrationBuilder.RenameColumn(
                name: "hierarchy_nomenclature_alt_id",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "hierarchynomenclaturealtid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "hierarchy_nomenclature_id",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "hierarchynomenclatureid");

            migrationBuilder.RenameIndex(
                name: "IX_hierarchy_nomenclature_service_id",
                schema: "master",
                table: "hierarchynomenclature",
                newName: "IX_hierarchynomenclature_serviceid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "finyearsetup",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "finyearsetup",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "start_month",
                schema: "master",
                table: "finyearsetup",
                newName: "startmonth");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "finyearsetup",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "finyearsetup",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "finyearsetup",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "end_month",
                schema: "master",
                table: "finyearsetup",
                newName: "endmonth");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "finyearsetup",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "finyearsetup",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "company_id",
                schema: "master",
                table: "finyearsetup",
                newName: "companyid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "financialyeardetail",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "financialyeardetail",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "start_date",
                schema: "master",
                table: "financialyeardetail",
                newName: "startdate");

            migrationBuilder.RenameColumn(
                name: "month_no",
                schema: "master",
                table: "financialyeardetail",
                newName: "monthno");

            migrationBuilder.RenameColumn(
                name: "month_name",
                schema: "master",
                table: "financialyeardetail",
                newName: "monthname");

            migrationBuilder.RenameColumn(
                name: "month_code",
                schema: "master",
                table: "financialyeardetail",
                newName: "monthcode");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "financialyeardetail",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "financialyeardetail",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "master",
                table: "financialyeardetail",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "end_date",
                schema: "master",
                table: "financialyeardetail",
                newName: "enddate");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "financialyeardetail",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "financialyeardetail",
                newName: "createdby");

            migrationBuilder.RenameIndex(
                name: "IX_financial_year_detail_finyear_id",
                schema: "master",
                table: "financialyeardetail",
                newName: "IX_financialyeardetail_finyearid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "financialyear",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "financialyear",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "start_date",
                schema: "master",
                table: "financialyear",
                newName: "startdate");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "financialyear",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "financialyear",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "financialyear",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_name",
                schema: "master",
                table: "financialyear",
                newName: "finyearname");

            migrationBuilder.RenameColumn(
                name: "financial_year_alt_id",
                schema: "master",
                table: "financialyear",
                newName: "financialyearaltid");

            migrationBuilder.RenameColumn(
                name: "end_date",
                schema: "master",
                table: "financialyear",
                newName: "enddate");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "financialyear",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "financialyear",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "company_id",
                schema: "master",
                table: "financialyear",
                newName: "companyid");

            migrationBuilder.RenameColumn(
                name: "user_id",
                schema: "public",
                table: "errorloginfos",
                newName: "userid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "public",
                table: "errorloginfos",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "public",
                table: "errorloginfos",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "property_name",
                schema: "public",
                table: "errorloginfos",
                newName: "propertyname");

            migrationBuilder.RenameColumn(
                name: "process_info",
                schema: "public",
                table: "errorloginfos",
                newName: "processinfo");

            migrationBuilder.RenameColumn(
                name: "log_type",
                schema: "public",
                table: "errorloginfos",
                newName: "logtype");

            migrationBuilder.RenameColumn(
                name: "log_trace",
                schema: "public",
                table: "errorloginfos",
                newName: "logtrace");

            migrationBuilder.RenameColumn(
                name: "log_message",
                schema: "public",
                table: "errorloginfos",
                newName: "logmessage");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "public",
                table: "errorloginfos",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_archived",
                schema: "public",
                table: "errorloginfos",
                newName: "isarchived");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "public",
                table: "errorloginfos",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "public",
                table: "errorloginfos",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "public",
                table: "errorloginfos",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "application_name",
                schema: "public",
                table: "errorloginfos",
                newName: "applicationname");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumerwisemeter",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "consumerwisemeter",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "sanction_load",
                schema: "master",
                table: "consumerwisemeter",
                newName: "sanctionload");

            migrationBuilder.RenameColumn(
                name: "pt_ratio",
                schema: "master",
                table: "consumerwisemeter",
                newName: "ptratio");

            migrationBuilder.RenameColumn(
                name: "pole_no",
                schema: "master",
                table: "consumerwisemeter",
                newName: "poleno");

            migrationBuilder.RenameColumn(
                name: "net_meter",
                schema: "master",
                table: "consumerwisemeter",
                newName: "netmeter");

            migrationBuilder.RenameColumn(
                name: "mru_no",
                schema: "master",
                table: "consumerwisemeter",
                newName: "mruno");

            migrationBuilder.RenameColumn(
                name: "meter_no",
                schema: "master",
                table: "consumerwisemeter",
                newName: "meterno");

            migrationBuilder.RenameColumn(
                name: "meter_last_used_date",
                schema: "master",
                table: "consumerwisemeter",
                newName: "meterlastuseddate");

            migrationBuilder.RenameColumn(
                name: "meter_install_date",
                schema: "master",
                table: "consumerwisemeter",
                newName: "meterinstalldate");

            migrationBuilder.RenameColumn(
                name: "meter_id",
                schema: "master",
                table: "consumerwisemeter",
                newName: "meterid");

            migrationBuilder.RenameColumn(
                name: "last_meter_reading_unit",
                schema: "master",
                table: "consumerwisemeter",
                newName: "lastmeterreadingunit");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "consumerwisemeter",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active_meter",
                schema: "master",
                table: "consumerwisemeter",
                newName: "isactivemeter");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "consumerwisemeter",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "initial_meter_units",
                schema: "master",
                table: "consumerwisemeter",
                newName: "initialmeterunits");

            migrationBuilder.RenameColumn(
                name: "dt_no",
                schema: "master",
                table: "consumerwisemeter",
                newName: "dtno");

            migrationBuilder.RenameColumn(
                name: "ct_ratio",
                schema: "master",
                table: "consumerwisemeter",
                newName: "ctratio");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "consumerwisemeter",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "consumerwisemeter",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "master",
                table: "consumerwisemeter",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "connection_type",
                schema: "master",
                table: "consumerwisemeter",
                newName: "connectiontype");

            migrationBuilder.RenameColumn(
                name: "connection_load",
                schema: "master",
                table: "consumerwisemeter",
                newName: "connectionload");

            migrationBuilder.RenameColumn(
                name: "consumer_wise_meter_id",
                schema: "master",
                table: "consumerwisemeter",
                newName: "consumerwisemeterid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_wise_meter_meter_id",
                schema: "master",
                table: "consumerwisemeter",
                newName: "IX_consumerwisemeter_meterid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_wise_meter_consumer_id",
                schema: "master",
                table: "consumerwisemeter",
                newName: "IX_consumerwisemeter_consumerid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "supply_type_id",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "supplytypeid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "billing_class_id",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "billingclassid");

            migrationBuilder.RenameColumn(
                name: "consumer_tariff_category_supply_type_id",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "consumertariffcategorysupplytypeid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_tariff_category_supply_type_tariff_category_id",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "IX_consumertariffcategorysupplytype_tariffcategoryid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_tariff_category_supply_type_supply_type_id",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "IX_consumertariffcategorysupplytype_supplytypeid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_tariff_category_supply_type_consumer_id",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "IX_consumertariffcategorysupplytype_consumerid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_tariff_category_supply_type_billing_class_id",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                newName: "IX_consumertariffcategorysupplytype_billingclassid");

            migrationBuilder.RenameColumn(
                name: "voltage_level",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "voltagelevel");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "tariffid");

            migrationBuilder.RenameColumn(
                name: "sanctioned_load",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "sanctionedload");

            migrationBuilder.RenameColumn(
                name: "payment_type_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "paymenttypeid");

            migrationBuilder.RenameColumn(
                name: "meter_location_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "meterlocationid");

            migrationBuilder.RenameColumn(
                name: "load_type_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "loadtypeid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "contract_demand",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "contractdemand");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "connection_type_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "connectiontypeid");

            migrationBuilder.RenameColumn(
                name: "connection_status_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "connectionstatusid");

            migrationBuilder.RenameColumn(
                name: "connected_to",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "connectedto");

            migrationBuilder.RenameColumn(
                name: "connected_pt_ratio",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "connectedptratio");

            migrationBuilder.RenameColumn(
                name: "connected_load",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "connectedload");

            migrationBuilder.RenameColumn(
                name: "connected_ct_ratio",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "connectedctratio");

            migrationBuilder.RenameColumn(
                name: "category_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "categoryid");

            migrationBuilder.RenameColumn(
                name: "consumer_supply_info_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "consumersupplyinfoid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_supply_info_consumer_id",
                schema: "master",
                table: "consumersupplyinfo",
                newName: "IX_consumersupplyinfo_consumerid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "town_village",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "townvillage");

            migrationBuilder.RenameColumn(
                name: "postal_code",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "postalcode");

            migrationBuilder.RenameColumn(
                name: "meter_id",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "meterid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "full_address",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "fulladdress");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "address_line2",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "addressline2");

            migrationBuilder.RenameColumn(
                name: "address_line1",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "addressline1");

            migrationBuilder.RenameColumn(
                name: "consumer_meter_installation_info_id",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "consumermeterinstallationinfoid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_meter_installation_info_meter_id",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "IX_consumermeterinstallationinfo_meterid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_meter_installation_info_consumer_id",
                schema: "master",
                table: "consumermeterinstallationinfo",
                newName: "IX_consumermeterinstallationinfo_consumerid");

            migrationBuilder.RenameColumn(
                name: "validation_type",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "validationtype");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "property_name",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "propertyname");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_import_dump_id",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "consumerimportdumpid");

            migrationBuilder.RenameColumn(
                name: "consumer_import_validation_info_id",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "consumerimportvalidationinfoid");

            migrationBuilder.RenameIndex(
                name: "IX_consumer_import_validation_info_consumer_import_dump_id",
                schema: "master",
                table: "consumerimportvalidationinfo",
                newName: "IX_consumerimportvalidationinfo_consumerimportdumpid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "calendaryearmaster",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "calendaryearmaster",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "start_month",
                schema: "master",
                table: "calendaryearmaster",
                newName: "startmonth");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "calendaryearmaster",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "calendaryearmaster",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "end_month",
                schema: "master",
                table: "calendaryearmaster",
                newName: "endmonth");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "calendaryearmaster",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "calendaryearmaster",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "calendar_year_description",
                schema: "master",
                table: "calendaryearmaster",
                newName: "calendaryeardescription");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "billinggroupmapping",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "billinggroupmapping",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "parent_admin_hierarchy_id",
                schema: "master",
                table: "billinggroupmapping",
                newName: "parentadminhierarchyid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "billinggroupmapping",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "billinggroupmapping",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "billinggroupmapping",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "billinggroupmapping",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "billing_group_id",
                schema: "master",
                table: "billinggroupmapping",
                newName: "billinggroupid");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_id",
                schema: "master",
                table: "billinggroupmapping",
                newName: "adminhierarchyid");

            migrationBuilder.RenameColumn(
                name: "billing_group_mapping_id",
                schema: "master",
                table: "billinggroupmapping",
                newName: "billinggroupmappingid");

            migrationBuilder.RenameIndex(
                name: "IX_billing_group_mapping_parent_admin_hierarchy_id",
                schema: "master",
                table: "billinggroupmapping",
                newName: "IX_billinggroupmapping_parentadminhierarchyid");

            migrationBuilder.RenameIndex(
                name: "IX_billing_group_mapping_billing_group_id",
                schema: "master",
                table: "billinggroupmapping",
                newName: "IX_billinggroupmapping_billinggroupid");

            migrationBuilder.RenameIndex(
                name: "IX_billing_group_mapping_admin_hierarchy_id",
                schema: "master",
                table: "billinggroupmapping",
                newName: "IX_billinggroupmapping_adminhierarchyid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "billinggroup",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "billinggroup",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "billinggroup",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "billinggroup",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "billinggroup",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "billinggroup",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "billinggroup",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "billing_group_sys_code",
                schema: "master",
                table: "billinggroup",
                newName: "billinggroupsyscode");

            migrationBuilder.RenameColumn(
                name: "billing_group_short_desc",
                schema: "master",
                table: "billinggroup",
                newName: "billinggroupshortdesc");

            migrationBuilder.RenameColumn(
                name: "billing_group_long_desc",
                schema: "master",
                table: "billinggroup",
                newName: "billinggrouplongdesc");

            migrationBuilder.RenameColumn(
                name: "billing_group_alt_id",
                schema: "master",
                table: "billinggroup",
                newName: "billinggroupaltid");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_alt_id",
                schema: "master",
                table: "billinggroup",
                newName: "adminhierarchyaltid");

            migrationBuilder.RenameColumn(
                name: "billing_group_id",
                schema: "master",
                table: "billinggroup",
                newName: "billinggroupid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "billingcycle",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "billingcycle",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "billingcycle",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "billingcycle",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "billingcycle",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "billingcycle",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "billing_cycle_times",
                schema: "master",
                table: "billingcycle",
                newName: "billingcycletimes");

            migrationBuilder.RenameColumn(
                name: "billing_cycle_sys_code",
                schema: "master",
                table: "billingcycle",
                newName: "billingcyclesyscode");

            migrationBuilder.RenameColumn(
                name: "billing_cycle_short_desc",
                schema: "master",
                table: "billingcycle",
                newName: "billingcycleshortdesc");

            migrationBuilder.RenameColumn(
                name: "billing_cycle_long_desc",
                schema: "master",
                table: "billingcycle",
                newName: "billingcyclelongdesc");

            migrationBuilder.RenameColumn(
                name: "billing_cycle_interval",
                schema: "master",
                table: "billingcycle",
                newName: "billingcycleinterval");

            migrationBuilder.RenameColumn(
                name: "billing_cycle_alt_id",
                schema: "master",
                table: "billingcycle",
                newName: "billingcyclealtid");

            migrationBuilder.RenameColumn(
                name: "billing_cycle_id",
                schema: "master",
                table: "billingcycle",
                newName: "billingcycleid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "billingclass",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "billingclass",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "supply_type_id",
                schema: "master",
                table: "billingclass",
                newName: "supplytypeid");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "billingclass",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "billingclass",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "billingclass",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "billingclass",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "billingclass",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "billing_class_sys_code",
                schema: "master",
                table: "billingclass",
                newName: "billingclasssyscode");

            migrationBuilder.RenameColumn(
                name: "billing_class_short_desc",
                schema: "master",
                table: "billingclass",
                newName: "billingclassshortdesc");

            migrationBuilder.RenameColumn(
                name: "billing_class_long_desc",
                schema: "master",
                table: "billingclass",
                newName: "billingclasslongdesc");

            migrationBuilder.RenameColumn(
                name: "billing_class_alt_id",
                schema: "master",
                table: "billingclass",
                newName: "billingclassaltid");

            migrationBuilder.RenameColumn(
                name: "billing_class_id",
                schema: "master",
                table: "billingclass",
                newName: "billingclassid");

            migrationBuilder.RenameIndex(
                name: "IX_billing_class_service_id",
                schema: "master",
                table: "billingclass",
                newName: "IX_billingclass_serviceid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "short_code",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "shortcode");

            migrationBuilder.RenameColumn(
                name: "sequence_no",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "sequenceno");

            migrationBuilder.RenameColumn(
                name: "is_required",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "isrequired");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "data_type",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "datatype");

            migrationBuilder.RenameColumn(
                name: "data_source",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "datasource");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "control_type",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "controltype");

            migrationBuilder.RenameColumn(
                name: "caption_description",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "captiondescription");

            migrationBuilder.RenameColumn(
                name: "bill_validation_type_id",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "billvalidationtypeid");

            migrationBuilder.RenameIndex(
                name: "IX_bill_validation_type_detail_bill_validation_type_id",
                schema: "master",
                table: "billvalidationtypedetail",
                newName: "IX_billvalidationtypedetail_billvalidationtypeid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "billvalidationtype",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "billvalidationtype",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "short_description",
                schema: "master",
                table: "billvalidationtype",
                newName: "shortdescription");

            migrationBuilder.RenameColumn(
                name: "short_code",
                schema: "master",
                table: "billvalidationtype",
                newName: "shortcode");

            migrationBuilder.RenameColumn(
                name: "long_description",
                schema: "master",
                table: "billvalidationtype",
                newName: "longdescription");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "billvalidationtype",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "billvalidationtype",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "billvalidationtype",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "billvalidationtype",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "bill_validation_type_detail_id",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "billvalidationtypedetailid");

            migrationBuilder.RenameColumn(
                name: "bill_validation_setup_id",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "billvalidationsetupid");

            migrationBuilder.RenameIndex(
                name: "IX_bill_validation_setup_detail_bill_validation_type_detail_id",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "IX_billvalidationsetupdetail_billvalidationtypedetailid");

            migrationBuilder.RenameIndex(
                name: "IX_bill_validation_setup_detail_bill_validation_setup_id",
                schema: "master",
                table: "billvalidationsetupdetail",
                newName: "IX_billvalidationsetupdetail_billvalidationsetupid");

            migrationBuilder.RenameColumn(
                name: "valid_to",
                schema: "master",
                table: "billvalidationsetup",
                newName: "validto");

            migrationBuilder.RenameColumn(
                name: "valid_from",
                schema: "master",
                table: "billvalidationsetup",
                newName: "validfrom");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "billvalidationsetup",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "billvalidationsetup",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "master",
                table: "billvalidationsetup",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "billvalidationsetup",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "billvalidationsetup",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "billvalidationsetup",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "billvalidationsetup",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "bill_validation_type_id",
                schema: "master",
                table: "billvalidationsetup",
                newName: "billvalidationtypeid");

            migrationBuilder.RenameIndex(
                name: "IX_bill_validation_setup_tariff_category_id",
                schema: "master",
                table: "billvalidationsetup",
                newName: "IX_billvalidationsetup_tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "contact_person_phone",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "contactpersonphone");

            migrationBuilder.RenameColumn(
                name: "contact_person_name",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "contactpersonname");

            migrationBuilder.RenameColumn(
                name: "contact_person_email",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "contactpersonemail");

            migrationBuilder.RenameColumn(
                name: "contact_person_designation",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "contactpersondesignation");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_id",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "adminhierarchyid");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_contact_id",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "adminhierarchycontactid");

            migrationBuilder.RenameIndex(
                name: "IX_admin_hierarchy_contact_admin_hierarchy_id",
                schema: "master",
                table: "adminhierarchycontact",
                newName: "IX_adminhierarchycontact_adminhierarchyid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "adminhierarchy",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "adminhierarchy",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_id",
                schema: "master",
                table: "adminhierarchy",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "adminhierarchy",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "adminhierarchy",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "hierarchy_nomenclature_id",
                schema: "master",
                table: "adminhierarchy",
                newName: "hierarchynomenclatureid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "adminhierarchy",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "adminhierarchy",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_syscode",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchysyscode");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_short_desc",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchyshortdesc");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_phone_no",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchyphoneno");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_parent_id",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchyparentid");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_order_no",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchyorderno");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_long_desc",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchylongdesc");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_email",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchyemail");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_alt_id",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchyaltid");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_address",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchyaddress");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_id",
                schema: "master",
                table: "adminhierarchy",
                newName: "adminhierarchyid");

            migrationBuilder.RenameIndex(
                name: "IX_admin_hierarchy_service_id",
                schema: "master",
                table: "adminhierarchy",
                newName: "IX_adminhierarchy_serviceid");

            migrationBuilder.RenameIndex(
                name: "IX_admin_hierarchy_hierarchy_nomenclature_id",
                schema: "master",
                table: "adminhierarchy",
                newName: "IX_adminhierarchy_hierarchynomenclatureid");

            migrationBuilder.AlterColumn<string>(
                name: "date_format",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true,
                defaultValue: "YYYY/MM/DD",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldDefaultValue: "yyyy/MM/dd");

            migrationBuilder.AddForeignKey(
                name: "FK_pfrule_tariffcategory_tariffcategoryid",
                schema: "master",
                table: "pfrule",
                column: "tariffcategoryid",
                principalSchema: "master",
                principalTable: "tariffcategory",
                principalColumn: "tariffcategoryid");
        }
    }
}
