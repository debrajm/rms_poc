using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billbasedaykey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "control_type_id",
                schema: "master",
                table: "config_key_master",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                schema: "master",
                table: "config_key_master",
                columns: new[] { "id", "control_type_id", "created_on", "created_by", "data_type_id", "default_value", "description", "display_name", "group_name", "group_sequence_no", "is_active", "is_required", "key", "options_json", "sequence_no", "updated_on", "updated_by" },
                values: new object[] { 1, 461, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin", 481, null, "Bill Base Day Buffer", "Bill Base Day Buffer", "Bill Calculation", 1, true, true, "Bill_Calculation_BaseDay_Buffer", null, 1, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "config_key_master",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "control_type_id",
                schema: "master",
                table: "config_key_master");
        }
    }
}
