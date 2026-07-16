using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffcomponenttodmapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tod_wise_rateslab_detail",
                schema: "master");

            migrationBuilder.DropColumn(
                name: "tariff_component_altid",
                schema: "master",
                table: "tariff_component");

            migrationBuilder.RenameColumn(
                name: "is_reuired",
                schema: "master",
                table: "tariff_component",
                newName: "is_required");

            migrationBuilder.AddColumn<int>(
                name: "tod_setup_id",
                schema: "master",
                table: "tariff_component",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tariff_component_tod_setup_id",
                schema: "master",
                table: "tariff_component",
                column: "tod_setup_id");

            migrationBuilder.AddForeignKey(
                name: "fk_tariffcomponent_todsetup",
                schema: "master",
                table: "tariff_component",
                column: "tod_setup_id",
                principalSchema: "master",
                principalTable: "tod_setup",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_tariffcomponent_todsetup",
                schema: "master",
                table: "tariff_component");

            migrationBuilder.DropIndex(
                name: "IX_tariff_component_tod_setup_id",
                schema: "master",
                table: "tariff_component");

            migrationBuilder.DropColumn(
                name: "tod_setup_id",
                schema: "master",
                table: "tariff_component");

            migrationBuilder.RenameColumn(
                name: "is_required",
                schema: "master",
                table: "tariff_component",
                newName: "is_reuired");

            migrationBuilder.AddColumn<Guid>(
                name: "tariff_component_altid",
                schema: "master",
                table: "tariff_component",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tod_wise_rateslab_detail",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rate_slab_detail_id = table.Column<int>(type: "integer", nullable: false),
                    tod_setup_id = table.Column<int>(type: "integer", nullable: false),
                    absolute_rate = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    calculation_rate = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    calculation_type = table.Column<int>(type: "integer", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pkey_tod_wise_rateslab_detail", x => x.id);
                    table.ForeignKey(
                        name: "tod_wise_rateslab_detail_rate_slab_detail_id_fkey",
                        column: x => x.rate_slab_detail_id,
                        principalSchema: "master",
                        principalTable: "rate_slab_details",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "tod_wise_rateslab_detail_tod_setup_id_fkey",
                        column: x => x.tod_setup_id,
                        principalSchema: "master",
                        principalTable: "tod_setup",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_tod_wise_rateslab_detail_rate_slab_detail_id",
                schema: "master",
                table: "tod_wise_rateslab_detail",
                column: "rate_slab_detail_id");

            migrationBuilder.CreateIndex(
                name: "tod_wise_rateslab_detail_tod_setup_id_rate_slab_detail_id_key",
                schema: "master",
                table: "tod_wise_rateslab_detail",
                columns: new[] { "tod_setup_id", "rate_slab_detail_id" },
                unique: true);
        }
    }
}
