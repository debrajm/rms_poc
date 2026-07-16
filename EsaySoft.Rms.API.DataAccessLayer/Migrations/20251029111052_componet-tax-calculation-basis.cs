using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class componettaxcalculationbasis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "calculation_basis",
                schema: "master",
                table: "rateslabdetails",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 724,
                column: "is_delete",
                value: true);

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "sys_code", "updated_date", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 791, null, "Consumption Charges", "TARIFF_PLAN_TAX_BASIS", null, null, "Consumption Charges", 1, "CC", null, null, null },
                    { 792, null, "Consumption Unit", "TARIFF_PLAN_TAX_BASIS", null, null, "Consumption Unit", 2, "CU", null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 791);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 792);

            migrationBuilder.DropColumn(
                name: "calculation_basis",
                schema: "master",
                table: "rateslabdetails");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 724,
                column: "is_delete",
                value: false);
        }
    }
}
