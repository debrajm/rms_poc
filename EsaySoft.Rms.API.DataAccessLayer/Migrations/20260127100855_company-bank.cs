using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class companybank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "company_alt_id",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_district_id",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_stateid",
                schema: "master",
                table: "company");

            migrationBuilder.RenameColumn(
                name: "company_tan",
                schema: "master",
                table: "company",
                newName: "company_pan");

            migrationBuilder.AlterColumn<string>(
                name: "language_code",
                schema: "master",
                table: "company",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                defaultValue: "EN",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldDefaultValue: "EN");

            migrationBuilder.AlterColumn<string>(
                name: "date_format",
                schema: "master",
                table: "company",
                type: "character varying(25)",
                maxLength: 25,
                nullable: true,
                defaultValue: "yyyy/MM/dd",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldDefaultValue: "yyyy/MM/dd");

            migrationBuilder.AlterColumn<string>(
                name: "company_city",
                schema: "master",
                table: "company",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_country",
                schema: "master",
                table: "company",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_district",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_gstn",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_hsn",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_logo",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_state",
                schema: "master",
                table: "company",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_tollno",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_vat",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "company_bank",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    company_id = table.Column<int>(type: "integer", nullable: false),
                    bank_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    account_type = table.Column<int>(type: "integer", nullable: false),
                    account_no = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ifsc_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    branch_address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pkey_company_bank", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_bank_company",
                        column: x => x.company_id,
                        principalSchema: "master",
                        principalTable: "company",
                        principalColumn: "company_id");
                });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "company",
                keyColumn: "company_id",
                keyValue: 1,
                columns: new[] { "company_country", "company_district", "company_gstn", "company_hsn", "company_logo", "company_state", "company_tollno", "company_vat" },
                values: new object[] { null, null, null, null, null, null, null, null });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "special_code", "sys_code", "updated_on", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 811, null, "Savings Account", "BANK_ACCOUNT_TYPE", null, null, "Savings Account", 1, null, "SAVACT", null, null, null },
                    { 812, null, "Current Account", "BANK_ACCOUNT_TYPE", null, null, "Current Account", 2, null, "CURACT", null, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_company_bank_company_id",
                schema: "master",
                table: "company_bank",
                column: "company_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "company_bank",
                schema: "master");

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 811);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 812);

            migrationBuilder.DropColumn(
                name: "company_country",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_district",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_gstn",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_hsn",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_logo",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_state",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_tollno",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_vat",
                schema: "master",
                table: "company");

            migrationBuilder.RenameColumn(
                name: "company_pan",
                schema: "master",
                table: "company",
                newName: "company_tan");

            migrationBuilder.AlterColumn<string>(
                name: "language_code",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true,
                defaultValue: "EN",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldDefaultValue: "EN");

            migrationBuilder.AlterColumn<string>(
                name: "date_format",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true,
                defaultValue: "yyyy/MM/dd",
                oldClrType: typeof(string),
                oldType: "character varying(25)",
                oldMaxLength: 25,
                oldNullable: true,
                oldDefaultValue: "yyyy/MM/dd");

            migrationBuilder.AlterColumn<string>(
                name: "company_city",
                schema: "master",
                table: "company",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "company_alt_id",
                schema: "master",
                table: "company",
                type: "uuid",
                nullable: false,
                defaultValueSql: "uuid_generate_v4()");

            migrationBuilder.AddColumn<int>(
                name: "company_district_id",
                schema: "master",
                table: "company",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "company_stateid",
                schema: "master",
                table: "company",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "company",
                keyColumn: "company_id",
                keyValue: 1,
                columns: new[] { "company_alt_id", "company_district_id", "company_stateid" },
                values: new object[] { new Guid("28bee5c7-fbd3-409d-bb94-bca767a4b55a"), null, null });
        }
    }
}
