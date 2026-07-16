using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class ncmstablecolumnrename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "applicationstatus",
                schema: "ncms",
                newName: "application_status",
                newSchema: "ncms");

            migrationBuilder.RenameTable(
                name: "applicationpayment",
                schema: "master",
                newName: "application_payment",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "applicationdocument",
                schema: "ncms",
                newName: "application_document",
                newSchema: "ncms");

            migrationBuilder.RenameTable(
                name: "applicantaddress",
                schema: "ncms",
                newName: "applicant_address",
                newSchema: "ncms");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "state",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "state",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "statename",
                schema: "master",
                table: "state",
                newName: "state_name");

            migrationBuilder.RenameColumn(
                name: "statecode",
                schema: "master",
                table: "state",
                newName: "state_code");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "state",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "state",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "state",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "state",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "countryid",
                schema: "master",
                table: "state",
                newName: "country_id");

            migrationBuilder.RenameColumn(
                name: "stateid",
                schema: "master",
                table: "state",
                newName: "state_id");

            migrationBuilder.RenameIndex(
                name: "IX_state_countryid",
                schema: "master",
                table: "state",
                newName: "IX_state_country_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "country",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "country",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "isocode",
                schema: "master",
                table: "country",
                newName: "iso_code");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "country",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "country",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "country",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "country",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "countryname",
                schema: "master",
                table: "country",
                newName: "country_name");

            migrationBuilder.RenameColumn(
                name: "countrycode",
                schema: "master",
                table: "country",
                newName: "country_code");

            migrationBuilder.RenameColumn(
                name: "countryid",
                schema: "master",
                table: "country",
                newName: "country_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "city",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "city",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "stateid",
                schema: "master",
                table: "city",
                newName: "state_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "city",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "city",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "city",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "city",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "cityname",
                schema: "master",
                table: "city",
                newName: "city_name");

            migrationBuilder.RenameColumn(
                name: "citycode",
                schema: "master",
                table: "city",
                newName: "city_code");

            migrationBuilder.RenameColumn(
                name: "cityid",
                schema: "master",
                table: "city",
                newName: "city_id");

            migrationBuilder.RenameIndex(
                name: "IX_city_stateid",
                schema: "master",
                table: "city",
                newName: "IX_city_state_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "ncms",
                table: "application",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "ncms",
                table: "application",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "ncms",
                table: "application",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "supplytypeid",
                schema: "ncms",
                table: "application",
                newName: "supply_type_id");

            migrationBuilder.RenameColumn(
                name: "purposesupplyid",
                schema: "ncms",
                table: "application",
                newName: "purpose_supply_id");

            migrationBuilder.RenameColumn(
                name: "officeselectionid",
                schema: "ncms",
                table: "application",
                newName: "office_selection_id");

            migrationBuilder.RenameColumn(
                name: "netmeter",
                schema: "ncms",
                table: "application",
                newName: "net_meter");

            migrationBuilder.RenameColumn(
                name: "loadtypeid",
                schema: "ncms",
                table: "application",
                newName: "load_type_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "ncms",
                table: "application",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "ncms",
                table: "application",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "existingconnectionid",
                schema: "ncms",
                table: "application",
                newName: "existing_connection_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "ncms",
                table: "application",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "ncms",
                table: "application",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "connectiontypeid",
                schema: "ncms",
                table: "application",
                newName: "connection_type_id");

            migrationBuilder.RenameColumn(
                name: "applicationstatusid",
                schema: "ncms",
                table: "application",
                newName: "application_status_id");

            migrationBuilder.RenameColumn(
                name: "applicationnumber",
                schema: "ncms",
                table: "application",
                newName: "application_number");

            migrationBuilder.RenameColumn(
                name: "applicationdate",
                schema: "ncms",
                table: "application",
                newName: "application_date");

            migrationBuilder.RenameColumn(
                name: "applicantid",
                schema: "ncms",
                table: "application",
                newName: "applicant_id");

            migrationBuilder.RenameColumn(
                name: "applicationid",
                schema: "ncms",
                table: "application",
                newName: "application_id");

            migrationBuilder.RenameIndex(
                name: "IX_application_applicantid",
                schema: "ncms",
                table: "application",
                newName: "IX_application_applicant_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "ncms",
                table: "applicant",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "ncms",
                table: "applicant",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "uniqueidtype",
                schema: "ncms",
                table: "applicant",
                newName: "unique_id_type");

            migrationBuilder.RenameColumn(
                name: "uniqueidnumber",
                schema: "ncms",
                table: "applicant",
                newName: "unique_id_number");

            migrationBuilder.RenameColumn(
                name: "nearestconsumerid",
                schema: "ncms",
                table: "applicant",
                newName: "nearest_consumer_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "ncms",
                table: "applicant",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "ncms",
                table: "applicant",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "ncms",
                table: "applicant",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "ncms",
                table: "applicant",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "applicantname",
                schema: "ncms",
                table: "applicant",
                newName: "applicant_name");

            migrationBuilder.RenameColumn(
                name: "alternatemobileno",
                schema: "ncms",
                table: "applicant",
                newName: "alternate_mobile_no");

            migrationBuilder.RenameColumn(
                name: "statusid",
                schema: "ncms",
                table: "application_status",
                newName: "status_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "ncms",
                table: "application_status",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "ncms",
                table: "application_status",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "applicationid",
                schema: "ncms",
                table: "application_status",
                newName: "application_id");

            migrationBuilder.RenameColumn(
                name: "applicationstatusid",
                schema: "ncms",
                table: "application_status",
                newName: "application_status_id");

            migrationBuilder.RenameIndex(
                name: "IX_applicationstatus_applicationid",
                schema: "ncms",
                table: "application_status",
                newName: "IX_application_status_application_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "master",
                table: "application_payment",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "application_payment",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "transactionid",
                schema: "master",
                table: "application_payment",
                newName: "transaction_id");

            migrationBuilder.RenameColumn(
                name: "paymentstatus",
                schema: "master",
                table: "application_payment",
                newName: "payment_status");

            migrationBuilder.RenameColumn(
                name: "paymentmode",
                schema: "master",
                table: "application_payment",
                newName: "payment_mode");

            migrationBuilder.RenameColumn(
                name: "paymentgateway",
                schema: "master",
                table: "application_payment",
                newName: "payment_gateway");

            migrationBuilder.RenameColumn(
                name: "paymentdate",
                schema: "master",
                table: "application_payment",
                newName: "payment_date");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "application_payment",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "application_payment",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "application_payment",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "application_payment",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "applicationid",
                schema: "master",
                table: "application_payment",
                newName: "application_id");

            migrationBuilder.RenameColumn(
                name: "paymentid",
                schema: "master",
                table: "application_payment",
                newName: "payment_id");

            migrationBuilder.RenameColumn(
                name: "uploadeddate",
                schema: "ncms",
                table: "application_document",
                newName: "uploaded_date");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "ncms",
                table: "application_document",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "ncms",
                table: "application_document",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "isprimarydocument",
                schema: "ncms",
                table: "application_document",
                newName: "is_primary_document");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "ncms",
                table: "application_document",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "ncms",
                table: "application_document",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "documenttypeid",
                schema: "ncms",
                table: "application_document",
                newName: "document_type_id");

            migrationBuilder.RenameColumn(
                name: "documentsize",
                schema: "ncms",
                table: "application_document",
                newName: "document_size");

            migrationBuilder.RenameColumn(
                name: "documentpath",
                schema: "ncms",
                table: "application_document",
                newName: "document_path");

            migrationBuilder.RenameColumn(
                name: "documentname",
                schema: "ncms",
                table: "application_document",
                newName: "document_name");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "ncms",
                table: "application_document",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "ncms",
                table: "application_document",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "applicationid",
                schema: "ncms",
                table: "application_document",
                newName: "application_id");

            migrationBuilder.RenameColumn(
                name: "documentid",
                schema: "ncms",
                table: "application_document",
                newName: "document_id");

            migrationBuilder.RenameIndex(
                name: "IX_applicationdocument_applicationid",
                schema: "ncms",
                table: "application_document",
                newName: "IX_application_document_application_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "ncms",
                table: "applicant_address",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "ncms",
                table: "applicant_address",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "stateid",
                schema: "ncms",
                table: "applicant_address",
                newName: "state_id");

            migrationBuilder.RenameColumn(
                name: "sameasprimary",
                schema: "ncms",
                table: "applicant_address",
                newName: "same_as_primary");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "ncms",
                table: "applicant_address",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "ncms",
                table: "applicant_address",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "ncms",
                table: "applicant_address",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "ncms",
                table: "applicant_address",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "countryid",
                schema: "ncms",
                table: "applicant_address",
                newName: "country_id");

            migrationBuilder.RenameColumn(
                name: "cityid",
                schema: "ncms",
                table: "applicant_address",
                newName: "city_id");

            migrationBuilder.RenameColumn(
                name: "applicantid",
                schema: "ncms",
                table: "applicant_address",
                newName: "applicant_id");

            migrationBuilder.RenameColumn(
                name: "addresstypeid",
                schema: "ncms",
                table: "applicant_address",
                newName: "address_type_id");

            migrationBuilder.RenameColumn(
                name: "addressline2",
                schema: "ncms",
                table: "applicant_address",
                newName: "address_line2");

            migrationBuilder.RenameColumn(
                name: "addressline1",
                schema: "ncms",
                table: "applicant_address",
                newName: "address_line1");

            migrationBuilder.RenameColumn(
                name: "addressid",
                schema: "ncms",
                table: "applicant_address",
                newName: "address_id");

            migrationBuilder.RenameIndex(
                name: "IX_applicantaddress_applicantid",
                schema: "ncms",
                table: "applicant_address",
                newName: "IX_applicant_address_applicant_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "application_status",
                schema: "ncms",
                newName: "applicationstatus",
                newSchema: "ncms");

            migrationBuilder.RenameTable(
                name: "application_payment",
                schema: "master",
                newName: "applicationpayment",
                newSchema: "master");

            migrationBuilder.RenameTable(
                name: "application_document",
                schema: "ncms",
                newName: "applicationdocument",
                newSchema: "ncms");

            migrationBuilder.RenameTable(
                name: "applicant_address",
                schema: "ncms",
                newName: "applicantaddress",
                newSchema: "ncms");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "state",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "state",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "state_name",
                schema: "master",
                table: "state",
                newName: "statename");

            migrationBuilder.RenameColumn(
                name: "state_code",
                schema: "master",
                table: "state",
                newName: "statecode");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "state",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "state",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "state",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "state",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "country_id",
                schema: "master",
                table: "state",
                newName: "countryid");

            migrationBuilder.RenameColumn(
                name: "state_id",
                schema: "master",
                table: "state",
                newName: "stateid");

            migrationBuilder.RenameIndex(
                name: "IX_state_country_id",
                schema: "master",
                table: "state",
                newName: "IX_state_countryid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "country",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "country",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "iso_code",
                schema: "master",
                table: "country",
                newName: "isocode");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "country",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "country",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "country",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "country",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "country_name",
                schema: "master",
                table: "country",
                newName: "countryname");

            migrationBuilder.RenameColumn(
                name: "country_code",
                schema: "master",
                table: "country",
                newName: "countrycode");

            migrationBuilder.RenameColumn(
                name: "country_id",
                schema: "master",
                table: "country",
                newName: "countryid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "city",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "city",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "state_id",
                schema: "master",
                table: "city",
                newName: "stateid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "city",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "city",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "city",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "city",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "city_name",
                schema: "master",
                table: "city",
                newName: "cityname");

            migrationBuilder.RenameColumn(
                name: "city_code",
                schema: "master",
                table: "city",
                newName: "citycode");

            migrationBuilder.RenameColumn(
                name: "city_id",
                schema: "master",
                table: "city",
                newName: "cityid");

            migrationBuilder.RenameIndex(
                name: "IX_city_state_id",
                schema: "master",
                table: "city",
                newName: "IX_city_stateid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "ncms",
                table: "application",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "ncms",
                table: "application",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "ncms",
                table: "application",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "supply_type_id",
                schema: "ncms",
                table: "application",
                newName: "supplytypeid");

            migrationBuilder.RenameColumn(
                name: "purpose_supply_id",
                schema: "ncms",
                table: "application",
                newName: "purposesupplyid");

            migrationBuilder.RenameColumn(
                name: "office_selection_id",
                schema: "ncms",
                table: "application",
                newName: "officeselectionid");

            migrationBuilder.RenameColumn(
                name: "net_meter",
                schema: "ncms",
                table: "application",
                newName: "netmeter");

            migrationBuilder.RenameColumn(
                name: "load_type_id",
                schema: "ncms",
                table: "application",
                newName: "loadtypeid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "ncms",
                table: "application",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "ncms",
                table: "application",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "existing_connection_id",
                schema: "ncms",
                table: "application",
                newName: "existingconnectionid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "ncms",
                table: "application",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "ncms",
                table: "application",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "connection_type_id",
                schema: "ncms",
                table: "application",
                newName: "connectiontypeid");

            migrationBuilder.RenameColumn(
                name: "application_status_id",
                schema: "ncms",
                table: "application",
                newName: "applicationstatusid");

            migrationBuilder.RenameColumn(
                name: "application_number",
                schema: "ncms",
                table: "application",
                newName: "applicationnumber");

            migrationBuilder.RenameColumn(
                name: "application_date",
                schema: "ncms",
                table: "application",
                newName: "applicationdate");

            migrationBuilder.RenameColumn(
                name: "applicant_id",
                schema: "ncms",
                table: "application",
                newName: "applicantid");

            migrationBuilder.RenameColumn(
                name: "application_id",
                schema: "ncms",
                table: "application",
                newName: "applicationid");

            migrationBuilder.RenameIndex(
                name: "IX_application_applicant_id",
                schema: "ncms",
                table: "application",
                newName: "IX_application_applicantid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "ncms",
                table: "applicant",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "ncms",
                table: "applicant",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "unique_id_type",
                schema: "ncms",
                table: "applicant",
                newName: "uniqueidtype");

            migrationBuilder.RenameColumn(
                name: "unique_id_number",
                schema: "ncms",
                table: "applicant",
                newName: "uniqueidnumber");

            migrationBuilder.RenameColumn(
                name: "nearest_consumer_id",
                schema: "ncms",
                table: "applicant",
                newName: "nearestconsumerid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "ncms",
                table: "applicant",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "ncms",
                table: "applicant",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "ncms",
                table: "applicant",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "ncms",
                table: "applicant",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "applicant_name",
                schema: "ncms",
                table: "applicant",
                newName: "applicantname");

            migrationBuilder.RenameColumn(
                name: "alternate_mobile_no",
                schema: "ncms",
                table: "applicant",
                newName: "alternatemobileno");

            migrationBuilder.RenameColumn(
                name: "status_id",
                schema: "ncms",
                table: "applicationstatus",
                newName: "statusid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "ncms",
                table: "applicationstatus",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "ncms",
                table: "applicationstatus",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "application_id",
                schema: "ncms",
                table: "applicationstatus",
                newName: "applicationid");

            migrationBuilder.RenameColumn(
                name: "application_status_id",
                schema: "ncms",
                table: "applicationstatus",
                newName: "applicationstatusid");

            migrationBuilder.RenameIndex(
                name: "IX_application_status_application_id",
                schema: "ncms",
                table: "applicationstatus",
                newName: "IX_applicationstatus_applicationid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "applicationpayment",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "applicationpayment",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "transaction_id",
                schema: "master",
                table: "applicationpayment",
                newName: "transactionid");

            migrationBuilder.RenameColumn(
                name: "payment_status",
                schema: "master",
                table: "applicationpayment",
                newName: "paymentstatus");

            migrationBuilder.RenameColumn(
                name: "payment_mode",
                schema: "master",
                table: "applicationpayment",
                newName: "paymentmode");

            migrationBuilder.RenameColumn(
                name: "payment_gateway",
                schema: "master",
                table: "applicationpayment",
                newName: "paymentgateway");

            migrationBuilder.RenameColumn(
                name: "payment_date",
                schema: "master",
                table: "applicationpayment",
                newName: "paymentdate");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "applicationpayment",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "applicationpayment",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "applicationpayment",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "applicationpayment",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "application_id",
                schema: "master",
                table: "applicationpayment",
                newName: "applicationid");

            migrationBuilder.RenameColumn(
                name: "payment_id",
                schema: "master",
                table: "applicationpayment",
                newName: "paymentid");

            migrationBuilder.RenameColumn(
                name: "uploaded_date",
                schema: "ncms",
                table: "applicationdocument",
                newName: "uploadeddate");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "ncms",
                table: "applicationdocument",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "ncms",
                table: "applicationdocument",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "is_primary_document",
                schema: "ncms",
                table: "applicationdocument",
                newName: "isprimarydocument");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "ncms",
                table: "applicationdocument",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "ncms",
                table: "applicationdocument",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "document_type_id",
                schema: "ncms",
                table: "applicationdocument",
                newName: "documenttypeid");

            migrationBuilder.RenameColumn(
                name: "document_size",
                schema: "ncms",
                table: "applicationdocument",
                newName: "documentsize");

            migrationBuilder.RenameColumn(
                name: "document_path",
                schema: "ncms",
                table: "applicationdocument",
                newName: "documentpath");

            migrationBuilder.RenameColumn(
                name: "document_name",
                schema: "ncms",
                table: "applicationdocument",
                newName: "documentname");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "ncms",
                table: "applicationdocument",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "ncms",
                table: "applicationdocument",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "application_id",
                schema: "ncms",
                table: "applicationdocument",
                newName: "applicationid");

            migrationBuilder.RenameColumn(
                name: "document_id",
                schema: "ncms",
                table: "applicationdocument",
                newName: "documentid");

            migrationBuilder.RenameIndex(
                name: "IX_application_document_application_id",
                schema: "ncms",
                table: "applicationdocument",
                newName: "IX_applicationdocument_applicationid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "ncms",
                table: "applicantaddress",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "ncms",
                table: "applicantaddress",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "state_id",
                schema: "ncms",
                table: "applicantaddress",
                newName: "stateid");

            migrationBuilder.RenameColumn(
                name: "same_as_primary",
                schema: "ncms",
                table: "applicantaddress",
                newName: "sameasprimary");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "ncms",
                table: "applicantaddress",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "ncms",
                table: "applicantaddress",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "ncms",
                table: "applicantaddress",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "ncms",
                table: "applicantaddress",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "country_id",
                schema: "ncms",
                table: "applicantaddress",
                newName: "countryid");

            migrationBuilder.RenameColumn(
                name: "city_id",
                schema: "ncms",
                table: "applicantaddress",
                newName: "cityid");

            migrationBuilder.RenameColumn(
                name: "applicant_id",
                schema: "ncms",
                table: "applicantaddress",
                newName: "applicantid");

            migrationBuilder.RenameColumn(
                name: "address_type_id",
                schema: "ncms",
                table: "applicantaddress",
                newName: "addresstypeid");

            migrationBuilder.RenameColumn(
                name: "address_line2",
                schema: "ncms",
                table: "applicantaddress",
                newName: "addressline2");

            migrationBuilder.RenameColumn(
                name: "address_line1",
                schema: "ncms",
                table: "applicantaddress",
                newName: "addressline1");

            migrationBuilder.RenameColumn(
                name: "address_id",
                schema: "ncms",
                table: "applicantaddress",
                newName: "addressid");

            migrationBuilder.RenameIndex(
                name: "IX_applicant_address_applicant_id",
                schema: "ncms",
                table: "applicantaddress",
                newName: "IX_applicantaddress_applicantid");
        }
    }
}
