using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class integrationapiinfoadd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "master",
                table: "integration_api_detail",
                columns: new[] { "id", "api_parameters", "api_type", "api_url", "api_version", "created_on", "created_by", "integration_code", "integration_description", "is_active", "updated_on", "updated_by" },
                values: new object[] { 1, "y", "POST", "api/ServiceRequest/UpdateServiceRequestDemandStatus", "v1", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "UPDATE_DEMAND_PAYMENT_STATUS", "Update Demand Payment Info", true, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "master",
                table: "integration_api_detail",
                keyColumn: "id",
                keyValue: 1);
        }
    }
}
