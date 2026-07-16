using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billheadersubsidy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "total_consumtion_unit",
                schema: "trans",
                table: "billing_header",
                type: "numeric(18,3)",
                precision: 18,
                scale: 3,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "total_subsidy_amount",
                schema: "trans",
                table: "billing_header",
                type: "numeric(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 630,
                columns: new[] { "long_description", "short_description", "sys_code" },
                values: new object[] { "ACTIVE", "ACTIVE", "AC" });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "sys_code", "updated_date", "updated_by", "utility_type" },
                values: new object[] { 703, null, "Subsidy", "REBATE_TYPE", null, null, "Subsidy", 3, "Subsidy", null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 703);

            migrationBuilder.DropColumn(
                name: "total_subsidy_amount",
                schema: "trans",
                table: "billing_header");

            migrationBuilder.AlterColumn<decimal>(
                name: "total_consumtion_unit",
                schema: "trans",
                table: "billing_header",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,3)",
                oldPrecision: 18,
                oldScale: 3,
                oldNullable: true);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 630,
                columns: new[] { "long_description", "short_description", "sys_code" },
                values: new object[] { "CD", "CD", "CD" });
        }
    }
}
