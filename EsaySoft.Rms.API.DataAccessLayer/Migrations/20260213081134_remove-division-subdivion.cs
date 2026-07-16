using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class removedivisionsubdivion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "division",
                schema: "master");

            migrationBuilder.DropTable(
                name: "sub_division",
                schema: "master");

            migrationBuilder.DropColumn(
                name: "division_id",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "sub_division_id",
                schema: "master",
                table: "consumer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "division_id",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "sub_division_id",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "division",
                schema: "master",
                columns: table => new
                {
                    division_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    division_alt_id = table.Column<Guid>(type: "uuid", nullable: false),
                    division_long_desc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    division_short_desc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    division_sys_code = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    service_id = table.Column<int>(type: "integer", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("division_pkey", x => x.division_id);
                });

            migrationBuilder.CreateTable(
                name: "sub_division",
                schema: "master",
                columns: table => new
                {
                    sub_division_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    division_id = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    service_id = table.Column<int>(type: "integer", nullable: true),
                    sub_division_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    sub_division_long_desc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    sub_division_short_desc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    sub_division_syscode = table.Column<string>(type: "text", nullable: false),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("subdivision_pkey", x => x.sub_division_id);
                });
        }
    }
}
