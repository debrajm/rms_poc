using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumermasterchange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "meter_category",
                schema: "master",
                table: "meter",
                type: "integer",
                nullable: false,
                defaultValue: 832);

            migrationBuilder.AddColumn<int>(
                name: "meter_owner_type",
                schema: "master",
                table: "consumer_wise_meter",
                type: "integer",
                nullable: false,
                defaultValue: 841);

            migrationBuilder.AddColumn<string>(
                name: "house_no",
                schema: "master",
                table: "consumer_meter_installation_info",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "applicant_type",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: false,
                defaultValue: 851);

            migrationBuilder.AddColumn<string>(
                name: "discom_emp_code",
                schema: "master",
                table: "consumer",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "discom_grade_designation",
                schema: "master",
                table: "consumer",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_discom_employee",
                schema: "master",
                table: "consumer",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_ebill_required",
                schema: "master",
                table: "consumer",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "special_code", "sys_code", "updated_on", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 831, null, "Smart Meter", "METER_CATEGORY", null, null, "Smart Meter", 1, null, "SMM", null, null, null },
                    { 832, null, "Conventional Meter", "METER_CATEGORY", null, null, "Conventional Meter", 2, null, "CMM", null, null, null },
                    { 833, null, "Non Smart Meter", "METER_CATEGORY", null, null, "Non Smart Meter", 3, null, "NSMM", null, null, null },
                    { 841, null, "Nigam / Discom", "METER_OWNER_STATUS", null, null, "Nigam / Discom", 1, null, "Nigam", null, null, null },
                    { 842, null, "Consumer", "METER_OWNER_STATUS", null, null, "Consumer", 2, null, "Consumer", null, null, null },
                    { 843, null, "Third Party", "METER_OWNER_STATUS", null, null, "Third Party", 3, null, "ThirdP", null, null, null },
                    { 851, null, "Owner", "APPLICANT_TYPE", null, null, "Owner", 1, null, "Owner", null, null, null },
                    { 852, null, "Tenant", "APPLICANT_TYPE", null, null, "Tenant", 2, null, "Tenant", null, null, null },
                    { 853, null, "Company", "APPLICANT_TYPE", null, null, "Company", 3, null, "Company", null, null, null },
                    { 861, null, "State Govt.", "GOVT_TYPE", null, null, "State Govt.", 1, null, "STATEGOVT", null, null, null },
                    { 862, null, "Central Govt.", "GOVT_TYPE", null, null, "Central Govt.", 2, null, "CENTGOVT", null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 831);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 832);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 833);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 841);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 842);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 843);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 851);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 852);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 853);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 861);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 862);

            migrationBuilder.DropColumn(
                name: "meter_category",
                schema: "master",
                table: "meter");

            migrationBuilder.DropColumn(
                name: "meter_owner_type",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "house_no",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropColumn(
                name: "applicant_type",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "discom_emp_code",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "discom_grade_designation",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "is_discom_employee",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "is_ebill_required",
                schema: "master",
                table: "consumer");
        }
    }
}
