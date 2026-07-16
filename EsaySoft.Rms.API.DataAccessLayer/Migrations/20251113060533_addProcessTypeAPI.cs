using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addProcessTypeAPI : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "apiname", "processdescription" },
                values: new object[] { "/api/GenerateBill/GenerateScheduleConsumerBill", "Monthly Bill Generation" });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "apiname", "apitype", "processdescription" },
                values: new object[] { "", "", "Bill Print" });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 4,
                column: "processdescription",
                value: "Bill Notification");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "apiname", "apitype", "processdescription" },
                values: new object[] { "/api/PaymentProcessing/ScheduleConsumerPaymentProcessing", "POST", "Payment Processing" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "apiname", "processdescription" },
                values: new object[] { "/api/MeterDataValidation/RunMeterDataValidationProcess", "Meter Data Validation" });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "apiname", "apitype", "processdescription" },
                values: new object[] { "/api/GenerateBill/GenerateScheduleConsumerBill", "POST", "Monthly Bill Generation" });

            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 4,
                column: "processdescription",
                value: "Bill Generation Verification");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "apiname", "apitype", "processdescription" },
                values: new object[] { "", "", "Bill Print" });

            migrationBuilder.InsertData(
                schema: "master",
                table: "processtype",
                columns: new[] { "id", "apiname", "apiparameters", "apitype", "createdon", "createdby", "processdescription", "updateddate", "updatedby" },
                values: new object[,]
                {
                    { 6, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Bill Distribution to Customer", null, null },
                    { 7, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Bill Notification", null, null },
                    { 8, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Payment Reconcilation", null, null },
                    { 9, "/api/PaymentProcessing/ConsumerPaymentProcessing", "", "POST", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Payment Processing", null, null }
                });
        }
    }
}
