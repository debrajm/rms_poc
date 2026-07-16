using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addtableConsumerImportDumpV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "consumer_import_dump",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumer_id = table.Column<string>(type: "text", nullable: false),
                    consumer_code = table.Column<string>(type: "text", nullable: false),
                    legacy_consumer_code = table.Column<string>(type: "text", nullable: true),
                    first_name = table.Column<string>(type: "text", nullable: true),
                    last_name = table.Column<string>(type: "text", nullable: true),
                    salutation = table.Column<string>(type: "text", nullable: true),
                    consumer_name = table.Column<string>(type: "text", nullable: true),
                    billing_address_line1 = table.Column<string>(type: "text", nullable: true),
                    billing_address_line2 = table.Column<string>(type: "text", nullable: true),
                    billing_landmark = table.Column<string>(type: "text", nullable: true),
                    billing_postcode = table.Column<string>(type: "text", nullable: true),
                    billing_town_village = table.Column<string>(type: "text", nullable: true),
                    billing_district = table.Column<string>(type: "text", nullable: true),
                    billing_state_region = table.Column<string>(type: "text", nullable: true),
                    billing_country = table.Column<string>(type: "text", nullable: true),
                    billing_address = table.Column<string>(type: "text", nullable: true),
                    mobile_number = table.Column<string>(type: "text", nullable: true),
                    alternate_mobile_number = table.Column<string>(type: "text", nullable: true),
                    landline_number = table.Column<long>(type: "bigint", nullable: false),
                    email_id = table.Column<string>(type: "text", nullable: true),
                    alternate_email_id = table.Column<string>(type: "text", nullable: true),
                    consumer_priority = table.Column<string>(type: "text", nullable: true),
                    installation_address_line1 = table.Column<string>(type: "text", nullable: true),
                    installation_address_line2 = table.Column<string>(type: "text", nullable: true),
                    installation_landmark = table.Column<string>(type: "text", nullable: true),
                    installation_postcode = table.Column<string>(type: "text", nullable: true),
                    installation_town_village = table.Column<string>(type: "text", nullable: true),
                    installation_district = table.Column<string>(type: "text", nullable: true),
                    installation_state_region = table.Column<string>(type: "text", nullable: true),
                    installation_country = table.Column<string>(type: "text", nullable: true),
                    installation_address = table.Column<string>(type: "text", nullable: true),
                    lattitude = table.Column<double>(type: "double precision", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true),
                    region_code = table.Column<string>(type: "text", nullable: true),
                    region_name = table.Column<string>(type: "text", nullable: true),
                    zone_code = table.Column<string>(type: "text", nullable: true),
                    zone_name = table.Column<string>(type: "text", nullable: true),
                    circle_code = table.Column<string>(type: "text", nullable: true),
                    circle_name = table.Column<string>(type: "text", nullable: true),
                    division_code = table.Column<string>(type: "text", nullable: true),
                    division_name = table.Column<string>(type: "text", nullable: true),
                    subdivision_code = table.Column<string>(type: "text", nullable: true),
                    subdivision_name = table.Column<string>(type: "text", nullable: true),
                    section_code = table.Column<string>(type: "text", nullable: true),
                    section_name = table.Column<string>(type: "text", nullable: true),
                    area_type = table.Column<string>(type: "text", nullable: true),
                    substation_prs_code = table.Column<string>(type: "text", nullable: true),
                    substation_prs_name = table.Column<string>(type: "text", nullable: true),
                    feeder_gas_main_code = table.Column<string>(type: "text", nullable: true),
                    feeder_gas_main_name = table.Column<string>(type: "text", nullable: true),
                    dt_regulator_code = table.Column<string>(type: "text", nullable: true),
                    dt_regulator_name = table.Column<string>(type: "text", nullable: true),
                    connection_type = table.Column<string>(type: "text", nullable: true),
                    voltage_level = table.Column<string>(type: "text", nullable: true),
                    tariff_code = table.Column<string>(type: "text", nullable: true),
                    category = table.Column<string>(type: "text", nullable: true),
                    classification = table.Column<string>(type: "text", nullable: true),
                    payment_type = table.Column<string>(type: "text", nullable: true),
                    net_meter = table.Column<string>(type: "text", nullable: true),
                    connection_status = table.Column<string>(type: "text", nullable: true),
                    sanctioned_load = table.Column<string>(type: "text", precision: 12, scale: 8, nullable: true),
                    connected_load = table.Column<string>(type: "text", precision: 12, scale: 8, nullable: true),
                    contract_demand = table.Column<string>(type: "text", nullable: true),
                    load_type = table.Column<string>(type: "text", nullable: true),
                    phase = table.Column<string>(type: "text", nullable: true),
                    msn = table.Column<string>(type: "text", nullable: true),
                    meter_make = table.Column<string>(type: "text", nullable: true),
                    meter_ct_ratio = table.Column<decimal>(type: "numeric", nullable: true),
                    meter_pt_ratio = table.Column<decimal>(type: "numeric", nullable: true),
                    mf = table.Column<decimal>(type: "numeric", nullable: true),
                    display_digit = table.Column<string>(type: "text", nullable: true),
                    communication_type = table.Column<string>(type: "text", nullable: true),
                    meter_location = table.Column<string>(type: "text", nullable: true),
                    connected_ct_ratio = table.Column<decimal>(type: "numeric", nullable: true),
                    connected_pt_ratio = table.Column<decimal>(type: "numeric", nullable: true),
                    connected_to = table.Column<string>(type: "text", nullable: true),
                    service_start_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    bill_day = table.Column<string>(type: "text", nullable: true),
                    bill_cycle = table.Column<string>(type: "text", nullable: true),
                    billing_group = table.Column<string>(type: "text", nullable: true),
                    utility_type = table.Column<string>(type: "text", nullable: true),
                    is_validate = table.Column<bool>(type: "boolean", nullable: true),
                    is_approve = table.Column<bool>(type: "boolean", nullable: true),
                    is_process = table.Column<int>(type: "integer", nullable: true),
                    validation_message = table.Column<string>(type: "jsonb", nullable: true),
                    mdm_consumer_id = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Createdby = table.Column<int>(type: "integer", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Updatedby = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumer_import_dump_pkey", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "consumer_import_dump",
                schema: "master");
        }
    }
}
