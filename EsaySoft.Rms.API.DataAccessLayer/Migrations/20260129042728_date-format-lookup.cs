using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class dateformatlookup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "special_code", "sys_code", "updated_on", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 821, null, "dd/MM/yyyy", "DATE_FORMAT", null, null, "dd/MM/yyyy", 1, null, "DDMMYYYY", null, null, null },
                    { 822, null, "MM/dd/yyyy", "DATE_FORMAT", null, null, "MM/dd/yyyy", 2, null, "MMDDYYYY", null, null, null },
                    { 823, null, "yyyy/MM/dd", "DATE_FORMAT", null, null, "yyyy/MM/dd", 3, null, "YYYYMMDD", null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 821);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 822);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 823);
        }
    }
}
