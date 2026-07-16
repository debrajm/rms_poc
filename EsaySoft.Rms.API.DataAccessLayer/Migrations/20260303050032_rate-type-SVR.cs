using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class ratetypeSVR : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "utility_altid",
                schema: "master",
                table: "utility");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 105,
                columns: new[] { "long_description", "short_description", "sys_code" },
                values: new object[] { "Slab Variable Rate", "SVR", "SVR" });

            migrationBuilder.InsertData(
                schema: "master",
                table: "utility",
                columns: new[] { "utility_id", "created_on", "created_by", "is_active", "updated_on", "updated_by", "utility_long_desc", "utility_short_desc", "utility_syscode" },
                values: new object[,]
                {
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin", true, null, null, "Electricity", "Electricity", "Electricity" },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin", true, null, null, "Water", "Water", "Water" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "utility",
                keyColumn: "utility_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "utility",
                keyColumn: "utility_id",
                keyValue: 3);

            migrationBuilder.AddColumn<Guid>(
                name: "utility_altid",
                schema: "master",
                table: "utility",
                type: "uuid",
                nullable: false,
                defaultValueSql: "uuid_generate_v4()");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 105,
                columns: new[] { "long_description", "short_description", "sys_code" },
                values: new object[] { "Rebate Rate", "RR", "RR" });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "utility",
                keyColumn: "utility_id",
                keyValue: 1,
                column: "utility_altid",
                value: new Guid("28bee5c7-fbd3-409d-bb94-bca767a4b56a"));
        }
    }
}
