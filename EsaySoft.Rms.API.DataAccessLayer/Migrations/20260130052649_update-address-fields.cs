using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using Microsoft.EntityFrameworkCore.Migrations;
using System.Collections.Generic;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class updateaddressfields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_consumer_meter_installation_info_city_id",
                schema: "master",
                table: "consumer_meter_installation_info",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_meter_installation_info_country_id",
                schema: "master",
                table: "consumer_meter_installation_info",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_meter_installation_info_state_id",
                schema: "master",
                table: "consumer_meter_installation_info",
                column: "state_id");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_meter_installation_info_street_id",
                schema: "master",
                table: "consumer_meter_installation_info",
                column: "street_id");

            migrationBuilder.AddForeignKey(
                name: "consumermeterinstallationinfo_cityid_fkey",
                schema: "master",
                table: "consumer_meter_installation_info",
                column: "city_id",
                principalSchema: "master",
                principalTable: "city",
                principalColumn: "city_id");

            migrationBuilder.AddForeignKey(
                name: "consumermeterinstallationinfo_countryid_fkey",
                schema: "master",
                table: "consumer_meter_installation_info",
                column: "country_id",
                principalSchema: "master",
                principalTable: "country",
                principalColumn: "country_id");

            migrationBuilder.AddForeignKey(
                name: "consumermeterinstallationinfo_stateid_fkey",
                schema: "master",
                table: "consumer_meter_installation_info",
                column: "state_id",
                principalSchema: "master",
                principalTable: "state",
                principalColumn: "state_id");

            migrationBuilder.AddForeignKey(
                name: "consumermeterinstallationinfo_streetid_fkey",
                schema: "master",
                table: "consumer_meter_installation_info",
                column: "street_id",
                principalSchema: "master",
                principalTable: "street",
                principalColumn: "street_id");

            migrationBuilder.Sql(@"insert into master.city(state_id, city_code, city_name,is_active, created_by,created_on)
                                    select state_id, district, district,true, 'admin',now() from (select distinct upper(trim(district)) as district, state_id from master.person) x
                                    where x.district not in (select upper(city_name) from master.city);");

            migrationBuilder.Sql(@"UPDATE master.person p
                                        SET city_id = c.city_id 
                                        FROM master.city c
                                        WHERE upper(p.district) = upper(c.city_name) and c.is_active =true
                                            AND p.city_id is null;");

            migrationBuilder.Sql(@"insert into master.street(city_id, street_code, street_name,is_active, created_by,created_on)
                                    select city_id, street, street,true, 'admin',now() from (select distinct upper(trim(town_village)) as street, city_id from master.person) x
                                    where x.street not in (select upper(street_name) from master.street);");

            migrationBuilder.Sql(@"UPDATE master.person p
                                            SET street_id = s.street_id 
                                            FROM master.street s
                                            WHERE upper(p.town_village) = upper(s.street_name) and s.is_active =true
                                                AND p.street_id is null;");

            migrationBuilder.Sql(@"insert into master.country(country_code, country_name, is_active, created_by, created_on)
                                    select substr(country,0,3), country, true, 'admin',now() from(select distinct upper(trim(country)) as country from master.consumer_meter_installation_info) x
                                    where x.country not in (select upper(country_name) from master.country);");

            migrationBuilder.Sql(@"UPDATE master.consumer_meter_installation_info p
                                            SET country_id = c.country_id
                                            FROM master.country c
                                            WHERE upper(p.country) = upper(c.country_name) and c.is_active = true
                                                AND p.country_id is null;");

            migrationBuilder.Sql(@"insert into master.state(country_id, state_code, state_name, is_active, created_by, created_on)
                                        select country_id, substr(state, 0, 5), state, true, 'admin',now() from(select distinct upper(trim(state)) as state, country_id from master.consumer_meter_installation_info) x
                                        where x.state not in (select upper(state_name) from master.state);");

            migrationBuilder.Sql(@"UPDATE master.consumer_meter_installation_info p
                                        SET state_id = s.state_id
                                        FROM master.state s
                                        WHERE upper(p.state) = upper(s.state_name) and s.is_active = true
                                            AND p.state_id is null;");

            migrationBuilder.Sql(@"insert into master.city(state_id, city_code, city_name, is_active, created_by, created_on)
                                        select state_id, district, district,true, 'admin',now() from(select distinct upper(trim(district)) as district, state_id from master.consumer_meter_installation_info) x
                                        where x.district not in (select upper(city_name) from master.city);");

            migrationBuilder.Sql(@"UPDATE master.consumer_meter_installation_info p
                                        SET city_id = c.city_id
                                        FROM master.city c
                                        WHERE upper(p.district) = upper(c.city_name) and c.is_active = true
                                            AND p.city_id is null;");

            migrationBuilder.Sql(@"insert into master.street(city_id, street_code, street_name, is_active, created_by, created_on)
                                        select city_id, street, street,true, 'admin',now() from(select distinct upper(trim(town_village)) as street, city_id from master.consumer_meter_installation_info) x
                                        where x.street not in (select upper(street_name) from master.street);");

            migrationBuilder.Sql(@"UPDATE master.consumer_meter_installation_info p
                                            SET street_id = s.street_id
                                            FROM master.street s
                                            WHERE upper(p.town_village) = upper(s.street_name) and s.is_active = true
                                                AND p.street_id is null;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "consumermeterinstallationinfo_cityid_fkey",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropForeignKey(
                name: "consumermeterinstallationinfo_countryid_fkey",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropForeignKey(
                name: "consumermeterinstallationinfo_stateid_fkey",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropForeignKey(
                name: "consumermeterinstallationinfo_streetid_fkey",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropIndex(
                name: "IX_consumer_meter_installation_info_city_id",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropIndex(
                name: "IX_consumer_meter_installation_info_country_id",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropIndex(
                name: "IX_consumer_meter_installation_info_state_id",
                schema: "master",
                table: "consumer_meter_installation_info");

            migrationBuilder.DropIndex(
                name: "IX_consumer_meter_installation_info_street_id",
                schema: "master",
                table: "consumer_meter_installation_info");
        }
    }
}
