using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class paymentcollectionchequeclear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ifsc_code",
                schema: "trans",
                table: "payment_collection_detail",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_cleared",
                schema: "trans",
                table: "payment_collection_detail",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ifsc_code",
                schema: "trans",
                table: "consumer_advance_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ifsc_code",
                schema: "trans",
                table: "payment_collection_detail");

            migrationBuilder.DropColumn(
                name: "is_cleared",
                schema: "trans",
                table: "payment_collection_detail");

            migrationBuilder.DropColumn(
                name: "ifsc_code",
                schema: "trans",
                table: "consumer_advance_detail");
        }
    }
}
