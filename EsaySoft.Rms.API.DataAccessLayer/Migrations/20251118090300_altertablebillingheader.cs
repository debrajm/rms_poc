using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class altertablebillingheader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "bulk_print_date",
                schema: "trans",
                table: "billing_header",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "individual_print_date",
                schema: "trans",
                table: "billing_header",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bulk_print_date",
                schema: "trans",
                table: "billing_header");

            migrationBuilder.DropColumn(
                name: "individual_print_date",
                schema: "trans",
                table: "billing_header");
        }
    }
}
