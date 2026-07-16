using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class crmpaymentinfocreatedby : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "crms_payment_info",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "crms_payment_info",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "crms_payment_info",
                newName: "created_on");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "crms_payment_info",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "crms_payment_info",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "crms_payment_info",
                newName: "createdon");
        }
    }
}
