using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffcategorydueday : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tariff_category_altid",
                schema: "master",
                table: "tariff_category");

            migrationBuilder.AddColumn<int>(
                name: "due_date_basis",
                schema: "master",
                table: "tariff_category",
                type: "integer",
                nullable: false,
                defaultValue: 871);

            migrationBuilder.AddColumn<int>(
                name: "due_day",
                schema: "master",
                table: "tariff_category",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "special_code", "sys_code", "updated_on", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 871, null, "Same Month Last Date", "DUE_DATE_TYPE", null, null, "Same Month Last Date", 1, null, "SAMMON", null, null, null },
                    { 872, null, "Fixed Date", "DUE_DATE_TYPE", null, null, "Fixed Date", 2, null, "FIXDATE", null, null, null },
                    { 873, null, "Bill Wise Relative Date", "DUE_DATE_TYPE", null, null, "Bill Wise Relative Date", 3, null, "RELDATE", null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 871);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 872);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 873);

            migrationBuilder.DropColumn(
                name: "due_date_basis",
                schema: "master",
                table: "tariff_category");

            migrationBuilder.DropColumn(
                name: "due_day",
                schema: "master",
                table: "tariff_category");

            migrationBuilder.AddColumn<Guid>(
                name: "tariff_category_altid",
                schema: "master",
                table: "tariff_category",
                type: "uuid",
                nullable: true);
        }
    }
}
