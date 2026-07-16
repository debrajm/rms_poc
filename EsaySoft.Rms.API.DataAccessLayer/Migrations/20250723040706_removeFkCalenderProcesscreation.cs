using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class removeFkCalenderProcesscreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "processcreation_calendarid_fkey",
                schema: "master",
                table: "processcreation");

            migrationBuilder.DropIndex(
                name: "IX_processcreation_calendaryearid",
                schema: "master",
                table: "processcreation");

            migrationBuilder.DropColumn(
                name: "calendaryearid",
                schema: "master",
                table: "processcreation");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "calendaryearid",
                schema: "master",
                table: "processcreation",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_processcreation_calendaryearid",
                schema: "master",
                table: "processcreation",
                column: "calendaryearid");

            migrationBuilder.AddForeignKey(
                name: "processcreation_calendarid_fkey",
                schema: "master",
                table: "processcreation",
                column: "calendaryearid",
                principalSchema: "master",
                principalTable: "calendaryearmaster",
                principalColumn: "id");
        }
    }
}
