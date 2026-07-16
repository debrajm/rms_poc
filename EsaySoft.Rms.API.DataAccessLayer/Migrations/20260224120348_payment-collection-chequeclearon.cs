using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class paymentcollectionchequeclearon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "cleared_on",
                schema: "trans",
                table: "payment_collection_detail",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "cleared_on",
                schema: "trans",
                table: "consumer_advance_detail",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_cleared",
                schema: "trans",
                table: "consumer_advance_detail",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cleared_on",
                schema: "trans",
                table: "payment_collection_detail");

            migrationBuilder.DropColumn(
                name: "cleared_on",
                schema: "trans",
                table: "consumer_advance_detail");

            migrationBuilder.DropColumn(
                name: "is_cleared",
                schema: "trans",
                table: "consumer_advance_detail");
        }
    }
}
