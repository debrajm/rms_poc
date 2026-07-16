using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class securitydeposit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "security_deposit",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tariff_id = table.Column<int>(type: "integer", nullable: false),
                    supply_type_id = table.Column<int>(type: "integer", nullable: false),
                    from_load = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    to_load = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    from_date = table.Column<DateTime>(type: "date", nullable: false),
                    to_date = table.Column<DateTime>(type: "date", nullable: true),
                    amount_type_id = table.Column<int>(type: "integer", nullable: false),
                    fixed_amount = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    max_security_amount = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    load_factor_rate = table.Column<decimal>(type: "numeric(12,4)", nullable: false),
                    month_count = table.Column<int>(type: "integer", nullable: false),
                    expression = table.Column<string>(type: "text", nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pkey_security_deposit", x => x.id);
                    table.ForeignKey(
                        name: "fk_security_deposit_supplytype",
                        column: x => x.supply_type_id,
                        principalSchema: "master",
                        principalTable: "supply_type",
                        principalColumn: "supply_type_id");
                    table.ForeignKey(
                        name: "fk_security_deposit_tariffcategory",
                        column: x => x.tariff_id,
                        principalSchema: "master",
                        principalTable: "tariff_category",
                        principalColumn: "tariff_category_id");
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "special_code", "sys_code", "updated_on", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 801, null, "Fixed Amount", "SECURITY_DEPOSIT_TYPE", null, null, "Fixed Amount", 1, null, "FIXAMT", null, null, null },
                    { 802, null, "Formula Based", "SECURITY_DEPOSIT_TYPE", null, null, "Formula Based", 2, null, "FORMULA", null, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_security_deposit_supply_type_id",
                schema: "master",
                table: "security_deposit",
                column: "supply_type_id");

            migrationBuilder.CreateIndex(
                name: "uk_security_deposit",
                schema: "master",
                table: "security_deposit",
                columns: new[] { "tariff_id", "supply_type_id", "from_load", "to_load", "from_date", "to_date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "security_deposit",
                schema: "master");

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 801);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 802);
        }
    }
}
