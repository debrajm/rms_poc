using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumersupplyconnectiontype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                           @"update master.consumer_supply_info csi
	                                set category_id = tc.category_id,
		                                connection_type_id = tc.supply_type_id,
		                                payment_type_id = tc.prepaid_postpaid_type 
                                from master.tariff_category tc
                                where tc.tariff_category_id = csi.tariff_id;");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_supply_info_connection_type_id",
                schema: "master",
                table: "consumer_supply_info",
                column: "connection_type_id");

            migrationBuilder.AddForeignKey(
                name: "consumersupplyinfo_connectiontypeid_fkey",
                schema: "master",
                table: "consumer_supply_info",
                column: "connection_type_id",
                principalSchema: "master",
                principalTable: "supply_type",
                principalColumn: "supply_type_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "consumersupplyinfo_connectiontypeid_fkey",
                schema: "master",
                table: "consumer_supply_info");

            migrationBuilder.DropIndex(
                name: "IX_consumer_supply_info_connection_type_id",
                schema: "master",
                table: "consumer_supply_info");
        }
    }
}
