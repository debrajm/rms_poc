using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumeraddressids : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "city_id",
                schema: "master",
                table: "person",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "country_id",
                schema: "master",
                table: "person",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "state_id",
                schema: "master",
                table: "person",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "street_id",
                schema: "master",
                table: "person",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "city_id",
                schema: "master",
                table: "consumer_meter_installation_info",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "country_id",
                schema: "master",
                table: "consumer_meter_installation_info",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "state_id",
                schema: "master",
                table: "consumer_meter_installation_info",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "street_id",
                schema: "master",
                table: "consumer_meter_installation_info",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "city_id",
                schema: "master",
                table: "person");

            migrationBuilder.DropColumn(
                name: "country_id",
                schema: "master",
                table: "person");

            migrationBuilder.DropColumn(
                name: "state_id",
                schema: "master",
                table: "person");

            migrationBuilder.DropColumn(
                name: "street_id",
                schema: "master",
                table: "person");

            migrationBuilder.DropColumn(
                name: "city_id",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropColumn(
                name: "country_id",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropColumn(
                name: "state_id",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropColumn(
                name: "street_id",
                schema: "master",
                table: "consumer_meter_installation_info");
        }
    }
}
