using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addtariffidlocationcount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary");

            migrationBuilder.Sql(@"truncate table trans.location_wise_process_summary;");

            migrationBuilder.AddColumn<int>(
                name: "tariff_id",
                schema: "trans",
                table: "location_wise_process_summary",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_location_wise_process_summary_tariff_id",
                schema: "trans",
                table: "location_wise_process_summary",
                column: "tariff_id");

            migrationBuilder.CreateIndex(
                name: "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary",
                columns: new[] { "admin_hierarchy_id", "finyear_id", "finyear_detail_id", "billing_group_id", "category_id", "tariff_id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_location_wise_process_summary_tariff_id",
                schema: "trans",
                table: "location_wise_process_summary",
                column: "tariff_id",
                principalSchema: "master",
                principalTable: "tariff_category",
                principalColumn: "tariff_category_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_location_wise_process_summary_tariff_id",
                schema: "trans",
                table: "location_wise_process_summary");

            migrationBuilder.DropIndex(
                name: "IX_location_wise_process_summary_tariff_id",
                schema: "trans",
                table: "location_wise_process_summary");

            migrationBuilder.DropIndex(
                name: "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary");

            migrationBuilder.DropColumn(
                name: "tariff_id",
                schema: "trans",
                table: "location_wise_process_summary");

            migrationBuilder.CreateIndex(
                name: "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary",
                columns: new[] { "admin_hierarchy_id", "finyear_id", "finyear_detail_id", "billing_group_id", "category_id" },
                unique: true);
        }
    }
}
