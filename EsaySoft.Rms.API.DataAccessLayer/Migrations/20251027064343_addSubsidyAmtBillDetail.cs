using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addSubsidyAmtBillDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "subsidy_amount",
                schema: "trans",
                table: "billing_rebate_detail",
                type: "numeric(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "component_subsidy_amount",
                schema: "trans",
                table: "billing_detail",
                type: "numeric(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "subsidy_amount",
                schema: "trans",
                table: "billing_rebate_detail");

            migrationBuilder.DropColumn(
                name: "component_subsidy_amount",
                schema: "trans",
                table: "billing_detail");
        }
    }
}
