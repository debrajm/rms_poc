using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class altertablecompanycurrencycode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "currency",
                keyColumn: "currencyid",
                keyValue: 2,
                column: "currencycode",
                value: "AZN");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "currency",
                keyColumn: "currencyid",
                keyValue: 2,
                column: "currencycode",
                value: "Manat");
        }
    }
}
