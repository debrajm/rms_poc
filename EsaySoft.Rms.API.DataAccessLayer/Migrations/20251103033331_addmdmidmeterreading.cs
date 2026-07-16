using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addmdmidmeterreading : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_manual_entry",
                schema: "trans",
                table: "meterreading",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "mdm_id",
                schema: "trans",
                table: "meterreading",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_manual_entry",
                schema: "trans",
                table: "meterreading");

            migrationBuilder.DropColumn(
                name: "mdm_id",
                schema: "trans",
                table: "meterreading");
        }
    }
}
