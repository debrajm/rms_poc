using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class bankmaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bank",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    bank_sys_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    bank_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ifsc_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    branch_address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    city_id = table.Column<int>(type: "integer", nullable: true),
                    state_id = table.Column<int>(type: "integer", nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pkey_bank", x => x.id);
                    table.ForeignKey(
                        name: "fk_bank_city",
                        column: x => x.city_id,
                        principalSchema: "master",
                        principalTable: "city",
                        principalColumn: "city_id");
                    table.ForeignKey(
                        name: "fk_bank_state",
                        column: x => x.state_id,
                        principalSchema: "master",
                        principalTable: "state",
                        principalColumn: "state_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_bank_city_id",
                schema: "master",
                table: "bank",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_bank_state_id",
                schema: "master",
                table: "bank",
                column: "state_id");

            migrationBuilder.CreateIndex(
                name: "uk_bank_sys_code",
                schema: "master",
                table: "bank",
                column: "bank_sys_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uk_ifsc_code",
                schema: "master",
                table: "bank",
                column: "ifsc_code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bank",
                schema: "master");
        }
    }
}
