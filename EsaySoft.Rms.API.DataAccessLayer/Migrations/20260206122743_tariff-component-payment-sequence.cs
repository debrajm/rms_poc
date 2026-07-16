using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class tariffcomponentpaymentsequence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_payment_precedence_tariff_category_id",
                schema: "master",
                table: "payment_precedence");

            migrationBuilder.AddColumn<long>(
                name: "tariff_category_tariff_component_id",
                schema: "master",
                table: "payment_precedence",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_payment_precedence_tariff_category_tariff_component_id",
                schema: "master",
                table: "payment_precedence",
                column: "tariff_category_tariff_component_id");

            migrationBuilder.CreateIndex(
                name: "ux_paymentprecedence_tariffcategory_tariffcomponent",
                schema: "master",
                table: "payment_precedence",
                columns: new[] { "tariff_category_id", "tariff_component_id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_paymentprecedence_tariffcategorytariffcomponent",
                schema: "master",
                table: "payment_precedence",
                column: "tariff_category_tariff_component_id",
                principalSchema: "master",
                principalTable: "tariff_category_tariff_component",
                principalColumn: "id");

            migrationBuilder.Sql(@"update master.payment_precedence pp  
	                                set tariff_category_tariff_component_id = tc.id
                                from master.tariff_category_tariff_component tc
                                where pp.tariff_category_id  = tc.tariff_category_id 
	                                and pp.tariff_component_id = tc.tariff_component_id 
	                                and (pp.tariff_category_tariff_component_id is null or pp.tariff_category_tariff_component_id <> tc.id);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_paymentprecedence_tariffcategorytariffcomponent",
                schema: "master",
                table: "payment_precedence");

            migrationBuilder.DropIndex(
                name: "IX_payment_precedence_tariff_category_tariff_component_id",
                schema: "master",
                table: "payment_precedence");

            migrationBuilder.DropIndex(
                name: "ux_paymentprecedence_tariffcategory_tariffcomponent",
                schema: "master",
                table: "payment_precedence");

            migrationBuilder.DropColumn(
                name: "tariff_category_tariff_component_id",
                schema: "master",
                table: "payment_precedence");

            migrationBuilder.CreateIndex(
                name: "IX_payment_precedence_tariff_category_id",
                schema: "master",
                table: "payment_precedence",
                column: "tariff_category_id");
        }
    }
}
