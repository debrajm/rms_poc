using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billingprintfileinfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "receipt_file_name",
                schema: "trans",
                table: "billing_header",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "receipt_file_path",
                schema: "trans",
                table: "billing_header",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "receipt_file_name",
                schema: "trans",
                table: "billing_header");

            migrationBuilder.DropColumn(
                name: "receipt_file_path",
                schema: "trans",
                table: "billing_header");
        }
    }
}
