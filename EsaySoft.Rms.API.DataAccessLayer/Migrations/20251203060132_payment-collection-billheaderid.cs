using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class paymentcollectionbillheaderid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "circle_id",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "region_id",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "section_id",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.AddColumn<long>(
                name: "billing_header_id",
                schema: "trans",
                table: "payment_collection_detail",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "billing_header_id",
                schema: "trans",
                table: "payment_collection",
                type: "bigint",
                nullable: true);

            // Populate billing_header_id from billing_header using PostgreSQL-compatible UPDATE ... FROM syntax.
            migrationBuilder.Sql(
                            @"UPDATE trans.payment_collection pc
                            SET billing_header_id = bh.id
                            FROM trans.billing_header bh
                            WHERE pc.bill_refid = bh.bill_no
                                AND (pc.billing_header_id IS NULL OR pc.billing_header_id <> bh.id);");

            // Populate billing_header_id from billing_header using PostgreSQL-compatible UPDATE ... FROM syntax.
            migrationBuilder.Sql(
                @"UPDATE trans.payment_collection_detail pc
                        SET billing_header_id = bh.id
                        FROM trans.billing_header bh
                        WHERE pc.bill_refid = bh.bill_no
                          AND (pc.billing_header_id IS NULL OR pc.billing_header_id <> bh.id);");

            migrationBuilder.CreateIndex(
                name: "idx_payment_collection_detail_bill_refid",
                schema: "trans",
                table: "payment_collection_detail",
                column: "bill_refid");

            migrationBuilder.CreateIndex(
                name: "idx_payment_collection_detail_billing_header_id",
                schema: "trans",
                table: "payment_collection_detail",
                column: "billing_header_id");

            migrationBuilder.CreateIndex(
                name: "idx_payment_collection_bill_refid",
                schema: "trans",
                table: "payment_collection",
                column: "bill_refid");

            migrationBuilder.CreateIndex(
                name: "idx_payment_collection_billing_header_id",
                schema: "trans",
                table: "payment_collection",
                column: "billing_header_id");

            migrationBuilder.AddForeignKey(
                name: "fk_paymentcollection_billingheader",
                schema: "trans",
                table: "payment_collection",
                column: "billing_header_id",
                principalSchema: "trans",
                principalTable: "billing_header",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_paymentcollectiondetails_billingheader",
                schema: "trans",
                table: "payment_collection_detail",
                column: "billing_header_id",
                principalSchema: "trans",
                principalTable: "billing_header",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_paymentcollection_billingheader",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropForeignKey(
                name: "fk_paymentcollectiondetails_billingheader",
                schema: "trans",
                table: "payment_collection_detail");

            migrationBuilder.DropIndex(
                name: "idx_payment_collection_detail_bill_refid",
                schema: "trans",
                table: "payment_collection_detail");

            migrationBuilder.DropIndex(
                name: "idx_payment_collection_detail_billing_header_id",
                schema: "trans",
                table: "payment_collection_detail");

            migrationBuilder.DropIndex(
                name: "idx_payment_collection_bill_refid",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropIndex(
                name: "idx_payment_collection_billing_header_id",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "billing_header_id",
                schema: "trans",
                table: "payment_collection_detail");

            migrationBuilder.DropColumn(
                name: "billing_header_id",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.AddColumn<int>(
                name: "circle_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "region_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "section_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true);
        }
    }
}
