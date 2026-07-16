using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumerbillprint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_billhdrid_tariffcatid_tariffcompid",
                schema: "trans",
                table: "billing_detail");

            migrationBuilder.AddColumn<bool>(
                name: "bill_print_required",
                schema: "master",
                table: "consumer",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "ix_rebateid_billhdrid_billno_tariffcatid",
                schema: "trans",
                table: "billing_rebate_detail",
                columns: new[] { "rebate_id", "billing_header_id", "bill_no", "tariff_category_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_billhdrid_tariffcatid_tariffcompid",
                schema: "trans",
                table: "billing_detail",
                columns: new[] { "bill_header_id", "tariff_category_id", "tariff_component_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_rebateid_billhdrid_billno_tariffcatid",
                schema: "trans",
                table: "billing_rebate_detail");

            migrationBuilder.DropIndex(
                name: "ix_billhdrid_tariffcatid_tariffcompid",
                schema: "trans",
                table: "billing_detail");

            migrationBuilder.DropColumn(
                name: "bill_print_required",
                schema: "master",
                table: "consumer");

            migrationBuilder.CreateIndex(
                name: "ix_billhdrid_tariffcatid_tariffcompid",
                schema: "trans",
                table: "billing_detail",
                columns: new[] { "bill_header_id", "tariff_category_id", "tariff_component_id" });
        }
    }
}
