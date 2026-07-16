using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billcancelreasonchange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 221,
                columns: new[] { "longdescription", "shortdescription", "syscode" },
                values: new object[] { "Incorrect meter reading", "Incorrect meter reading", "INCORRECTMTRREADING" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 221,
                columns: new[] { "longdescription", "shortdescription", "syscode" },
                values: new object[] { "Incorrect customer details", "Incorrect customer", "INCORRECTCUST" });
        }
    }
}
