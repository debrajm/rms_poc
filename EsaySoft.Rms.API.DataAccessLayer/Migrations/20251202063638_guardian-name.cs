using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class guardianname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "guardian_name",
                schema: "master",
                table: "person",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "guardian_name",
                schema: "master",
                table: "person");
        }
    }
}
