using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billingsummarytablelastpaidamount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "last_paid_admount",
                schema: "trans",
                table: "consumer_billing_summary",
                newName: "last_paid_amount");

            migrationBuilder.AlterColumn<decimal>(
                name: "last_meter_reading",
                schema: "trans",
                table: "consumer_billing_summary",
                type: "numeric(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,3)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "last_consume_unit",
                schema: "trans",
                table: "consumer_billing_summary");

            migrationBuilder.RenameColumn(
                name: "last_paid_amount",
                schema: "trans",
                table: "consumer_billing_summary",
                newName: "last_paid_admount");

            migrationBuilder.AlterColumn<decimal>(
                name: "last_meter_reading",
                schema: "trans",
                table: "consumer_billing_summary",
                type: "numeric(18,3)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,3)",
                oldNullable: true);
        }
    }
}
