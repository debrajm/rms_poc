using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class locationwiseprocesssummary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "consumer_process_summary",
                schema: "trans");

            migrationBuilder.CreateTable(
                name: "location_wise_process_summary",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    admin_hierarchy_id = table.Column<int>(type: "integer", nullable: false),
                    finyear_id = table.Column<int>(type: "integer", nullable: false),
                    finyear_detail_id = table.Column<int>(type: "integer", nullable: false),
                    billing_group_id = table.Column<long>(type: "bigint", nullable: false),
                    active_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    temp_disconnect_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    perm_disconnet_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_reading_receive_count = table.Column<long>(type: "bigint", nullable: false),
                    total_valid_reading_count = table.Column<long>(type: "bigint", nullable: false),
                    total_in_valid_reading_count = table.Column<long>(type: "bigint", nullable: false),
                    total_consumer_unit = table.Column<long>(type: "bigint", nullable: false),
                    total_billed_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_valid_bill_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_invalid_bill_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_un_billed_counsumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_billed_amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    full_paid_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    partial_paid_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_receive_amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    last_processed_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_location_wise_process_summary", x => x.id);
                    table.ForeignKey(
                        name: "fk_consumer_process_summary_admin_hierarchy_id",
                        column: x => x.admin_hierarchy_id,
                        principalSchema: "master",
                        principalTable: "admin_hierarchy",
                        principalColumn: "admin_hierarchy_id");
                    table.ForeignKey(
                        name: "fk_consumer_process_summary_billing_group_id",
                        column: x => x.billing_group_id,
                        principalSchema: "master",
                        principalTable: "billing_group",
                        principalColumn: "billing_group_id");
                    table.ForeignKey(
                        name: "fk_consumer_process_summary_finyear_detail_id",
                        column: x => x.finyear_detail_id,
                        principalSchema: "master",
                        principalTable: "financial_year_detail",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_consumer_process_summary_finyear_id",
                        column: x => x.finyear_id,
                        principalSchema: "master",
                        principalTable: "financial_year",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_location_wise_process_summary_billing_group_id",
                schema: "trans",
                table: "location_wise_process_summary",
                column: "billing_group_id");

            migrationBuilder.CreateIndex(
                name: "IX_location_wise_process_summary_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary",
                column: "finyear_detail_id");

            migrationBuilder.CreateIndex(
                name: "IX_location_wise_process_summary_finyear_id",
                schema: "trans",
                table: "location_wise_process_summary",
                column: "finyear_id");

            migrationBuilder.CreateIndex(
                name: "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "location_wise_process_summary",
                columns: new[] { "admin_hierarchy_id", "finyear_id", "finyear_detail_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "location_wise_process_summary",
                schema: "trans");

            migrationBuilder.CreateTable(
                name: "consumer_process_summary",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    admin_hierarchy_id = table.Column<int>(type: "integer", nullable: false),
                    billing_group_id = table.Column<long>(type: "bigint", nullable: false),
                    finyear_detail_id = table.Column<int>(type: "integer", nullable: false),
                    finyear_id = table.Column<int>(type: "integer", nullable: false),
                    active_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    full_paid_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    last_processed_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    partial_paid_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    perm_disconnet_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    temp_disconnect_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_billed_amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    total_billed_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_consumer_unit = table.Column<long>(type: "bigint", nullable: false),
                    total_in_valid_reading_count = table.Column<long>(type: "bigint", nullable: false),
                    total_invalid_bill_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_reading_receive_count = table.Column<long>(type: "bigint", nullable: false),
                    total_receive_amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    total_un_billed_counsumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_valid_bill_consumer_count = table.Column<long>(type: "bigint", nullable: false),
                    total_valid_reading_count = table.Column<long>(type: "bigint", nullable: false),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consumer_process_summary_id", x => x.id);
                    table.ForeignKey(
                        name: "fk_consumer_process_summary_admin_hierarchy_id",
                        column: x => x.admin_hierarchy_id,
                        principalSchema: "master",
                        principalTable: "admin_hierarchy",
                        principalColumn: "admin_hierarchy_id");
                    table.ForeignKey(
                        name: "fk_consumer_process_summary_billing_group_id",
                        column: x => x.billing_group_id,
                        principalSchema: "master",
                        principalTable: "billing_group",
                        principalColumn: "billing_group_id");
                    table.ForeignKey(
                        name: "fk_consumer_process_summary_finyear_detail_id",
                        column: x => x.finyear_detail_id,
                        principalSchema: "master",
                        principalTable: "financial_year_detail",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_consumer_process_summary_finyear_id",
                        column: x => x.finyear_id,
                        principalSchema: "master",
                        principalTable: "financial_year",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_consumer_process_summary_billing_group_id",
                schema: "trans",
                table: "consumer_process_summary",
                column: "billing_group_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_process_summary_finyear_detail_id",
                schema: "trans",
                table: "consumer_process_summary",
                column: "finyear_detail_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_process_summary_finyear_id",
                schema: "trans",
                table: "consumer_process_summary",
                column: "finyear_id");

            migrationBuilder.CreateIndex(
                name: "uk_consumer_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id",
                schema: "trans",
                table: "consumer_process_summary",
                columns: new[] { "admin_hierarchy_id", "finyear_id", "finyear_detail_id" },
                unique: true);
        }
    }
}
