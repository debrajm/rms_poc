using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumerbank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "address",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "city",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "connection_load",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "district_id",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "dt_no",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "email",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "first_name",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "last_name",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "mruno",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "phone_no",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "pincode",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "pole_no",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "sanction_load",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropColumn(
                name: "state_id",
                schema: "master",
                table: "consumer");

            migrationBuilder.AddColumn<string>(
                name: "house_no",
                schema: "master",
                table: "person",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "consumer_bank_info",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumer_id = table.Column<int>(type: "integer", nullable: false),
                    bank_id = table.Column<int>(type: "integer", nullable: false),
                    account_type_id = table.Column<int>(type: "integer", nullable: false),
                    account_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    account_holder_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    micr = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    is_primary = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_verified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    verified_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    verified_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pkey_consumer_bank_info", x => x.id);
                    table.ForeignKey(
                        name: "fk_consumer_bank_info_bank",
                        column: x => x.bank_id,
                        principalSchema: "master",
                        principalTable: "bank",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_consumer_bank_info_consumer",
                        column: x => x.consumer_id,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumer_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_person_city_id",
                schema: "master",
                table: "person",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_person_country_id",
                schema: "master",
                table: "person",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "IX_person_state_id",
                schema: "master",
                table: "person",
                column: "state_id");

            migrationBuilder.CreateIndex(
                name: "IX_person_street_id",
                schema: "master",
                table: "person",
                column: "street_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_bank_info_bank_id",
                schema: "master",
                table: "consumer_bank_info",
                column: "bank_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_bank_info_consumer_id",
                schema: "master",
                table: "consumer_bank_info",
                column: "consumer_id");

            migrationBuilder.AddForeignKey(
                name: "fk_person_city",
                schema: "master",
                table: "person",
                column: "city_id",
                principalSchema: "master",
                principalTable: "city",
                principalColumn: "city_id");

            migrationBuilder.AddForeignKey(
                name: "fk_person_country",
                schema: "master",
                table: "person",
                column: "country_id",
                principalSchema: "master",
                principalTable: "country",
                principalColumn: "country_id");

            migrationBuilder.AddForeignKey(
                name: "fk_person_state",
                schema: "master",
                table: "person",
                column: "state_id",
                principalSchema: "master",
                principalTable: "state",
                principalColumn: "state_id");

            migrationBuilder.AddForeignKey(
                name: "fk_person_street",
                schema: "master",
                table: "person",
                column: "street_id",
                principalSchema: "master",
                principalTable: "street",
                principalColumn: "street_id");

            migrationBuilder.Sql(@"insert into master.country(country_code,country_name,created_by,created_on)
                                select substr(country,0,3), country,'admin',now() from (select distinct upper(trim(country)) as country from master.person) x
                                where x.country not in (select upper(country_name) from master.country);");

            migrationBuilder.Sql(@"UPDATE master.person p SET country_id = c.country_id 
                                    FROM master.country c WHERE upper(p.country) = upper(c.country_name) and c.is_active =true
                                        AND p.country_id is null;");

            migrationBuilder.Sql(@"insert into master.state(country_id, state_code, state_name,created_by,created_on)
                                    select country_id, substr(state,0,5), state,'admin',now() from (select distinct upper(trim(state)) as state, country_id from master.person) x
                                    where x.state not in (select upper(state_name) from master.state);");

            migrationBuilder.Sql(@"UPDATE master.person p SET state_id = s.state_id 
                                    FROM master.state s WHERE upper(p.state) = upper(s.state_name) and s.is_active =true
                                        AND p.state_id is null;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_person_city",
                schema: "master",
                table: "person");

            migrationBuilder.DropForeignKey(
                name: "fk_person_country",
                schema: "master",
                table: "person");

            migrationBuilder.DropForeignKey(
                name: "fk_person_state",
                schema: "master",
                table: "person");

            migrationBuilder.DropForeignKey(
                name: "fk_person_street",
                schema: "master",
                table: "person");

            migrationBuilder.DropTable(
                name: "consumer_bank_info",
                schema: "master");

            migrationBuilder.DropIndex(
                name: "IX_person_city_id",
                schema: "master",
                table: "person");

            migrationBuilder.DropIndex(
                name: "IX_person_country_id",
                schema: "master",
                table: "person");

            migrationBuilder.DropIndex(
                name: "IX_person_state_id",
                schema: "master",
                table: "person");

            migrationBuilder.DropIndex(
                name: "IX_person_street_id",
                schema: "master",
                table: "person");

            migrationBuilder.DropColumn(
                name: "house_no",
                schema: "master",
                table: "person");

            migrationBuilder.AddColumn<string>(
                name: "address",
                schema: "master",
                table: "consumer",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "city",
                schema: "master",
                table: "consumer",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "connection_load",
                schema: "master",
                table: "consumer",
                type: "numeric(12,8)",
                precision: 12,
                scale: 8,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "district_id",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "dt_no",
                schema: "master",
                table: "consumer",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "email",
                schema: "master",
                table: "consumer",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "first_name",
                schema: "master",
                table: "consumer",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_name",
                schema: "master",
                table: "consumer",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "mruno",
                schema: "master",
                table: "consumer",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "phone_no",
                schema: "master",
                table: "consumer",
                type: "character varying(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "pincode",
                schema: "master",
                table: "consumer",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "pole_no",
                schema: "master",
                table: "consumer",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "sanction_load",
                schema: "master",
                table: "consumer",
                type: "numeric(12,8)",
                precision: 12,
                scale: 8,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "state_id",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: true);
        }
    }
}
