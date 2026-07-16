using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class meterreplacement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "tender_no",
                schema: "master",
                table: "meter",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_replacement",
                schema: "master",
                table: "consumer_wise_meter",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "mco_date_time",
                schema: "master",
                table: "consumer_wise_meter",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "meter_box_seal_no",
                schema: "master",
                table: "consumer_wise_meter",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "meter_manufacturer_year",
                schema: "master",
                table: "consumer_wise_meter",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "meter_seal_no",
                schema: "master",
                table: "consumer_wise_meter",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "meter_terminal_no",
                schema: "master",
                table: "consumer_wise_meter",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "order_date",
                schema: "master",
                table: "consumer_wise_meter",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "order_no",
                schema: "master",
                table: "consumer_wise_meter",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "replacement_reason_id",
                schema: "master",
                table: "consumer_wise_meter",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "weekly_off_day",
                schema: "master",
                table: "company",
                type: "integer",
                nullable: false,
                defaultValue: 917);

            migrationBuilder.AddColumn<int>(
                name: "weekly_other_off_day",
                schema: "master",
                table: "company",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "company",
                keyColumn: "company_id",
                keyValue: 1,
                column: "weekly_other_off_day",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 871,
                column: "sortorder",
                value: 2);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 872,
                column: "sortorder",
                value: 3);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 873,
                column: "sortorder",
                value: 1);

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "created_by", "long_description", "lookup_category", "lookup_value", "parent_id", "short_description", "sortorder", "special_code", "sys_code", "updated_on", "updated_by", "utility_type" },
                values: new object[,]
                {
                    { 881, null, "Meter MalFunction", "METER_REPLACE_REASON", null, null, "Meter MalFunction", 1, null, "MTMAL", null, null, null },
                    { 882, null, "Meter Damaged", "METER_REPLACE_REASON", null, null, "Meter Damaged", 2, null, "DMG", null, null, null },
                    { 883, null, "Meter Burnt", "METER_REPLACE_REASON", null, null, "Meter Burnt", 3, null, "BURNt", null, null, null },
                    { 884, null, "Meter Accuracy Issue", "METER_REPLACE_REASON", null, null, "Meter Accuracy Issue", 4, null, "MAI", null, null, null },
                    { 885, null, "Meter Upgrade", "METER_REPLACE_REASON", null, null, "Meter Upgrade", 5, null, "MUP", null, null, null },
                    { 886, null, "Meter Expired", "METER_REPLACE_REASON", null, null, "Meter Expired", 6, null, "MEXP", null, null, null },
                    { 887, null, "Consumer Request", "METER_REPLACE_REASON", null, null, "Consumer Request", 7, null, "CR", null, null, null },
                    { 888, null, "Theft/Tampering Detected", "METER_REPLACE_REASON", null, null, "Theft/Tampering Detected", 8, null, "TTD", null, null, null },
                    { 889, null, "Load Change", "METER_REPLACE_REASON", null, null, "Load Change", 9, null, "LC", null, null, null },
                    { 910, null, "Others", "METER_REPLACE_REASON", null, null, "Others", 10, null, "OTH", null, null, null },
                    { 911, null, "Monday", "WEEK_DAY", null, null, "Monday", 1, null, "Mon", null, null, null },
                    { 912, null, "Tuesday", "WEEK_DAY", null, null, "Tuesday", 2, null, "Tue", null, null, null },
                    { 913, null, "Wednesday", "WEEK_DAY", null, null, "Wednesday", 3, null, "Wed", null, null, null },
                    { 914, null, "Thursday", "WEEK_DAY", null, null, "Thursday", 4, null, "Thu", null, null, null },
                    { 915, null, "Friday", "WEEK_DAY", null, null, "Friday", 5, null, "Fri", null, null, null },
                    { 916, null, "Saturday", "WEEK_DAY", null, null, "Saturday", 6, null, "Sat", null, null, null },
                    { 917, null, "Sunday", "WEEK_DAY", null, null, "Sunday", 7, null, "Sun", null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 881);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 882);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 883);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 884);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 885);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 886);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 887);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 888);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 889);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 910);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 911);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 912);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 913);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 914);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 915);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 916);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 917);

            migrationBuilder.DropColumn(
                name: "tender_no",
                schema: "master",
                table: "meter");

            migrationBuilder.DropColumn(
                name: "is_replacement",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "mco_date_time",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "meter_box_seal_no",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "meter_manufacturer_year",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "meter_seal_no",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "meter_terminal_no",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "order_date",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "order_no",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "replacement_reason_id",
                schema: "master",
                table: "consumer_wise_meter");

            migrationBuilder.DropColumn(
                name: "weekly_off_day",
                schema: "master",
                table: "company");

            migrationBuilder.DropColumn(
                name: "weekly_other_off_day",
                schema: "master",
                table: "company");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 871,
                column: "sortorder",
                value: 1);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 872,
                column: "sortorder",
                value: 2);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 873,
                column: "sortorder",
                value: 3);
        }
    }
}
