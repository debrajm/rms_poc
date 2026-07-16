using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffplanrebate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_rebatetariffplanmapping_rebateid_categoryid",
                schema: "master",
                table: "rebate_tariff_plan_mapping");

            migrationBuilder.DropIndex(
                name: "ux_rebatetariffmapping_rebateid_categoryid_componentid",
                schema: "master",
                table: "rebate_tariff_mapping");

            migrationBuilder.DropColumn(
                name: "is_variable",
                schema: "master",
                table: "tariff_category_tariff_component");

            migrationBuilder.DropColumn(
                name: "tariff_category_component_desc",
                schema: "master",
                table: "tariff_category_tariff_component");

            migrationBuilder.AddColumn<long>(
                name: "tariff_category_tariff_component_id",
                schema: "master",
                table: "rebate_tariff_mapping",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "tariff_component_category_rate_slab_id",
                schema: "master",
                table: "rate_slab_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateIndex(
                name: "IX_rebate_tariff_plan_mapping_rebate_end_monthid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                column: "rebate_end_monthid");

            migrationBuilder.CreateIndex(
                name: "ux_rebatetariffplanmapping_rebateid_categoryid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                columns: new[] { "rebate_id", "tariff_category_id", "rebate_start_monthid", "rebate_end_monthid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rebate_tariff_mapping_rebate_end_monthid",
                schema: "master",
                table: "rebate_tariff_mapping",
                column: "rebate_end_monthid");

            migrationBuilder.CreateIndex(
                name: "IX_rebate_tariff_mapping_tariff_category_tariff_component_id",
                schema: "master",
                table: "rebate_tariff_mapping",
                column: "tariff_category_tariff_component_id");

            migrationBuilder.CreateIndex(
                name: "ux_rebatetariffmapping_rebateid_categoryid_componentid",
                schema: "master",
                table: "rebate_tariff_mapping",
                columns: new[] { "rebate_id", "tariff_category_id", "tariff_component_id", "rebate_start_monthid", "rebate_end_monthid" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_rebatetariffmapping_rebateendmonthid",
                schema: "master",
                table: "rebate_tariff_mapping",
                column: "rebate_end_monthid",
                principalSchema: "master",
                principalTable: "financial_year_detail",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_rebatetariffmapping_tariffcategorytariffcomponentid",
                schema: "master",
                table: "rebate_tariff_mapping",
                column: "tariff_category_tariff_component_id",
                principalSchema: "master",
                principalTable: "tariff_category_tariff_component",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_rebatetariffmapping_rebateendmonthid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                column: "rebate_end_monthid",
                principalSchema: "master",
                principalTable: "financial_year_detail",
                principalColumn: "id");

            migrationBuilder.Sql(@"update master.rebate_tariff_mapping rtm  
	                                    set tariff_category_tariff_component_id = tc.id
                                    from master.tariff_category_tariff_component tc
                                    where rtm.tariff_category_id  = tc.tariff_category_id 
	                                    and rtm.tariff_component_id = tc.tariff_component_id 
	                                    and (rtm.tariff_category_tariff_component_id is null or rtm.tariff_category_tariff_component_id <> tc.id);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_rebatetariffmapping_rebateendmonthid",
                schema: "master",
                table: "rebate_tariff_mapping");

            migrationBuilder.DropForeignKey(
                name: "fk_rebatetariffmapping_tariffcategorytariffcomponentid",
                schema: "master",
                table: "rebate_tariff_mapping");

            migrationBuilder.DropForeignKey(
                name: "fk_rebatetariffmapping_rebateendmonthid",
                schema: "master",
                table: "rebate_tariff_plan_mapping");

            migrationBuilder.DropIndex(
                name: "IX_rebate_tariff_plan_mapping_rebate_end_monthid",
                schema: "master",
                table: "rebate_tariff_plan_mapping");

            migrationBuilder.DropIndex(
                name: "ux_rebatetariffplanmapping_rebateid_categoryid",
                schema: "master",
                table: "rebate_tariff_plan_mapping");

            migrationBuilder.DropIndex(
                name: "IX_rebate_tariff_mapping_rebate_end_monthid",
                schema: "master",
                table: "rebate_tariff_mapping");

            migrationBuilder.DropIndex(
                name: "IX_rebate_tariff_mapping_tariff_category_tariff_component_id",
                schema: "master",
                table: "rebate_tariff_mapping");

            migrationBuilder.DropIndex(
                name: "ux_rebatetariffmapping_rebateid_categoryid_componentid",
                schema: "master",
                table: "rebate_tariff_mapping");

            migrationBuilder.DropColumn(
                name: "tariff_category_tariff_component_id",
                schema: "master",
                table: "rebate_tariff_mapping");

            migrationBuilder.AddColumn<string>(
                name: "is_variable",
                schema: "master",
                table: "tariff_category_tariff_component",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tariff_category_component_desc",
                schema: "master",
                table: "tariff_category_tariff_component",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "tariff_component_category_rate_slab_id",
                schema: "master",
                table: "rate_slab_details",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ux_rebatetariffplanmapping_rebateid_categoryid",
                schema: "master",
                table: "rebate_tariff_plan_mapping",
                columns: new[] { "rebate_id", "tariff_category_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_rebatetariffmapping_rebateid_categoryid_componentid",
                schema: "master",
                table: "rebate_tariff_mapping",
                columns: new[] { "rebate_id", "tariff_category_id", "tariff_component_id" },
                unique: true);
        }
    }
}
