using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumernosetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "consumerno_setup",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    company_id = table.Column<int>(type: "integer", nullable: false),
                    service_id = table.Column<int>(type: "integer", nullable: false),
                    utility_id = table.Column<int>(type: "integer", nullable: false),
                    start_number = table.Column<int>(type: "integer", nullable: false),
                    incremented_by = table.Column<int>(type: "integer", nullable: false),
                    total_length = table.Column<int>(type: "integer", nullable: false),
                    is_zero_padding = table.Column<bool>(type: "boolean", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pkey_consumerno_setup", x => x.id);
                    table.ForeignKey(
                        name: "fk_consumerno_setup_company",
                        column: x => x.company_id,
                        principalSchema: "master",
                        principalTable: "company",
                        principalColumn: "company_id");
                    table.ForeignKey(
                        name: "fk_consumerno_setup_service",
                        column: x => x.service_id,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "service_id");
                    table.ForeignKey(
                        name: "fk_consumerno_setup_utility",
                        column: x => x.utility_id,
                        principalSchema: "master",
                        principalTable: "utility",
                        principalColumn: "utility_id");
                });

            migrationBuilder.CreateTable(
                name: "consumerno_setup_detail",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumerno_setup_id = table.Column<int>(type: "integer", nullable: false),
                    field_type_id = table.Column<int>(type: "integer", nullable: false),
                    field_length = table.Column<int>(type: "integer", nullable: false),
                    sequence_no = table.Column<int>(type: "integer", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pkey_consumerno_setup_detail", x => x.id);
                    table.ForeignKey(
                        name: "fk_consumerno_setup_detail_consumerno_setup",
                        column: x => x.consumerno_setup_id,
                        principalSchema: "master",
                        principalTable: "consumerno_setup",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_consumerno_setup_detail_hierarchynomenclature",
                        column: x => x.field_type_id,
                        principalSchema: "master",
                        principalTable: "hierarchy_nomenclature",
                        principalColumn: "hierarchy_nomenclature_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_consumerno_setup_service_id",
                schema: "master",
                table: "consumerno_setup",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumerno_setup_utility_id",
                schema: "master",
                table: "consumerno_setup",
                column: "utility_id");

            migrationBuilder.CreateIndex(
                name: "uk_consumerno_setup_company_service_utility",
                schema: "master",
                table: "consumerno_setup",
                columns: new[] { "company_id", "service_id", "utility_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_consumerno_setup_detail_field_type_id",
                schema: "master",
                table: "consumerno_setup_detail",
                column: "field_type_id");

            migrationBuilder.CreateIndex(
                name: "uk_consumerno_setup_detail",
                schema: "master",
                table: "consumerno_setup_detail",
                columns: new[] { "consumerno_setup_id", "field_type_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "consumerno_setup_detail",
                schema: "master");

            migrationBuilder.DropTable(
                name: "consumerno_setup",
                schema: "master");
        }
    }
}
