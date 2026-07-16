using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class createPaymentImportDump : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "payment_collection_import_dump",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumer_id = table.Column<string>(type: "text", nullable: true),
                    bill_no = table.Column<long>(type: "bigint", nullable: true),
                    bill_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    payment_collection_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    payment_mode = table.Column<string>(type: "text", nullable: true),
                    receipt_no = table.Column<string>(type: "text", nullable: true),
                    payable_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    paid_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    transaction_ref_no = table.Column<string>(type: "text", nullable: true),
                    transaction_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cheque_no = table.Column<string>(type: "text", nullable: true),
                    cheque_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ifsc_code = table.Column<string>(type: "text", nullable: true),
                    gateway = table.Column<string>(type: "text", nullable: true),
                    division_code = table.Column<string>(type: "text", nullable: true),
                    sub_division_code = table.Column<string>(type: "text", nullable: true),
                    billing_group = table.Column<string>(type: "text", nullable: true),
                    utility_type = table.Column<string>(type: "text", nullable: true),
                    is_validate = table.Column<bool>(type: "boolean", nullable: true),
                    is_approve = table.Column<bool>(type: "boolean", nullable: true),
                    is_process = table.Column<int>(type: "integer", nullable: true),
                    validation_message = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Createdby = table.Column<int>(type: "integer", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Updatedby = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("payment_collection_import_dump_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payment_collection_import_validation_info",
                schema: "trans",
                columns: table => new
                {
                    payment_collection_import_validation_info_id = table.Column<string>(type: "text", nullable: false),
                    payment_collection_import_dump_id = table.Column<long>(type: "bigint", nullable: false),
                    validation_type = table.Column<int>(type: "integer", nullable: true),
                    property_name = table.Column<string>(type: "text", nullable: true),
                    message = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("payment_collection_import_validation_info_id_pkey", x => x.payment_collection_import_validation_info_id);
                    table.ForeignKey(
                        name: "payment_collection_import_validation_info_payment_collection_import_validation_info_id_fkey",
                        column: x => x.payment_collection_import_dump_id,
                        principalSchema: "trans",
                        principalTable: "payment_collection_import_dump",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_payment_collection_import_validation_info_payment_collectio~",
                schema: "trans",
                table: "payment_collection_import_validation_info",
                column: "payment_collection_import_dump_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "payment_collection_import_validation_info",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "payment_collection_import_dump",
                schema: "trans");
        }
    }
}
