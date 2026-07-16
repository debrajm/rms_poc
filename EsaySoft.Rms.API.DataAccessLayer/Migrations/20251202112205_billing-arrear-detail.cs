using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billingarreardetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_locked",
                schema: "trans",
                table: "billing_header",
                type: "boolean",
                nullable: false,
                defaultValueSql: "false");

            migrationBuilder.CreateTable(
                name: "billing_arrear_detail",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    bill_header_id = table.Column<long>(type: "bigint", nullable: false),
                    bill_no = table.Column<long>(type: "bigint", nullable: true),
                    arrear_bill_header_id = table.Column<long>(type: "bigint", nullable: false),
                    arrear_bill_no = table.Column<long>(type: "bigint", nullable: true),
                    arrear_amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billing_arrear_detail_id", x => x.id);
                    table.ForeignKey(
                        name: "fk_billing_arrear_detail_arrear_bill_header_id",
                        column: x => x.arrear_bill_header_id,
                        principalSchema: "trans",
                        principalTable: "billing_header",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_billing_arrear_detail_bill_header_id",
                        column: x => x.bill_header_id,
                        principalSchema: "trans",
                        principalTable: "billing_header",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_billing_arrear_detail_arrear_bill_header_id",
                schema: "trans",
                table: "billing_arrear_detail",
                column: "arrear_bill_header_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_arrear_detail_bill_header_id",
                schema: "trans",
                table: "billing_arrear_detail",
                column: "bill_header_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "billing_arrear_detail",
                schema: "trans");

            migrationBuilder.DropColumn(
                name: "is_locked",
                schema: "trans",
                table: "billing_header");
        }
    }
}
