using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addcolumnMeterdataparser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "filename",
                schema: "job",
                table: "meterdataparser",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "filepath",
                schema: "job",
                table: "meterdataparser",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "filesize",
                schema: "job",
                table: "meterdataparser",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "messages",
                schema: "job",
                table: "meterdataparser",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "originalfilename",
                schema: "job",
                table: "meterdataparser",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "totalinserted",
                schema: "job",
                table: "meterdataparser",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "totalrecord",
                schema: "job",
                table: "meterdataparser",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "uploadedat",
                schema: "job",
                table: "meterdataparser",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "filename",
                schema: "job",
                table: "meterdataparser");

            migrationBuilder.DropColumn(
                name: "filepath",
                schema: "job",
                table: "meterdataparser");

            migrationBuilder.DropColumn(
                name: "filesize",
                schema: "job",
                table: "meterdataparser");

            migrationBuilder.DropColumn(
                name: "messages",
                schema: "job",
                table: "meterdataparser");

            migrationBuilder.DropColumn(
                name: "originalfilename",
                schema: "job",
                table: "meterdataparser");

            migrationBuilder.DropColumn(
                name: "totalinserted",
                schema: "job",
                table: "meterdataparser");

            migrationBuilder.DropColumn(
                name: "totalrecord",
                schema: "job",
                table: "meterdataparser");

            migrationBuilder.DropColumn(
                name: "uploadedat",
                schema: "job",
                table: "meterdataparser");
        }
    }
}
