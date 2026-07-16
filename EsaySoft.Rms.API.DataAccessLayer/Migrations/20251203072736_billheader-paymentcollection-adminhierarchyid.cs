using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billheaderpaymentcollectionadminhierarchyid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "payment_collection_archival",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(
                @"UPDATE trans.billing_header bh
                        SET admin_hierarchy_id = c.admin_hierarchy_id
                        FROM master.consumer c
                        WHERE bh.consumer_id  = c.consumer_id
                          AND (bh.admin_hierarchy_id IS NULL OR bh.admin_hierarchy_id <> c.admin_hierarchy_id);");

            migrationBuilder.Sql(
                    @"UPDATE trans.payment_collection pc
                            SET admin_hierarchy_id = bh.admin_hierarchy_id
                            FROM trans.billing_header bh
                            WHERE pc.billing_header_id = bh.id
                              AND (pc.admin_hierarchy_id IS NULL OR pc.admin_hierarchy_id <> bh.admin_hierarchy_id);");

            migrationBuilder.CreateIndex(
                name: "IX_payment_collection_admin_hierarchy_id",
                schema: "trans",
                table: "payment_collection",
                column: "admin_hierarchy_id");

            migrationBuilder.CreateIndex(
                name: "IX_billing_header_admin_hierarchy_id",
                schema: "trans",
                table: "billing_header",
                column: "admin_hierarchy_id");

            migrationBuilder.AddForeignKey(
                name: "billing_header_adminhierarchyid_fkey",
                schema: "trans",
                table: "billing_header",
                column: "admin_hierarchy_id",
                principalSchema: "master",
                principalTable: "admin_hierarchy",
                principalColumn: "admin_hierarchy_id");

            migrationBuilder.AddForeignKey(
                name: "fk_paymentcollection_adminhierarchy",
                schema: "trans",
                table: "payment_collection",
                column: "admin_hierarchy_id",
                principalSchema: "master",
                principalTable: "admin_hierarchy",
                principalColumn: "admin_hierarchy_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "billing_header_adminhierarchyid_fkey",
                schema: "trans",
                table: "billing_header");

            migrationBuilder.DropForeignKey(
                name: "fk_paymentcollection_adminhierarchy",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropIndex(
                name: "IX_payment_collection_admin_hierarchy_id",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropIndex(
                name: "IX_billing_header_admin_hierarchy_id",
                schema: "trans",
                table: "billing_header");

            migrationBuilder.DropColumn(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "billing_header");
        }
    }
}
