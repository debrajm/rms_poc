using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class crmnewconnectionapi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "master",
                table: "integration_api_detail",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "integration_code", "integration_description" },
                values: new object[] { "UPDATE_SERVICE_REQUEST_DEMAND_PAYMENT_STATUS", "Update Service Request Demand Payment Info" });

            migrationBuilder.InsertData(
                schema: "master",
                table: "integration_api_detail",
                columns: new[] { "id", "api_parameters", "api_type", "api_url", "api_version", "created_on", "created_by", "integration_code", "integration_description", "is_active", "updated_on", "updated_by" },
                values: new object[] { 2, "y", "POST", "api/Integration/UpdateDemandNotePaymentData", "v1", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "UPDATE_NEW_CONNECTION_DEMAND_PAYMENT_STATUS", "Update New Connection Demand Payment Info", true, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "integration_api_detail",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "integration_api_detail",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "integration_code", "integration_description" },
                values: new object[] { "UPDATE_DEMAND_PAYMENT_STATUS", "Update Demand Payment Info" });
        }
    }
}
