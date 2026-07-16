using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billnouniqueindex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "consumer_consumer_no_key",
                schema: "master",
                table: "consumer",
                column: "consumer_no",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_billing_header_bill_no",
                schema: "trans",
                table: "billing_header",
                column: "bill_no",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "consumer_consumer_no_key",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropIndex(
                name: "ix_billing_header_bill_no",
                schema: "trans",
                table: "billing_header");
        }
    }
}
