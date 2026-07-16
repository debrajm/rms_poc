using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addFKconsumeridConsumertariffcategorysupplytype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_consumertariffcategorysupplytype_consumerid",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                column: "consumerid");

            migrationBuilder.AddForeignKey(
                name: "consumertariffcompsupplytype_consumerid_fkey",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                column: "consumerid",
                principalSchema: "master",
                principalTable: "consumer",
                principalColumn: "consumerid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "consumertariffcompsupplytype_consumerid_fkey",
                schema: "master",
                table: "consumertariffcategorysupplytype");

            migrationBuilder.DropIndex(
                name: "IX_consumertariffcategorysupplytype_consumerid",
                schema: "master",
                table: "consumertariffcategorysupplytype");
        }
    }
}
