using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addrateslabdetailfk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_billing_slab_detail_rate_slab_detail_id",
                schema: "trans",
                table: "billing_slab_detail",
                column: "rate_slab_detail_id");

            migrationBuilder.AddForeignKey(
                name: "billingslabdetail_rateslabdetailid_fkey",
                schema: "trans",
                table: "billing_slab_detail",
                column: "rate_slab_detail_id",
                principalSchema: "master",
                principalTable: "rate_slab_details",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "billingslabdetail_rateslabdetailid_fkey",
                schema: "trans",
                table: "billing_slab_detail");

            migrationBuilder.DropIndex(
                name: "IX_billing_slab_detail_rate_slab_detail_id",
                schema: "trans",
                table: "billing_slab_detail");
        }
    }
}
