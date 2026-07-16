using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addcolumnoffice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "circle_code",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.DropColumn(
                name: "circle_name",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.DropColumn(
                name: "division_code",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.DropColumn(
                name: "division_name",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.DropColumn(
                name: "region_code",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.DropColumn(
                name: "region_name",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.DropColumn(
                name: "section_code",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.DropColumn(
                name: "section_name",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.DropColumn(
                name: "subdivision_code",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.DropColumn(
                name: "subdivision_name",
                schema: "master",
                table: "consumer_import_dump");

            migrationBuilder.RenameColumn(
                name: "zone_name",
                schema: "master",
                table: "consumer_import_dump",
                newName: "office_name");

            migrationBuilder.RenameColumn(
                name: "zone_code",
                schema: "master",
                table: "consumer_import_dump",
                newName: "office_code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "office_name",
                schema: "master",
                table: "consumer_import_dump",
                newName: "zone_name");

            migrationBuilder.RenameColumn(
                name: "office_code",
                schema: "master",
                table: "consumer_import_dump",
                newName: "zone_code");

            migrationBuilder.AddColumn<string>(
                name: "circle_code",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "circle_name",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "division_code",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "division_name",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "region_code",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "region_name",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "section_code",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "section_name",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "subdivision_code",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "subdivision_name",
                schema: "master",
                table: "consumer_import_dump",
                type: "text",
                nullable: true);
        }
    }
}
