using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffapplicableon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ServiceStartDate",
                schema: "master",
                table: "consumer_supply_info",
                newName: "service_start_date");

            migrationBuilder.AddColumn<DateTime>(
                name: "tariff_applicable_on",
                schema: "master",
                table: "consumer_supply_info",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "billing_group_id",
                schema: "trans",
                table: "consumer_process_summary",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_consumer_supply_info_tariff_id",
                schema: "master",
                table: "consumer_supply_info",
                column: "tariff_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_process_summary_billing_group_id",
                schema: "trans",
                table: "consumer_process_summary",
                column: "billing_group_id");

            migrationBuilder.AddForeignKey(
                name: "fk_consumer_process_summary_billing_group_id",
                schema: "trans",
                table: "consumer_process_summary",
                column: "billing_group_id",
                principalSchema: "master",
                principalTable: "billing_group",
                principalColumn: "billing_group_id");

            migrationBuilder.AddForeignKey(
                name: "consumersupplyinfo_tariffid_fkey",
                schema: "master",
                table: "consumer_supply_info",
                column: "tariff_id",
                principalSchema: "master",
                principalTable: "tariff_category",
                principalColumn: "tariff_category_id");

            migrationBuilder.Sql("UPDATE master.Consumer_Supply_Info SET tariff_applicable_on = service_start_date WHERE tariff_applicable_on IS NULL");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_consumer_process_summary_billing_group_id",
                schema: "trans",
                table: "consumer_process_summary");

            migrationBuilder.DropForeignKey(
                name: "consumersupplyinfo_tariffid_fkey",
                schema: "master",
                table: "consumer_supply_info");

            migrationBuilder.DropIndex(
                name: "IX_consumer_supply_info_tariff_id",
                schema: "master",
                table: "consumer_supply_info");

            migrationBuilder.DropIndex(
                name: "IX_consumer_process_summary_billing_group_id",
                schema: "trans",
                table: "consumer_process_summary");

            migrationBuilder.DropColumn(
                name: "tariff_applicable_on",
                schema: "master",
                table: "consumer_supply_info");

            migrationBuilder.DropColumn(
                name: "billing_group_id",
                schema: "trans",
                table: "consumer_process_summary");

            migrationBuilder.RenameColumn(
                name: "service_start_date",
                schema: "master",
                table: "consumer_supply_info",
                newName: "ServiceStartDate");
        }
    }
}
