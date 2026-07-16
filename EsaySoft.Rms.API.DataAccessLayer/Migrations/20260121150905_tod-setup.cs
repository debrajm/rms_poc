using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class todsetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tod_meter_config_detail",
                schema: "master");

            migrationBuilder.DropTable(
                name: "tod_meter_config",
                schema: "master");

            migrationBuilder.CreateTable(
                name: "tod_setup",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tod_sys_code = table.Column<string>(type: "text", nullable: false),
                    tod_short_desc = table.Column<string>(type: "text", nullable: false),
                    tod_long_desc = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pkey_tod_setup", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tod_setup_detail",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tod_setup_id = table.Column<int>(type: "integer", nullable: false),
                    effective_from = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    effective_to = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    duration = table.Column<int>(type: "integer", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pkey_tod_setup_detail", x => x.id);
                    table.ForeignKey(
                        name: "fk_tod_setup_detail_tod_setup",
                        column: x => x.tod_setup_id,
                        principalSchema: "master",
                        principalTable: "tod_setup",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "uk_tod_setup_detail",
                schema: "master",
                table: "tod_setup_detail",
                columns: new[] { "tod_setup_id", "effective_from", "effective_to", "start_time", "end_time" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tod_setup_detail",
                schema: "master");

            migrationBuilder.DropTable(
                name: "tod_setup",
                schema: "master");

            migrationBuilder.CreateTable(
                name: "tod_meter_config",
                schema: "master",
                columns: table => new
                {
                    tod_meter_config_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    service_id = table.Column<int>(type: "integer", nullable: true),
                    tod_end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    tod_meter_config_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    tod_meter_config_longdesc = table.Column<string>(type: "text", nullable: true),
                    tod_meter_config_shortdesc = table.Column<string>(type: "text", nullable: true),
                    tod_meter_config_syscode = table.Column<string>(type: "text", nullable: true),
                    tod_reading_mapping_id = table.Column<int>(type: "integer", nullable: true),
                    tod_start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("todmeterconfig_pkey", x => x.tod_meter_config_id);
                });

            migrationBuilder.CreateTable(
                name: "tod_meter_config_detail",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    Tod_meter_configid = table.Column<int>(type: "integer", nullable: true),
                    component_id = table.Column<long>(type: "bigint", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    unit_price = table.Column<decimal>(type: "numeric(8,3)", precision: 8, scale: 3, nullable: true, defaultValueSql: "0.000"),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("todmeterconfigdetail_pkey", x => x.id);
                    table.ForeignKey(
                        name: "fk_todmeterconfigdetails_todmeterconfig",
                        column: x => x.Tod_meter_configid,
                        principalSchema: "master",
                        principalTable: "tod_meter_config",
                        principalColumn: "tod_meter_config_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_tod_meter_config_detail_Tod_meter_configid",
                schema: "master",
                table: "tod_meter_config_detail",
                column: "Tod_meter_configid");
        }
    }
}
