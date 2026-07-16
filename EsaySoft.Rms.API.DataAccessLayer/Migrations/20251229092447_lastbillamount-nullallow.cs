using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class lastbillamountnullallow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "last_bill_amount",
                schema: "trans",
                table: "consumer_billing_summary",
                type: "numeric(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,3)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "last_bill_amount",
                schema: "trans",
                table: "consumer_billing_summary",
                type: "numeric(18,3)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,3)",
                oldNullable: true);
        }
    }
}
