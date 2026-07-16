using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class rateslabdetailnamechange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "rateslabdetails",
                schema: "master",
                newName: "rate_slab_details",
                newSchema: "master");

            migrationBuilder.RenameIndex(
                name: "IX_rateslabdetails_rate_slab_id",
                schema: "master",
                table: "rate_slab_details",
                newName: "IX_rate_slab_details_rate_slab_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "rate_slab_details",
                schema: "master",
                newName: "rateslabdetails",
                newSchema: "master");

            migrationBuilder.RenameIndex(
                name: "IX_rate_slab_details_rate_slab_id",
                schema: "master",
                table: "rateslabdetails",
                newName: "IX_rateslabdetails_rate_slab_id");
        }
    }
}
