using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class companydateformat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_rebatetariffplanmapping_rebateid",
                schema: "master",
                table: "rebatetariffplanmapping");

            migrationBuilder.DropIndex(
                name: "IX_rebatetariffmapping_rebateid",
                schema: "master",
                table: "rebatetariffmapping");

            migrationBuilder.DropIndex(
                name: "IX_rebateconsumermapping_consumerid",
                schema: "master",
                table: "rebateconsumermapping");

            migrationBuilder.AddColumn<string>(
                name: "date_format",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true,
                defaultValue: "YYYY/MM/DD");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "company",
                keyColumn: "companyid",
                keyValue: 1,
                column: "date_format",
                value: "YYYY/MM/DD");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 351,
                column: "utility_type",
                value: "ENERGY");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 352,
                column: "utility_type",
                value: "ENERGY");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 743,
                column: "is_delete",
                value: true);

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "sys_code", "updated_date", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 371, null, "High", "METER_PHASE_TYPE", null, null, "High", 1, "High", null, null, "GAS" },
                    { 372, null, "Medium", "METER_PHASE_TYPE", null, null, "Medium", 2, "Medium", null, null, "GAS" },
                    { 373, null, "Low", "METER_PHASE_TYPE", null, null, "Low", 3, "Low", null, null, "GAS" }
                });

            migrationBuilder.CreateIndex(
                name: "ux_rebatetariffplanmapping_rebateid_categoryid",
                schema: "master",
                table: "rebatetariffplanmapping",
                columns: new[] { "rebateid", "tariffcategoryid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_rebatetariffmapping_rebateid_categoryid_componentid",
                schema: "master",
                table: "rebatetariffmapping",
                columns: new[] { "rebateid", "tariffcategoryid", "tariffcomponentid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_rebateconsumermapping_consumerid_rebateid",
                schema: "master",
                table: "rebateconsumermapping",
                columns: new[] { "consumerid", "rebateid" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_rebatetariffplanmapping_rebateid_categoryid",
                schema: "master",
                table: "rebatetariffplanmapping");

            migrationBuilder.DropIndex(
                name: "ux_rebatetariffmapping_rebateid_categoryid_componentid",
                schema: "master",
                table: "rebatetariffmapping");

            migrationBuilder.DropIndex(
                name: "ux_rebateconsumermapping_consumerid_rebateid",
                schema: "master",
                table: "rebateconsumermapping");

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 373);

            migrationBuilder.DropColumn(
                name: "date_format",
                schema: "master",
                table: "company");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 351,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 352,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 743,
                column: "is_delete",
                value: false);

            migrationBuilder.CreateIndex(
                name: "IX_rebatetariffplanmapping_rebateid",
                schema: "master",
                table: "rebatetariffplanmapping",
                column: "rebateid");

            migrationBuilder.CreateIndex(
                name: "IX_rebatetariffmapping_rebateid",
                schema: "master",
                table: "rebatetariffmapping",
                column: "rebateid");

            migrationBuilder.CreateIndex(
                name: "IX_rebateconsumermapping_consumerid",
                schema: "master",
                table: "rebateconsumermapping",
                column: "consumerid");
        }
    }
}
