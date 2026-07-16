using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class changesinconsumer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "new_consumer_kyc_details",
                schema: "master");

            migrationBuilder.DropTable(
                name: "new_consumer",
                schema: "master");

            migrationBuilder.RenameColumn(
                name: "phon_eno",
                schema: "master",
                table: "consumer",
                newName: "phone_no");

            migrationBuilder.AlterColumn<int>(
                name: "finyear_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "finyear_detail_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "consumer_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "billing_header_id",
                schema: "trans",
                table: "payment_collection",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "billing_group_id",
                schema: "trans",
                table: "payment_collection",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "mdm_consumer_id",
                schema: "master",
                table: "consumer",
                type: "text",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "billing_group_id",
                schema: "master",
                table: "consumer",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "admin_hierarchy_id",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "tariff_category_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "finyear_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "finyear_detail_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.Sql(
               @"update master.consumer set network_hierarchy_id = null where network_hierarchy_id = 0;");

            migrationBuilder.CreateIndex(
                name: "IX_payment_collection_billing_group_id",
                schema: "trans",
                table: "payment_collection",
                column: "billing_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_consumer_adminhierarchyid_networkid_billingcycle_billinggroup",
                schema: "master",
                table: "consumer",
                columns: new[] { "admin_hierarchy_id", "network_hierarchy_id", "billing_cycle_id", "billing_group_id" });

            migrationBuilder.CreateIndex(
                name: "IX_consumer_billing_group_id",
                schema: "master",
                table: "consumer",
                column: "billing_group_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_network_hierarchy_id",
                schema: "master",
                table: "consumer",
                column: "network_hierarchy_id");

            migrationBuilder.AddForeignKey(
                name: "consumer_admin_hierarchy_id_fkey",
                schema: "master",
                table: "consumer",
                column: "admin_hierarchy_id",
                principalSchema: "master",
                principalTable: "admin_hierarchy",
                principalColumn: "admin_hierarchy_id");

            migrationBuilder.AddForeignKey(
                name: "consumer_billing_group_id_fkey",
                schema: "master",
                table: "consumer",
                column: "billing_group_id",
                principalSchema: "master",
                principalTable: "billing_group",
                principalColumn: "billing_group_id");

            migrationBuilder.AddForeignKey(
                name: "consumer_network_hierarchy_id_fkey",
                schema: "master",
                table: "consumer",
                column: "network_hierarchy_id",
                principalSchema: "master",
                principalTable: "network_admin_hierarchy",
                principalColumn: "network_admin_hierarchy_id");

            migrationBuilder.AddForeignKey(
                name: "fk_paymentcollection_billinggroup",
                schema: "trans",
                table: "payment_collection",
                column: "billing_group_id",
                principalSchema: "master",
                principalTable: "billing_group",
                principalColumn: "billing_group_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "consumer_admin_hierarchy_id_fkey",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropForeignKey(
                name: "consumer_billing_group_id_fkey",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropForeignKey(
                name: "consumer_network_hierarchy_id_fkey",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropForeignKey(
                name: "fk_paymentcollection_billinggroup",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropIndex(
                name: "IX_payment_collection_billing_group_id",
                schema: "trans",
                table: "payment_collection");

            migrationBuilder.DropIndex(
                name: "ix_consumer_adminhierarchyid_networkid_billingcycle_billinggroup",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropIndex(
                name: "IX_consumer_billing_group_id",
                schema: "master",
                table: "consumer");

            migrationBuilder.DropIndex(
                name: "IX_consumer_network_hierarchy_id",
                schema: "master",
                table: "consumer");

            migrationBuilder.RenameColumn(
                name: "phone_no",
                schema: "master",
                table: "consumer",
                newName: "phon_eno");

            migrationBuilder.AlterColumn<int>(
                name: "finyear_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "finyear_detail_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "consumer_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<long>(
                name: "billing_header_id",
                schema: "trans",
                table: "payment_collection",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "billing_group_id",
                schema: "trans",
                table: "payment_collection",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "payment_collection",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<long>(
                name: "mdm_consumer_id",
                schema: "master",
                table: "consumer",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "billing_group_id",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "admin_hierarchy_id",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "tariff_category_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "finyear_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "finyear_detail_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "admin_hierarchy_id",
                schema: "trans",
                table: "billing_header",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateTable(
                name: "new_consumer",
                schema: "master",
                columns: table => new
                {
                    consumer_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    admin_hierarchy_id = table.Column<int>(type: "integer", nullable: true),
                    service_id = table.Column<int>(type: "integer", nullable: true),
                    consumer_account_no = table.Column<string>(type: "text", nullable: false),
                    consumer_alt_id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    consumer_email = table.Column<string>(type: "text", nullable: true),
                    consumer_first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    consumer_full_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    consumer_guardian_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    consumer_land_line = table.Column<string>(type: "text", nullable: true),
                    consumer_last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    consumer_lat = table.Column<string>(type: "text", nullable: true),
                    consumer_long = table.Column<string>(type: "text", nullable: true),
                    consumer_middle_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    consumer_mobile = table.Column<string>(type: "text", nullable: true),
                    consumer_no = table.Column<string>(type: "text", nullable: false),
                    consumer_salutation_id = table.Column<int>(type: "integer", nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("newconsumer_pkey", x => x.consumer_id);
                    table.ForeignKey(
                        name: "consumer_adminhierarchyid_fkey",
                        column: x => x.admin_hierarchy_id,
                        principalSchema: "master",
                        principalTable: "admin_hierarchy",
                        principalColumn: "admin_hierarchy_id");
                    table.ForeignKey(
                        name: "consumer_serviceid_fkey",
                        column: x => x.service_id,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "service_id");
                });

            migrationBuilder.CreateTable(
                name: "new_consumer_kyc_details",
                schema: "master",
                columns: table => new
                {
                    consumer_kyc_details_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumer_id = table.Column<long>(type: "bigint", nullable: true),
                    consumer_bill_address1 = table.Column<string>(type: "text", nullable: true),
                    consumer_bill_address2 = table.Column<string>(type: "text", nullable: true),
                    consumer_bill_address3 = table.Column<string>(type: "text", nullable: true),
                    consumer_bill_district_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_bill_panchayat_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_bill_pincode = table.Column<int>(type: "integer", nullable: true),
                    consumer_bill_state_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_bill_town_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_date_of_birth = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    consumer_location_type_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_occupation = table.Column<string>(type: "text", nullable: true),
                    consumer_pan = table.Column<string>(type: "text", nullable: true),
                    consumer_site_address1 = table.Column<string>(type: "text", nullable: true),
                    consumer_site_address2 = table.Column<string>(type: "text", nullable: true),
                    consumer_site_address3 = table.Column<string>(type: "text", nullable: true),
                    consumer_site_district_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_site_panchayat_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_site_pincode = table.Column<int>(type: "integer", nullable: true),
                    consumer_site_state_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_site_town_altid = table.Column<Guid>(type: "uuid", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumerkycdetails_pkey", x => x.consumer_kyc_details_id);
                    table.ForeignKey(
                        name: "consumerkycdetails_consumerid_fkey",
                        column: x => x.consumer_id,
                        principalSchema: "master",
                        principalTable: "new_consumer",
                        principalColumn: "consumer_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_new_consumer_admin_hierarchy_id",
                schema: "master",
                table: "new_consumer",
                column: "admin_hierarchy_id");

            migrationBuilder.CreateIndex(
                name: "IX_new_consumer_service_id",
                schema: "master",
                table: "new_consumer",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_new_consumer_kyc_details_consumer_id",
                schema: "master",
                table: "new_consumer_kyc_details",
                column: "consumer_id");
        }
    }
}
