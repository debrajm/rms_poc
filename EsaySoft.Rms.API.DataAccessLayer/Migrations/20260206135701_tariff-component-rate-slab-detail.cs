using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffcomponentrateslabdetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "rate_slab_desc",
                schema: "master",
                table: "rate_slab_details");

            migrationBuilder.DropColumn(
                name: "unit_type",
                schema: "master",
                table: "rate_slab_details");

            migrationBuilder.RenameColumn(
                name: "rate_slabid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "rate_slab_id");

            migrationBuilder.RenameIndex(
                name: "IX_tariff_component_category_rate_slab_rate_slabid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "IX_tariff_component_category_rate_slab_rate_slab_id");

            migrationBuilder.AddColumn<int>(
                name: "tariff_component_category_rate_slab_id",
                schema: "master",
                table: "rate_slab_details",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "uom_type_id",
                schema: "master",
                table: "rate_slab_details",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_rate_slab_details_tariff_component_category_rate_slab_id",
                schema: "master",
                table: "rate_slab_details",
                column: "tariff_component_category_rate_slab_id");

            migrationBuilder.AddForeignKey(
                name: "fk_rateslabdetails_tariffcomponentcategoryrateslab",
                schema: "master",
                table: "rate_slab_details",
                column: "tariff_component_category_rate_slab_id",
                principalSchema: "master",
                principalTable: "tariff_component_category_rate_slab",
                principalColumn: "tariff_component_category_rate_slab_id");

            migrationBuilder.Sql(@"update  master.rate_slab_details rsd 
	                                    set start_date = tc.start_date, end_date = tc.end_date, tariff_component_category_rate_slab_id = tcr.tariff_component_category_rate_slab_id
                                    from master.tariff_component_category_rate_slab tcr
                                    inner join master.tariff_category tc on tcr.tariff_category_id = tc.tariff_category_id
                                    where tcr.rate_slab_id = rsd.rate_slab_id 
                                    and (rsd.tariff_component_category_rate_slab_id is null or rsd.tariff_component_category_rate_slab_id <> tcr.tariff_component_category_rate_slab_id);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_rateslabdetails_tariffcomponentcategoryrateslab",
                schema: "master",
                table: "rate_slab_details");

            migrationBuilder.DropIndex(
                name: "IX_rate_slab_details_tariff_component_category_rate_slab_id",
                schema: "master",
                table: "rate_slab_details");

            migrationBuilder.DropColumn(
                name: "tariff_component_category_rate_slab_id",
                schema: "master",
                table: "rate_slab_details");

            migrationBuilder.DropColumn(
                name: "uom_type_id",
                schema: "master",
                table: "rate_slab_details");

            migrationBuilder.RenameColumn(
                name: "rate_slab_id",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "rate_slabid");

            migrationBuilder.RenameIndex(
                name: "IX_tariff_component_category_rate_slab_rate_slab_id",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                newName: "IX_tariff_component_category_rate_slab_rate_slabid");

            migrationBuilder.AddColumn<string>(
                name: "rate_slab_desc",
                schema: "master",
                table: "rate_slab_details",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "unit_type",
                schema: "master",
                table: "rate_slab_details",
                type: "text",
                nullable: true);
        }
    }
}
