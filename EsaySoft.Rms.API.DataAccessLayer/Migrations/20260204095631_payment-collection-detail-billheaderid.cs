using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class paymentcollectiondetailbillheaderid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Populate billing_header_id from billing_header using PostgreSQL-compatible UPDATE ... FROM syntax.
            migrationBuilder.Sql(
                @"UPDATE trans.payment_collection_detail pc
                        SET billing_header_id = bh.id
                        FROM trans.billing_header bh
                        WHERE pc.bill_refid = bh.bill_no
                          AND (pc.billing_header_id IS NULL OR pc.billing_header_id <> bh.id);");

            migrationBuilder.AlterColumn<long>(
                name: "billing_header_id",
                schema: "trans",
                table: "payment_collection_detail",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "billing_header_id",
                schema: "trans",
                table: "payment_collection_detail",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");
        }
    }
}
