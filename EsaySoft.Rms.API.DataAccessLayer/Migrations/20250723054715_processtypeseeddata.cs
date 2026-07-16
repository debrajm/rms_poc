using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class processtypeseeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "apiname", "apitype" },
                values: new object[] { "/api/GenerateBill/GenerateScheduleConsumerBill", "POST" });

            migrationBuilder.InsertData(
                schema: "master",
                table: "processtype",
                columns: new[] { "id", "apiname", "apiparameters", "apitype", "createdon", "createdby", "processdescription", "updateddate", "updatedby" },
                values: new object[] { 9, "/api/PaymentProcessing/ConsumerPaymentProcessing", "", "POST", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Payment Processing", null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "processtype",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "apiname", "apitype" },
                values: new object[] { "", "" });
        }
    }
}
