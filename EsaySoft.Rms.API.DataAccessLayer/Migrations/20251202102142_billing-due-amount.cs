using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billingdueamount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "due_amount",
                schema: "trans",
                table: "billing_detail",
                type: "numeric(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);


            migrationBuilder.Sql("UPDATE trans.billing_detail SET due_amount = calculated_amount WHERE due_amount IS NULL");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "due_amount",
                schema: "trans",
                table: "billing_detail");
        }
    }
}
