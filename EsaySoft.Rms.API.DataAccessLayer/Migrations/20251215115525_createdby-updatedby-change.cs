using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class createdbyupdatedbychange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "utility",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "utility",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "security",
                table: "user_wise_admin_hierarchy",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "security",
                table: "user_wise_admin_hierarchy",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "security",
                table: "user_role",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "security",
                table: "user_role",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "security",
                table: "user_module",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "security",
                table: "user_module",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "security",
                table: "user_menu",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "security",
                table: "user_menu",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Updatedby",
                schema: "job",
                table: "uploaded_file_details",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Createdby",
                schema: "job",
                table: "uploaded_file_details",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "tod_meter_config_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "tod_meter_config_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "tod_meter_config",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "tod_meter_config",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "tmp",
                table: "temptransbillarchival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "tmp",
                table: "temptransbillarchival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "tmp",
                table: "temptransbill",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "tmp",
                table: "temptransbill",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "tariff_component",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "tariff_component",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "tariff_category_tariff_component",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "tariff_category_tariff_component",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "tariff_category",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "tariff_category",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "tariff_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "tariff_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "ncms",
                table: "t_service_verification",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "ncms",
                table: "t_field_inspection",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "supply_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "supply_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "sub_division",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "sub_division",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "street",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "street",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "master",
                table: "state",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "master",
                table: "state",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "service",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "service",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Updatedby",
                schema: "job",
                table: "schedule_log",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Createdby",
                schema: "job",
                table: "schedule_log",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "job",
                table: "schedule_job",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "security",
                table: "role",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "security",
                table: "role",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "rebate_tariff_mapping",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "rebate_tariff_mapping",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "rebate_slab",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "rebate_slab",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "rebate_master",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "rebate_master",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "rebate_consumer_mapping",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "rebate_consumer_mapping",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "rate_slab_details",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "rate_slab_details",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "rate_slab",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "rate_slab",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "processing_cycle",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "processing_cycle",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "process_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "process_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "process_creation_details",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "process_creation_details",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "process_creation",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "process_creation",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "pf_rule",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "pf_rule",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "person",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "person",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "payment_precedence",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "payment_precedence",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "payment_posting_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "payment_posting_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "payment_posting",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "payment_posting",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Updatedby",
                schema: "trans",
                table: "payment_collection_import_dump",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Createdby",
                schema: "trans",
                table: "payment_collection_import_dump",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection_detail_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection_detail_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "network_admin_hierarchy",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "network_admin_hierarchy",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "monthly_payment_process_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "monthly_payment_process_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "monthly_payment_process_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "monthly_payment_process_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "monthly_payment_process",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "monthly_payment_process",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "security",
                table: "module",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "security",
                table: "module",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "meter_reading_three_phase",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "meter_reading_three_phase",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "meter_reading_single_phase",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "meter_reading_single_phase",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "job",
                table: "meter_reading_failed",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "meter_reading_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "meter_reading_archival",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "meter_reading",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "meter_reading",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Updatedby",
                schema: "master",
                table: "meter_import_dump",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Createdby",
                schema: "master",
                table: "meter_import_dump",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "job",
                table: "meter_data_parser",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "job",
                table: "meter_data_parser",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "meter",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "meter",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "security",
                table: "menu",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "security",
                table: "menu",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "lookups",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "lookups",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "security",
                table: "login_user",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "security",
                table: "login_user",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "location_wise_process_summary",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "location_wise_process_summary",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "ledger",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "ledger",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "language",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "language",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "integration_api_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "integration_api_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "holiday_calendar",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "holiday_calendar",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "hierarchy_nomenclature",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "hierarchy_nomenclature",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "finyear_setup",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "finyear_setup",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "financial_year_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "financial_year_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "financial_year",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "financial_year",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "file_details",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "file_details",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "public",
                table: "error_log_infos",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "public",
                table: "error_log_infos",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "division",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "division",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "data_counter",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "currency",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "currency",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "crms_payment_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "crms_payment_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "crms_payment_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "crms_payment_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "master",
                table: "country",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "master",
                table: "country",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "consumer_wise_meter",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "consumer_wise_meter",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "consumer_supply_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "consumer_supply_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "consumer_meter_installation_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "consumer_meter_installation_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "consumer_import_validation_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "consumer_import_validation_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Updatedby",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Createdby",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "consumer_connection_history",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "consumer_connection_history",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "consumer_change_history",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "consumer_change_history",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "consumer",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "consumer",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "company",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "master",
                table: "city",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "master",
                table: "city",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "calendar_year_master",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "calendar_year_master",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "billing_slab_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "billing_slab_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "billing_rebate_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "billing_rebate_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "billing_header",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "billing_header",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "billing_group_mapping",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "billing_group_mapping",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "billing_group",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "billing_group",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "billing_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "billing_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "billing_cycle",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "billing_cycle",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "billing_class",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "billing_class",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "trans",
                table: "billing_arrear_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "trans",
                table: "billing_arrear_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "bill_validation_type_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "bill_validation_type_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "bill_validation_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "bill_validation_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "bill_validation_setup_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "bill_validation_setup_detail",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "bill_validation_setup",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "bill_validation_setup",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "job",
                table: "batch_process_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "job",
                table: "batch_process_info",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "ncms",
                table: "applicationstatus",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "master",
                table: "applicationpayment",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "master",
                table: "applicationpayment",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "ncms",
                table: "applicationdocument",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "ncms",
                table: "applicationdocument",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "ncms",
                table: "application",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "ncms",
                table: "application",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "ncms",
                table: "applicantaddress",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "ncms",
                table: "applicantaddress",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updatedby",
                schema: "ncms",
                table: "applicant",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "createdby",
                schema: "ncms",
                table: "applicant",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "admin_hierarchy_contact",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "admin_hierarchy_contact",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "updated_by",
                schema: "master",
                table: "admin_hierarchy",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "created_by",
                schema: "master",
                table: "admin_hierarchy",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "company",
                keyColumn: "company_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "currency",
                keyColumn: "currency_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "currency",
                keyColumn: "currency_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "integration_api_detail",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "integration_api_detail",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "language",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "language",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "language",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "language",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "login_user",
                keyColumn: "user_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "login_user",
                keyColumn: "user_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 101,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 102,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 103,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 104,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 105,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 106,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 107,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 201,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 202,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 203,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 204,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 205,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 206,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 207,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 208,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 209,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 210,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 211,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 212,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 221,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 222,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 223,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 224,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 225,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 226,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 227,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 228,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 229,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 230,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 231,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 232,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 233,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 234,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 235,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 236,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 237,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 238,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 251,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 252,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 253,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 301,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 302,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 303,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 304,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 305,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 306,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 320,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 321,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 322,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 323,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 324,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 325,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 326,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 327,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 328,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 329,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 341,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 342,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 345,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 346,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 347,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 351,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 352,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 355,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 356,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 357,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 358,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 371,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 372,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 373,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 401,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 402,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 403,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 404,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 405,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 406,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 425,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 426,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 427,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 434,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 435,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 436,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 437,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 438,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 439,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 440,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 445,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 446,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 448,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 449,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 450,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 451,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 452,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 453,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 454,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 455,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 456,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 457,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 458,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 461,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 462,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 463,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 464,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 465,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 466,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 481,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 482,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 483,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 484,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 485,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 486,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 501,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 502,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 503,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 504,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 505,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 506,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 507,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 508,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 509,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 510,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 521,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 522,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 523,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 524,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 525,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 526,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 600,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 601,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 610,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 611,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 612,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 613,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 614,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 620,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 621,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 622,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 630,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 631,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 632,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 640,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 641,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 651,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 652,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 653,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 654,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 655,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 656,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 657,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 681,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 682,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 701,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 702,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 703,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 721,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 722,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 723,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 724,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 741,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 742,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 743,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 761,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 762,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 771,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 772,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 773,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 781,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 782,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 783,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 791,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 792,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 5,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 6,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 7,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 8,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 9,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 10,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 11,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 12,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 13,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 14,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 15,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 31,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 32,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 33,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 34,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 35,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 36,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 37,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 38,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 51,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 52,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 53,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 71,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 72,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 73,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 81,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 82,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 83,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 84,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 91,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 92,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 93,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 94,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 95,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 96,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 97,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 98,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 99,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 100,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 101,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 102,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 51,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 52,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 53,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 54,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 55,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 56,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 57,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 71,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 72,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 73,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 91,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 92,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 93,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 5,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 6,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 7,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "service",
                keyColumn: "service_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "supply_type",
                keyColumn: "supply_type_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "supply_type",
                keyColumn: "supply_type_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "user_role",
                keyColumn: "user_role_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "user_role",
                keyColumn: "user_role_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "utility",
                keyColumn: "utility_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { "admin", null });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "utility",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "utility",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "security",
                table: "user_wise_admin_hierarchy",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "security",
                table: "user_wise_admin_hierarchy",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "security",
                table: "user_role",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "security",
                table: "user_role",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "security",
                table: "user_module",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "security",
                table: "user_module",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "security",
                table: "user_menu",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "security",
                table: "user_menu",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Updatedby",
                schema: "job",
                table: "uploaded_file_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Createdby",
                schema: "job",
                table: "uploaded_file_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "tod_meter_config_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "tod_meter_config_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "tod_meter_config",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "tod_meter_config",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "tmp",
                table: "temptransbillarchival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "tmp",
                table: "temptransbillarchival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "tmp",
                table: "temptransbill",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "tmp",
                table: "temptransbill",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "tariff_plan_wise_min_payamount",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "tariff_plan_component_wise_min_payamount",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "tariff_component",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "tariff_component",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "tariff_category_tariff_component",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "tariff_category_tariff_component",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "tariff_category",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "tariff_category",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "tariff_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "tariff_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "ncms",
                table: "t_service_verification",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "ncms",
                table: "t_field_inspection",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "supply_type",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "supply_type",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "sub_division",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "sub_division",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "street",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "street",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "master",
                table: "state",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "master",
                table: "state",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "service",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "service",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Updatedby",
                schema: "job",
                table: "schedule_log",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Createdby",
                schema: "job",
                table: "schedule_log",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "job",
                table: "schedule_job",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "security",
                table: "role",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "security",
                table: "role",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "rebate_tariff_mapping",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "rebate_tariff_mapping",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "rebate_slab",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "rebate_slab",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "rebate_master",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "rebate_master",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "rebate_consumer_mapping",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "rebate_consumer_mapping",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "rate_slab_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "rate_slab_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "rate_slab",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "rate_slab",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "processing_cycle",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "processing_cycle",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "process_type",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "process_type",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "process_creation_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "process_creation_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "process_creation",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "process_creation",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "pf_rule",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "pf_rule",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "person",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "person",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "payment_precedence",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "payment_precedence",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "payment_posting_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "payment_posting_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "payment_posting",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "payment_posting",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Updatedby",
                schema: "trans",
                table: "payment_collection_import_dump",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Createdby",
                schema: "trans",
                table: "payment_collection_import_dump",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection_detail_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection_detail_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "network_hierarchy_nomenclature",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "network_admin_hierarchy",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "network_admin_hierarchy",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "monthly_payment_process_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "monthly_payment_process_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "monthly_payment_process_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "monthly_payment_process_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "monthly_payment_process",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "monthly_payment_process",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "security",
                table: "module",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "security",
                table: "module",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "meter_reading_three_phase",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "meter_reading_three_phase",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "meter_reading_single_phase",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "meter_reading_single_phase",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "job",
                table: "meter_reading_failed",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "meter_reading_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "meter_reading_archival",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "meter_reading",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "meter_reading",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Updatedby",
                schema: "master",
                table: "meter_import_dump",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Createdby",
                schema: "master",
                table: "meter_import_dump",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "job",
                table: "meter_data_parser",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "job",
                table: "meter_data_parser",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "meter",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "meter",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "security",
                table: "menu",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "security",
                table: "menu",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "lookups",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "lookups",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "security",
                table: "login_user",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "security",
                table: "login_user",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "location_wise_process_summary",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "location_wise_process_summary",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "ledger",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "ledger",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "language",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "language",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "integration_api_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "integration_api_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "holiday_calendar",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "holiday_calendar",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "hierarchy_nomenclature",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "hierarchy_nomenclature",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "finyear_setup",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "finyear_setup",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "financial_year_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "financial_year_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "financial_year",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "financial_year",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "file_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "file_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "public",
                table: "error_log_infos",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "public",
                table: "error_log_infos",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "division",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "division",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "data_counter",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "currency",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "currency",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "crms_payment_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "crms_payment_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "crms_payment_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "crms_payment_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "master",
                table: "country",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "master",
                table: "country",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "consumer_wise_meter",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "consumer_wise_meter",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "consumer_tariff_category_supply_type",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "consumer_supply_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "consumer_supply_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "consumer_meter_installation_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "consumer_meter_installation_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "consumer_import_validation_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "consumer_import_validation_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Updatedby",
                schema: "master",
                table: "consumer_import_dump",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Createdby",
                schema: "master",
                table: "consumer_import_dump",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "consumer_connection_history",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "consumer_connection_history",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "consumer_change_history",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "consumer_change_history",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "company",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "company",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "master",
                table: "city",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "master",
                table: "city",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "calendar_year_master",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "calendar_year_master",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "billing_slab_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "billing_slab_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "billing_rebate_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "billing_rebate_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "billing_group_mapping",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "billing_group_mapping",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "billing_group",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "billing_group",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "billing_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "billing_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "billing_cycle",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "billing_cycle",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "billing_class",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "billing_class",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "trans",
                table: "billing_arrear_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "trans",
                table: "billing_arrear_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "bill_validation_type_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "bill_validation_type_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "bill_validation_type",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "bill_validation_type",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "bill_validation_setup_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "bill_validation_setup_detail",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "bill_validation_setup",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "bill_validation_setup",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "job",
                table: "batch_process_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "job",
                table: "batch_process_info",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "ncms",
                table: "applicationstatus",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "master",
                table: "applicationpayment",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "master",
                table: "applicationpayment",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "ncms",
                table: "applicationdocument",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "ncms",
                table: "applicationdocument",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "ncms",
                table: "application",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "ncms",
                table: "application",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "ncms",
                table: "applicantaddress",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "ncms",
                table: "applicantaddress",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updatedby",
                schema: "ncms",
                table: "applicant",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "createdby",
                schema: "ncms",
                table: "applicant",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "admin_hierarchy_contact",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "admin_hierarchy_contact",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                schema: "master",
                table: "admin_hierarchy",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                schema: "master",
                table: "admin_hierarchy",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "bill_validation_type_detail",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "company",
                keyColumn: "company_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "currency",
                keyColumn: "currency_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "currency",
                keyColumn: "currency_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "integration_api_detail",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "integration_api_detail",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "language",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "language",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "language",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "language",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "login_user",
                keyColumn: "user_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "login_user",
                keyColumn: "user_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 101,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 102,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 103,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 104,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 105,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 106,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 107,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 201,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 202,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 203,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 204,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 205,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 206,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 207,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 208,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 209,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 210,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 211,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 212,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 221,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 222,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 223,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 224,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 225,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 226,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 227,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 228,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 229,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 230,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 231,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 232,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 233,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 234,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 235,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 236,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 237,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 238,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 251,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 252,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 253,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 301,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 302,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 303,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 304,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 305,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 306,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 320,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 321,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 322,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 323,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 324,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 325,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 326,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 327,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 328,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 329,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 341,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 342,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 345,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 346,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 347,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 351,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 352,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 355,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 356,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 357,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 358,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 371,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 372,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 373,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 401,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 402,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 403,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 404,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 405,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 406,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 425,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 426,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 427,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 434,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 435,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 436,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 437,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 438,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 439,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 440,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 445,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 446,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 448,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 449,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 450,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 451,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 452,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 453,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 454,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 455,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 456,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 457,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 458,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 461,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 462,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 463,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 464,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 465,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 466,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 481,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 482,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 483,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 484,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 485,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 486,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 501,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 502,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 503,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 504,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 505,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 506,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 507,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 508,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 509,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 510,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 521,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 522,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 523,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 524,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 525,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 526,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 600,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 601,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 610,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 611,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 612,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 613,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 614,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 620,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 621,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 622,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 630,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 631,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 632,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 640,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 641,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 651,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 652,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 653,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 654,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 655,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 656,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 657,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 681,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 682,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 701,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 702,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 703,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 721,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 722,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 723,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 724,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 741,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 742,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 743,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 761,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 762,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 771,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 772,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 773,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 781,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 782,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 783,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 791,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 792,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 5,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 6,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 7,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 8,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 9,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 10,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 11,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 12,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 13,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 14,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 15,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 31,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 32,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 33,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 34,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 3, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 35,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 5, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 36,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 37,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 38,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 51,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 52,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 53,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 71,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 72,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 73,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 81,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 82,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 83,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 84,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 91,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 92,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 93,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 94,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 95,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 96,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 97,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 98,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 99,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 100,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 101,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "menu",
                keyColumn: "menu_id",
                keyValue: 102,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 51,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 52,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 53,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 54,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 55,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 56,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 57,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 71,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 72,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 73,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 91,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 92,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "module",
                keyColumn: "module_id",
                keyValue: 93,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "process_type",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 3,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 4,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 5,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 6,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "role",
                keyColumn: "role_id",
                keyValue: 7,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "service",
                keyColumn: "service_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "supply_type",
                keyColumn: "supply_type_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "supply_type",
                keyColumn: "supply_type_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "user_role",
                keyColumn: "user_role_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "security",
                table: "user_role",
                keyColumn: "user_role_id",
                keyValue: 2,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "utility",
                keyColumn: "utility_id",
                keyValue: 1,
                columns: new[] { "created_by", "updated_by" },
                values: new object[] { 1, null });
        }
    }
}
