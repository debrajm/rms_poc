using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffratedecimal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "minunit",
                schema: "tmp",
                table: "temptransbill",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "maxunit",
                schema: "tmp",
                table: "temptransbill",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "uom_id",
                schema: "master",
                table: "tariff_component",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "min_unit",
                schema: "master",
                table: "rate_slab_details",
                type: "numeric(18,3)",
                precision: 18,
                scale: 3,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "max_unit",
                schema: "master",
                table: "rate_slab_details",
                type: "numeric(18,3)",
                precision: 18,
                scale: 3,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.Sql(@"update master.tariff_component_category_rate_slab tcr  
	                                    set tariff_category_tariff_component_id = tc.id
                                    from master.tariff_category_tariff_component tc
                                    where tcr.tariff_category_id  = tc.tariff_category_id 
	                                    and tcr.tariff_component_id = tc.tariff_component_id 
	                                    and (tcr.tariff_category_tariff_component_id is null or tcr.tariff_category_tariff_component_id <> tc.id);");

            migrationBuilder.Sql(@"update master.payment_precedence pp  
	                                    set tariff_category_tariff_component_id = tc.id
                                    from master.tariff_category_tariff_component tc
                                    where pp.tariff_category_id  = tc.tariff_category_id 
	                                    and pp.tariff_component_id = tc.tariff_component_id 
	                                    and (pp.tariff_category_tariff_component_id is null or pp.tariff_category_tariff_component_id <> tc.id);");

            migrationBuilder.Sql(@"update  master.rate_slab_details rsd 
	                                    set start_date = tc.start_date, end_date = tc.end_date, tariff_component_category_rate_slab_id = tcr.tariff_component_category_rate_slab_id
                                    from master.tariff_component_category_rate_slab tcr
                                    inner join master.tariff_category tc on tcr.tariff_category_id = tc.tariff_category_id
                                    where tcr.rate_slab_id = rsd.rate_slab_id 
                                    and (rsd.tariff_component_category_rate_slab_id is null or rsd.tariff_component_category_rate_slab_id <> tcr.tariff_component_category_rate_slab_id);");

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
            migrationBuilder.DropColumn(
                name: "uom_id",
                schema: "master",
                table: "tariff_component");

            migrationBuilder.AlterColumn<int>(
                name: "minunit",
                schema: "tmp",
                table: "temptransbill",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "maxunit",
                schema: "tmp",
                table: "temptransbill",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "min_unit",
                schema: "master",
                table: "rate_slab_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,3)",
                oldPrecision: 18,
                oldScale: 3,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "max_unit",
                schema: "master",
                table: "rate_slab_details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,3)",
                oldPrecision: 18,
                oldScale: 3,
                oldNullable: true);
        }
    }
}
