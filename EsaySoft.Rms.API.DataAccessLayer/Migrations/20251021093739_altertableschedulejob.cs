using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class altertableschedulejob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "created_by",
                schema: "job",
                table: "schedule_job",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                schema: "job",
                table: "schedule_job",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                schema: "job",
                table: "schedule_job",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_by",
                schema: "job",
                table: "schedule_job");

            migrationBuilder.DropColumn(
                name: "is_active",
                schema: "job",
                table: "schedule_job");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                schema: "job",
                table: "schedule_job");
        }
    }
}
