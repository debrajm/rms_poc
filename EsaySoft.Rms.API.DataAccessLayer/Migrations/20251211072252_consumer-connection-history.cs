using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumerconnectionhistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "utility",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tod_meter_config",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariff_component",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariff_category",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "tariff_archival",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "supply_type",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "sub_division",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "service",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "section",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebate_slab",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebate_master",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rate_slab_details",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "rate_slab",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "processing_cycle",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "process_type",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "process_creation_details",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "process_creation",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "pf_rule",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "person",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "payment_precedence",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "payment_posting",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "payment_collection",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "meter_reading",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "job",
                table: "meter_data_parser",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "meter",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "lookups",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "location_wise_process_summary",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "ledger",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "language",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "holiday_calendar",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "finyear_setup",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "financial_year_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "financial_year",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "file_details",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "public",
                table: "error_log_infos",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "division",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "currency",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "crms_payment_info",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumer_supply_info",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "consumer_change_history",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "consumer_change_history",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "consumer_change_history",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "consumer_change_history",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "billing_slab_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "billing_rebate_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "billing_header",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "billing_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "billing_class",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "billing_arrear_detail",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "job",
                table: "batch_process_info",
                newName: "updated_on");

            migrationBuilder.CreateTable(
                name: "consumer_connection_history",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumer_id = table.Column<int>(type: "integer", nullable: false),
                    from_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    to_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    connection_status_id = table.Column<int>(type: "integer", nullable: false),
                    service_request_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consumer_connection_history", x => x.id);
                    table.ForeignKey(
                        name: "FK_consumer_connection_history_consumer_consumer_id",
                        column: x => x.consumer_id,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumer_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_consumer_connection_history_consumer_id",
                schema: "master",
                table: "consumer_connection_history",
                column: "consumer_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_connection_history_fromdate_todate",
                schema: "master",
                table: "consumer_connection_history",
                columns: new[] { "consumer_id", "from_date", "to_date" });

            migrationBuilder.Sql(
              @"insert into master.consumer_connection_history(consumer_id,from_date,to_date,connection_status_id,created_by, created_on)
                select c.consumer_id, csi.service_start_date, '9999-12-31', c.consumer_status, c.created_by, c.created_on  
                from master.consumer c 
                inner join master.consumer_supply_info csi on csi.consumer_id = c.consumer_id 
                where c.consumer_id not in (select consumer_id from master.consumer_connection_history);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "consumer_connection_history",
                schema: "master");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "utility",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "tod_meter_config_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "tod_meter_config",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "tariff_component",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "tariff_category_tariff_component",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "tariff_category",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "tariff_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "supply_type",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "sub_division",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "service",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "section",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "rebate_tariff_mapping",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "rebate_slab",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "rebate_master",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "rebate_consumer_mapping",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "rate_slab_details",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "rate_slab",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "processing_cycle",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "process_type",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "process_creation_details",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "process_creation",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "pf_rule",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "person",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "payment_precedence",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "payment_posting",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "payment_collection",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "meter_reading",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "job",
                table: "meter_data_parser",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "meter",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "lookups",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "location_wise_process_summary",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "ledger",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "language",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "holiday_calendar",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "hierarchy_nomenclature",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "finyear_setup",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "financial_year_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "financial_year",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "file_details",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "public",
                table: "error_log_infos",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "division",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "currency",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "crms_payment_info",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "consumer_wise_meter",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "consumer_supply_info",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "consumer_meter_installation_info",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "consumer_import_validation_info",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "consumer_change_history",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "consumer_change_history",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "consumer_change_history",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "consumer_change_history",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "billing_slab_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "billing_rebate_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "billing_header",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "billing_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "master",
                table: "billing_class",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "trans",
                table: "billing_arrear_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "job",
                table: "batch_process_info",
                newName: "updated_date");
        }
    }
}
