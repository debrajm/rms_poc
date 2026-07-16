using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class crmsremovegatewayutilitytype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gateway",
                schema: "trans",
                table: "crms_payment_info");

            migrationBuilder.DropColumn(
                name: "utility_type",
                schema: "trans",
                table: "crms_payment_info");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "gateway",
                schema: "trans",
                table: "crms_payment_info",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "utility_type",
                schema: "trans",
                table: "crms_payment_info",
                type: "text",
                nullable: true);
        }
    }
}
