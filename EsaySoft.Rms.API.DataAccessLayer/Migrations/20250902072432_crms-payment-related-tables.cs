using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class crmspaymentrelatedtables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "crms_payment_info",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumer_application_no = table.Column<string>(type: "text", nullable: false),
                    crm_service_request_id = table.Column<long>(type: "bigint", nullable: false),
                    applicant_name = table.Column<string>(type: "text", nullable: false),
                    connection_type = table.Column<string>(type: "text", nullable: true),
                    office = table.Column<string>(type: "text", nullable: true),
                    supply_type = table.Column<string>(type: "text", nullable: true),
                    load_type = table.Column<string>(type: "text", nullable: true),
                    phase = table.Column<string>(type: "text", nullable: true),
                    tariff_category = table.Column<string>(type: "text", nullable: true),
                    gateway = table.Column<string>(type: "text", nullable: true),
                    utility_type = table.Column<string>(type: "text", nullable: true),
                    total_payable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    paid_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    payment_collection_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    due_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    is_payment_done = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_synced_with_crms = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_canceled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_crms_payment_info_id", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "crms_payment_detail",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    crms_payment_info_id = table.Column<long>(type: "bigint", nullable: false),
                    payment_collection_month = table.Column<int>(type: "integer", nullable: true),
                    payment_collection_year = table.Column<int>(type: "integer", nullable: true),
                    payment_mode = table.Column<string>(type: "text", nullable: false),
                    payment_collection_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    payable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    paid_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    due_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    payment_collection_status = table.Column<string>(type: "text", nullable: false),
                    cheque_no = table.Column<string>(type: "text", nullable: true),
                    cheque_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    drawee_bank = table.Column<string>(type: "text", nullable: true),
                    transaction_no = table.Column<string>(type: "text", nullable: true),
                    transaction_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fin_year_id = table.Column<int>(type: "integer", nullable: true),
                    fin_year_detail_id = table.Column<int>(type: "integer", nullable: true),
                    payment_receipt_no = table.Column<string>(type: "text", nullable: true),
                    cancel_reason = table.Column<string>(type: "text", nullable: true),
                    cancel_other_reason = table.Column<string>(type: "text", nullable: true),
                    cancel_reason_id = table.Column<int>(type: "integer", nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_crms_payment_detail_id", x => x.id);
                    table.ForeignKey(
                        name: "fk_crms_payment_detail_crms_payment_info",
                        column: x => x.crms_payment_info_id,
                        principalSchema: "trans",
                        principalTable: "crms_payment_info",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_crms_payment_detail_crms_payment_info_id",
                schema: "trans",
                table: "crms_payment_detail",
                column: "crms_payment_info_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "crms_payment_detail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "crms_payment_info",
                schema: "trans");
        }
    }
}
