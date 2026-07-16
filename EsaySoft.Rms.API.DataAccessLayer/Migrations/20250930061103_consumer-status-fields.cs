using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumerstatusfields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "premise_id",
                schema: "master",
                table: "consumermeterinstallationinfo",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "consumer_status",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: false,
                defaultValue: 771);

            migrationBuilder.AddColumn<string>(
                name: "service_account_no",
                schema: "master",
                table: "consumer",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "sys_code", "updated_date", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 771, null, "Active", "CONSUMER_STATUS", null, null, "Active", 1, "ACT", null, null, null },
                    { 772, null, "Temporary Disconnected", "CONSUMER_STATUS", null, null, "Temporary Disconnected", 2, "TD", null, null, null },
                    { 773, null, "Permanent Disconnected", "CONSUMER_STATUS", null, null, "Permanent Disconnected", 3, "PD", null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 771);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 772);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 773);

            migrationBuilder.DropColumn(
                name: "premise_id",
                schema: "master",
                table: "consumermeterinstallationinfo");

            migrationBuilder.DropColumn(
                name: "consumer_status",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "service_account_no",
                schema: "master",
                table: "consumer");
        }
    }
}
