using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addBaseEntityFileUploadDeail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                schema: "job",
                table: "uploadedfiledetails",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Createdby",
                schema: "job",
                table: "uploadedfiledetails",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "job",
                table: "uploadedfiledetails",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "job",
                table: "uploadedfiledetails",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                schema: "job",
                table: "uploadedfiledetails",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updatedby",
                schema: "job",
                table: "uploadedfiledetails",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                schema: "job",
                table: "uploadedfiledetails");

            migrationBuilder.DropColumn(
                name: "Createdby",
                schema: "job",
                table: "uploadedfiledetails");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "job",
                table: "uploadedfiledetails");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "job",
                table: "uploadedfiledetails");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                schema: "job",
                table: "uploadedfiledetails");

            migrationBuilder.DropColumn(
                name: "Updatedby",
                schema: "job",
                table: "uploadedfiledetails");
        }
    }
}
