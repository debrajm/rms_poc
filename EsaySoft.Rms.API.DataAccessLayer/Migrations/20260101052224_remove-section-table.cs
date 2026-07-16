using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class removesectiontable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "section",
                schema: "master");

            migrationBuilder.DropColumn(
                name: "circle_id",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "region_id",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "section_id",
                schema: "trans",
                table: "payment_collection_archival");

            migrationBuilder.DropColumn(
                name: "circle_id",
                schema: "trans",
                table: "monthly_payment_process_archival");

            migrationBuilder.DropColumn(
                name: "region_id",
                schema: "trans",
                table: "monthly_payment_process_archival");

            migrationBuilder.DropColumn(
                name: "section_id",
                schema: "trans",
                table: "monthly_payment_process_archival");

            migrationBuilder.DropColumn(
                name: "circle_id",
                schema: "trans",
                table: "monthly_payment_process");

            migrationBuilder.DropColumn(
                name: "region_id",
                schema: "trans",
                table: "monthly_payment_process");

            migrationBuilder.DropColumn(
                name: "section_id",
                schema: "trans",
                table: "monthly_payment_process");

            migrationBuilder.DropColumn(
                name: "section_id",
                schema: "trans",
                table: "billing_header");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "circle_id",
                schema: "trans",
                table: "payment_collection_archival",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "region_id",
                schema: "trans",
                table: "payment_collection_archival",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "section_id",
                schema: "trans",
                table: "payment_collection_archival",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "circle_id",
                schema: "trans",
                table: "monthly_payment_process_archival",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "region_id",
                schema: "trans",
                table: "monthly_payment_process_archival",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "section_id",
                schema: "trans",
                table: "monthly_payment_process_archival",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "circle_id",
                schema: "trans",
                table: "monthly_payment_process",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "region_id",
                schema: "trans",
                table: "monthly_payment_process",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "section_id",
                schema: "trans",
                table: "monthly_payment_process",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "section_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "section",
                schema: "master",
                columns: table => new
                {
                    section_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    division_id = table.Column<int>(type: "integer", nullable: true),
                    sub_division_id = table.Column<int>(type: "integer", nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    section_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    section_long_desc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    section_short_desc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    section_sys_code = table.Column<string>(type: "text", nullable: false),
                    service_id = table.Column<int>(type: "integer", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("section_pkey", x => x.section_id);
                    table.ForeignKey(
                        name: "section_divisionid_fkey",
                        column: x => x.division_id,
                        principalSchema: "master",
                        principalTable: "division",
                        principalColumn: "division_id");
                    table.ForeignKey(
                        name: "section_subdivisionid_fkey",
                        column: x => x.sub_division_id,
                        principalSchema: "master",
                        principalTable: "sub_division",
                        principalColumn: "sub_division_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_section_division_id",
                schema: "master",
                table: "section",
                column: "division_id");

            migrationBuilder.CreateIndex(
                name: "IX_section_sub_division_id",
                schema: "master",
                table: "section",
                column: "sub_division_id");
        }
    }
}
