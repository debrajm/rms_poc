using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class connectionenddate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "applied_to_date",
                schema: "master",
                table: "consumer_connection_history",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "applied_to_date",
                schema: "master",
                table: "consumer_connection_history");
        }
    }
}
