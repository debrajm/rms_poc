using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumerconnectionpurpose : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "connection_purpose_id",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_consumer_connection_purpose_id",
                schema: "master",
                table: "consumer",
                column: "connection_purpose_id");

            migrationBuilder.AddForeignKey(
                name: "consumer_connection_purpose_id_fkey",
                schema: "master",
                table: "consumer",
                column: "connection_purpose_id",
                principalSchema: "master",
                principalTable: "connection_purpose",
                principalColumn: "id");

            // Populate billing_header_id from billing_header using PostgreSQL-compatible UPDATE ... FROM syntax.
            migrationBuilder.Sql(
                @"UPDATE trans.payment_collection_detail pc
                        SET billing_header_id = bh.id
                        FROM trans.billing_header bh
                        WHERE pc.bill_refid = bh.bill_no
                          AND (pc.billing_header_id IS NULL OR pc.billing_header_id <> bh.id);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "consumer_connection_purpose_id_fkey",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropIndex(
                name: "IX_consumer_connection_purpose_id",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "connection_purpose_id",
                schema: "master",
                table: "consumer");
        }
    }
}
