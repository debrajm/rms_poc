using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class crmspaymentconsumerid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "consumer_id",
                schema: "trans",
                table: "crms_payment_info",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "reference_no",
                schema: "trans",
                table: "crms_payment_info",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_crms_payment_info_consumer_id",
                schema: "trans",
                table: "crms_payment_info",
                column: "consumer_id");

            migrationBuilder.AddForeignKey(
                name: "fk_crms_payment_info_consumer_id",
                schema: "trans",
                table: "crms_payment_info",
                column: "consumer_id",
                principalSchema: "master",
                principalTable: "consumer",
                principalColumn: "consumerid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_crms_payment_info_consumer_id",
                schema: "trans",
                table: "crms_payment_info");

            migrationBuilder.DropIndex(
                name: "IX_crms_payment_info_consumer_id",
                schema: "trans",
                table: "crms_payment_info");

            migrationBuilder.DropColumn(
                name: "consumer_id",
                schema: "trans",
                table: "crms_payment_info");

            migrationBuilder.DropColumn(
                name: "reference_no",
                schema: "trans",
                table: "crms_payment_info");
        }
    }
}
