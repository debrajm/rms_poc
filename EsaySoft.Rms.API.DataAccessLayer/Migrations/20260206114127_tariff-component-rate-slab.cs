using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffcomponentrateslab : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tariff_ararchival_altid",
                schema: "master",
                table: "tariff_component_category_rate_slab");

            migrationBuilder.AddColumn<long>(
                name: "tariff_category_tariff_component_id",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tariff_component_category_rate_slab_tariff_category_tariff_~",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                column: "tariff_category_tariff_component_id");

            migrationBuilder.AddForeignKey(
                name: "fk_tariffcomponentcategoryrateslab_tariffcategorytariffcomponent",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                column: "tariff_category_tariff_component_id",
                principalSchema: "master",
                principalTable: "tariff_category_tariff_component",
                principalColumn: "id");

            migrationBuilder.Sql(@"update master.tariff_component_category_rate_slab tcr  
	                                        set tariff_category_tariff_component_id = tc.id
                                        from master.tariff_category_tariff_component tc
                                        where tcr.tariff_category_id  = tc.tariff_category_id 
	                                        and tcr.tariff_component_id = tc.tariff_component_id 
	                                        and (tcr.tariff_category_tariff_component_id is null or tcr.tariff_category_tariff_component_id <> tc.id);");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_tariffcomponentcategoryrateslab_tariffcategorytariffcomponent",
                schema: "master",
                table: "tariff_component_category_rate_slab");

            migrationBuilder.DropIndex(
                name: "IX_tariff_component_category_rate_slab_tariff_category_tariff_~",
                schema: "master",
                table: "tariff_component_category_rate_slab");

            migrationBuilder.DropColumn(
                name: "tariff_category_tariff_component_id",
                schema: "master",
                table: "tariff_component_category_rate_slab");

            migrationBuilder.AddColumn<Guid>(
                name: "tariff_ararchival_altid",
                schema: "master",
                table: "tariff_component_category_rate_slab",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
