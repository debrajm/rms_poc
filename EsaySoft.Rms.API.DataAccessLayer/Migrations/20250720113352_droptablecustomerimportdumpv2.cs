using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class droptablecustomerimportdumpv2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "consumerimportdump",
                schema: "master");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "consumerimportdump",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    alternateemailid = table.Column<string>(type: "text", nullable: true),
                    alternatemobilenumber = table.Column<string>(type: "text", nullable: true),
                    areatype = table.Column<string>(type: "text", nullable: true),
                    billcycle = table.Column<string>(type: "text", nullable: true),
                    billday = table.Column<string>(type: "text", nullable: true),
                    billingaddress = table.Column<string>(type: "text", nullable: true),
                    billingaddressline1 = table.Column<string>(type: "text", nullable: true),
                    billingaddressline2 = table.Column<string>(type: "text", nullable: true),
                    billingcountry = table.Column<string>(type: "text", nullable: true),
                    billingdistrict = table.Column<string>(type: "text", nullable: true),
                    billinggroup = table.Column<string>(type: "text", nullable: true),
                    billinglandmark = table.Column<string>(type: "text", nullable: true),
                    billingpostcode = table.Column<string>(type: "text", nullable: true),
                    billingstateregion = table.Column<string>(type: "text", nullable: true),
                    billingtownvillage = table.Column<string>(type: "text", nullable: true),
                    category = table.Column<string>(type: "text", nullable: true),
                    circlecode = table.Column<string>(type: "text", nullable: true),
                    circlename = table.Column<string>(type: "text", nullable: true),
                    classification = table.Column<string>(type: "text", nullable: true),
                    communicationtype = table.Column<string>(type: "text", nullable: false),
                    connectedctratio = table.Column<decimal>(type: "numeric", nullable: true),
                    connectedload = table.Column<string>(type: "text", precision: 12, scale: 8, nullable: true),
                    connectedptratio = table.Column<decimal>(type: "numeric", nullable: true),
                    connectedto = table.Column<string>(type: "text", nullable: false),
                    connectionstatus = table.Column<string>(type: "text", nullable: true),
                    connectiontype = table.Column<string>(type: "text", nullable: true),
                    consumercode = table.Column<string>(type: "text", nullable: false),
                    consumerid = table.Column<string>(type: "text", nullable: false),
                    consumername = table.Column<string>(type: "text", nullable: true),
                    consumerpriority = table.Column<string>(type: "text", nullable: true),
                    contractdemand = table.Column<string>(type: "text", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Createdby = table.Column<int>(type: "integer", nullable: true),
                    dtregulatorcode = table.Column<string>(type: "text", nullable: true),
                    dtregulatorname = table.Column<string>(type: "text", nullable: true),
                    displaydigit = table.Column<string>(type: "text", nullable: false),
                    divisioncode = table.Column<string>(type: "text", nullable: true),
                    divisionname = table.Column<string>(type: "text", nullable: true),
                    emailid = table.Column<string>(type: "text", nullable: true),
                    feedergasmaincode = table.Column<string>(type: "text", nullable: true),
                    feedergasmainname = table.Column<string>(type: "text", nullable: true),
                    firstname = table.Column<string>(type: "text", nullable: true),
                    installationaddress = table.Column<string>(type: "text", nullable: true),
                    installationaAddressline2 = table.Column<string>(type: "text", nullable: true),
                    installationadressline1 = table.Column<string>(type: "text", nullable: true),
                    installationcountry = table.Column<string>(type: "text", nullable: true),
                    installationdistrict = table.Column<string>(type: "text", nullable: true),
                    installationlandmark = table.Column<string>(type: "text", nullable: true),
                    installationpostcode = table.Column<string>(type: "text", nullable: true),
                    installationstateregion = table.Column<string>(type: "text", nullable: true),
                    installationtownvillage = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    isapprove = table.Column<bool>(type: "boolean", nullable: true),
                    isprocess = table.Column<int>(type: "integer", nullable: true),
                    isvalidate = table.Column<bool>(type: "boolean", nullable: true),
                    landlinenumber = table.Column<long>(type: "bigint", nullable: false),
                    lastname = table.Column<string>(type: "text", nullable: true),
                    lattitude = table.Column<double>(type: "double precision", nullable: true),
                    legacyconsumercode = table.Column<string>(type: "text", nullable: true),
                    loadtype = table.Column<string>(type: "text", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true),
                    mf = table.Column<decimal>(type: "numeric", nullable: true),
                    msn = table.Column<string>(type: "text", nullable: true),
                    meterctratio = table.Column<decimal>(type: "numeric", nullable: true),
                    meterlocation = table.Column<string>(type: "text", nullable: false),
                    metermake = table.Column<string>(type: "text", nullable: true),
                    meterptratio = table.Column<decimal>(type: "numeric", nullable: true),
                    mobilenumber = table.Column<string>(type: "text", nullable: true),
                    netmeter = table.Column<string>(type: "text", nullable: true),
                    paymenttype = table.Column<string>(type: "text", nullable: true),
                    phase = table.Column<string>(type: "text", nullable: true),
                    regioncode = table.Column<string>(type: "text", nullable: true),
                    regionname = table.Column<string>(type: "text", nullable: true),
                    salutation = table.Column<string>(type: "text", nullable: true),
                    sanctionedload = table.Column<string>(type: "text", precision: 12, scale: 8, nullable: true),
                    sectioncode = table.Column<string>(type: "text", nullable: true),
                    sectionname = table.Column<string>(type: "text", nullable: true),
                    servicestartdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    subdivisioncode = table.Column<string>(type: "text", nullable: true),
                    subdivisionname = table.Column<string>(type: "text", nullable: true),
                    substationprscode = table.Column<string>(type: "text", nullable: true),
                    substationprsname = table.Column<string>(type: "text", nullable: true),
                    tariffcode = table.Column<string>(type: "text", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Updatedby = table.Column<int>(type: "integer", nullable: true),
                    utilitytype = table.Column<string>(type: "text", nullable: true),
                    validationmessage = table.Column<string>(type: "jsonb", nullable: true),
                    voltagelevel = table.Column<string>(type: "text", nullable: true),
                    zonecode = table.Column<string>(type: "text", nullable: true),
                    zonename = table.Column<string>(type: "text", nullable: true),
                    mdmconsumerid = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumerimportdump_pkey", x => x.id);
                });
        }
    }
}
