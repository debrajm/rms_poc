using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class meterstatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 449,
                columns: new[] { "longdescription", "shortdescription", "syscode" },
                values: new object[] { "AVAILABLE", "AVAILABLE", "AVAILABLE" });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[] { 450, null, "DEFECTIVE", "METER_STATUS", null, null, "DEFECTIVE", 3, "DEFECTIVE", null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 450);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 449,
                columns: new[] { "longdescription", "shortdescription", "syscode" },
                values: new object[] { "NOT INSTALLED", "NOT INSTALLED", "NOTINSTALLED" });
        }
    }
}
