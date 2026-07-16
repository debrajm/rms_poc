using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumertransferinfo1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "utility_name",
                schema: "master",
                table: "consumer_transfer_info",
                newName: "utility_company_name");

            migrationBuilder.RenameColumn(
                name: "transfer_no",
                schema: "master",
                table: "consumer_transfer_info",
                newName: "new_consumer_no");

            migrationBuilder.RenameColumn(
                name: "consumer_transfer_type",
                schema: "master",
                table: "consumer_transfer_info",
                newName: "utility_company_id");

            migrationBuilder.AddColumn<string>(
                name: "business_partner_no",
                schema: "master",
                table: "consumer_transfer_info",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "consumer_transfer_type_id",
                schema: "master",
                table: "consumer_transfer_info",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "premise_no",
                schema: "master",
                table: "consumer_transfer_info",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "remarks",
                schema: "master",
                table: "consumer_transfer_info",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "transfer_end_date",
                schema: "master",
                table: "consumer_transfer_info",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "utility_conpany",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pkey_utility_conpany", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_consumer_transfer_info_utility_company_id",
                schema: "master",
                table: "consumer_transfer_info",
                column: "utility_company_id");

            migrationBuilder.AddForeignKey(
                name: "fk_consumer_transfer_info_utility_company_id",
                schema: "master",
                table: "consumer_transfer_info",
                column: "utility_company_id",
                principalSchema: "master",
                principalTable: "utility_conpany",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_consumer_transfer_info_utility_company_id",
                schema: "master",
                table: "consumer_transfer_info");

            migrationBuilder.DropTable(
                name: "utility_conpany",
                schema: "master");

            migrationBuilder.DropIndex(
                name: "IX_consumer_transfer_info_utility_company_id",
                schema: "master",
                table: "consumer_transfer_info");

            migrationBuilder.DropColumn(
                name: "business_partner_no",
                schema: "master",
                table: "consumer_transfer_info");

            migrationBuilder.DropColumn(
                name: "consumer_transfer_type_id",
                schema: "master",
                table: "consumer_transfer_info");

            migrationBuilder.DropColumn(
                name: "premise_no",
                schema: "master",
                table: "consumer_transfer_info");

            migrationBuilder.DropColumn(
                name: "remarks",
                schema: "master",
                table: "consumer_transfer_info");

            migrationBuilder.DropColumn(
                name: "transfer_end_date",
                schema: "master",
                table: "consumer_transfer_info");

            migrationBuilder.RenameColumn(
                name: "utility_company_name",
                schema: "master",
                table: "consumer_transfer_info",
                newName: "utility_name");

            migrationBuilder.RenameColumn(
                name: "utility_company_id",
                schema: "master",
                table: "consumer_transfer_info",
                newName: "consumer_transfer_type");

            migrationBuilder.RenameColumn(
                name: "new_consumer_no",
                schema: "master",
                table: "consumer_transfer_info",
                newName: "transfer_no");
        }
    }
}
