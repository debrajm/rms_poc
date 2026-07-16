using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class dropheaderidslabdetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_billing_slab_detail_billing_header_BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail");

            migrationBuilder.DropIndex(
                name: "IX_billing_slab_detail_BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail");

            migrationBuilder.DropColumn(
                name: "BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_billing_slab_detail_BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail",
                column: "BillingHeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_billing_slab_detail_billing_header_BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail",
                column: "BillingHeaderId",
                principalSchema: "trans",
                principalTable: "billing_header",
                principalColumn: "id");
        }
    }
}
