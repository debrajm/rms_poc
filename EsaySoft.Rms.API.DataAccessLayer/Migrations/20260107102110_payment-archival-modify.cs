using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class paymentarchivalmodify : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cheque_date",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "cheque_no",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "drawee_bank",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "gateway",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "payment_collection_date",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "payment_mode",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "trasaction_date",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "trasaction_no",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "utility_type",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "AdminHierarchyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AdminHierarchyId",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "admin_hierarchy_id");

            migrationBuilder.AddColumn<DateTime>(
                name: "cheque_date",
                schema: "trans",
                table: "payment_collection_archival",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cheque_no",
                schema: "trans",
                table: "payment_collection_archival",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "drawee_bank",
                schema: "trans",
                table: "payment_collection_archival",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gateway",
                schema: "trans",
                table: "payment_collection_archival",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "payment_collection_date",
                schema: "trans",
                table: "payment_collection_archival",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "payment_mode",
                schema: "trans",
                table: "payment_collection_archival",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "trasaction_date",
                schema: "trans",
                table: "payment_collection_archival",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trasaction_no",
                schema: "trans",
                table: "payment_collection_archival",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "utility_type",
                schema: "trans",
                table: "payment_collection_archival",
                type: "text",
                nullable: true);
        }
    }
}
