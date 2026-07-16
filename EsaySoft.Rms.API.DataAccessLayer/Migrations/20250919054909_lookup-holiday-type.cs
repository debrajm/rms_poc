using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class lookupholidaytype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 425,
                column: "is_delete",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 425,
                column: "is_delete",
                value: false);
        }
    }
}
