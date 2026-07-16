using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class consumerchangehistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "consumer_change_history",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumer_id = table.Column<int>(type: "integer", nullable: false),
                    request_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    property_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    old_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    change_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    changed_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    changed_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consumer_change_history", x => x.id);
                    table.ForeignKey(
                        name: "FK_consumer_change_history_consumer_consumer_id",
                        column: x => x.consumer_id,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumerid");
                });

            migrationBuilder.CreateIndex(
                name: "IX_consumer_change_history_consumer_id",
                schema: "master",
                table: "consumer_change_history",
                column: "consumer_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_change_history_consumer_property_changedon",
                schema: "master",
                table: "consumer_change_history",
                columns: new[] { "consumer_id", "changed_on" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "consumer_change_history",
                schema: "master");
        }
    }
}
