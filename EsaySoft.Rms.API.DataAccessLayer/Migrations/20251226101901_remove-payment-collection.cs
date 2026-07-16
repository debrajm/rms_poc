using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class removepaymentcollection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_paymentcollection_fileid",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropIndex(
                name: "IX_payment_collection_fileid",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "cheque_date",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "cheque_no",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "drawee_bank",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "fileid",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "gateway",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "payment_collection_date",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "payment_mode",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "receipt_refno",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "trasaction_date",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "trasaction_no",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropColumn(
                name: "utility_type",
                schema: "trans",
                table: "payment_collection");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "cheque_date",
                schema: "trans",
                table: "payment_collection",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cheque_no",
                schema: "trans",
                table: "payment_collection",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "drawee_bank",
                schema: "trans",
                table: "payment_collection",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "fileid",
                schema: "trans",
                table: "payment_collection",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gateway",
                schema: "trans",
                table: "payment_collection",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "payment_collection_date",
                schema: "trans",
                table: "payment_collection",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "payment_mode",
                schema: "trans",
                table: "payment_collection",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "receipt_refno",
                schema: "trans",
                table: "payment_collection",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "trasaction_date",
                schema: "trans",
                table: "payment_collection",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trasaction_no",
                schema: "trans",
                table: "payment_collection",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "utility_type",
                schema: "trans",
                table: "payment_collection",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_payment_collection_fileid",
                schema: "trans",
                table: "payment_collection",
                column: "fileid");

            migrationBuilder.AddForeignKey(
                name: "fk_paymentcollection_fileid",
                schema: "trans",
                table: "payment_collection",
                column: "fileid",
                principalSchema: "trans",
                principalTable: "file_details",
                principalColumn: "file_id");
        }
    }
}
