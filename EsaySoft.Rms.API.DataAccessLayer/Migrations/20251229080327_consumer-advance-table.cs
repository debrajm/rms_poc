using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumeradvancetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"update master.consumer set consumer_status = 630 where consumer_status = 771;");
            migrationBuilder.Sql(@"update master.consumer set consumer_status = 631 where consumer_status = 772;");
            migrationBuilder.Sql(@"update master.consumer set consumer_status = 632 where consumer_status = 773;");
            migrationBuilder.Sql(@"update master.consumer_connection_history set connection_status_id = 630 where connection_status_id = 771;");
            migrationBuilder.Sql(@"update master.consumer_connection_history set connection_status_id = 631 where connection_status_id = 772;");
            migrationBuilder.Sql(@"update master.consumer_connection_history set connection_status_id = 632 where connection_status_id = 773;");

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 771);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 772);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 773);

            migrationBuilder.AlterColumn<int>(
                name: "consumer_status",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: false,
                defaultValue: 630,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 771);

            migrationBuilder.CreateTable(
                name: "consumer_advance_detail",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumer_id = table.Column<int>(type: "integer", nullable: false),
                    finyear_id = table.Column<int>(type: "integer", nullable: false),
                    finyear_detail_id = table.Column<int>(type: "integer", nullable: false),
                    payment_collection_detail_id = table.Column<long>(type: "bigint", nullable: true),
                    payment_date = table.Column<DateTime>(type: "date", nullable: false),
                    receipt_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    paid_amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    paymentmode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cheque_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cheque_date = table.Column<DateTime>(type: "date", nullable: true),
                    drawee_bank = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    transaction_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    transaction_date = table.Column<DateTime>(type: "date", nullable: true),
                    is_canceled = table.Column<bool>(type: "boolean", nullable: false),
                    cancel_reason_id = table.Column<int>(type: "integer", nullable: true),
                    cancel_reason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    cancel_other_reason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consumer_advance_detail", x => x.id);
                    table.ForeignKey(
                        name: "fk_consumer_advance_detail_consumer_id",
                        column: x => x.consumer_id,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumer_id");
                    table.ForeignKey(
                        name: "fk_consumer_advance_detail_finyear_id",
                        column: x => x.finyear_id,
                        principalSchema: "master",
                        principalTable: "financial_year",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_consumer_advance_finyear_detail_id",
                        column: x => x.finyear_detail_id,
                        principalSchema: "master",
                        principalTable: "financial_year_detail",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_consumer_advance_payment_collection_detail_id",
                        column: x => x.payment_collection_detail_id,
                        principalSchema: "trans",
                        principalTable: "payment_collection_detail",
                        principalColumn: "payment_collection_detail_id");
                });

            migrationBuilder.CreateTable(
                name: "consumer_billing_summary",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumer_id = table.Column<int>(type: "integer", nullable: false),
                    last_meter_reading = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    last_meter_reading_date = table.Column<decimal>(type: "timestamp without time zone", nullable: true),
                    last_consume_unit = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    average_reading = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    billing_header_id = table.Column<long>(type: "bigint", nullable: true),
                    last_bill_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    last_bill_amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    payment_collection_detail_id = table.Column<long>(type: "bigint", nullable: true),
                    last_paid_admount = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    last_payment_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    due_amount = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    advance_amount = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consumer_billing_summary", x => x.id);
                    table.ForeignKey(
                        name: "fk_consumer_billing_summary_billing_header_id",
                        column: x => x.billing_header_id,
                        principalSchema: "trans",
                        principalTable: "billing_header",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_consumer_billing_summary_consumer_id",
                        column: x => x.consumer_id,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumer_id");
                    table.ForeignKey(
                        name: "fk_consumer_billing_summary_payment_collection_detail_id",
                        column: x => x.payment_collection_detail_id,
                        principalSchema: "trans",
                        principalTable: "payment_collection_detail",
                        principalColumn: "payment_collection_detail_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_consumer_advance_detail_finyear_detail_id",
                schema: "trans",
                table: "consumer_advance_detail",
                column: "finyear_detail_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_advance_detail_finyear_id",
                schema: "trans",
                table: "consumer_advance_detail",
                column: "finyear_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_advance_detail_payment_collection_detail_id",
                schema: "trans",
                table: "consumer_advance_detail",
                column: "payment_collection_detail_id");

            migrationBuilder.CreateIndex(
                name: "ix_consumer_billing_summary_consumer_id",
                schema: "trans",
                table: "consumer_advance_detail",
                column: "consumer_id");

            migrationBuilder.CreateIndex(
                name: "ux_consumer_advance_consumer_id_finyearid_detail_id",
                schema: "trans",
                table: "consumer_advance_detail",
                columns: new[] { "consumer_id", "finyear_id", "finyear_detail_id" });

            migrationBuilder.CreateIndex(
                name: "IX_consumer_billing_summary_billing_header_id",
                schema: "trans",
                table: "consumer_billing_summary",
                column: "billing_header_id");

            migrationBuilder.CreateIndex(
                name: "ix_consumer_billing_summary_consumer_id1",
                schema: "trans",
                table: "consumer_billing_summary",
                column: "consumer_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_billing_summary_payment_collection_detail_id",
                schema: "trans",
                table: "consumer_billing_summary",
                column: "payment_collection_detail_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "consumer_advance_detail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "consumer_billing_summary",
                schema: "trans");

            migrationBuilder.AlterColumn<int>(
                name: "consumer_status",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: false,
                defaultValue: 771,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 630);

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "sys_code", "updated_on", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 771, null, "Active", "CONSUMER_STATUS", null, null, "Active", 1, "ACT", null, null, null },
                    { 772, null, "Temporary Disconnected", "CONSUMER_STATUS", null, null, "Temporary Disconnected", 2, "TD", null, null, null },
                    { 773, null, "Permanent Disconnected", "CONSUMER_STATUS", null, null, "Permanent Disconnected", 3, "PD", null, null, null }
                });
        }
    }
}
