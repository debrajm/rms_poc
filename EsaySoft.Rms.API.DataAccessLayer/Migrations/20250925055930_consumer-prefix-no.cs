using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumerprefixno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "consumer_no",
                schema: "master",
                table: "consumer",
                newName: "consumer_no_prefix");

            migrationBuilder.AddColumn<int>(
                name: "consumer_sequence_no",
                schema: "master",
                table: "consumer",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "consumer_sequence_no",
                schema: "master",
                table: "consumer");

            migrationBuilder.RenameColumn(
                name: "consumer_no_prefix",
                schema: "master",
                table: "consumer",
                newName: "consumer_no");
        }
    }
}
