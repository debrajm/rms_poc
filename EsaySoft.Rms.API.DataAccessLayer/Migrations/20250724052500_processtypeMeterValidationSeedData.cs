using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class processtypeMeterValidationSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "apiname", "apitype" },
                values: new object[] { "/api/MeterDataValidation/RunMeterDataValidationProcess", "POST" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "apiname", "apitype" },
                values: new object[] { "", "" });
        }
    }
}
