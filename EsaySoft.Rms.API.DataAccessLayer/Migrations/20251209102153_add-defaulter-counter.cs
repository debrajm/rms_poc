using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class adddefaultercounter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "defaulter_count",
                schema: "trans",
                table: "location_wise_process_summary",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<decimal>(
                name: "total_defaulter_amount",
                schema: "trans",
                table: "location_wise_process_summary",
                type: "numeric(18,3)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "defaulter_count",
                schema: "trans",
                table: "location_wise_process_summary");

            migrationBuilder.DropColumn(
                name: "total_defaulter_amount",
                schema: "trans",
                table: "location_wise_process_summary");
        }
    }
}
