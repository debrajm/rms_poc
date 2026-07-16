using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class altertableConsumerImportValidationInforelatation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "consumerimportvalidationinfo_consumerimportdumpid_fkey",
                schema: "master",
                table: "consumerimportvalidationinfo");

            migrationBuilder.AddForeignKey(
                name: "consumerimportvalidationinfo_consumerimportdumpid_fkey",
                schema: "master",
                table: "consumerimportvalidationinfo",
                column: "consumerimportdumpid",
                principalSchema: "master",
                principalTable: "consumer_import_dump",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "consumerimportvalidationinfo_consumerimportdumpid_fkey",
                schema: "master",
                table: "consumerimportvalidationinfo");

            migrationBuilder.AddForeignKey(
                name: "consumerimportvalidationinfo_consumerimportdumpid_fkey",
                schema: "master",
                table: "consumerimportvalidationinfo",
                column: "consumerimportdumpid",
                principalSchema: "master",
                principalTable: "consumerimportdump",
                principalColumn: "id");
        }
    }
}
