using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class createFileUploadDeail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "uploadedfiledetails",
                schema: "job",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    filename = table.Column<string>(type: "text", nullable: true),
                    filepath = table.Column<string>(type: "text", nullable: true),
                    originalfilename = table.Column<string>(type: "text", nullable: true),
                    filesize = table.Column<int>(type: "integer", nullable: true),
                    fileutilitytype = table.Column<string>(type: "text", nullable: true),
                    uploadedat = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    totalinserted = table.Column<long>(type: "bigint", nullable: true),
                    totalrecord = table.Column<long>(type: "bigint", nullable: true),
                    success = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    messages = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("uploadedfiledetail_pkey", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "uploadedfiledetails",
                schema: "job");
        }
    }
}
