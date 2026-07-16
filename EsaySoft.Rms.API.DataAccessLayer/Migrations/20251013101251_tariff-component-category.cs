using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffcomponentcategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "category_type",
                schema: "master",
                table: "tariffcomponent",
                type: "integer",
                nullable: true,
                defaultValue: 781);

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "sys_code", "updated_date", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 781, null, "Revenue", "TARIFF_COMPONENT_TYPE", null, null, "Revenue", 1, "REV", null, null, null },
                    { 782, null, "Tax", "TARIFF_COMPONENT_TYPE", null, null, "Tax", 2, "TAX", null, null, null },
                    { 783, null, "Rebate", "TARIFF_COMPONENT_TYPE", null, null, "Rebate", 3, "RBT", null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 781);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 782);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 783);

            migrationBuilder.DropColumn(
                name: "category_type",
                schema: "master",
                table: "tariffcomponent");
        }
    }
}
