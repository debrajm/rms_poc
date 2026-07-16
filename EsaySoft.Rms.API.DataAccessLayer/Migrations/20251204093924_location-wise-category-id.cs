using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class locationwisecategoryid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary");

            migrationBuilder.AddColumn<int>(
                name: "category_id",
                schema: "trans",
                table: "location_wise_process_summary",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary",
                columns: new[] { "admin_hierarchy_id", "finyear_id", "finyear_detail_id", "billing_group_id", "category_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary");

            migrationBuilder.DropColumn(
                name: "category_id",
                schema: "trans",
                table: "location_wise_process_summary");

            migrationBuilder.CreateIndex(
                name: "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary",
                columns: new[] { "admin_hierarchy_id", "finyear_id", "finyear_detail_id" },
                unique: true);
        }
    }
}
