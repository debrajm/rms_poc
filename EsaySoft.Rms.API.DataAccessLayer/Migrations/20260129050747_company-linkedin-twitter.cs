using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class companylinkedintwitter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "company_linkedin",
                schema: "master",
                table: "company",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_twitter",
                schema: "master",
                table: "company",
                type: "character varying",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "company",
                keyColumn: "company_id",
                keyValue: 1,
                columns: new[] { "company_linkedin", "company_twitter" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "company_linkedin",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "company_twitter",
                schema: "master",
                table: "company");
        }
    }
}
