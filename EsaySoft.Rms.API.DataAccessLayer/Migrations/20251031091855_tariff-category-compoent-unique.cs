using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffcategorycompoentunique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tariffcategorytariffcomponent_tariffcategoryid",
                schema: "master",
                table: "tariffcategorytariffcomponent");

            migrationBuilder.CreateIndex(
                name: "ix_tariffcategorytariffcomponent_componentid_categoryid",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                columns: new[] { "tariffcategoryid", "tariffcomponentid" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_tariffcategorytariffcomponent_componentid_categoryid",
                schema: "master",
                table: "tariffcategorytariffcomponent");

            migrationBuilder.CreateIndex(
                name: "IX_tariffcategorytariffcomponent_tariffcategoryid",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                column: "tariffcategoryid");
        }
    }
}
