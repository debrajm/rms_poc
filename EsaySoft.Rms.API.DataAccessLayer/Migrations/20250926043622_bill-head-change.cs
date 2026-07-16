using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billheadchange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "generatebillslabdetail_billhdrid_fkey",
                schema: "trans",
                table: "billing_slab_detail");

            migrationBuilder.DropIndex(
                name: "ix_billdetailid_billhdrid",
                schema: "trans",
                table: "billing_slab_detail");

            migrationBuilder.DropPrimaryKey(
                name: "pk_billing_relate_detail_id",
                schema: "trans",
                table: "billing_relate_detail");

            migrationBuilder.DropColumn(
                name: "is_amfc_add",
                schema: "trans",
                table: "billing_header");

            migrationBuilder.DropColumn(
                name: "is_mmfc_add",
                schema: "trans",
                table: "billing_header");

            migrationBuilder.RenameTable(
                name: "billing_relate_detail",
                schema: "trans",
                newName: "billing_rebate_detail",
                newSchema: "trans");

            migrationBuilder.RenameColumn(
                name: "billing_header_id",
                schema: "trans",
                table: "billing_slab_detail",
                newName: "BillingHeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_billing_slab_detail_billing_header_id",
                schema: "trans",
                table: "billing_slab_detail",
                newName: "IX_billing_slab_detail_BillingHeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_billing_relate_detail_tariff_category_id",
                schema: "trans",
                table: "billing_rebate_detail",
                newName: "IX_billing_rebate_detail_tariff_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_billing_relate_detail_billing_header_id",
                schema: "trans",
                table: "billing_rebate_detail",
                newName: "IX_billing_rebate_detail_billing_header_id");

            migrationBuilder.AlterColumn<long>(
                name: "BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "pk_billing_rebate_detail_id",
                schema: "trans",
                table: "billing_rebate_detail",
                column: "rebate_detail_id");

            migrationBuilder.CreateIndex(
                name: "ix_billdetailid_billhdrid",
                schema: "trans",
                table: "billing_slab_detail",
                columns: new[] { "bill_detail_id", "bill_no" });

            migrationBuilder.AddForeignKey(
                name: "FK_billing_slab_detail_billing_header_BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail",
                column: "BillingHeaderId",
                principalSchema: "trans",
                principalTable: "billing_header",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_billing_slab_detail_billing_header_BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail");

            migrationBuilder.DropIndex(
                name: "ix_billdetailid_billhdrid",
                schema: "trans",
                table: "billing_slab_detail");

            migrationBuilder.DropPrimaryKey(
                name: "pk_billing_rebate_detail_id",
                schema: "trans",
                table: "billing_rebate_detail");

            migrationBuilder.RenameTable(
                name: "billing_rebate_detail",
                schema: "trans",
                newName: "billing_relate_detail",
                newSchema: "trans");

            migrationBuilder.RenameColumn(
                name: "BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail",
                newName: "billing_header_id");

            migrationBuilder.RenameIndex(
                name: "IX_billing_slab_detail_BillingHeaderId",
                schema: "trans",
                table: "billing_slab_detail",
                newName: "IX_billing_slab_detail_billing_header_id");

            migrationBuilder.RenameIndex(
                name: "IX_billing_rebate_detail_tariff_category_id",
                schema: "trans",
                table: "billing_relate_detail",
                newName: "IX_billing_relate_detail_tariff_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_billing_rebate_detail_billing_header_id",
                schema: "trans",
                table: "billing_relate_detail",
                newName: "IX_billing_relate_detail_billing_header_id");

            migrationBuilder.AlterColumn<long>(
                name: "billing_header_id",
                schema: "trans",
                table: "billing_slab_detail",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<bool>(
                name: "is_amfc_add",
                schema: "trans",
                table: "billing_header",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_mmfc_add",
                schema: "trans",
                table: "billing_header",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "pk_billing_relate_detail_id",
                schema: "trans",
                table: "billing_relate_detail",
                column: "rebate_detail_id");

            migrationBuilder.CreateIndex(
                name: "ix_billdetailid_billhdrid",
                schema: "trans",
                table: "billing_slab_detail",
                columns: new[] { "bill_detail_id", "billing_header_id" });

            migrationBuilder.AddForeignKey(
                name: "generatebillslabdetail_billhdrid_fkey",
                schema: "trans",
                table: "billing_slab_detail",
                column: "billing_header_id",
                principalSchema: "trans",
                principalTable: "billing_header",
                principalColumn: "id");
        }
    }
}
