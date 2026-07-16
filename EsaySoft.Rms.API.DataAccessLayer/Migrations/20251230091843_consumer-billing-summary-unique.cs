using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumerbillingsummaryunique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_consumer_billing_summary_consumer_id1",
                schema: "trans",
                table: "consumer_billing_summary");

            migrationBuilder.CreateIndex(
                name: "ix_consumer_billing_summary_consumer_id1",
                schema: "trans",
                table: "consumer_billing_summary",
                column: "consumer_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_consumer_billing_summary_consumer_id1",
                schema: "trans",
                table: "consumer_billing_summary");

            migrationBuilder.CreateIndex(
                name: "ix_consumer_billing_summary_consumer_id1",
                schema: "trans",
                table: "consumer_billing_summary",
                column: "consumer_id");
        }
    }
}
