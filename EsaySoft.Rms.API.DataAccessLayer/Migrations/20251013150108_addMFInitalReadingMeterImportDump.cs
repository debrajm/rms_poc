using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addMFInitalReadingMeterImportDump : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "initialreading",
                schema: "master",
                table: "meterimportdump",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "mf",
                schema: "master",
                table: "meterimportdump",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "initialreading",
                schema: "master",
                table: "meter",
                type: "numeric",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "initialreading",
                schema: "master",
                table: "meterimportdump");

            migrationBuilder.DropColumn(
                name: "mf",
                schema: "master",
                table: "meterimportdump");

            migrationBuilder.DropColumn(
                name: "initialreading",
                schema: "master",
                table: "meter");
        }
    }
}
