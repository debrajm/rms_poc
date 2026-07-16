using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class locationuniqueindex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_street_city_id",
                schema: "master",
                table: "street");

            migrationBuilder.DropIndex(
                name: "IX_state_country_id",
                schema: "master",
                table: "state");

            migrationBuilder.DropIndex(
                name: "IX_city_state_id",
                schema: "master",
                table: "city");

            migrationBuilder.CreateIndex(
                name: "idx_cityid_streetname",
                schema: "master",
                table: "street",
                columns: new[] { "city_id", "street_code", "street_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_streetcode_streetname",
                schema: "master",
                table: "street",
                columns: new[] { "street_code", "street_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_countryid_statename",
                schema: "master",
                table: "state",
                columns: new[] { "country_id", "state_code", "state_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_statecode_statename",
                schema: "master",
                table: "state",
                columns: new[] { "state_code", "state_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_country_name",
                schema: "master",
                table: "country",
                column: "country_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_citycode_cityname",
                schema: "master",
                table: "city",
                columns: new[] { "city_code", "city_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_stateid_cityname",
                schema: "master",
                table: "city",
                columns: new[] { "state_id", "city_code", "city_name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_cityid_streetname",
                schema: "master",
                table: "street");

            migrationBuilder.DropIndex(
                name: "idx_streetcode_streetname",
                schema: "master",
                table: "street");

            migrationBuilder.DropIndex(
                name: "idx_countryid_statename",
                schema: "master",
                table: "state");

            migrationBuilder.DropIndex(
                name: "idx_statecode_statename",
                schema: "master",
                table: "state");

            migrationBuilder.DropIndex(
                name: "idx_country_name",
                schema: "master",
                table: "country");

            migrationBuilder.DropIndex(
                name: "idx_citycode_cityname",
                schema: "master",
                table: "city");

            migrationBuilder.DropIndex(
                name: "idx_stateid_cityname",
                schema: "master",
                table: "city");

            migrationBuilder.CreateIndex(
                name: "IX_street_city_id",
                schema: "master",
                table: "street",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_state_country_id",
                schema: "master",
                table: "state",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "IX_city_state_id",
                schema: "master",
                table: "city",
                column: "state_id");
        }
    }
}
