using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class countryphonecode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "phone_code",
                schema: "master",
                table: "country",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "phone_no_length",
                schema: "master",
                table: "country",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "phone_code",
                schema: "master",
                table: "country");

            migrationBuilder.DropColumn(
                name: "phone_no_length",
                schema: "master",
                table: "country");
        }
    }
}
