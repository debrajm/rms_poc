using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class initialdatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "master");

            migrationBuilder.EnsureSchema(
                name: "ncms");

            migrationBuilder.EnsureSchema(
                name: "trans");

            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.EnsureSchema(
                name: "security");

            migrationBuilder.EnsureSchema(
                name: "job");

            migrationBuilder.EnsureSchema(
                name: "tmp");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:uuid-ossp", ",,");

            migrationBuilder.CreateTable(
                name: "applicant",
                schema: "ncms",
                columns: table => new
                {
                    applicantid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    salutation = table.Column<string>(type: "text", nullable: false),
                    applicantname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    mobileno = table.Column<long>(type: "bigint", nullable: false),
                    alternatemobileno = table.Column<long>(type: "bigint", nullable: true),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    uniqueidtype = table.Column<string>(type: "text", nullable: true),
                    uniqueidnumber = table.Column<string>(type: "text", nullable: true),
                    nearestconsumerid = table.Column<long>(type: "bigint", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("applicant_pkey", x => x.applicantid);
                });

            migrationBuilder.CreateTable(
                name: "applicationpayment",
                schema: "master",
                columns: table => new
                {
                    paymentid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    applicationid = table.Column<long>(type: "bigint", nullable: false),
                    amount = table.Column<double>(type: "double precision", nullable: false),
                    paymentdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    paymentmode = table.Column<string>(type: "text", nullable: false),
                    bank = table.Column<string>(type: "text", nullable: false),
                    paymentgateway = table.Column<string>(type: "text", nullable: false),
                    transactionid = table.Column<string>(type: "text", nullable: false),
                    paymentstatus = table.Column<string>(type: "text", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment", x => x.paymentid);
                });

            migrationBuilder.CreateTable(
                name: "billingcycle",
                schema: "master",
                columns: table => new
                {
                    billingcycleid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'', '1', '', '2147483647', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billingcyclealtid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    billingcyclesyscode = table.Column<string>(type: "text", nullable: true),
                    billingcycleshortdesc = table.Column<string>(type: "text", nullable: true),
                    billingcyclelongdesc = table.Column<string>(type: "text", nullable: true),
                    billingcycleinterval = table.Column<int>(type: "integer", nullable: true),
                    billingcycletimes = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("billingcycle_pkey", x => x.billingcycleid);
                });

            migrationBuilder.CreateTable(
                name: "billinggroup",
                schema: "master",
                columns: table => new
                {
                    billinggroupid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'', '1', '', '2147483647', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billinggroupaltid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    billinggroupsyscode = table.Column<string>(type: "text", nullable: true),
                    billinggroupshortdesc = table.Column<string>(type: "text", nullable: true),
                    billinggrouplongdesc = table.Column<string>(type: "text", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    adminhierarchyaltid = table.Column<Guid>(type: "uuid", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("billinggroup_pkey", x => x.billinggroupid);
                });

            migrationBuilder.CreateTable(
                name: "billvalidationtype",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    shortcode = table.Column<string>(type: "text", nullable: false),
                    shortdescription = table.Column<string>(type: "text", nullable: false),
                    longdescription = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("billvalidationtype_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "calendaryearmaster",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    calendaryeardescription = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    startmonth = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    endmonth = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("calendaryearmaster_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "consumerimportdump",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumerid = table.Column<string>(type: "text", nullable: false),
                    consumercode = table.Column<string>(type: "text", nullable: false),
                    legacyconsumercode = table.Column<string>(type: "text", nullable: true),
                    firstname = table.Column<string>(type: "text", nullable: true),
                    lastname = table.Column<string>(type: "text", nullable: true),
                    salutation = table.Column<string>(type: "text", nullable: true),
                    consumername = table.Column<string>(type: "text", nullable: true),
                    billingaddressline1 = table.Column<string>(type: "text", nullable: true),
                    billingaddressline2 = table.Column<string>(type: "text", nullable: true),
                    billinglandmark = table.Column<string>(type: "text", nullable: true),
                    billingpostcode = table.Column<string>(type: "text", nullable: true),
                    billingtownvillage = table.Column<string>(type: "text", nullable: true),
                    billingdistrict = table.Column<string>(type: "text", nullable: true),
                    billingstateregion = table.Column<string>(type: "text", nullable: true),
                    billingcountry = table.Column<string>(type: "text", nullable: true),
                    billingaddress = table.Column<string>(type: "text", nullable: true),
                    mobilenumber = table.Column<string>(type: "text", nullable: true),
                    alternatemobilenumber = table.Column<string>(type: "text", nullable: true),
                    landlinenumber = table.Column<long>(type: "bigint", nullable: false),
                    emailid = table.Column<string>(type: "text", nullable: true),
                    alternateemailid = table.Column<string>(type: "text", nullable: true),
                    consumerpriority = table.Column<string>(type: "text", nullable: true),
                    installationadressline1 = table.Column<string>(type: "text", nullable: true),
                    installationaAddressline2 = table.Column<string>(type: "text", nullable: true),
                    installationlandmark = table.Column<string>(type: "text", nullable: true),
                    installationpostcode = table.Column<string>(type: "text", nullable: true),
                    installationtownvillage = table.Column<string>(type: "text", nullable: true),
                    installationdistrict = table.Column<string>(type: "text", nullable: true),
                    installationstateregion = table.Column<string>(type: "text", nullable: true),
                    installationcountry = table.Column<string>(type: "text", nullable: true),
                    installationaddress = table.Column<string>(type: "text", nullable: true),
                    lattitude = table.Column<double>(type: "double precision", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true),
                    regioncode = table.Column<string>(type: "text", nullable: true),
                    regionname = table.Column<string>(type: "text", nullable: true),
                    zonecode = table.Column<string>(type: "text", nullable: true),
                    zonename = table.Column<string>(type: "text", nullable: true),
                    circlecode = table.Column<string>(type: "text", nullable: true),
                    circlename = table.Column<string>(type: "text", nullable: true),
                    divisioncode = table.Column<string>(type: "text", nullable: true),
                    divisionname = table.Column<string>(type: "text", nullable: true),
                    subdivisioncode = table.Column<string>(type: "text", nullable: true),
                    subdivisionname = table.Column<string>(type: "text", nullable: true),
                    sectioncode = table.Column<string>(type: "text", nullable: true),
                    sectionname = table.Column<string>(type: "text", nullable: true),
                    areatype = table.Column<string>(type: "text", nullable: true),
                    substationprscode = table.Column<string>(type: "text", nullable: true),
                    substationprsname = table.Column<string>(type: "text", nullable: true),
                    feedergasmaincode = table.Column<string>(type: "text", nullable: true),
                    feedergasmainname = table.Column<string>(type: "text", nullable: true),
                    dtregulatorcode = table.Column<string>(type: "text", nullable: true),
                    dtregulatorname = table.Column<string>(type: "text", nullable: true),
                    connectiontype = table.Column<string>(type: "text", nullable: true),
                    voltagelevel = table.Column<string>(type: "text", nullable: true),
                    tariffcode = table.Column<string>(type: "text", nullable: true),
                    category = table.Column<string>(type: "text", nullable: true),
                    classification = table.Column<string>(type: "text", nullable: true),
                    paymenttype = table.Column<string>(type: "text", nullable: true),
                    netmeter = table.Column<string>(type: "text", nullable: true),
                    connectionstatus = table.Column<string>(type: "text", nullable: true),
                    sanctionedload = table.Column<string>(type: "text", precision: 12, scale: 8, nullable: true),
                    connectedload = table.Column<string>(type: "text", precision: 12, scale: 8, nullable: true),
                    contractdemand = table.Column<string>(type: "text", nullable: true),
                    loadtype = table.Column<string>(type: "text", nullable: true),
                    phase = table.Column<string>(type: "text", nullable: true),
                    msn = table.Column<string>(type: "text", nullable: true),
                    metermake = table.Column<string>(type: "text", nullable: true),
                    meterctratio = table.Column<decimal>(type: "numeric", nullable: true),
                    meterptratio = table.Column<decimal>(type: "numeric", nullable: true),
                    mf = table.Column<decimal>(type: "numeric", nullable: true),
                    displaydigit = table.Column<string>(type: "text", nullable: false),
                    communicationtype = table.Column<string>(type: "text", nullable: false),
                    meterlocation = table.Column<string>(type: "text", nullable: false),
                    connectedctratio = table.Column<decimal>(type: "numeric", nullable: true),
                    connectedptratio = table.Column<decimal>(type: "numeric", nullable: true),
                    connectedto = table.Column<string>(type: "text", nullable: false),
                    servicestartdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    billday = table.Column<string>(type: "text", nullable: true),
                    billcycle = table.Column<string>(type: "text", nullable: true),
                    billinggroup = table.Column<string>(type: "text", nullable: true),
                    utilitytype = table.Column<string>(type: "text", nullable: true),
                    isvalidate = table.Column<bool>(type: "boolean", nullable: true),
                    isapprove = table.Column<bool>(type: "boolean", nullable: true),
                    isprocess = table.Column<int>(type: "integer", nullable: true),
                    validationmessage = table.Column<string>(type: "jsonb", nullable: true),
                    mdmconsumerid = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Createdby = table.Column<int>(type: "integer", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Updatedby = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumerimportdump_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "country",
                schema: "master",
                columns: table => new
                {
                    countryid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    countryname = table.Column<string>(type: "text", nullable: true),
                    isocode = table.Column<string>(type: "text", nullable: true),
                    countrycode = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("country_pkey", x => x.countryid);
                });

            migrationBuilder.CreateTable(
                name: "currency",
                schema: "master",
                columns: table => new
                {
                    currencyid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    currencycountry = table.Column<string>(type: "text", nullable: false),
                    currencycode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    currencydescription = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    currencysymbol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    subcurrencyunit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SubCurrencyValue = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("currency_pkey", x => x.currencyid);
                });

            migrationBuilder.CreateTable(
                name: "datacounter",
                schema: "trans",
                columns: table => new
                {
                    datacounterid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    maxid = table.Column<long>(type: "bigint", nullable: false),
                    count = table.Column<long>(type: "bigint", nullable: false),
                    table = table.Column<string>(type: "text", nullable: true),
                    profile = table.Column<string>(type: "text", nullable: true),
                    limit = table.Column<long>(type: "bigint", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("datacounter_pkey", x => x.datacounterid);
                });

            migrationBuilder.CreateTable(
                name: "division",
                schema: "master",
                columns: table => new
                {
                    divisionid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    divisionaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    divisionsyscode = table.Column<string>(type: "text", nullable: false),
                    divisionshortdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    divisionlongdesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("division_pkey", x => x.divisionid);
                });

            migrationBuilder.CreateTable(
                name: "errorloginfos",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    logtype = table.Column<string>(type: "text", nullable: false),
                    applicationname = table.Column<string>(type: "text", nullable: false),
                    userid = table.Column<long>(type: "bigint", nullable: false),
                    processinfo = table.Column<string>(type: "text", nullable: false),
                    logmessage = table.Column<string>(type: "text", nullable: false),
                    logtrace = table.Column<string>(type: "text", nullable: false),
                    isarchived = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("errorlog_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "filedetails",
                schema: "trans",
                columns: table => new
                {
                    fileid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    filename = table.Column<string>(type: "text", nullable: false),
                    originalfilename = table.Column<string>(type: "text", nullable: false),
                    filesize = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("filedetail_pkey", x => x.fileid);
                });

            migrationBuilder.CreateTable(
                name: "financialyear",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    companyid = table.Column<int>(type: "integer", nullable: false),
                    serviceid = table.Column<int>(type: "integer", nullable: false),
                    financialyearaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    Finyearcode = table.Column<string>(type: "text", nullable: false),
                    finyearname = table.Column<string>(type: "text", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("financialyear_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "finyearsetup",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    companyid = table.Column<int>(type: "integer", nullable: false),
                    serviceid = table.Column<int>(type: "integer", nullable: false),
                    startmonth = table.Column<int>(type: "integer", nullable: false),
                    endmonth = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("finyearsetup_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "language",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    languagecode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    languagename = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("language_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ledger",
                schema: "master",
                columns: table => new
                {
                    ledgerid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'', '1', '', '2147483647', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ledgeraltid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    ledgersyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ledgershortdesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ledgerlongdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ledgerparentid = table.Column<long>(type: "bigint", nullable: true),
                    Isgeneralledger = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ledger_pkey", x => x.ledgerid);
                });

            migrationBuilder.CreateTable(
                name: "lookups",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    syscode = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    shortdescription = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    longdescription = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    lookupcategory = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    lookupvalue = table.Column<int>(type: "integer", nullable: true),
                    sortorder = table.Column<int>(type: "integer", nullable: true),
                    parentid = table.Column<int>(type: "integer", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("lookups_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "meter",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    meterid = table.Column<string>(type: "text", nullable: false),
                    meteraltid = table.Column<Guid>(type: "uuid", nullable: false),
                    metersyscode = table.Column<string>(type: "text", nullable: false),
                    metershortdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    meterlongdesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    meterinstallationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    meterserialno = table.Column<string>(type: "text", nullable: false),
                    metermanufactureno = table.Column<string>(type: "text", nullable: false),
                    metertype = table.Column<int>(type: "integer", nullable: true),
                    deviceno = table.Column<string>(type: "text", nullable: false),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    metermanufacturename = table.Column<string>(type: "text", nullable: false),
                    phase = table.Column<int>(type: "integer", nullable: true),
                    accuracyclass = table.Column<decimal>(type: "numeric", nullable: true),
                    displaydigit = table.Column<long>(type: "bigint", nullable: true),
                    currentrating = table.Column<string>(type: "text", nullable: true),
                    protocol = table.Column<int>(type: "integer", nullable: true),
                    ibval = table.Column<int>(type: "integer", nullable: true),
                    ibvalunit = table.Column<int>(type: "integer", nullable: true),
                    imaxval = table.Column<int>(type: "integer", nullable: true),
                    imaxvalunit = table.Column<int>(type: "integer", nullable: true),
                    volumeval = table.Column<decimal>(type: "numeric", nullable: true),
                    volumevalunit = table.Column<int>(type: "integer", nullable: true),
                    qminval = table.Column<decimal>(type: "numeric", nullable: true),
                    qminvalunit = table.Column<int>(type: "integer", nullable: true),
                    qtval = table.Column<decimal>(type: "numeric", nullable: true),
                    qtvalunit = table.Column<int>(type: "integer", nullable: true),
                    qmaxval = table.Column<decimal>(type: "numeric", nullable: true),
                    qmaxvalunit = table.Column<int>(type: "integer", nullable: true),
                    pmaxval = table.Column<decimal>(type: "numeric", nullable: true),
                    pmaxvalunit = table.Column<int>(type: "integer", nullable: true),
                    communicationtype = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("meter_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "meterdataparser",
                schema: "job",
                columns: table => new
                {
                    parserid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    parseraltid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    ispicked = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    isparsed = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    jsondatastring = table.Column<string>(type: "text", nullable: false),
                    meterphasetype = table.Column<int>(type: "integer", nullable: true),
                    faileddatastring = table.Column<string>(type: "text", nullable: false),
                    parsestatus = table.Column<string>(type: "text", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("meterdataparser_pkey", x => new { x.parseraltid, x.parserid });
                });

            migrationBuilder.CreateTable(
                name: "meterimportdump",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    msn = table.Column<string>(type: "text", nullable: false),
                    makeofmeter = table.Column<string>(type: "text", nullable: true),
                    phase = table.Column<string>(type: "text", nullable: true),
                    type = table.Column<string>(type: "text", nullable: true),
                    accuracyclass = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true),
                    displaydigit = table.Column<long>(type: "bigint", nullable: true),
                    currentrating = table.Column<string>(type: "text", nullable: true),
                    protocol = table.Column<string>(type: "text", nullable: true),
                    ib = table.Column<string>(type: "text", nullable: true),
                    imax = table.Column<string>(type: "text", nullable: true),
                    volume = table.Column<string>(type: "text", nullable: true),
                    qmin = table.Column<string>(type: "text", nullable: true),
                    qt = table.Column<string>(type: "text", nullable: true),
                    qmax = table.Column<string>(type: "text", nullable: true),
                    pmax = table.Column<string>(type: "text", nullable: true),
                    communicationtype = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "text", nullable: true),
                    utilitytype = table.Column<string>(type: "text", nullable: true),
                    isvalidate = table.Column<bool>(type: "boolean", nullable: true),
                    isapprove = table.Column<bool>(type: "boolean", nullable: true),
                    isprocess = table.Column<int>(type: "integer", nullable: true),
                    validationmessage = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Createdby = table.Column<int>(type: "integer", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Updatedby = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("meterimportdump_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "meterreading",
                schema: "trans",
                columns: table => new
                {
                    meterreadingid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    meterid = table.Column<string>(type: "text", nullable: false),
                    meterreadingmonth = table.Column<int>(type: "integer", nullable: true),
                    meterreadingyear = table.Column<int>(type: "integer", nullable: true),
                    meterpastreading = table.Column<decimal>(type: "numeric", nullable: true),
                    metercurrreading = table.Column<decimal>(type: "numeric", nullable: true),
                    meterconsumeunits = table.Column<decimal>(type: "numeric", nullable: true),
                    meterpastreadingdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    metercurrentreadingddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    meterreadingprocessdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    kwhvalueactualpwr = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahvalueapparentpwr = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    powerfactorrefvalue = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    meterphasetype = table.Column<int>(type: "integer", nullable: false),
                    rkvah = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    status = table.Column<string>(type: "character varying", nullable: false),
                    mdkva = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    reliabilityindex = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    avgmeterreading = table.Column<decimal>(type: "numeric", nullable: true),
                    mdkw = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    mdkwts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvats = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    pwrondur = table.Column<int>(type: "integer", nullable: true),
                    validationstatus = table.Column<int>(type: "integer", nullable: true),
                    isaccept = table.Column<bool>(type: "boolean", nullable: true),
                    ismodification = table.Column<bool>(type: "boolean", nullable: true),
                    isassessment = table.Column<bool>(type: "boolean", nullable: true),
                    validationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    kwhimp1 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp2 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp3 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp4 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp5 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp6 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp7 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp8 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    prvkvahimp = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp1 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp2 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp3 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp4 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp5 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp6 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp7 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp8 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    pf = table.Column<decimal>(type: "numeric(12,10)", precision: 12, scale: 10, nullable: true),
                    cf = table.Column<decimal>(type: "numeric(12,10)", precision: 12, scale: 10, nullable: false, defaultValue: 1m),
                    servicetype = table.Column<string>(type: "text", nullable: true),
                    validationmessage = table.Column<string>(type: "text", nullable: true),
                    minthresholdlimit = table.Column<decimal>(type: "numeric", nullable: true),
                    maxthresholdlimit = table.Column<decimal>(type: "numeric", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("meterreading_pkey", x => x.meterreadingid);
                });

            migrationBuilder.CreateTable(
                name: "meterreadingarchival",
                schema: "trans",
                columns: table => new
                {
                    meterreadingid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    meterid = table.Column<string>(type: "text", nullable: false),
                    meterreadingmonth = table.Column<int>(type: "integer", nullable: true),
                    meterreadingyear = table.Column<int>(type: "integer", nullable: true),
                    meterpastreading = table.Column<decimal>(type: "numeric", nullable: true),
                    metercurrreading = table.Column<decimal>(type: "numeric", nullable: true),
                    meterconsumeunits = table.Column<decimal>(type: "numeric", nullable: true),
                    meterpastreadingdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    metercurrentreadingddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    meterreadingprocessdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    kwhvalueactualpwr = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahvalueapparentpwr = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    powerfactorrefvalue = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    meterphasetype = table.Column<int>(type: "integer", nullable: false),
                    rkvah = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    status = table.Column<string>(type: "character varying", nullable: false),
                    mdkva = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    reliabilityindex = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    avgmeterreading = table.Column<decimal>(type: "numeric", nullable: true),
                    mdkw = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    mdkwts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvats = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    pwrondur = table.Column<int>(type: "integer", nullable: true),
                    validationstatus = table.Column<int>(type: "integer", nullable: true),
                    isaccept = table.Column<bool>(type: "boolean", nullable: true),
                    ismodification = table.Column<bool>(type: "boolean", nullable: true),
                    isassessment = table.Column<bool>(type: "boolean", nullable: true),
                    validationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    kwhimp1 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp2 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp3 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp4 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp5 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp6 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp7 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kwhimp8 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    prvkvahimp = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp1 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp2 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp3 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp4 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp5 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp6 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp7 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahimp8 = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    pf = table.Column<decimal>(type: "numeric(12,10)", precision: 12, scale: 10, nullable: true),
                    cf = table.Column<decimal>(type: "numeric(12,10)", precision: 12, scale: 10, nullable: false, defaultValue: 1m),
                    servicetype = table.Column<string>(type: "text", nullable: true),
                    validationmessage = table.Column<string>(type: "text", nullable: true),
                    minthresholdlimit = table.Column<decimal>(type: "numeric", nullable: true),
                    maxthresholdlimit = table.Column<decimal>(type: "numeric", nullable: true),
                    iscancelled = table.Column<bool>(type: "boolean", nullable: false),
                    cancelledby = table.Column<int>(type: "integer", nullable: false),
                    cancelreason = table.Column<string>(type: "text", nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("meterreadingarchival_pkey", x => x.meterreadingid);
                });

            migrationBuilder.CreateTable(
                name: "meterreadingsinglephase",
                schema: "trans",
                columns: table => new
                {
                    meterreadingsinglephaseid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    meterserialno = table.Column<string>(type: "text", nullable: false),
                    ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    pf = table.Column<decimal>(type: "numeric(12,10)", precision: 12, scale: 10, nullable: true),
                    kwhimp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp1 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp2 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp3 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp4 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp5 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp6 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp7 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp8 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp1 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp2 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp3 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp4 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp5 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp6 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp7 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp8 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp = table.Column<decimal>(type: "numeric(12,10)", precision: 12, scale: 10, nullable: true),
                    mdkwimpts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaimp = table.Column<decimal>(type: "numeric(12,10)", precision: 12, scale: 10, nullable: true),
                    mdkvaimpts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    pwrondur = table.Column<int>(type: "integer", nullable: true),
                    kwhexp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahexp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwexp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwexpts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaexp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaexpts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    phase = table.Column<int>(type: "integer", nullable: true),
                    kwhvalueactualpwr = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahvalueapparentpwr = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("meterreadingsinglephase_pkey", x => x.meterreadingsinglephaseid);
                });

            migrationBuilder.CreateTable(
                name: "meterreadingthreephase",
                schema: "trans",
                columns: table => new
                {
                    meterreadingthreephaseid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    meterserialno = table.Column<string>(type: "text", nullable: false),
                    ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    pf = table.Column<decimal>(type: "numeric(12,10)", precision: 12, scale: 10, nullable: true),
                    kwhimp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp1 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp2 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp3 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp4 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp5 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp6 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp7 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kwhimp8 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp1 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp2 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp3 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp4 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp5 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp6 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp7 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahimp8 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaimp = table.Column<decimal>(type: "numeric(12,10)", precision: 12, scale: 10, nullable: true),
                    mdkvaimpts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    pwrondur = table.Column<int>(type: "integer", nullable: true),
                    kwhexp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvahexp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimpts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkwimp1 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp1ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkwimp2 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp2ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkwimp3 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp3ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkwimp4 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp4ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkwimp5 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp5ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkwimp6 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp6ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkwimp7 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp7ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkwimp8 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwimp8ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaimp1 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaimp1ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaimp2 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaimp2ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaimp3 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaimp3ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaimp4 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaimp4ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaimp5 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaimp5ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaimp6 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaimp6ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaimp7 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaimp7ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaimp8 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaimp8ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    kvarhq1 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvarhq2 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvarhq3 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    kvarhq4 = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwexp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkwexpts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mdkvaexp = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    mdkvaexpts = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    phase = table.Column<int>(type: "integer", nullable: true),
                    kwhvalueactualpwr = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    kvahvalueapparentpwr = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("meterreadingthreephase_pkey", x => x.meterreadingthreephaseid);
                });

            migrationBuilder.CreateTable(
                name: "module",
                schema: "security",
                columns: table => new
                {
                    moduleid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    modulecode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    modulename = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    moduledesc = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    iconname = table.Column<string>(type: "text", nullable: false),
                    moduleroute = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    parentid = table.Column<int>(type: "integer", nullable: true),
                    orderno = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("moduleid_pkey", x => x.moduleid);
                });

            migrationBuilder.CreateTable(
                name: "monthlypaymentprocessarchival",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    monthlypaymentprocessid = table.Column<long>(type: "bigint", nullable: false),
                    paymentcollectionid = table.Column<long>(type: "bigint", nullable: true),
                    monthlypaymentprocessmonth = table.Column<int>(type: "integer", nullable: true),
                    monthlypaymentprocessyear = table.Column<int>(type: "integer", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: true),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    billinggroupid = table.Column<int>(type: "integer", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    payableamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paidamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    dueamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentprocessstatus = table.Column<string>(type: "character varying", nullable: true),
                    totaladjustmentamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentprocessdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    regionid = table.Column<int>(type: "integer", nullable: true),
                    circleid = table.Column<int>(type: "integer", nullable: true),
                    sectionid = table.Column<int>(type: "integer", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    iscancelled = table.Column<bool>(type: "boolean", nullable: false),
                    cancelledby = table.Column<int>(type: "integer", nullable: false),
                    cancelreason = table.Column<string>(type: "text", nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("monthlypaymentprocessarchival_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "monthlypaymentprocessdetailarchival",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    monthlypaymentprocessdetailid = table.Column<long>(type: "bigint", nullable: false),
                    monthlypaymentprocessid = table.Column<long>(type: "bigint", nullable: true),
                    paymentcollectionid = table.Column<long>(type: "bigint", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: true),
                    componentamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    componentpaidamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    componentdueamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    totaladjustmentamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentadjustmentdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    iscancelled = table.Column<bool>(type: "boolean", nullable: false),
                    cancelledby = table.Column<int>(type: "integer", nullable: false),
                    cancelreason = table.Column<string>(type: "text", nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("monthlypaymentprocessdetailarchival_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "paymentcollectionarchival",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    paymentcollectionid = table.Column<long>(type: "bigint", nullable: false),
                    paymentcollectionmonth = table.Column<int>(type: "integer", nullable: true),
                    paymentcollectionyear = table.Column<int>(type: "integer", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: true),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    billinggroupid = table.Column<long>(type: "bigint", nullable: true),
                    paymentmode = table.Column<string>(type: "character varying", nullable: false),
                    paymentcollectiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    payableamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paidamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    dueamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentcollectionstatus = table.Column<string>(type: "character varying", nullable: false),
                    chequeno = table.Column<string>(type: "character varying", nullable: true),
                    chequedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    draweebank = table.Column<string>(type: "character varying", nullable: true),
                    trasactionno = table.Column<string>(type: "character varying", nullable: true),
                    trasactiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    billrefid = table.Column<long>(type: "bigint", nullable: true),
                    receiptrefno = table.Column<string>(type: "text", nullable: true),
                    prvconsumerid = table.Column<string>(type: "text", nullable: false),
                    gateway = table.Column<string>(type: "text", nullable: true),
                    utilitytype = table.Column<string>(type: "text", nullable: true),
                    regionid = table.Column<int>(type: "integer", nullable: true),
                    circleid = table.Column<int>(type: "integer", nullable: true),
                    sectionid = table.Column<int>(type: "integer", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    iscancelled = table.Column<bool>(type: "boolean", nullable: false),
                    cancelledby = table.Column<int>(type: "integer", nullable: false),
                    cancelreason = table.Column<string>(type: "text", nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: false),
                    cancelotherreason = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("paymentcollectionarchival_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "paymentcollectiondetailarchival",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    paymentcollectiondetailid = table.Column<long>(type: "bigint", nullable: false),
                    paymentcollectionid = table.Column<long>(type: "bigint", nullable: true),
                    paymentcollectionmonth = table.Column<int>(type: "integer", nullable: true),
                    paymentcollectionyear = table.Column<int>(type: "integer", nullable: true),
                    billrefid = table.Column<long>(type: "bigint", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: true),
                    paymentmode = table.Column<string>(type: "character varying", nullable: false),
                    paymentcollectiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    payableamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paidamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    dueamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentcollectionstatus = table.Column<string>(type: "character varying", nullable: false),
                    chequeno = table.Column<string>(type: "character varying", nullable: true),
                    chequedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    draweebank = table.Column<string>(type: "character varying", nullable: true),
                    trasactionno = table.Column<string>(type: "character varying", nullable: true),
                    trasactiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    paymentreceiptno = table.Column<string>(type: "text", nullable: true),
                    cancelreason = table.Column<string>(type: "text", nullable: true),
                    cancelotherreason = table.Column<string>(type: "text", nullable: true),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("paymentcollectiondetailarchival_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "person",
                schema: "master",
                columns: table => new
                {
                    personid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    salutation = table.Column<string>(type: "text", nullable: false),
                    firstname = table.Column<string>(type: "text", nullable: false),
                    lastname = table.Column<string>(type: "text", nullable: false),
                    fullname = table.Column<string>(type: "text", nullable: false),
                    addressline1 = table.Column<string>(type: "text", nullable: false),
                    addressline2 = table.Column<string>(type: "text", nullable: true),
                    landmark = table.Column<string>(type: "text", nullable: true),
                    postalcode = table.Column<string>(type: "text", nullable: false),
                    townvillage = table.Column<string>(type: "text", nullable: false),
                    district = table.Column<string>(type: "text", nullable: false),
                    state = table.Column<string>(type: "text", nullable: false),
                    country = table.Column<string>(type: "text", nullable: false),
                    fulladdress = table.Column<string>(type: "text", nullable: false),
                    mobileno = table.Column<string>(type: "text", nullable: false),
                    alternatemobileno = table.Column<string>(type: "text", nullable: true),
                    phoneno = table.Column<string>(type: "text", nullable: true),
                    emailid = table.Column<string>(type: "text", nullable: true),
                    alternateemailid = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("person_pkey", x => x.personid);
                });

            migrationBuilder.CreateTable(
                name: "processtype",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    processdescription = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    apiname = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    apitype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    apiparameters = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("processtype_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rateslab",
                schema: "master",
                columns: table => new
                {
                    rateslabid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rateslabaltid = table.Column<Guid>(type: "uuid", nullable: true),
                    rateslabsyscode = table.Column<string>(type: "text", nullable: true),
                    rateslabshortdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    rateslablongdesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    rateslabtype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: false),
                    istodapply = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    uomid = table.Column<int>(type: "integer", nullable: true),
                    Uomdesc = table.Column<string>(type: "text", nullable: false),
                    rateslabtypeperiodid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rateslab", x => x.rateslabid);
                });

            migrationBuilder.CreateTable(
                name: "rebatemaster",
                schema: "master",
                columns: table => new
                {
                    rebatemasterid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rebatemasteraltid = table.Column<Guid>(type: "uuid", nullable: true),
                    rebatemastersyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    rebatemastershortdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    rebatemasterlongdesc = table.Column<string>(type: "text", nullable: true),
                    rebatetype = table.Column<int>(type: "integer", nullable: false),
                    rebatebasedon = table.Column<int>(type: "integer", nullable: false),
                    rebatevaluetype = table.Column<int>(type: "integer", nullable: false),
                    rebatecalculationtype = table.Column<int>(type: "integer", nullable: false),
                    paymentmethodtype = table.Column<int>(type: "integer", nullable: true),
                    rebatevalue = table.Column<decimal>(type: "numeric", nullable: false),
                    rebateconditionvalue = table.Column<int>(type: "integer", nullable: true),
                    utilityid = table.Column<int>(type: "integer", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rebatemaster", x => x.rebatemasterid);
                });

            migrationBuilder.CreateTable(
                name: "role",
                schema: "security",
                columns: table => new
                {
                    roleid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    description = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    roletype = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("rolemaster_pkey", x => x.roleid);
                });

            migrationBuilder.CreateTable(
                name: "subdivision",
                schema: "master",
                columns: table => new
                {
                    subdivisionid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    subdivisionaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    subdivisionsyscode = table.Column<string>(type: "text", nullable: false),
                    subdivisionshortdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    subdivisionlongdesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("subdivision_pkey", x => x.subdivisionid);
                });

            migrationBuilder.CreateTable(
                name: "t_field_inspection",
                schema: "ncms",
                columns: table => new
                {
                    field_inspection_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    application_id = table.Column<long>(type: "bigint", nullable: false),
                    status_id = table.Column<int>(type: "integer", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    document_id_1 = table.Column<long>(type: "bigint", nullable: true),
                    document_id_2 = table.Column<long>(type: "bigint", nullable: true),
                    document_id_3 = table.Column<long>(type: "bigint", nullable: true),
                    document_id_4 = table.Column<long>(type: "bigint", nullable: true),
                    document_id_5 = table.Column<long>(type: "bigint", nullable: true),
                    action_by = table.Column<string>(type: "text", nullable: true),
                    action_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("fieldinspection_pkey", x => x.field_inspection_id);
                });

            migrationBuilder.CreateTable(
                name: "t_service_verification",
                schema: "ncms",
                columns: table => new
                {
                    service_verification_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    application_id = table.Column<long>(type: "bigint", nullable: false),
                    status_id = table.Column<int>(type: "integer", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    action_by = table.Column<string>(type: "text", nullable: true),
                    action_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("serviceverification_pkey", x => x.service_verification_id);
                });

            migrationBuilder.CreateTable(
                name: "tariffarchival",
                schema: "master",
                columns: table => new
                {
                    tariffarchivalid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tariffararchivalaltid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    serviceid = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tariffarchival_pkey", x => x.tariffarchivalid);
                });

            migrationBuilder.CreateTable(
                name: "tariffcategory",
                schema: "master",
                columns: table => new
                {
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tariffcategoryshortdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    tariffcategorylongdesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    supplytypeid = table.Column<int>(type: "integer", nullable: true),
                    isslab = table.Column<bool>(type: "boolean", nullable: true),
                    tariffcategoryaltid = table.Column<Guid>(type: "uuid", nullable: true),
                    tariffcategorysyscode = table.Column<string>(type: "text", nullable: true),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: false),
                    powerfactor = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true),
                    ispfruleapplied = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    loadtype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    loadfactorpercentage = table.Column<int>(type: "integer", nullable: true),
                    prepaidpostpaidtype = table.Column<int>(type: "integer", nullable: true),
                    ledgerid = table.Column<long>(type: "bigint", nullable: true),
                    noofdays = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tariffcategory", x => x.tariffcategoryid);
                });

            migrationBuilder.CreateTable(
                name: "tariffcomponent",
                schema: "master",
                columns: table => new
                {
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'', '1', '', '2147483647', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tariffcomponentaltid = table.Column<Guid>(type: "uuid", nullable: true),
                    tariffcomponentsyscode = table.Column<string>(type: "text", nullable: true),
                    tariffcomponentshortdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    tariffcomponentlongdesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: false),
                    subledgerid = table.Column<long>(type: "bigint", nullable: true),
                    istodapply = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    isreuired = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    ledgerid = table.Column<long>(type: "bigint", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tariffcomponent", x => x.tariffcomponentid);
                });

            migrationBuilder.CreateTable(
                name: "temptransbill",
                schema: "tmp",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    refid = table.Column<long>(type: "bigint", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: true),
                    consumername = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    tariffcategorydesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    tariffcomponentlongdesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    slabtype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    minunit = table.Column<int>(type: "integer", nullable: true),
                    maxunit = table.Column<int>(type: "integer", nullable: true),
                    unitprice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    ismmfcadd = table.Column<bool>(type: "boolean", nullable: true),
                    isamfcadd = table.Column<bool>(type: "boolean", nullable: true),
                    totalprice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totalenergycharge = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totalbillamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    billstatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    unitconsume = table.Column<decimal>(type: "numeric", nullable: true),
                    yearmonth = table.Column<string>(type: "text", nullable: false),
                    divisiondesc = table.Column<string>(type: "text", nullable: false),
                    subdivisiondesc = table.Column<string>(type: "text", nullable: false),
                    billinggroupdesc = table.Column<string>(type: "text", nullable: false),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: true),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    billinggroupid = table.Column<int>(type: "integer", nullable: true),
                    sectionid = table.Column<int>(type: "integer", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    rebateid = table.Column<int>(type: "integer", nullable: true),
                    rebateamount = table.Column<decimal>(type: "numeric", nullable: true),
                    cancelreason = table.Column<string>(type: "text", nullable: true),
                    cancelotherreason = table.Column<string>(type: "text", nullable: true),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: true),
                    billduedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    billdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("temptransbill_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "temptransbillarchival",
                schema: "tmp",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    refid = table.Column<long>(type: "bigint", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: true),
                    consumername = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    tariffcategorydesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    tariffcomponentlongdesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    slabtype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    minunit = table.Column<int>(type: "integer", nullable: true),
                    maxunit = table.Column<int>(type: "integer", nullable: true),
                    unitprice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    ismmfcadd = table.Column<bool>(type: "boolean", nullable: true),
                    isamfcadd = table.Column<bool>(type: "boolean", nullable: true),
                    totalprice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totalenergycharge = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totalbillamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    billstatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    unitconsume = table.Column<decimal>(type: "numeric", nullable: true),
                    yearmonth = table.Column<string>(type: "text", nullable: false),
                    divisiondesc = table.Column<string>(type: "text", nullable: false),
                    subdivisiondesc = table.Column<string>(type: "text", nullable: false),
                    billinggroupdesc = table.Column<string>(type: "text", nullable: false),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: true),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    billinggroupid = table.Column<int>(type: "integer", nullable: true),
                    sectionid = table.Column<int>(type: "integer", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    iscancelled = table.Column<bool>(type: "boolean", nullable: false),
                    cancelledby = table.Column<int>(type: "integer", nullable: false),
                    cancelreason = table.Column<string>(type: "text", nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: false),
                    cancelotherreason = table.Column<string>(type: "text", nullable: true),
                    billduedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    billdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("temptransbillarchival_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "todmeterconfig",
                schema: "master",
                columns: table => new
                {
                    todmeterconfigid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    todmeterconfigaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    todmeterconfigsyscode = table.Column<string>(type: "text", nullable: true),
                    todmeterconfigshortdesc = table.Column<string>(type: "text", nullable: true),
                    todmeterconfiglongdesc = table.Column<string>(type: "text", nullable: true),
                    todstarttime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    todendtime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    todreadingmappingid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("todmeterconfig_pkey", x => x.todmeterconfigid);
                });

            migrationBuilder.CreateTable(
                name: "utility",
                schema: "master",
                columns: table => new
                {
                    utilityid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    utilityaltid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    utilitysyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    utilityshortdesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    utilitylongdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("utility_pkey", x => x.utilityid);
                });

            migrationBuilder.CreateTable(
                name: "applicantaddress",
                schema: "ncms",
                columns: table => new
                {
                    addressid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    applicantid = table.Column<long>(type: "bigint", nullable: false),
                    addressline1 = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    addressline2 = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    cityid = table.Column<int>(type: "integer", nullable: true),
                    district = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    stateid = table.Column<int>(type: "integer", nullable: true),
                    countryid = table.Column<int>(type: "integer", nullable: true),
                    pincode = table.Column<int>(type: "integer", nullable: false),
                    latitude = table.Column<double>(type: "double precision", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true),
                    sameasprimary = table.Column<bool>(type: "boolean", nullable: true),
                    addresstypeid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("applicantaddress_pkey", x => x.addressid);
                    table.ForeignKey(
                        name: "fk_applicantaddress_applicantid",
                        column: x => x.applicantid,
                        principalSchema: "ncms",
                        principalTable: "applicant",
                        principalColumn: "applicantid");
                });

            migrationBuilder.CreateTable(
                name: "application",
                schema: "ncms",
                columns: table => new
                {
                    applicationid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    applicationnumber = table.Column<string>(type: "text", nullable: false),
                    applicantid = table.Column<long>(type: "bigint", nullable: false),
                    applicationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    applicationstatusid = table.Column<int>(type: "integer", nullable: true),
                    connectiontypeid = table.Column<int>(type: "integer", nullable: true),
                    officeselectionid = table.Column<int>(type: "integer", nullable: true),
                    supplytypeid = table.Column<int>(type: "integer", nullable: true),
                    purposesupplyid = table.Column<int>(type: "integer", nullable: true),
                    loadtypeid = table.Column<int>(type: "integer", nullable: true),
                    phase = table.Column<string>(type: "text", nullable: true),
                    netmeter = table.Column<bool>(type: "boolean", nullable: true),
                    tariffcategoryid = table.Column<long>(type: "bigint", nullable: true),
                    existingconnectionid = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("application_pkey", x => x.applicationid);
                    table.ForeignKey(
                        name: "fk_application_applicantid",
                        column: x => x.applicantid,
                        principalSchema: "ncms",
                        principalTable: "applicant",
                        principalColumn: "applicantid");
                });

            migrationBuilder.CreateTable(
                name: "billvalidationtypedetail",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    billvalidationtypeid = table.Column<int>(type: "integer", nullable: false),
                    shortcode = table.Column<string>(type: "text", nullable: false),
                    captiondescription = table.Column<string>(type: "text", nullable: false),
                    sequenceno = table.Column<int>(type: "integer", nullable: false),
                    controltype = table.Column<int>(type: "integer", nullable: false),
                    datatype = table.Column<int>(type: "integer", nullable: false),
                    isrequired = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    datasource = table.Column<string>(type: "jsonb", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("billvalidationtypedetail_pkey", x => x.id);
                    table.ForeignKey(
                        name: "billvalidationtypedetails_billvalidationtypeid_fkey",
                        column: x => x.billvalidationtypeid,
                        principalSchema: "master",
                        principalTable: "billvalidationtype",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "consumerimportvalidationinfo",
                schema: "master",
                columns: table => new
                {
                    consumerimportvalidationinfoid = table.Column<string>(type: "text", nullable: false),
                    consumerimportdumpid = table.Column<long>(type: "bigint", nullable: false),
                    validationtype = table.Column<int>(type: "integer", nullable: false),
                    propertyname = table.Column<string>(type: "text", nullable: false),
                    message = table.Column<string>(type: "text", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumerimportvalidationinfo_pkey", x => x.consumerimportvalidationinfoid);
                    table.ForeignKey(
                        name: "consumerimportvalidationinfo_consumerimportdumpid_fkey",
                        column: x => x.consumerimportdumpid,
                        principalSchema: "master",
                        principalTable: "consumerimportdump",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "state",
                schema: "master",
                columns: table => new
                {
                    stateid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    statename = table.Column<string>(type: "text", nullable: true),
                    statecode = table.Column<string>(type: "text", nullable: true),
                    countryid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("state_pkey", x => x.stateid);
                    table.ForeignKey(
                        name: "fk_state_countryid",
                        column: x => x.countryid,
                        principalSchema: "master",
                        principalTable: "country",
                        principalColumn: "countryid");
                });

            migrationBuilder.CreateTable(
                name: "company",
                schema: "master",
                columns: table => new
                {
                    companyid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    companyaltid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    companysyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    companyname = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    companyaddress1 = table.Column<string>(type: "text", nullable: true),
                    companyaddress2 = table.Column<string>(type: "text", nullable: true),
                    companycity = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    companydistrictid = table.Column<int>(type: "integer", nullable: true),
                    companystateid = table.Column<int>(type: "integer", nullable: true),
                    companypincode = table.Column<string>(type: "character varying", nullable: true),
                    companyemail = table.Column<string>(type: "character varying", nullable: true),
                    companyphoneno = table.Column<string>(type: "character varying", nullable: true),
                    companywebsite = table.Column<string>(type: "character varying", nullable: true),
                    companytan = table.Column<string>(type: "character varying", nullable: true),
                    companycontactperson = table.Column<string>(type: "character varying", nullable: true),
                    languagecode = table.Column<string>(type: "text", nullable: true, defaultValue: "EN"),
                    isavgbill = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    minpaymentamount = table.Column<decimal>(type: "numeric", nullable: true),
                    currencyid = table.Column<int>(type: "integer", nullable: true, defaultValue: 1),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("company_pkey", x => x.companyid);
                    table.ForeignKey(
                        name: "company_currency_id_fkey",
                        column: x => x.currencyid,
                        principalSchema: "master",
                        principalTable: "currency",
                        principalColumn: "currencyid");
                });

            migrationBuilder.CreateTable(
                name: "paymentcollection",
                schema: "trans",
                columns: table => new
                {
                    paymentcollectionid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    paymentcollectionmonth = table.Column<int>(type: "integer", nullable: true),
                    paymentcollectionyear = table.Column<int>(type: "integer", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: true),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    billinggroupid = table.Column<long>(type: "bigint", nullable: true),
                    paymentmode = table.Column<string>(type: "character varying", nullable: false),
                    paymentcollectiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    payableamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paidamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    dueamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentcollectionstatus = table.Column<string>(type: "character varying", nullable: false),
                    chequeno = table.Column<string>(type: "character varying", nullable: true),
                    chequedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    draweebank = table.Column<string>(type: "character varying", nullable: true),
                    trasactionno = table.Column<string>(type: "character varying", nullable: true),
                    trasactiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    billrefid = table.Column<long>(type: "bigint", nullable: true),
                    receiptrefno = table.Column<string>(type: "text", nullable: true),
                    prvconsumerid = table.Column<string>(type: "text", nullable: false),
                    gateway = table.Column<string>(type: "text", nullable: true),
                    utilitytype = table.Column<string>(type: "text", nullable: true),
                    regionid = table.Column<int>(type: "integer", nullable: true),
                    circleid = table.Column<int>(type: "integer", nullable: true),
                    sectionid = table.Column<int>(type: "integer", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    cancelreason = table.Column<string>(type: "text", nullable: true),
                    cancelotherreason = table.Column<string>(type: "text", nullable: true),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: true),
                    fileid = table.Column<long>(type: "bigint", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("paymentcollection_pkey", x => x.paymentcollectionid);
                    table.ForeignKey(
                        name: "fk_paymentcollection_fileid",
                        column: x => x.fileid,
                        principalSchema: "trans",
                        principalTable: "filedetails",
                        principalColumn: "fileid");
                });

            migrationBuilder.CreateTable(
                name: "financialyeardetail",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    finyearid = table.Column<int>(type: "integer", nullable: false),
                    monthname = table.Column<string>(type: "text", nullable: false),
                    monthcode = table.Column<string>(type: "text", nullable: false),
                    monthno = table.Column<int>(type: "integer", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("financialyeardetail_pkey", x => x.id);
                    table.ForeignKey(
                        name: "fk_financialyeardetails_financialyear",
                        column: x => x.finyearid,
                        principalSchema: "master",
                        principalTable: "financialyear",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "menu",
                schema: "security",
                columns: table => new
                {
                    menuid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    moduleid = table.Column<int>(type: "integer", nullable: true),
                    menucode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    menuname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    menuroute = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    parentmenuid = table.Column<int>(type: "integer", nullable: true),
                    iconname = table.Column<string>(type: "text", nullable: false),
                    orderno = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("menuid_pkey", x => x.menuid);
                    table.ForeignKey(
                        name: "menu_moduleid_fkey",
                        column: x => x.moduleid,
                        principalSchema: "security",
                        principalTable: "module",
                        principalColumn: "moduleid");
                });

            migrationBuilder.CreateTable(
                name: "consumer",
                schema: "master",
                columns: table => new
                {
                    consumerid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    personid = table.Column<long>(type: "bigint", nullable: true),
                    consumeraltid = table.Column<Guid>(type: "uuid", nullable: true),
                    consumercode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    legacyconsumercode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    firstname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    lastname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    fullname = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    phoneno = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    accountno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    address = table.Column<string>(type: "text", nullable: true),
                    city = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    stateid = table.Column<int>(type: "integer", nullable: true),
                    districtid = table.Column<int>(type: "integer", nullable: true),
                    pincode = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    latitude = table.Column<double>(type: "double precision", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true),
                    adminhierarchyid = table.Column<int>(type: "integer", nullable: true),
                    networkhierarchyid = table.Column<int>(type: "integer", nullable: true),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    sectionid = table.Column<int>(type: "integer", nullable: true),
                    dtno = table.Column<string>(type: "text", nullable: true),
                    poleno = table.Column<string>(type: "text", nullable: true),
                    mruno = table.Column<string>(type: "text", nullable: true),
                    walkingsequence = table.Column<string>(type: "text", nullable: true),
                    organizationtype = table.Column<string>(type: "text", nullable: true),
                    connectiontype = table.Column<string>(type: "text", nullable: true),
                    prvconsumerid = table.Column<string>(type: "text", nullable: true),
                    billinggroupid = table.Column<int>(type: "integer", nullable: false),
                    billingcycleid = table.Column<long>(type: "bigint", nullable: false),
                    billday = table.Column<int>(type: "integer", nullable: false, defaultValue: 30),
                    meterid = table.Column<string>(type: "text", nullable: false),
                    connectionload = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    sanctionload = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    consumerpriority = table.Column<int>(type: "integer", nullable: false),
                    initialmeterunits = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    areatypeid = table.Column<int>(type: "integer", nullable: true),
                    ispublish = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    creditbalence = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    mdmconsumerid = table.Column<long>(type: "bigint", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumer_pkey", x => x.consumerid);
                    table.ForeignKey(
                        name: "consumer_person_id_fkey",
                        column: x => x.personid,
                        principalSchema: "master",
                        principalTable: "person",
                        principalColumn: "personid");
                });

            migrationBuilder.CreateTable(
                name: "processcreation",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    calendaryearid = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    processname = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    startdayofmonth = table.Column<int>(type: "integer", nullable: true),
                    starttime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    processtypeid = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    cutoffday = table.Column<int>(type: "integer", nullable: true, defaultValue: 1),
                    startday = table.Column<int>(type: "integer", nullable: true, defaultValue: 1),
                    startdayofffset = table.Column<int>(type: "integer", nullable: true, defaultValue: 1),
                    enddayoffset = table.Column<int>(type: "integer", nullable: true, defaultValue: 1),
                    isautomated = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    runtillendoffset = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    billgroupid = table.Column<long>(type: "bigint", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("processcreation_pkey", x => x.id);
                    table.ForeignKey(
                        name: "processcreation_calendarid_fkey",
                        column: x => x.calendaryearid,
                        principalSchema: "master",
                        principalTable: "calendaryearmaster",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "processcreation_processtypeid_fkey",
                        column: x => x.processtypeid,
                        principalSchema: "master",
                        principalTable: "processtype",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "rateslabdetails",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rateslabid = table.Column<int>(type: "integer", nullable: true),
                    rateslabdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    minunit = table.Column<int>(type: "integer", nullable: true),
                    maxunit = table.Column<int>(type: "integer", nullable: true),
                    unitprice = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true, defaultValueSql: "0.00"),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    unitpercentage = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true, defaultValueSql: "0.00"),
                    componentid = table.Column<long>(type: "bigint", nullable: false),
                    validationapplied = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    validationrule = table.Column<string>(type: "text", nullable: false),
                    validationvalue = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    percentcomponentid = table.Column<long>(type: "bigint", nullable: true),
                    unittype = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rateslabdetails", x => x.id);
                    table.ForeignKey(
                        name: "fk_rateslabdetails_rateslab",
                        column: x => x.rateslabid,
                        principalSchema: "master",
                        principalTable: "rateslab",
                        principalColumn: "rateslabid");
                });

            migrationBuilder.CreateTable(
                name: "rebateslab",
                schema: "master",
                columns: table => new
                {
                    rebateslabid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rebateid = table.Column<long>(type: "bigint", nullable: false),
                    slabcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    slabname = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    slabfrom = table.Column<int>(type: "integer", nullable: false),
                    slabupto = table.Column<int>(type: "integer", nullable: false),
                    slabvalue = table.Column<decimal>(type: "numeric", nullable: false),
                    slabcalculationtype = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rebateslab", x => x.rebateslabid);
                    table.ForeignKey(
                        name: "fk_rebateslab_rebate",
                        column: x => x.rebateid,
                        principalSchema: "master",
                        principalTable: "rebatemaster",
                        principalColumn: "rebatemasterid");
                });

            migrationBuilder.CreateTable(
                name: "section",
                schema: "master",
                columns: table => new
                {
                    sectionid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    sectionaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    sectionsyscode = table.Column<string>(type: "text", nullable: false),
                    sectionshortdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    sectionlongdesc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("section_pkey", x => x.sectionid);
                    table.ForeignKey(
                        name: "section_divisionid_fkey",
                        column: x => x.divisionid,
                        principalSchema: "master",
                        principalTable: "division",
                        principalColumn: "divisionid");
                    table.ForeignKey(
                        name: "section_subdivisionid_fkey",
                        column: x => x.subdivisionid,
                        principalSchema: "master",
                        principalTable: "subdivision",
                        principalColumn: "subdivisionid");
                });

            migrationBuilder.CreateTable(
                name: "billvalidationsetup",
                schema: "master",
                columns: table => new
                {
                    billvalidationtypeid = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'', '1', '', '2147483647', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    description = table.Column<string>(type: "text", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: false),
                    validfrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    validto = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("billvalidationsetup_pkey", x => x.billvalidationtypeid);
                    table.ForeignKey(
                        name: "billvalidationsetup_billvalidationtypeid_fkey",
                        column: x => x.billvalidationtypeid,
                        principalSchema: "master",
                        principalTable: "billvalidationtype",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "billvalidationsetup_tariffcategoryid_fkey",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                });

            migrationBuilder.CreateTable(
                name: "pfrule",
                schema: "master",
                columns: table => new
                {
                    pfruleid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    pfrulealtid = table.Column<Guid>(type: "uuid", nullable: false),
                    pfrulesyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    pfruleshortdesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    pfrulelongdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    pfruleminval = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true),
                    pfrulemaxval = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true),
                    pfruleflatprice = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pfrule_pkey", x => x.pfruleid);
                    table.ForeignKey(
                        name: "FK_pfrule_tariffcategory_tariffcategoryid",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                });

            migrationBuilder.CreateTable(
                name: "tariffplanwiseminpayamount",
                schema: "master",
                columns: table => new
                {
                    tariffplanwiseminpayamountid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: false),
                    calculationtype = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tariffplanwiseminpayamount", x => x.tariffplanwiseminpayamountid);
                    table.ForeignKey(
                        name: "fk_tariffplanwiseminpayamount_tariffcategory",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                });

            migrationBuilder.CreateTable(
                name: "paymentprecedence",
                schema: "master",
                columns: table => new
                {
                    paymentprecedenceid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: false),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: false),
                    precedenceno = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_paymentpresidence", x => x.paymentprecedenceid);
                    table.ForeignKey(
                        name: "fk_paymentprecedence_tariffcategory",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                    table.ForeignKey(
                        name: "fk_paymentprecedence_tariffcomponent",
                        column: x => x.tariffcomponentid,
                        principalSchema: "master",
                        principalTable: "tariffcomponent",
                        principalColumn: "tariffcomponentid");
                });

            migrationBuilder.CreateTable(
                name: "tariffcategorytariffcomponent",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'', '1', '', '2147483647', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: false),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: false),
                    serviceid = table.Column<int>(type: "integer", nullable: false),
                    tariffcategorycomponentdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    isvariable = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tariffcategorytariffcomponent", x => x.id);
                    table.ForeignKey(
                        name: "fk_tariffcategorytariffcomponent_tariffcategory",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                    table.ForeignKey(
                        name: "fk_tariffcategorytariffcomponent_tariffcomponent",
                        column: x => x.tariffcomponentid,
                        principalSchema: "master",
                        principalTable: "tariffcomponent",
                        principalColumn: "tariffcomponentid");
                });

            migrationBuilder.CreateTable(
                name: "tariffcomponentcategoryrateslab",
                schema: "master",
                columns: table => new
                {
                    tariffcomponentcategoryrateslabid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: false),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: false),
                    rateslabid = table.Column<int>(type: "integer", nullable: true),
                    tariffararchivalaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tariffcomponentcategoryrateslab", x => x.tariffcomponentcategoryrateslabid);
                    table.ForeignKey(
                        name: "fk_tariffcomponentcategoryrateslab_rateslab",
                        column: x => x.rateslabid,
                        principalSchema: "master",
                        principalTable: "rateslab",
                        principalColumn: "rateslabid");
                    table.ForeignKey(
                        name: "fk_tariffcomponentcategoryrateslab_tariffcategory",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                    table.ForeignKey(
                        name: "fk_tariffcomponentcategoryrateslab_tariffcomponent",
                        column: x => x.tariffcomponentid,
                        principalSchema: "master",
                        principalTable: "tariffcomponent",
                        principalColumn: "tariffcomponentid");
                });

            migrationBuilder.CreateTable(
                name: "tariffplancomponentwiseminpayamount",
                schema: "master",
                columns: table => new
                {
                    tariffplancomponentwiseminpayamountid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: false),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: false),
                    calculationtype = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tariffplancomponentwiseminpayamount", x => x.tariffplancomponentwiseminpayamountid);
                    table.ForeignKey(
                        name: "fk_tariffplancomponentwiseminpayamount_tariffcategory",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                    table.ForeignKey(
                        name: "fk_tariffplancomponentwiseminpayamount_tariffcomponent",
                        column: x => x.tariffcomponentid,
                        principalSchema: "master",
                        principalTable: "tariffcomponent",
                        principalColumn: "tariffcomponentid");
                });

            migrationBuilder.CreateTable(
                name: "todmeterconfigdetail",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    Todmeterconfigid = table.Column<int>(type: "integer", nullable: true),
                    componentid = table.Column<long>(type: "bigint", nullable: false),
                    unitprice = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true, defaultValueSql: "0.00"),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("todmeterconfigdetail_pkey", x => x.id);
                    table.ForeignKey(
                        name: "fk_todmeterconfigdetails_todmeterconfig",
                        column: x => x.Todmeterconfigid,
                        principalSchema: "master",
                        principalTable: "todmeterconfig",
                        principalColumn: "todmeterconfigid");
                });

            migrationBuilder.CreateTable(
                name: "applicationdocument",
                schema: "ncms",
                columns: table => new
                {
                    documentid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    applicationid = table.Column<long>(type: "bigint", nullable: false),
                    documenttypeid = table.Column<int>(type: "integer", nullable: true),
                    documentname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    documentsize = table.Column<long>(type: "bigint", nullable: true),
                    documentpath = table.Column<string>(type: "text", nullable: true),
                    uploadeddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    isprimarydocument = table.Column<bool>(type: "boolean", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_applicationdocument", x => x.documentid);
                    table.ForeignKey(
                        name: "fk_applicationdocument_applicationid",
                        column: x => x.applicationid,
                        principalSchema: "ncms",
                        principalTable: "application",
                        principalColumn: "applicationid");
                });

            migrationBuilder.CreateTable(
                name: "applicationstatus",
                schema: "ncms",
                columns: table => new
                {
                    applicationstatusid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    applicationid = table.Column<long>(type: "bigint", nullable: false),
                    statusid = table.Column<int>(type: "integer", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_applicationstatus", x => x.applicationstatusid);
                    table.ForeignKey(
                        name: "fk_applicationstatus_applicationid",
                        column: x => x.applicationid,
                        principalSchema: "ncms",
                        principalTable: "application",
                        principalColumn: "applicationid");
                });

            migrationBuilder.CreateTable(
                name: "city",
                schema: "master",
                columns: table => new
                {
                    cityid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    cityname = table.Column<string>(type: "text", nullable: true),
                    citycode = table.Column<string>(type: "text", nullable: true),
                    stateid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("city_pkey", x => x.cityid);
                    table.ForeignKey(
                        name: "fk_city_stateid",
                        column: x => x.stateid,
                        principalSchema: "master",
                        principalTable: "state",
                        principalColumn: "stateid");
                });

            migrationBuilder.CreateTable(
                name: "service",
                schema: "master",
                columns: table => new
                {
                    serviceid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    servicealtid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    servicesyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    serviceshortdesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    servicelongdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    companyid = table.Column<int>(type: "integer", nullable: true),
                    utilityid = table.Column<int>(type: "integer", nullable: true),
                    serviceinstallationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    servicecontactperson = table.Column<string>(type: "character varying", nullable: true),
                    servicecontactpersonphoneno = table.Column<string>(type: "character varying", nullable: true),
                    servicecontactpersonemail = table.Column<string>(type: "character varying", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("service_pkey", x => x.serviceid);
                    table.ForeignKey(
                        name: "service_companyaltid_fkey",
                        column: x => x.companyid,
                        principalSchema: "master",
                        principalTable: "company",
                        principalColumn: "companyid");
                    table.ForeignKey(
                        name: "service_utilityaltid_fkey",
                        column: x => x.utilityid,
                        principalSchema: "master",
                        principalTable: "utility",
                        principalColumn: "utilityid");
                });

            migrationBuilder.CreateTable(
                name: "monthlypaymentprocess",
                schema: "trans",
                columns: table => new
                {
                    monthlypaymentprocessid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    paymentcollectionid = table.Column<long>(type: "bigint", nullable: true),
                    monthlypaymentprocessmonth = table.Column<int>(type: "integer", nullable: true),
                    monthlypaymentprocessyear = table.Column<int>(type: "integer", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: true),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    billinggroupid = table.Column<int>(type: "integer", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    payableamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paidamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    dueamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentprocessstatus = table.Column<string>(type: "character varying", nullable: true),
                    totaladjustmentamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentprocessdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    regionid = table.Column<int>(type: "integer", nullable: true),
                    circleid = table.Column<int>(type: "integer", nullable: true),
                    sectionid = table.Column<int>(type: "integer", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("monthlypaymentprocess_pkey", x => x.monthlypaymentprocessid);
                    table.ForeignKey(
                        name: "monthlypaymentprocess_paymentcollectionid_fkey",
                        column: x => x.paymentcollectionid,
                        principalSchema: "trans",
                        principalTable: "paymentcollection",
                        principalColumn: "paymentcollectionid");
                });

            migrationBuilder.CreateTable(
                name: "paymentcollectiondetail",
                schema: "trans",
                columns: table => new
                {
                    paymentcollectiondetailid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    paymentcollectionid = table.Column<long>(type: "bigint", nullable: true),
                    paymentcollectionmonth = table.Column<int>(type: "integer", nullable: true),
                    paymentcollectionyear = table.Column<int>(type: "integer", nullable: true),
                    billrefid = table.Column<long>(type: "bigint", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: true),
                    paymentmode = table.Column<string>(type: "character varying", nullable: false),
                    paymentcollectiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    payableamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paidamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    dueamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentcollectionstatus = table.Column<string>(type: "character varying", nullable: false),
                    chequeno = table.Column<string>(type: "character varying", nullable: true),
                    chequedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    draweebank = table.Column<string>(type: "character varying", nullable: true),
                    trasactionno = table.Column<string>(type: "character varying", nullable: true),
                    trasactiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    paymentreceiptno = table.Column<string>(type: "text", nullable: true),
                    cancelreason = table.Column<string>(type: "text", nullable: true),
                    cancelotherreason = table.Column<string>(type: "text", nullable: true),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: true),
                    PaymentcollectionArchivalId = table.Column<long>(type: "bigint", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("paymentcollectiondetail_pkey", x => x.paymentcollectiondetailid);
                    table.ForeignKey(
                        name: "FK_paymentcollectiondetail_paymentcollection_paymentcollection~",
                        column: x => x.paymentcollectionid,
                        principalSchema: "trans",
                        principalTable: "paymentcollection",
                        principalColumn: "paymentcollectionid");
                    table.ForeignKey(
                        name: "FK_paymentcollectiondetail_paymentcollectionarchival_Paymentco~",
                        column: x => x.PaymentcollectionArchivalId,
                        principalSchema: "trans",
                        principalTable: "paymentcollectionarchival",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "rebatetariffmapping",
                schema: "master",
                columns: table => new
                {
                    rebatetariffmappingid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rebateid = table.Column<long>(type: "bigint", nullable: false),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    rebatestartmonthid = table.Column<int>(type: "integer", nullable: false),
                    rebateendmonthid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rebatetariffmapping", x => x.rebatetariffmappingid);
                    table.ForeignKey(
                        name: "fk_rebatetariffmapping_rebateid",
                        column: x => x.rebateid,
                        principalSchema: "master",
                        principalTable: "rebatemaster",
                        principalColumn: "rebatemasterid");
                    table.ForeignKey(
                        name: "fk_rebatetariffmapping_rebatestartmonthid",
                        column: x => x.rebatestartmonthid,
                        principalSchema: "master",
                        principalTable: "financialyeardetail",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_rebatetariffmapping_tariffcategoryid",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                    table.ForeignKey(
                        name: "fk_rebatetariffmapping_tariffcomponentid",
                        column: x => x.tariffcomponentid,
                        principalSchema: "master",
                        principalTable: "tariffcomponent",
                        principalColumn: "tariffcomponentid");
                });

            migrationBuilder.CreateTable(
                name: "rebatetariffplanmapping",
                schema: "master",
                columns: table => new
                {
                    rebatetariffplanmappingid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rebateid = table.Column<long>(type: "bigint", nullable: false),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    rebatestartmonthid = table.Column<int>(type: "integer", nullable: false),
                    rebateendmonthid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rebatetariffplanmapping", x => x.rebatetariffplanmappingid);
                    table.ForeignKey(
                        name: "fk_rebatetariffmapping_rebateid",
                        column: x => x.rebateid,
                        principalSchema: "master",
                        principalTable: "rebatemaster",
                        principalColumn: "rebatemasterid");
                    table.ForeignKey(
                        name: "fk_rebatetariffmapping_rebatestartmonthid",
                        column: x => x.rebatestartmonthid,
                        principalSchema: "master",
                        principalTable: "financialyeardetail",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_rebatetariffmapping_tariffcategoryid",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                });

            migrationBuilder.CreateTable(
                name: "consumermeterinstallationinfo",
                schema: "master",
                columns: table => new
                {
                    consumermeterinstallationinfoid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumerid = table.Column<int>(type: "integer", nullable: false),
                    meterid = table.Column<int>(type: "integer", nullable: false),
                    addressline1 = table.Column<string>(type: "text", nullable: false),
                    addressline2 = table.Column<string>(type: "text", nullable: true),
                    landmark = table.Column<string>(type: "text", nullable: true),
                    postalcode = table.Column<string>(type: "text", nullable: false),
                    townvillage = table.Column<string>(type: "text", nullable: false),
                    district = table.Column<string>(type: "text", nullable: false),
                    state = table.Column<string>(type: "text", nullable: false),
                    country = table.Column<string>(type: "text", nullable: false),
                    fulladdress = table.Column<string>(type: "text", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumermeterinstallationinfo_pkey", x => x.consumermeterinstallationinfoid);
                    table.ForeignKey(
                        name: "consumermeterinstallationinfo_consumerid_fkey",
                        column: x => x.consumerid,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumerid");
                    table.ForeignKey(
                        name: "consumermeterinstallationinfo_meterid_fkey",
                        column: x => x.meterid,
                        principalSchema: "master",
                        principalTable: "meter",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "consumersupplyinfo",
                schema: "master",
                columns: table => new
                {
                    consumersupplyinfoid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumerid = table.Column<int>(type: "integer", nullable: false),
                    connectiontypeid = table.Column<int>(type: "integer", nullable: false),
                    voltagelevel = table.Column<string>(type: "text", nullable: true),
                    tariffid = table.Column<int>(type: "integer", nullable: false),
                    categoryid = table.Column<int>(type: "integer", nullable: false),
                    classification = table.Column<string>(type: "text", nullable: true),
                    paymenttypeid = table.Column<int>(type: "integer", nullable: false),
                    connectionstatusid = table.Column<int>(type: "integer", nullable: false),
                    sanctionedload = table.Column<decimal>(type: "numeric", nullable: false),
                    connectedload = table.Column<decimal>(type: "numeric", nullable: false),
                    contractdemand = table.Column<decimal>(type: "numeric", nullable: false),
                    loadtypeid = table.Column<int>(type: "integer", nullable: false),
                    meterlocationid = table.Column<int>(type: "integer", nullable: false),
                    connectedctratio = table.Column<decimal>(type: "numeric", nullable: false),
                    connectedptratio = table.Column<decimal>(type: "numeric", nullable: false),
                    connectedto = table.Column<string>(type: "text", nullable: false),
                    ServiceStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumersupplyinfo_pkey", x => x.consumersupplyinfoid);
                    table.ForeignKey(
                        name: "consumersupplyinfo_consumerid_fkey",
                        column: x => x.consumerid,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumerid");
                });

            migrationBuilder.CreateTable(
                name: "consumerwisemeter",
                schema: "master",
                columns: table => new
                {
                    consumerwisemeterid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'', '1', '', '2147483647', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumerid = table.Column<int>(type: "integer", nullable: false),
                    meterid = table.Column<int>(type: "integer", nullable: false),
                    meterno = table.Column<string>(type: "text", nullable: false),
                    connectiontype = table.Column<string>(type: "text", nullable: true),
                    dtno = table.Column<string>(type: "text", nullable: true),
                    poleno = table.Column<string>(type: "text", nullable: true),
                    mruno = table.Column<string>(type: "text", nullable: true),
                    connectionload = table.Column<decimal>(type: "numeric", nullable: true),
                    sanctionload = table.Column<decimal>(type: "numeric", nullable: true),
                    initialmeterunits = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    lastmeterreadingunit = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: true),
                    phase = table.Column<string>(type: "text", nullable: true),
                    mf = table.Column<int>(type: "integer", nullable: true),
                    ctratio = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    ptratio = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    netmeter = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    meterinstalldate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    meterlastuseddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    isactivemeter = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumer_wise_meter_pkey", x => x.consumerwisemeterid);
                    table.ForeignKey(
                        name: "consumer_meter_consumer_id_fkey",
                        column: x => x.consumerid,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumerid");
                    table.ForeignKey(
                        name: "consumer_meter_meter_id_fkey",
                        column: x => x.meterid,
                        principalSchema: "master",
                        principalTable: "meter",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "generatebillhdr",
                schema: "trans",
                columns: table => new
                {
                    billhdrid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billno = table.Column<long>(type: "bigint", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: false),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    billinggroupid = table.Column<long>(type: "bigint", nullable: true),
                    sectionid = table.Column<int>(type: "integer", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    totalconsumtionunit = table.Column<decimal>(type: "numeric", nullable: true),
                    totalbillamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totalrebateamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totaltaxamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totalpayableamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    billstatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    yearmonth = table.Column<string>(type: "text", nullable: true),
                    billdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    billduedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancelreason = table.Column<string>(type: "text", nullable: true),
                    cancelotherreason = table.Column<string>(type: "text", nullable: true),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: true),
                    ismmfcadd = table.Column<bool>(type: "boolean", nullable: true),
                    isamfcadd = table.Column<bool>(type: "boolean", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("generatebillhdr_pkey", x => x.billhdrid);
                    table.ForeignKey(
                        name: "generatebillhdr_billinggroupid_fkey",
                        column: x => x.billinggroupid,
                        principalSchema: "master",
                        principalTable: "billinggroup",
                        principalColumn: "billinggroupid");
                    table.ForeignKey(
                        name: "generatebillhdr_consumerid_fkey",
                        column: x => x.consumerid,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumerid");
                    table.ForeignKey(
                        name: "generatebillhdr_finyeardetailid_fkey",
                        column: x => x.finyeardetailid,
                        principalSchema: "master",
                        principalTable: "financialyeardetail",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "generatebillhdr_finyearid_fkey",
                        column: x => x.finyearid,
                        principalSchema: "master",
                        principalTable: "financialyear",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "generatebillhdr_tariffcategoryid_fkey",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                });

            migrationBuilder.CreateTable(
                name: "paymentposting",
                schema: "trans",
                columns: table => new
                {
                    paymentpostingid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    finyr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    voucherno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    voucherdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    prefixtype = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    billingmonth = table.Column<int>(type: "integer", nullable: false),
                    billingyear = table.Column<int>(type: "integer", nullable: false),
                    consumerid = table.Column<int>(type: "integer", nullable: false),
                    divisionid = table.Column<int>(type: "integer", nullable: false),
                    subdivisionid = table.Column<int>(type: "integer", nullable: false),
                    billinggroupid = table.Column<long>(type: "bigint", nullable: false),
                    paymentcollectionid = table.Column<long>(type: "bigint", nullable: false),
                    dramount = table.Column<decimal>(type: "numeric", nullable: false),
                    cramount = table.Column<decimal>(type: "numeric", nullable: false),
                    transactiontype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    narration = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    refvoucherno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    refaccountpostingid = table.Column<long>(type: "bigint", nullable: true),
                    isreveralentry = table.Column<bool>(type: "boolean", nullable: false),
                    deletereason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("paymentposting_pkey", x => x.paymentpostingid);
                    table.ForeignKey(
                        name: "paymentposting_billinggroupid_fkey",
                        column: x => x.billinggroupid,
                        principalSchema: "master",
                        principalTable: "billinggroup",
                        principalColumn: "billinggroupid");
                    table.ForeignKey(
                        name: "paymentposting_consumerid_fkey",
                        column: x => x.consumerid,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumerid");
                    table.ForeignKey(
                        name: "paymentposting_paymentcollectionid_fkey",
                        column: x => x.paymentcollectionid,
                        principalSchema: "trans",
                        principalTable: "paymentcollection",
                        principalColumn: "paymentcollectionid");
                });

            migrationBuilder.CreateTable(
                name: "rebateconsumermapping",
                schema: "master",
                columns: table => new
                {
                    rebateconsumermappingid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rebateid = table.Column<long>(type: "bigint", nullable: false),
                    consumerid = table.Column<int>(type: "integer", nullable: false),
                    rebatestartmonthid = table.Column<int>(type: "integer", nullable: false),
                    rebateendmonthid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rebateconsumermapping", x => x.rebateconsumermappingid);
                    table.ForeignKey(
                        name: "fk_rebateconsumermapping_consumerid",
                        column: x => x.consumerid,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumerid");
                    table.ForeignKey(
                        name: "fk_rebateconsumermapping_rebateid",
                        column: x => x.rebateid,
                        principalSchema: "master",
                        principalTable: "rebatemaster",
                        principalColumn: "rebatemasterid");
                    table.ForeignKey(
                        name: "fk_rebateconsumermapping_rebatestartmonthid",
                        column: x => x.rebatestartmonthid,
                        principalSchema: "master",
                        principalTable: "financialyeardetail",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "processcreationdetails",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    processcreationid = table.Column<long>(type: "bigint", nullable: false),
                    processdetailname = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    starttime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    CustomeStartdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CustomeStarttime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("processcreationdetail_pkey", x => x.id);
                    table.ForeignKey(
                        name: "processcreationdetail_processcreation_fkey",
                        column: x => x.processcreationid,
                        principalSchema: "master",
                        principalTable: "processcreation",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "billvalidationsetupdetail",
                schema: "master",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'', '1', '', '2147483647', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billvalidationsetupid = table.Column<int>(type: "integer", nullable: false),
                    billvalidationtypedetailid = table.Column<int>(type: "integer", nullable: false),
                    value = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("billvalidationsetupdetail_pkey", x => x.Id);
                    table.ForeignKey(
                        name: "billvalidationsetupdetail_billvalidationsetupid_fkey",
                        column: x => x.billvalidationsetupid,
                        principalSchema: "master",
                        principalTable: "billvalidationsetup",
                        principalColumn: "billvalidationtypeid");
                    table.ForeignKey(
                        name: "billvalidationsetupdetail_billvalidationtypedetailid_fkey",
                        column: x => x.billvalidationtypedetailid,
                        principalSchema: "master",
                        principalTable: "billvalidationtypedetail",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "billingclass",
                schema: "master",
                columns: table => new
                {
                    billingclassid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billingclassaltid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    billingclasssyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    billingclassshortdesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    billingclasslongdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    supplytypeid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billingclass", x => x.billingclassid);
                    table.ForeignKey(
                        name: "billingclass_serviceid_fkey",
                        column: x => x.serviceid,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "serviceid");
                });

            migrationBuilder.CreateTable(
                name: "hierarchynomenclature",
                schema: "master",
                columns: table => new
                {
                    hierarchynomenclatureid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    hierarchynomenclaturealtid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    hierarchynomenclaturesyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    hierarchynomenclatureshortdesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    hierarchynomenclaturelongdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    hierarchynomenclatureparentid = table.Column<int>(type: "integer", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    hierarchynomenclaturetype = table.Column<string>(type: "text", nullable: true),
                    hierarchynomenclaturelookupid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hierarchynomenclature_pkey", x => x.hierarchynomenclatureid);
                    table.ForeignKey(
                        name: "hierarchynomenclature_serviceid_fkey",
                        column: x => x.serviceid,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "serviceid");
                });

            migrationBuilder.CreateTable(
                name: "holidaycalendar",
                schema: "master",
                columns: table => new
                {
                    holidaycalendarid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    holidaycalendaraltid = table.Column<Guid>(type: "uuid", nullable: false),
                    holidaycalendarsyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    holidaycalendarshortdesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    holidaycalendarlongdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    holidaycalendartype = table.Column<int>(type: "integer", nullable: false),
                    holidaycalendaryear = table.Column<int>(type: "integer", nullable: false),
                    holidaycalendarmonth = table.Column<int>(type: "integer", nullable: false),
                    holidaycalendardate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("holidaycalendar_pkey", x => x.holidaycalendarid);
                    table.ForeignKey(
                        name: "holidaycalendar_serviceid_fkey",
                        column: x => x.serviceid,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "serviceid");
                });

            migrationBuilder.CreateTable(
                name: "networkhierarchynomenclature",
                schema: "master",
                columns: table => new
                {
                    networkhierarchyid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    networkhierarchyaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    networkhierarchysyscode = table.Column<string>(type: "text", nullable: true),
                    networkhierarchyshortdesc = table.Column<string>(type: "text", nullable: true),
                    networkhierarchylongdesc = table.Column<string>(type: "text", nullable: true),
                    networkhierarchyparentid = table.Column<int>(type: "integer", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    networkhierarchytype = table.Column<string>(type: "text", nullable: true),
                    networkhierarchylookupid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("networkhierarchy_pkey", x => x.networkhierarchyid);
                    table.ForeignKey(
                        name: "networkhierarchynomenclature_serviceid_fkey",
                        column: x => x.serviceid,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "serviceid");
                });

            migrationBuilder.CreateTable(
                name: "processingcycle",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    processingcyclealtid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    processingcycleid = table.Column<int>(type: "integer", nullable: true),
                    processingcyclesyscode = table.Column<string>(type: "text", nullable: true),
                    processingcycleshortdesc = table.Column<string>(type: "text", nullable: true),
                    processingcyclelongdesc = table.Column<string>(type: "text", nullable: true),
                    processingcycledate = table.Column<int>(type: "integer", nullable: true),
                    processingcycledatecutoff = table.Column<int>(type: "integer", nullable: true),
                    readingdateoffset = table.Column<int>(type: "integer", nullable: true),
                    readingcutoffdateoffset = table.Column<int>(type: "integer", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("processingcycle_pkey", x => x.id);
                    table.ForeignKey(
                        name: "processingcycle_serviceid_fkey",
                        column: x => x.serviceid,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "serviceid");
                });

            migrationBuilder.CreateTable(
                name: "supplytype",
                schema: "master",
                columns: table => new
                {
                    supplytypeid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    supplytypealtid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    supplytypesyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    supplytypeshortdesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    supplytypelongdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplytype", x => x.supplytypeid);
                    table.ForeignKey(
                        name: "supplytype_serviceid_fkey",
                        column: x => x.serviceid,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "serviceid");
                });

            migrationBuilder.CreateTable(
                name: "monthlypaymentprocessdetail",
                schema: "trans",
                columns: table => new
                {
                    monthlypaymentprocessdetailid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    monthlypaymentprocessid = table.Column<long>(type: "bigint", nullable: true),
                    paymentcollectionid = table.Column<long>(type: "bigint", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: true),
                    componentamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    componentpaidamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    componentdueamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    totaladjustmentamount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    paymentadjustmentdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    paymentprocessstatus = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("monthlypaymentprocessdetail_pkey", x => x.monthlypaymentprocessdetailid);
                    table.ForeignKey(
                        name: "monthlypaymentprocessdetail_monthlypaymentprocessid_fkey",
                        column: x => x.monthlypaymentprocessid,
                        principalSchema: "trans",
                        principalTable: "monthlypaymentprocess",
                        principalColumn: "monthlypaymentprocessid");
                });

            migrationBuilder.CreateTable(
                name: "generatebilldetail",
                schema: "trans",
                columns: table => new
                {
                    billdetailid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billhdrid = table.Column<long>(type: "bigint", nullable: false),
                    billno = table.Column<long>(type: "bigint", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: true),
                    slabtype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    unitpercent = table.Column<decimal>(type: "numeric", nullable: true),
                    componentrebateid = table.Column<int>(type: "integer", nullable: true),
                    totalprice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    componentrebateamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    calculatedamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    billstatus = table.Column<string>(type: "text", nullable: true),
                    unitconsume = table.Column<decimal>(type: "numeric", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("generatebilldetail_pkey", x => x.billdetailid);
                    table.ForeignKey(
                        name: "generatebilldetail_billhdrid_fkey",
                        column: x => x.billhdrid,
                        principalSchema: "trans",
                        principalTable: "generatebillhdr",
                        principalColumn: "billhdrid");
                    table.ForeignKey(
                        name: "generatebilldetail_tariffcategoryid_fkey",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                    table.ForeignKey(
                        name: "generatebilldetail_tariffcomponentid_fkey",
                        column: x => x.tariffcomponentid,
                        principalSchema: "master",
                        principalTable: "tariffcomponent",
                        principalColumn: "tariffcomponentid");
                });

            migrationBuilder.CreateTable(
                name: "generatebillrebatedetail",
                schema: "trans",
                columns: table => new
                {
                    rebatedetailid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rebateid = table.Column<long>(type: "bigint", nullable: true),
                    billhdrid = table.Column<long>(type: "bigint", nullable: true),
                    billno = table.Column<long>(type: "bigint", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    rebateamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("generatebillrebatedetail_pkey", x => x.rebatedetailid);
                    table.ForeignKey(
                        name: "generatebillrebatedetail_billhdrid_fkey",
                        column: x => x.billhdrid,
                        principalSchema: "trans",
                        principalTable: "generatebillhdr",
                        principalColumn: "billhdrid");
                    table.ForeignKey(
                        name: "generatebillrebatedetail_rebateid_fkey",
                        column: x => x.rebateid,
                        principalSchema: "master",
                        principalTable: "rebatemaster",
                        principalColumn: "rebatemasterid");
                    table.ForeignKey(
                        name: "generatebillrebatedetail_tariffcategoryid_fkey",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                });

            migrationBuilder.CreateTable(
                name: "paymentpostingdetail",
                schema: "trans",
                columns: table => new
                {
                    paymentpostingdetailid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    paymentpostingid = table.Column<long>(type: "bigint", nullable: false),
                    serialno = table.Column<int>(type: "integer", nullable: false),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: false),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: false),
                    ledgerid = table.Column<int>(type: "integer", nullable: false),
                    parentledgerid = table.Column<int>(type: "integer", nullable: true),
                    amtcr = table.Column<decimal>(type: "numeric", nullable: false),
                    amtdr = table.Column<decimal>(type: "numeric", nullable: false),
                    narration = table.Column<string>(type: "text", nullable: false),
                    refpaymentpostingserialno = table.Column<int>(type: "integer", nullable: true),
                    refpaymentpostingdetailid = table.Column<long>(type: "bigint", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("paymentpostingdetail_pkey", x => x.paymentpostingdetailid);
                    table.ForeignKey(
                        name: "paymentpostingdetail_paymentpostingid_fkey",
                        column: x => x.paymentpostingid,
                        principalSchema: "trans",
                        principalTable: "paymentposting",
                        principalColumn: "paymentpostingid");
                    table.ForeignKey(
                        name: "paymentpostingdetail_tariffcategoryid_fkey",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                    table.ForeignKey(
                        name: "paymentpostingdetail_tariffcomponentid_fkey",
                        column: x => x.tariffcomponentid,
                        principalSchema: "master",
                        principalTable: "tariffcomponent",
                        principalColumn: "tariffcomponentid");
                });

            migrationBuilder.CreateTable(
                name: "schedulelog",
                schema: "job",
                columns: table => new
                {
                    schedulelogid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    customerid = table.Column<int>(type: "integer", nullable: false),
                    apiurl = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    methodtype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    @params = table.Column<string>(name: "params", type: "jsonb", nullable: false),
                    resultdata = table.Column<string>(type: "jsonb", nullable: true),
                    isprocessed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    excutionon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    processedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    isprocessing = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    iserror = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    isdiscarded = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    logmessage = table.Column<string>(type: "text", nullable: true),
                    reason = table.Column<string>(type: "text", nullable: true),
                    errorlogtrace = table.Column<string>(type: "text", nullable: true),
                    postcompletenotifyparams = table.Column<string>(type: "text", nullable: true),
                    parentschedulelogid = table.Column<long>(type: "bigint", nullable: true),
                    processcraetiondetailid = table.Column<long>(type: "bigint", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Createdby = table.Column<int>(type: "integer", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Updatedby = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("schedulelog_pkey", x => x.schedulelogid);
                    table.ForeignKey(
                        name: "schedulelog_processcreationdetailid_fkey",
                        column: x => x.processcraetiondetailid,
                        principalSchema: "master",
                        principalTable: "processcreationdetails",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "adminhierarchy",
                schema: "master",
                columns: table => new
                {
                    adminhierarchyid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    adminhierarchyaltid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    adminhierarchysyscode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    adminhierarchyshortdesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    adminhierarchylongdesc = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    adminhierarchyparentid = table.Column<int>(type: "integer", nullable: true),
                    adminhierarchyorderno = table.Column<int>(type: "integer", nullable: true),
                    hierarchynomenclatureid = table.Column<int>(type: "integer", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    adminhierarchyaddress = table.Column<string>(type: "text", nullable: true),
                    adminhierarchyphoneno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    adminhierarchyemail = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("adminhierarchy_pkey", x => x.adminhierarchyid);
                    table.ForeignKey(
                        name: "adminhierarchy_hierarchynomenclatureid_fkey",
                        column: x => x.hierarchynomenclatureid,
                        principalSchema: "master",
                        principalTable: "hierarchynomenclature",
                        principalColumn: "hierarchynomenclatureid");
                    table.ForeignKey(
                        name: "adminhierarchy_serviceid_fkey",
                        column: x => x.serviceid,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "serviceid");
                });

            migrationBuilder.CreateTable(
                name: "networkadminhierarchy",
                schema: "master",
                columns: table => new
                {
                    networkadminhierarchyid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    networkadminhierarchyaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    networkadminhierarchysyscode = table.Column<string>(type: "text", nullable: true),
                    networkadminhierarchyshortdesc = table.Column<string>(type: "text", nullable: true),
                    networkadminhierarchylongdesc = table.Column<string>(type: "text", nullable: true),
                    networkadminhierarchyparentid = table.Column<int>(type: "integer", nullable: true),
                    networkadminhierarchyorderno = table.Column<int>(type: "integer", nullable: true),
                    networkhierarchyid = table.Column<int>(type: "integer", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    networkadminhierarchyremark = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("networkadminhierarchy_pkey", x => x.networkadminhierarchyid);
                    table.ForeignKey(
                        name: "networkadminhierarchy_networkHierarchyid_fkey",
                        column: x => x.networkhierarchyid,
                        principalSchema: "master",
                        principalTable: "networkhierarchynomenclature",
                        principalColumn: "networkhierarchyid");
                    table.ForeignKey(
                        name: "networkadminhierarchy_serviceid_fkey",
                        column: x => x.serviceid,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "serviceid");
                });

            migrationBuilder.CreateTable(
                name: "consumertariffcategorysupplytype",
                schema: "master",
                columns: table => new
                {
                    consumertariffcategorysupplytypeid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumerid = table.Column<int>(type: "integer", nullable: true),
                    supplytypeid = table.Column<int>(type: "integer", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    billingclassid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumertariffcompsupplytype_pkey", x => x.consumertariffcategorysupplytypeid);
                    table.ForeignKey(
                        name: "consumertariffcompsupplytype_billingclassid_fkey",
                        column: x => x.billingclassid,
                        principalSchema: "master",
                        principalTable: "billingclass",
                        principalColumn: "billingclassid");
                    table.ForeignKey(
                        name: "consumertariffcompsupplytype_supplytypeid_fkey",
                        column: x => x.supplytypeid,
                        principalSchema: "master",
                        principalTable: "supplytype",
                        principalColumn: "supplytypeid");
                    table.ForeignKey(
                        name: "consumertariffcompsupplytype_tariffcategoryid_fkey",
                        column: x => x.tariffcategoryid,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                });

            migrationBuilder.CreateTable(
                name: "generatebillslabdetail",
                schema: "trans",
                columns: table => new
                {
                    slabdetailid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billdetailid = table.Column<long>(type: "bigint", nullable: true),
                    billhdrid = table.Column<long>(type: "bigint", nullable: true),
                    billno = table.Column<long>(type: "bigint", nullable: true),
                    minunit = table.Column<decimal>(type: "numeric", nullable: true),
                    maxunit = table.Column<decimal>(type: "numeric", nullable: true),
                    unitprice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    consumeunit = table.Column<decimal>(type: "numeric", nullable: true),
                    unitamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("generatebillslabdetail_pkey", x => x.slabdetailid);
                    table.ForeignKey(
                        name: "generatebillslabdetail_billdetailid_fkey",
                        column: x => x.billdetailid,
                        principalSchema: "trans",
                        principalTable: "generatebilldetail",
                        principalColumn: "billdetailid");
                    table.ForeignKey(
                        name: "generatebillslabdetail_billhdrid_fkey",
                        column: x => x.billhdrid,
                        principalSchema: "trans",
                        principalTable: "generatebillhdr",
                        principalColumn: "billhdrid");
                });

            migrationBuilder.CreateTable(
                name: "adminhierarchycontact",
                schema: "master",
                columns: table => new
                {
                    adminhierarchycontactid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    adminhierarchyid = table.Column<int>(type: "integer", nullable: false),
                    contactpersonname = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    contactpersondesignation = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    contactpersonemail = table.Column<string>(type: "text", nullable: true),
                    contactpersonphone = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("AdminhierarchyContact_pkey", x => x.adminhierarchycontactid);
                    table.ForeignKey(
                        name: "adminhierarchycontact_adminhyerarchy_fkey",
                        column: x => x.adminhierarchyid,
                        principalSchema: "master",
                        principalTable: "adminhierarchy",
                        principalColumn: "adminhierarchyid");
                });

            migrationBuilder.CreateTable(
                name: "billinggroupmapping",
                schema: "master",
                columns: table => new
                {
                    billinggroupmappingid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'', '1', '', '2147483647', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billinggroupid = table.Column<long>(type: "bigint", nullable: false),
                    adminhierarchyid = table.Column<int>(type: "integer", nullable: false),
                    parentadminhierarchyid = table.Column<int>(type: "integer", nullable: false),
                    supplytypeid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("billinggroupmapping_pkey", x => x.billinggroupmappingid);
                    table.ForeignKey(
                        name: "billinggroupmapping_adminhierarchyid_fkey",
                        column: x => x.adminhierarchyid,
                        principalSchema: "master",
                        principalTable: "adminhierarchy",
                        principalColumn: "adminhierarchyid");
                    table.ForeignKey(
                        name: "billinggroupmapping_billinggroupid_fkey",
                        column: x => x.billinggroupid,
                        principalSchema: "master",
                        principalTable: "billinggroup",
                        principalColumn: "billinggroupid");
                    table.ForeignKey(
                        name: "billinggroupmapping_parentadminhierarchyid_fkey",
                        column: x => x.parentadminhierarchyid,
                        principalSchema: "master",
                        principalTable: "adminhierarchy",
                        principalColumn: "adminhierarchyid");
                });

            migrationBuilder.CreateTable(
                name: "loginuser",
                schema: "security",
                columns: table => new
                {
                    userid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    username = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    password = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    companyid = table.Column<int>(type: "integer", nullable: true),
                    firstname = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    lastname = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    mobilephone = table.Column<long>(type: "bigint", nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    verificationcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    verificationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    verificationexpirydate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    issystemuser = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    isforcepasswordreset = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    issuperadmin = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    profileimage = table.Column<string>(type: "text", nullable: true),
                    adminhierarchyid = table.Column<int>(type: "integer", nullable: true),
                    refreshtoken = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    refreshtokenexpirytime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    languagecode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, defaultValue: "EN"),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("loginuser_pkey", x => x.userid);
                    table.ForeignKey(
                        name: "loginuser_adminhierarchyid_fkey",
                        column: x => x.adminhierarchyid,
                        principalSchema: "master",
                        principalTable: "adminhierarchy",
                        principalColumn: "adminhierarchyid");
                    table.ForeignKey(
                        name: "loginuser_companyid_fkey",
                        column: x => x.companyid,
                        principalSchema: "master",
                        principalTable: "company",
                        principalColumn: "companyid");
                });

            migrationBuilder.CreateTable(
                name: "newconsumer",
                schema: "master",
                columns: table => new
                {
                    consumerid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumeraltid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    consumerno = table.Column<string>(type: "text", nullable: false),
                    consumeraccountno = table.Column<string>(type: "text", nullable: false),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    adminhierarchyid = table.Column<int>(type: "integer", nullable: true),
                    consumersalutationid = table.Column<int>(type: "integer", nullable: true),
                    consumerfirstname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    consumermiddlename = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    consumerlastname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    consumerfullname = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    consumerguardianname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    consumeremail = table.Column<string>(type: "text", nullable: true),
                    consumermobile = table.Column<string>(type: "text", nullable: true),
                    consumerlandline = table.Column<string>(type: "text", nullable: true),
                    consumerlat = table.Column<string>(type: "text", nullable: true),
                    consumerlong = table.Column<string>(type: "text", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("newconsumer_pkey", x => x.consumerid);
                    table.ForeignKey(
                        name: "consumer_adminhierarchyid_fkey",
                        column: x => x.adminhierarchyid,
                        principalSchema: "master",
                        principalTable: "adminhierarchy",
                        principalColumn: "adminhierarchyid");
                    table.ForeignKey(
                        name: "consumer_serviceid_fkey",
                        column: x => x.serviceid,
                        principalSchema: "master",
                        principalTable: "service",
                        principalColumn: "serviceid");
                });

            migrationBuilder.CreateTable(
                name: "usermenu",
                schema: "security",
                columns: table => new
                {
                    usermenuid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    userid = table.Column<int>(type: "integer", nullable: false),
                    menuid = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("usermenuid_pkey", x => x.usermenuid);
                    table.ForeignKey(
                        name: "usermodule__module_fk",
                        column: x => x.menuid,
                        principalSchema: "security",
                        principalTable: "menu",
                        principalColumn: "menuid");
                    table.ForeignKey(
                        name: "usermodule__user_fk",
                        column: x => x.userid,
                        principalSchema: "security",
                        principalTable: "loginuser",
                        principalColumn: "userid");
                });

            migrationBuilder.CreateTable(
                name: "usermodule",
                schema: "security",
                columns: table => new
                {
                    usermoduleid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    userid = table.Column<int>(type: "integer", nullable: false),
                    moduleid = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("usermoduleid_pkey", x => x.usermoduleid);
                    table.ForeignKey(
                        name: "usermodule__module_fk",
                        column: x => x.moduleid,
                        principalSchema: "security",
                        principalTable: "module",
                        principalColumn: "moduleid");
                    table.ForeignKey(
                        name: "usermodule__user_fk",
                        column: x => x.userid,
                        principalSchema: "security",
                        principalTable: "loginuser",
                        principalColumn: "userid");
                });

            migrationBuilder.CreateTable(
                name: "userrole",
                schema: "security",
                columns: table => new
                {
                    userroleid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    roleid = table.Column<int>(type: "integer", nullable: false),
                    userid = table.Column<int>(type: "integer", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("userrole_pkey", x => x.userroleid);
                    table.ForeignKey(
                        name: "userrole__role_fk",
                        column: x => x.roleid,
                        principalSchema: "security",
                        principalTable: "role",
                        principalColumn: "roleid");
                    table.ForeignKey(
                        name: "userrole__user_fk",
                        column: x => x.userid,
                        principalSchema: "security",
                        principalTable: "loginuser",
                        principalColumn: "userid");
                });

            migrationBuilder.CreateTable(
                name: "newconsumerkycdetails",
                schema: "master",
                columns: table => new
                {
                    consumerkycdetailsid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    consumerid = table.Column<long>(type: "bigint", nullable: true),
                    consumersiteaddress1 = table.Column<string>(type: "text", nullable: true),
                    consumersiteaddress2 = table.Column<string>(type: "text", nullable: true),
                    consumersiteaddress3 = table.Column<string>(type: "text", nullable: true),
                    consumersitestatealtid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumersitedistrictaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumersitepanchayataltid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumersitetownaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumersitepincode = table.Column<int>(type: "integer", nullable: true),
                    consumerbilladdress1 = table.Column<string>(type: "text", nullable: true),
                    consumerbilladdress2 = table.Column<string>(type: "text", nullable: true),
                    consumerbilladdress3 = table.Column<string>(type: "text", nullable: true),
                    consumerbillstatealtid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumerbilldistrictaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumerbillpanchayataltid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumerbilltownaltid = table.Column<Guid>(type: "uuid", nullable: false),
                    consumerbillpincode = table.Column<int>(type: "integer", nullable: true),
                    consumerpan = table.Column<string>(type: "text", nullable: true),
                    consumeroccupation = table.Column<string>(type: "text", nullable: true),
                    consumerdateofbirth = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    consumerlocationtypealtid = table.Column<Guid>(type: "uuid", nullable: false),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consumerkycdetails_pkey", x => x.consumerkycdetailsid);
                    table.ForeignKey(
                        name: "consumerkycdetails_consumerid_fkey",
                        column: x => x.consumerid,
                        principalSchema: "master",
                        principalTable: "newconsumer",
                        principalColumn: "consumerid");
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "billvalidationtype",
                columns: new[] { "id", "createdon", "createdby", "isactive", "longdescription", "shortcode", "shortdescription", "updatedon", "updatedby" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, "Capping", "Capping", "Capping", null, null },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, "Low Bill Value", "LowBill", "Low Bill Value", null, null },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, "High Bill Value", "HighBill", "High Bill Value", null, null },
                    { 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, "House Lock", "HouseLock", "House Lock", null, null }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "currency",
                columns: new[] { "currencyid", "createdon", "createdby", "currencycode", "currencycountry", "currencydescription", "currencysymbol", "subcurrencyunit", "SubCurrencyValue", "updateddate", "updatedby" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "INR", "IND", "Rupees", "₹", "Paisa", 100, null, null },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Manat", "AZN", "Manat", "₼", "gapiks.", 100, null, null }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "language",
                columns: new[] { "id", "createdon", "createdby", "isactive", "languagecode", "languagename", "updateddate", "updatedby" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, "EN", "English", null, null },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, "AZ", "Azari", null, null },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, "RU", "Russian", null, null },
                    { 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, "FR", "French", null, null }
                });

            migrationBuilder.InsertData(
                schema: "security",
                table: "loginuser",
                columns: new[] { "userid", "adminhierarchyid", "companyid", "createdon", "createdby", "email", "firstname", "isactive", "issuperadmin", "issystemuser", "lastname", "mobilephone", "password", "profileimage", "refreshtoken", "refreshtokenexpirytime", "updatedon", "updatedby", "username", "verificationcode", "verificationdate", "verificationexpirydate" },
                values: new object[] { 1, null, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "admin@testmail.com", "Super Admin", true, true, true, ".", 1234567890L, "L/1OEhT+kgyqWGYkcZrqTogygwSQh9ChIy1TmTkNZAQ=", null, null, null, null, null, "superadmin", null, null, null });

            migrationBuilder.InsertData(
                schema: "security",
                table: "loginuser",
                columns: new[] { "userid", "adminhierarchyid", "companyid", "createdon", "createdby", "email", "firstname", "isactive", "issystemuser", "lastname", "mobilephone", "password", "profileimage", "refreshtoken", "refreshtokenexpirytime", "updatedon", "updatedby", "username", "verificationcode", "verificationdate", "verificationexpirydate" },
                values: new object[] { 2, null, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "admin@testmail.com", "Admin", true, true, ".", 1234567890L, "L/1OEhT+kgyqWGYkcZrqTogygwSQh9ChIy1TmTkNZAQ=", null, null, null, null, null, "admin", null, null, null });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[,]
                {
                    { 101, null, "Flate Rate", "RATE_SLAB_TYPE", null, null, "FL", 1, "FL", null, null },
                    { 102, null, "Variable Rate", "RATE_SLAB_TYPE", null, null, "VR", 2, "VR", null, null },
                    { 103, null, "Fixed Rate", "RATE_SLAB_TYPE", null, null, "FX", 3, "FX", null, null },
                    { 104, null, "Additional Fixed Rate", "RATE_SLAB_TYPE", null, null, "FA", 4, "FA", null, null },
                    { 105, null, "Rebate Rate", "RATE_SLAB_TYPE", null, null, "RR", 5, "RR", null, null },
                    { 106, null, "Percentage", "RATE_SLAB_TYPE", null, null, "PX", 6, "PX", null, null },
                    { 107, null, "Maximum Demand", "RATE_SLAB_TYPE", null, null, "MD", 7, "MD", null, null },
                    { 201, null, "January", "MONTH_TYPE", null, null, "JAN", 1, "01", null, null },
                    { 202, null, "February", "MONTH_TYPE", null, null, "FEB", 2, "02", null, null },
                    { 203, null, "March", "MONTH_TYPE", null, null, "MAR", 3, "03", null, null },
                    { 204, null, "April", "MONTH_TYPE", null, null, "APR", 4, "04", null, null },
                    { 205, null, "May", "MONTH_TYPE", null, null, "MAY", 5, "05", null, null },
                    { 206, null, "June", "MONTH_TYPE", null, null, "JUN", 6, "06", null, null },
                    { 207, null, "July", "MONTH_TYPE", null, null, "JUL", 7, "07", null, null },
                    { 208, null, "August", "MONTH_TYPE", null, null, "AUG", 8, "08", null, null },
                    { 209, null, "September", "MONTH_TYPE", null, null, "SEP", 9, "09", null, null },
                    { 210, null, "October", "MONTH_TYPE", null, null, "OCT", 10, "10", null, null },
                    { 211, null, "November", "MONTH_TYPE", null, null, "NOV", 11, "11", null, null },
                    { 212, null, "December", "MONTH_TYPE", null, null, "DEC", 12, "12", null, null },
                    { 221, null, "Incorrect customer details", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Incorrect customer", 1, "INCORRECTCUST", null, null },
                    { 222, null, "Incorrect bill date", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Incorrect bill date", 2, "INCORRECTBILLDATE", null, null },
                    { 223, null, "Incorrect billing period", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Incorrect billing period", 3, "INCORRECTBILLPERIOD", null, null },
                    { 224, null, "Incorrect tax calculations", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Incorrect tax calculations", 4, "INCORRECTTAX", null, null },
                    { 225, null, "Incorrect Calculation", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Incorrect Calculation", 5, "INCORRECTBILLCAL", null, null },
                    { 226, null, "Wrong currency used in the bill", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Wrong currency", 6, "WRONGCURRENCY", null, null },
                    { 227, null, "Duplicate bill", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Duplicate bill", 7, "DUPBILL", null, null },
                    { 228, null, "Customer requested bill cancellation", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Customer requested", 8, "CUSTREQUEST", null, null },
                    { 229, null, "Incorrect consumption details", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Incorrect consumption", 9, "INCORRECTCONSUMPTION", null, null },
                    { 230, null, "Incorrect payment method details", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Incorrect payment method", 10, "INCORRECTPAYMENTMETHOD", null, null },
                    { 231, null, "System error during bill generation", "BILL_CANCELLATION_REASONS_TYPE", null, null, "System error billing", 11, "SYSTEMERROR", null, null },
                    { 232, null, "Fraudulent or unauthorized transaction detected", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Fraudulent or unauthorized transaction", 12, "FRAUDTRANSACTION", null, null },
                    { 233, null, "Bill generated for inactive account", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Bill generated inactive account", 13, "BILLGENERATEINAVTIVEACCOUNT", null, null },
                    { 234, null, "Manual cancellation requested", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Manual cancellation", 14, "MANUALCANCEL", null, null },
                    { 235, null, "Error in the previous bill", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Error previous bill", 15, "ERRORLASTBILL", null, null },
                    { 236, null, "Meter Faulty", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Meter Faulty", 16, "METERFAULTY", null, null },
                    { 237, null, "Calculation errors in billing software", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Calculation errors billing software", 17, "ERRORBILLSOFTWARE", null, null },
                    { 238, null, "Others", "BILL_CANCELLATION_REASONS_TYPE", null, null, "Others", 18, "OTHERS", null, null },
                    { 251, null, "Payment received for the wrong bill", "PAYMENT_CANCELLATION_REASONS_TYPE", null, null, "Payment received wrong bill", 1, "PAYMENTWRONGBILL", null, null },
                    { 252, null, "Payment reversed to source", "PAYMENT_CANCELLATION_REASONS_TYPE", null, null, "Payment reversed to source", 2, "PAYMENTREVERSESOURCE", null, null },
                    { 253, null, "Others", "PAYMENT_CANCELLATION_REASONS_TYPE", null, null, "Others", 3, "OTHERS", null, null },
                    { 301, null, "CASH", "PAYMENT_TYPE", null, null, "CASH", 1, "CASH", null, null },
                    { 302, null, "CHEQUE", "PAYMENT_TYPE", null, null, "CHEQUE", 2, "CHEQUE", null, null },
                    { 303, null, "CREDIT/ DEBIT CARD", "PAYMENT_TYPE", null, null, "CREDIT/ DEBIT CARD", 3, "CREDIT / DEBIT CARD", null, null },
                    { 304, null, "WALLET", "PAYMENT_TYPE", null, null, "WALLET", 4, "WALLET", null, null },
                    { 305, null, "UPI", "PAYMENT_TYPE", null, null, "UPI", 5, "UPI", null, null }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "isdelete", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[] { 306, null, true, "NET BANKING", "PAYMENT_TYPE", null, null, "NET BANKING", 6, "NETBANKING", null, null });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[] { 320, null, "OK", "METER_READING_STATUS_TYPE", null, null, "OK", 1, "OK", null, null });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "isdelete", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[] { 321, null, true, "Round Complete", "METER_READING_STATUS_TYPE", null, 320, "Round Complete", 2, "RC", null, null });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[] { 322, null, "House Lock", "METER_READING_STATUS_TYPE", null, null, "House Lock", 3, "HLK", null, null });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "isdelete", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[] { 323, null, true, "Reading Not Taken", "METER_READING_STATUS_TYPE", null, 322, "Reading Not Taken", 4, "RNT", null, null });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[] { 324, null, "Defective", "METER_READING_STATUS_TYPE", null, null, "Defective", 5, "Defective", null, null });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "isdelete", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[,]
                {
                    { 325, null, true, "Meter Not Available", "METER_READING_STATUS_TYPE", null, 324, "Meter Not Available", 6, "MNA", null, null },
                    { 326, null, true, "Meter Inaccessible", "METER_READING_STATUS_TYPE", null, 322, "Meter Inaccessible", 7, "MTRINACCESS", null, null },
                    { 327, null, true, "Ok Meter", "METER_READING_STATUS_TYPE", null, 320, "Ok Meter", 8, "OKMTR", null, null },
                    { 328, null, true, "House Lock", "METER_READING_STATUS_TYPE", null, 322, "House Lock", 9, "HLK2", null, null },
                    { 329, null, true, "Defective Meter", "METER_READING_STATUS_TYPE", null, 324, "Defective Meter", 10, "DEFMTR", null, null }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "lookups",
                columns: new[] { "id", "createdby", "longdescription", "lookupcategory", "lookupvalue", "parentid", "shortdescription", "sortorder", "syscode", "updateddate", "updatedby" },
                values: new object[,]
                {
                    { 341, null, "DLMS", "METER_PROTOCOL", null, null, "DLMS", 1, "DLMS", null, null },
                    { 342, null, "Non-DLMS", "METER_PROTOCOL", null, null, "Non-DLMS", 2, "NONDLMS", null, null },
                    { 345, null, "WC", "METER_TYPE", null, null, "WC", 1, "WC", null, null },
                    { 346, null, "HT", "METER_TYPE", null, null, "HT", 2, "HT", null, null },
                    { 347, null, "LTCT", "METER_TYPE", null, null, "LTCT", 1, "LTCT", null, null },
                    { 351, null, "Single Phase", "METER_PHASE_TYPE", null, null, "Single Phase", 1, "SP", null, null },
                    { 352, null, "Three Phase", "METER_PHASE_TYPE", null, null, "Three Phase", 2, "TP", null, null },
                    { 355, null, "Valid", "METER_VALIDATION_TYPE", null, null, "Valid", 1, "VALID", null, null },
                    { 356, null, "Warning", "METER_VALIDATION_TYPE", null, null, "Warning", 2, "WARNING", null, null },
                    { 357, null, "Avarage", "METER_VALIDATION_TYPE", null, null, "Avarage", 3, "AVG", null, null },
                    { 358, null, "Pending", "METER_VALIDATION_TYPE", null, null, "Pending", 3, "PENDING", null, null },
                    { 401, null, "Equal to", "CONDITION_TYPE", null, null, "Equal to", 1, "EQ", null, null },
                    { 402, null, "Greater than", "CONDITION_TYPE", null, null, "Greater than", 2, "GT", null, null },
                    { 403, null, "Less than", "CONDITION_TYPE", null, null, "Less than", 3, "LT", null, null },
                    { 404, null, "Greater than Equal to", "CONDITION_TYPE", null, null, "Greater than Equal to", 4, "GE", null, null },
                    { 405, null, "Less than Equal to", "CONDITION_TYPE", null, null, "Less than Equal to", 5, "LE", null, null },
                    { 406, null, "Not Equal to", "CONDITION_TYPE", null, null, "Not Equal to", 6, "NE", null, null },
                    { 425, null, "Week End Holiday", "HOLIDAY_TYPE", null, null, "Week End Holiday", 1, "WE", null, null },
                    { 426, null, "Festive Holiday", "HOLIDAY_TYPE", null, null, "Festive Holiday", 2, "FH", null, null },
                    { 427, null, "National Holiday", "HOLIDAY_TYPE", null, null, "National Holiday", 3, "NH", null, null },
                    { 434, null, "amp", "UNIT_TYPE", null, null, "amp", 1, "amp", null, null },
                    { 435, null, "kWh", "UNIT_TYPE", null, null, "kWh", 2, "kWh", null, null },
                    { 436, null, "kVA", "UNIT_TYPE", null, null, "kVA", 3, "kVA", null, null },
                    { 437, null, "HP", "UNIT_TYPE", null, null, "HP", 4, "HP", null, null },
                    { 438, null, "SCM", "UNIT_TYPE", null, null, "SCM", 5, "SCM", null, null },
                    { 439, null, "CDM", "UNIT_TYPE", null, null, "CDM", 6, "CDM", null, null },
                    { 440, null, "BAR", "UNIT_TYPE", null, null, "BAR", 7, "BAR", null, null },
                    { 445, null, "Pre Paid", "METER_BILL_TYPE", null, null, "Pre Paid", 1, "PREPAID", null, null },
                    { 446, null, "Post Paid", "METER_BILL_TYPE", null, null, "Post Paid", 2, "POSTPAID", null, null },
                    { 448, null, "INSTALLED", "METER_STATUS", null, null, "INSTALLED", 1, "INSTALLED", null, null },
                    { 449, null, "NOT INSTALLED", "METER_STATUS", null, null, "NOT INSTALLED", 2, "NOTINSTALLED", null, null },
                    { 451, null, "TOD1", "COMPONENT_TYPE", null, null, "TOD1", 1, "TOD1", null, null },
                    { 452, null, "TOD2", "COMPONENT_TYPE", null, null, "TOD2", 2, "TOD2", null, null },
                    { 453, null, "TOD3", "COMPONENT_TYPE", null, null, "TOD3", 3, "TOD3", null, null },
                    { 454, null, "TOD4", "COMPONENT_TYPE", null, null, "TOD4", 4, "TOD4", null, null },
                    { 455, null, "TOD5", "COMPONENT_TYPE", null, null, "TOD5", 5, "TOD5", null, null },
                    { 456, null, "TOD6", "COMPONENT_TYPE", null, null, "TOD6", 6, "TOD6", null, null },
                    { 457, null, "TOD7", "COMPONENT_TYPE", null, null, "TOD7", 7, "TOD7", null, null },
                    { 458, null, "TOD8", "COMPONENT_TYPE", null, null, "TOD8", 8, "TOD8", null, null },
                    { 461, null, "Textbox", "INPUT_CONTROL_TYPE", null, null, "Textbox", 8, "Textbox", null, null },
                    { 462, null, "Dropdown", "INPUT_CONTROL_TYPE", null, null, "Dropdown", 8, "Dropdown", null, null },
                    { 463, null, "Checkbox", "INPUT_CONTROL_TYPE", null, null, "Checkbox", 8, "Checkbox", null, null },
                    { 464, null, "RadioButton", "INPUT_CONTROL_TYPE", null, null, "RadioButton", 8, "RadioButton", null, null },
                    { 465, null, "DatePicker", "INPUT_CONTROL_TYPE", null, null, "DatePicker", 8, "DatePicker", null, null },
                    { 466, null, "TimePicker", "INPUT_CONTROL_TYPE", null, null, "TimePicker", 8, "TimePicker", null, null },
                    { 481, null, "Int", "INPUT_CONTROL_DATATYPE", null, null, "Int", 8, "Int", null, null },
                    { 482, null, "Long", "INPUT_CONTROL_DATATYPE", null, null, "Long", 8, "Long", null, null },
                    { 483, null, "Decimal", "INPUT_CONTROL_DATATYPE", null, null, "Decimal", 8, "Decimal", null, null },
                    { 484, null, "String", "INPUT_CONTROL_DATATYPE", null, null, "String", 8, "String", null, null },
                    { 485, null, "Date", "INPUT_CONTROL_DATATYPE", null, null, "Date", 8, "Date", null, null },
                    { 486, null, "Boolean", "INPUT_CONTROL_DATATYPE", null, null, "Boolean", 8, "Boolean", null, null },
                    { 501, null, "Head Office", "HIERARCHY_TYPE", null, null, "Head Office", 1, "HO", null, null },
                    { 502, null, "Region", "HIERARCHY_TYPE", null, null, "Region", 2, "REG", null, null },
                    { 503, null, "Division", "HIERARCHY_TYPE", null, null, "Division", 3, "DIV", null, null },
                    { 504, null, "Sub-Division", "HIERARCHY_TYPE", null, null, "Sub-Division", 4, "SUBDIV", null, null },
                    { 505, null, "Local Office", "HIERARCHY_TYPE", null, null, "Local Office", 5, "LO", null, null },
                    { 506, null, "Junior Office", "HIERARCHY_TYPE", null, null, "Junior Office", 6, "JO", null, null },
                    { 507, null, "Sub Junior Office", "HIERARCHY_TYPE", null, null, "Sub Junior Office", 7, "SJO", null, null },
                    { 508, null, "Zone", "HIERARCHY_TYPE", null, null, "Zone", 8, "ZONE", null, null },
                    { 509, null, "Circle", "HIERARCHY_TYPE", null, null, "Circle", 9, "CIRCLE", null, null },
                    { 510, null, "Section", "HIERARCHY_TYPE", null, null, "Section", 10, "SECTION", null, null },
                    { 521, null, "GPRS", "COMMUNICATION_TYPE", null, null, "GPRS", 1, "GPRS", null, null },
                    { 522, null, "RF", "COMMUNICATION_TYPE", null, null, "RF", 2, "RF", null, null },
                    { 523, null, "Nb-IoT", "COMMUNICATION_TYPE", null, null, "Nb-IoT", 3, "NbIoT", null, null },
                    { 524, null, "LoRA", "COMMUNICATION_TYPE", null, null, "LoRA", 4, "LoRA", null, null },
                    { 525, null, "Manual", "COMMUNICATION_TYPE", null, null, "Manual", 5, "Manual", null, null },
                    { 526, null, "AMR", "COMMUNICATION_TYPE", null, null, "AMR", 6, "AMR", null, null },
                    { 600, null, "HP", "CONNECTION_TYPE_GAS", null, null, "HP", 1, "HP", null, null },
                    { 601, null, "LP", "CONNECTION_TYPE_GAS", null, null, "LP", 2, "LP", null, null },
                    { 610, null, "Domestic", "CATEGORY_TYPE_GAS", null, null, "Domestic", 1, "DOM", null, null },
                    { 611, null, "Commecial", "CATEGORY_TYPE_GAS", null, null, "Commecial", 2, "COM", null, null },
                    { 612, null, "Industrial", "CATEGORY_TYPE_GAS", null, null, "Industrial", 3, "IND", null, null },
                    { 613, null, "Govt", "CATEGORY_TYPE_GAS", null, null, "Govt", 4, "GOV", null, null },
                    { 614, null, "Pulic Services", "CATEGORY_TYPE_GAS", null, null, "Pulic Services", 5, "PUS", null, null },
                    { 620, null, "High", "CONSUMER_TYPE_GAS", null, null, "High", 1, "High", null, null },
                    { 621, null, "Medium", "CONSUMER_TYPE_GAS", null, null, "Medium", 2, "Medium", null, null },
                    { 622, null, "Low", "CONSUMER_TYPE_GAS", null, null, "Low", 3, "Low", null, null },
                    { 630, null, "CD", "CONNECTIONSTATUS_TYPE_GAS", null, null, "CD", 1, "CD", null, null },
                    { 631, null, "TD", "CONNECTIONSTATUS_TYPE_GAS", null, null, "TD", 2, "TD", null, null },
                    { 632, null, "PD", "CONNECTIONSTATUS_TYPE_GAS", null, null, "PD", 3, "PD", null, null },
                    { 640, null, "Inside", "METERLOCATION_TYPE_GAS", null, null, "Inside", 1, "IN", null, null },
                    { 641, null, "Outside", "METERLOCATION_TYPE_GAS", null, null, "Outside", 2, "OUT", null, null },
                    { 651, null, "Daily", "PERIOD_TYPE", null, null, "Daily", 1, "DAILY", null, null },
                    { 652, null, "Weekly", "PERIOD_TYPE", null, null, "Weekly", 2, "WEEKLY", null, null },
                    { 653, null, "Bi-Monthly", "PERIOD_TYPE", null, null, "Bi-Monthly", 3, "BIMONTHLY", null, null },
                    { 654, null, "Monthly", "PERIOD_TYPE", null, null, "Monthly", 4, "MONTHLY", null, null },
                    { 655, null, "Quarterly", "PERIOD_TYPE", null, null, "Quarterly", 5, "QUARTERLY", null, null },
                    { 656, null, "Half-Yearly", "PERIOD_TYPE", null, null, "Half-Yearly", 6, "HALFYEARLY", null, null },
                    { 657, null, "Yearly", "PERIOD_TYPE", null, null, "Yearly", 7, "YEARLY", null, null },
                    { 681, null, "Urban", "AREA_TYPE", null, null, "Urban", 1, "Urban", null, null },
                    { 682, null, "Rural", "AREA_TYPE", null, null, "Rural", 2, "Rural", null, null },
                    { 701, null, "Rebate", "REBATE_TYPE", null, null, "Rebate", 1, "Rebate", null, null },
                    { 702, null, "Discount", "REBATE_TYPE", null, null, "Discount", 2, "Discount", null, null },
                    { 721, null, "Tarif Component", "REBATE_BASED_TYPE", null, null, "Tarif Component", 1, "Tarif", null, null },
                    { 722, null, "Consumer Wise", "REBATE_BASED_TYPE", null, null, "Consumer Wise", 2, "ConsumerWise", null, null },
                    { 723, null, "Billing Amount", "REBATE_BASED_TYPE", null, null, "Billing Amount", 3, "BillAmount", null, null },
                    { 724, null, "Consumption", "REBATE_BASED_TYPE", null, null, "Consumption", 4, "Consumption", null, null },
                    { 741, null, "Amount", "REBATE_VALUE_TYPE", null, null, "Amount", 1, "Amount", null, null },
                    { 742, null, "Slab", "REBATE_VALUE_TYPE", null, null, "Slab", 2, "Slab", null, null },
                    { 743, null, "Months", "REBATE_VALUE_TYPE", null, null, "Months", 3, "Months", null, null },
                    { 761, null, "Fixed Amount", "REBATE_CALCULATION_TYPE", null, null, "Fixed Amount", 1, "FIXAMT", null, null },
                    { 762, null, "Percentage", "REBATE_CALCULATION_TYPE", null, null, "Percentage", 2, "PERC", null, null }
                });

            migrationBuilder.InsertData(
                schema: "security",
                table: "module",
                columns: new[] { "moduleid", "createdon", "createdby", "iconname", "isactive", "modulecode", "moduledesc", "modulename", "moduleroute", "orderno", "parentid", "updatedon", "updatedby" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-gear", true, "Configuration", "Revenue Management system options define key processing, configuration, integration and accounting options at the application level, including currency conversion rate types, source document and transaction source extraction start dates, and revenue accounting and thresholds.", "Configuration", "configuration-dashboard", 1, null, null, null },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-invoice-dollar", true, "MBC", "Utility Billing & Customer Service is designed to assist utilities to manage their revenue, customer satisfaction and business operations in an efficient manner. This is commonly used in industries such as electricity, water and gas supply, where the usage is metered.", "MBC", "mbc-dashboard", 2, null, null, null },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-user-plus", true, "NCMS", "NCMS is a tool that helps businesses manage and analyze customer interactions and data. It can help businesses improve customer relationships and customer lifetime value (CLV). NCMS System integrates practices and technologies to analyze interactions across the customer lifecycle. The aim of NCMS is to enhance business relationships and increase efficiency, all while driving growth.", "NCMS", "ncms-dashboard", 2, null, null, null },
                    { 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-comments", true, "Complaint_Management", "Complaint management is the process of handling, managing, responding to, and reporting customer grievances. This process requires a streamlined approach and constant monitoring to ensure faster resolutions.", "Complaint Management", "complaint-management-dashboard", 2, null, null, null },
                    { 51, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-power-off", true, "Exit_Module", "", "Exit Module", "exit-module", 1, 1, null, null },
                    { 52, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-user-cog", true, "Master_Data", "", "Master Data", "", 1, 2, null, null },
                    { 53, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-sliders", true, "Master_Config", "", "Master Config", "", 2, 2, null, null },
                    { 54, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-gauge-simple-high", true, "Meter_Reading", "", "Meter Reading", "", 3, 2, null, null },
                    { 55, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-money-check-dollar", true, "Payment", "", "Payment", "", 4, 2, null, null },
                    { 56, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-power-off", true, "Exit_Module", "", "Exit Module", "exit-module", 10, 2, null, null },
                    { 57, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-power-off", true, "Billing", "", "Billing", "exit-module", 5, 2, null, null },
                    { 71, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-user-cog", true, "New_Connection_Application", "", "New Connection Application", "new-connection-application", 1, 3, null, null },
                    { 72, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-clipboard-list", true, "New_Consumer_Connection", "", "New Consumer Connection", "new-consumer-connection", 2, 3, null, null },
                    { 73, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-power-off", true, "Exit_Module", "", "Exit Module", "exit-module", 3, 3, null, null },
                    { 91, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-user-cog", true, "Complain_Registration", "", "Complain Registration", "complain-registration", 1, 4, null, null },
                    { 92, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-clipboard-list", true, "Complain_Status", "", "Complain Status", "complain-status", 2, 4, null, null },
                    { 93, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-power-off", true, "Exit_Module", "", "Exit Module", "exit-module", 3, 4, null, null }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "processtype",
                columns: new[] { "id", "apiname", "apiparameters", "apitype", "createdon", "createdby", "processdescription", "updateddate", "updatedby" },
                values: new object[,]
                {
                    { 1, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Meter Data Reader", null, null },
                    { 2, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Meter Data Validation", null, null },
                    { 3, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Monthly Bill Generation", null, null },
                    { 4, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Bill Generation Verification", null, null },
                    { 5, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Bill Print", null, null },
                    { 6, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Bill Distribution to Customer", null, null },
                    { 7, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Bill Notification", null, null },
                    { 8, "", "", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Payment Reconcilation", null, null }
                });

            migrationBuilder.InsertData(
                schema: "security",
                table: "role",
                columns: new[] { "roleid", "code", "createdon", "createdby", "description", "isactive", "roletype", "updatedon", "updatedby" },
                values: new object[,]
                {
                    { 1, "SuperAdmin", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Super Admin", true, 1, null, null },
                    { 2, "Admin", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Admin", true, 2, null, null },
                    { 3, "CashCollector", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Cash Collector", true, 3, null, null },
                    { 4, "MeterReader", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Meter Reader", true, 4, null, null },
                    { 5, "BillGenerator", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Bill Generator", true, 5, null, null },
                    { 6, "PaymentReceiver", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Payment Receiver", true, 6, null, null },
                    { 7, "BillProcessor", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Bill Processor", true, 7, null, null }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "supplytype",
                columns: new[] { "supplytypeid", "createdon", "createdby", "isactive", "serviceid", "supplytypealtid", "supplytypelongdesc", "supplytypeshortdesc", "supplytypesyscode", "updateddate", "updatedby" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, null, new Guid("28bee5c7-fbd3-409d-bb94-bca767a4b54a"), "LT Consumer", "LT", "LT", null, null },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, null, new Guid("8cf02448-943c-4b36-bdd0-91908652b2b1"), "HT Consumer", "HT", "HT", null, null }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "utility",
                columns: new[] { "utilityid", "createdon", "createdby", "isactive", "updateddate", "updatedby", "utilityaltid", "utilitylongdesc", "utilityshortdesc", "utilitysyscode" },
                values: new object[] { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, null, null, new Guid("28bee5c7-fbd3-409d-bb94-bca767a4b56a"), "Gas", "Gas", "Gas" });

            migrationBuilder.InsertData(
                schema: "master",
                table: "billvalidationtypedetail",
                columns: new[] { "id", "billvalidationtypeid", "captiondescription", "controltype", "createdon", "createdby", "datasource", "datatype", "isactive", "isrequired", "sequenceno", "shortcode", "updatedon", "updatedby" },
                values: new object[,]
                {
                    { 1, 1, "Min", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, true, true, 1, "Capping", null, null },
                    { 2, 1, "Max", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, true, true, 2, "Capping", null, null },
                    { 3, 2, "Months", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, true, true, 1, "LowBill", null, null },
                    { 4, 2, "Division Comp", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, true, true, 2, "LowBill", null, null },
                    { 5, 3, "Months", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, true, true, 1, "HighBill", null, null },
                    { 6, 3, "Division Comp", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, true, true, 2, "HighBill", null, null },
                    { 7, 4, "Months", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, true, true, 1, "HouseLock", null, null }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "company",
                columns: new[] { "companyid", "companyaddress1", "companyaddress2", "companyaltid", "companycity", "companycontactperson", "companydistrictid", "companyemail", "companyname", "companyphoneno", "companypincode", "companystateid", "companysyscode", "companytan", "companywebsite", "createdon", "createdby", "isactive", "minpaymentamount", "updatedon", "updatedby" },
                values: new object[] { 1, "Baku", null, new Guid("28bee5c7-fbd3-409d-bb94-bca767a4b55a"), "Baku", null, null, null, "Azeri", null, null, null, "Azeri", null, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, null, null, null });

            migrationBuilder.InsertData(
                schema: "security",
                table: "menu",
                columns: new[] { "menuid", "createdon", "createdby", "iconname", "isactive", "menucode", "menuname", "menuroute", "moduleid", "orderno", "parentmenuid", "updatedon", "updatedby" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Tariff_Creation", "Tariff Creation", "tariff-creation", 52, 1, null, null, null },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Component_Creation", "Component Creation", "component-creation", 52, 2, null, null, null },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Rate_Slab_Creation", "Rate Slab Creation", "rate-slab-creation", 52, 3, null, null, null },
                    { 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Consumer_Entry", "Consumer Entry", "consumer-creation", 52, 4, null, null, null },
                    { 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Meter_Entry", "Meter Entry", "meter-creation", 52, 5, null, null, null },
                    { 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Consumer_List", "Consumer_List", "consumer-list", 52, 6, null, null, null },
                    { 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Meter_List", "Meter List", "meter-list", 52, 7, null, null, null },
                    { 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Admin_Hierarchy", "Admin Hierarchy", "admin-hierarchy-creation", 52, 8, null, null, null },
                    { 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Network_Hierarchy", "Network_Hierarchy", "network-hierarchy-creation", 52, 9, null, null, null },
                    { 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Holiday_Creation", "Holiday Creation", "holiday-creation", 52, 10, null, null, null },
                    { 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Ledger", "Ledger", "ledger-master", 52, 11, null, null, null },
                    { 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa -file-alt", true, "Processing_Cycle", "Processing Cycle", "bill-group-creation", 52, 12, null, null, null },
                    { 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Billing_Cycle", "Billing Cycle", "billing-cycle", 52, 13, null, null, null },
                    { 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Rebate_Entry", "Rebate Entry", "rebate-entry", 52, 14, null, null, null },
                    { 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Supply_Type", "Supply Type", "supply-type", 52, 15, null, null, null },
                    { 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Tariff_Configuration", "Tariff Configuration", "tariff-configuration", 52, 1, null, null, null },
                    { 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Office_Configuration", "Office Configuration", "office-configuration", 53, 2, null, null, null },
                    { 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Network_Configuration", "Network Configuration", "network-configuration", 53, 3, null, null, null },
                    { 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "fa-file-alt", true, "Processing_Cycle_Mapping", "Processing Cycle Mapping", "bill-group-mapping", 53, 4, null, null, null },
                    { 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, "fa-file-alt", true, "MBC_Calendar", "MBC Calendar", "mbc-calendar", 53, 5, null, null, null },
                    { 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Process_Configuration", "Process Configuration", "process-configuration", 53, 1, 35, null, null },
                    { 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Process_Master_Activation", "Process Master Activation", "process-admin", 53, 2, 35, null, null },
                    { 38, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Task_Calendar", "Task_Calendar", "task-calendar", 53, 1, 35, null, null },
                    { 51, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Manual_Meter_Reading_Entry", "Manual Meter Reading Entry", "manual-meter-reading-entry", 54, 1, null, null, null },
                    { 52, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Meter_Reading_Validation", "Meter Reading Validation", "meter-reading-validation", 54, 2, null, null, null },
                    { 53, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "MDM_Data", "MDM Data", "mdm-data", 54, 3, null, null, null },
                    { 71, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Payment_Collection", "Payment Collection", "", 55, 1, null, null, null },
                    { 72, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Cash_Desk", "Cash Desk", "cash-desk", 55, 1, 71, null, null },
                    { 73, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Money_Receipt_Print", "Money Receipt Print", "money-receipt-print", 55, 2, 71, null, null },
                    { 81, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Payment_Processing", "Payment Processing", "", 55, 2, null, null, null },
                    { 82, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Manual_Reconciliation", "Manual Reconciliation", "manual-reconciliation", 55, 1, 81, null, null },
                    { 83, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Bank_Reconciliation", "Bank Reconciliation", "bank-reconciliation", 55, 2, 81, null, null },
                    { 84, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Reports", "Reports", "payment-reports", 55, 3, 81, null, null },
                    { 91, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Manual_Bill_Generation", "Manual Bill Generation", "manual-bill-generation", 57, 1, null, null, null },
                    { 92, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Bill_Processing_Status", "Bill Processing Status", "bill-processing-status", 57, 2, null, null, null },
                    { 93, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Bill_Validation", "Bill Validation", "bill-validation", 57, 3, null, null, null },
                    { 94, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Bill_Print", "Bill Print", "bill-print", 57, 4, null, null, null },
                    { 95, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Bill_Print_Status", "Bill Print Status", "bill-print-status", 57, 5, null, null, null },
                    { 96, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Bill_Print_Schedular", "Bill Print Schedular", "bill-print-schedular", 57, 6, null, null, null },
                    { 97, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Bill_Processing_Schedular", "Bill Processing Schedular", "bill-processing-schedular", 57, 7, null, null, null },
                    { 98, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Tariff_Creation", "Tariff", "tariff", 57, 1, null, null, null },
                    { 99, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Tariff_Creation", "Tariff", "tariff", 57, 1, null, null, null },
                    { 100, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Tariff_Creation", "Tariff", "tariff", 57, 1, null, null, null },
                    { 101, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Tariff_Creation", "Tariff", "tariff", 57, 1, null, null, null },
                    { 102, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "fa-file-alt", true, "Tariff_Creation", "Tariff", "tariff", 57, 1, null, null, null }
                });

            migrationBuilder.InsertData(
                schema: "security",
                table: "userrole",
                columns: new[] { "userroleid", "createdon", "createdby", "roleid", "updatedon", "updatedby", "userid" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, 1, null, null, 1 },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, 2, null, null, 2 }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "service",
                columns: new[] { "serviceid", "companyid", "createdon", "createdby", "isactive", "servicealtid", "servicecontactperson", "servicecontactpersonemail", "servicecontactpersonphoneno", "serviceinstallationdate", "servicelongdesc", "serviceshortdesc", "servicesyscode", "updateddate", "updatedby", "utilityid" },
                values: new object[] { 1, 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, true, new Guid("28bee5c7-fbd3-409d-bb94-bca767a4b57a"), null, null, null, null, "AZERI-GAS", "AZERI-GAS", "AZERI-GAS", null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_adminhierarchy_hierarchynomenclatureid",
                schema: "master",
                table: "adminhierarchy",
                column: "hierarchynomenclatureid");

            migrationBuilder.CreateIndex(
                name: "IX_adminhierarchy_serviceid",
                schema: "master",
                table: "adminhierarchy",
                column: "serviceid");

            migrationBuilder.CreateIndex(
                name: "IX_adminhierarchycontact_adminhierarchyid",
                schema: "master",
                table: "adminhierarchycontact",
                column: "adminhierarchyid");

            migrationBuilder.CreateIndex(
                name: "IX_applicantaddress_applicantid",
                schema: "ncms",
                table: "applicantaddress",
                column: "applicantid");

            migrationBuilder.CreateIndex(
                name: "IX_application_applicantid",
                schema: "ncms",
                table: "application",
                column: "applicantid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_applicationdocument_applicationid",
                schema: "ncms",
                table: "applicationdocument",
                column: "applicationid");

            migrationBuilder.CreateIndex(
                name: "IX_applicationstatus_applicationid",
                schema: "ncms",
                table: "applicationstatus",
                column: "applicationid");

            migrationBuilder.CreateIndex(
                name: "IX_billingclass_serviceid",
                schema: "master",
                table: "billingclass",
                column: "serviceid");

            migrationBuilder.CreateIndex(
                name: "IX_billinggroupmapping_adminhierarchyid",
                schema: "master",
                table: "billinggroupmapping",
                column: "adminhierarchyid");

            migrationBuilder.CreateIndex(
                name: "IX_billinggroupmapping_billinggroupid",
                schema: "master",
                table: "billinggroupmapping",
                column: "billinggroupid");

            migrationBuilder.CreateIndex(
                name: "IX_billinggroupmapping_parentadminhierarchyid",
                schema: "master",
                table: "billinggroupmapping",
                column: "parentadminhierarchyid");

            migrationBuilder.CreateIndex(
                name: "IX_billvalidationsetup_tariffcategoryid",
                schema: "master",
                table: "billvalidationsetup",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_billvalidationsetupdetail_billvalidationsetupid",
                schema: "master",
                table: "billvalidationsetupdetail",
                column: "billvalidationsetupid");

            migrationBuilder.CreateIndex(
                name: "IX_billvalidationsetupdetail_billvalidationtypedetailid",
                schema: "master",
                table: "billvalidationsetupdetail",
                column: "billvalidationtypedetailid");

            migrationBuilder.CreateIndex(
                name: "IX_billvalidationtypedetail_billvalidationtypeid",
                schema: "master",
                table: "billvalidationtypedetail",
                column: "billvalidationtypeid");

            migrationBuilder.CreateIndex(
                name: "IX_city_stateid",
                schema: "master",
                table: "city",
                column: "stateid");

            migrationBuilder.CreateIndex(
                name: "IX_company_currencyid",
                schema: "master",
                table: "company",
                column: "currencyid");

            migrationBuilder.CreateIndex(
                name: "IX_consumer_personid",
                schema: "master",
                table: "consumer",
                column: "personid");

            migrationBuilder.CreateIndex(
                name: "IX_consumerimportvalidationinfo_consumerimportdumpid",
                schema: "master",
                table: "consumerimportvalidationinfo",
                column: "consumerimportdumpid");

            migrationBuilder.CreateIndex(
                name: "IX_consumermeterinstallationinfo_consumerid",
                schema: "master",
                table: "consumermeterinstallationinfo",
                column: "consumerid");

            migrationBuilder.CreateIndex(
                name: "IX_consumermeterinstallationinfo_meterid",
                schema: "master",
                table: "consumermeterinstallationinfo",
                column: "meterid");

            migrationBuilder.CreateIndex(
                name: "IX_consumersupplyinfo_consumerid",
                schema: "master",
                table: "consumersupplyinfo",
                column: "consumerid");

            migrationBuilder.CreateIndex(
                name: "IX_consumertariffcategorysupplytype_billingclassid",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                column: "billingclassid");

            migrationBuilder.CreateIndex(
                name: "IX_consumertariffcategorysupplytype_supplytypeid",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                column: "supplytypeid");

            migrationBuilder.CreateIndex(
                name: "IX_consumertariffcategorysupplytype_tariffcategoryid",
                schema: "master",
                table: "consumertariffcategorysupplytype",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_consumerwisemeter_consumerid",
                schema: "master",
                table: "consumerwisemeter",
                column: "consumerid");

            migrationBuilder.CreateIndex(
                name: "IX_consumerwisemeter_meterid",
                schema: "master",
                table: "consumerwisemeter",
                column: "meterid");

            migrationBuilder.CreateIndex(
                name: "IX_financialyeardetail_finyearid",
                schema: "master",
                table: "financialyeardetail",
                column: "finyearid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebilldetail_billhdrid",
                schema: "trans",
                table: "generatebilldetail",
                column: "billhdrid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebilldetail_tariffcategoryid",
                schema: "trans",
                table: "generatebilldetail",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebilldetail_tariffcomponentid",
                schema: "trans",
                table: "generatebilldetail",
                column: "tariffcomponentid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillhdr_billinggroupid",
                schema: "trans",
                table: "generatebillhdr",
                column: "billinggroupid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillhdr_consumerid",
                schema: "trans",
                table: "generatebillhdr",
                column: "consumerid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillhdr_finyeardetailid",
                schema: "trans",
                table: "generatebillhdr",
                column: "finyeardetailid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillhdr_finyearid",
                schema: "trans",
                table: "generatebillhdr",
                column: "finyearid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillhdr_tariffcategoryid",
                schema: "trans",
                table: "generatebillhdr",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillrebatedetail_billhdrid",
                schema: "trans",
                table: "generatebillrebatedetail",
                column: "billhdrid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillrebatedetail_rebateid",
                schema: "trans",
                table: "generatebillrebatedetail",
                column: "rebateid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillrebatedetail_tariffcategoryid",
                schema: "trans",
                table: "generatebillrebatedetail",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillslabdetail_billdetailid",
                schema: "trans",
                table: "generatebillslabdetail",
                column: "billdetailid");

            migrationBuilder.CreateIndex(
                name: "IX_generatebillslabdetail_billhdrid",
                schema: "trans",
                table: "generatebillslabdetail",
                column: "billhdrid");

            migrationBuilder.CreateIndex(
                name: "IX_hierarchynomenclature_serviceid",
                schema: "master",
                table: "hierarchynomenclature",
                column: "serviceid");

            migrationBuilder.CreateIndex(
                name: "IX_holidaycalendar_serviceid",
                schema: "master",
                table: "holidaycalendar",
                column: "serviceid");

            migrationBuilder.CreateIndex(
                name: "IX_loginuser_adminhierarchyid",
                schema: "security",
                table: "loginuser",
                column: "adminhierarchyid");

            migrationBuilder.CreateIndex(
                name: "IX_loginuser_companyid",
                schema: "security",
                table: "loginuser",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "loginuser_userid_ukkey",
                schema: "security",
                table: "loginuser",
                column: "userid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "loginuser_username_ukkey",
                schema: "security",
                table: "loginuser",
                column: "username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_menu_moduleid",
                schema: "security",
                table: "menu",
                column: "moduleid");

            migrationBuilder.CreateIndex(
                name: "menuid_ukkey",
                schema: "security",
                table: "menu",
                column: "menuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_meterreading_meterid_metercurrentreadingddate",
                schema: "trans",
                table: "meterreading",
                columns: new[] { "meterid", "metercurrentreadingddate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "moduleid_ukkey",
                schema: "security",
                table: "module",
                column: "moduleid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_monthlypaymentprocess_paymentcollectionid",
                schema: "trans",
                table: "monthlypaymentprocess",
                column: "paymentcollectionid");

            migrationBuilder.CreateIndex(
                name: "IX_monthlypaymentprocessdetail_monthlypaymentprocessid",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                column: "monthlypaymentprocessid");

            migrationBuilder.CreateIndex(
                name: "IX_networkadminhierarchy_networkhierarchyid",
                schema: "master",
                table: "networkadminhierarchy",
                column: "networkhierarchyid");

            migrationBuilder.CreateIndex(
                name: "IX_networkadminhierarchy_serviceid",
                schema: "master",
                table: "networkadminhierarchy",
                column: "serviceid");

            migrationBuilder.CreateIndex(
                name: "IX_networkhierarchynomenclature_serviceid",
                schema: "master",
                table: "networkhierarchynomenclature",
                column: "serviceid");

            migrationBuilder.CreateIndex(
                name: "IX_newconsumer_adminhierarchyid",
                schema: "master",
                table: "newconsumer",
                column: "adminhierarchyid");

            migrationBuilder.CreateIndex(
                name: "IX_newconsumer_serviceid",
                schema: "master",
                table: "newconsumer",
                column: "serviceid");

            migrationBuilder.CreateIndex(
                name: "IX_newconsumerkycdetails_consumerid",
                schema: "master",
                table: "newconsumerkycdetails",
                column: "consumerid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentcollection_fileid",
                schema: "trans",
                table: "paymentcollection",
                column: "fileid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentcollectiondetail_PaymentcollectionArchivalId",
                schema: "trans",
                table: "paymentcollectiondetail",
                column: "PaymentcollectionArchivalId");

            migrationBuilder.CreateIndex(
                name: "IX_paymentcollectiondetail_paymentcollectionid",
                schema: "trans",
                table: "paymentcollectiondetail",
                column: "paymentcollectionid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentposting_billinggroupid",
                schema: "trans",
                table: "paymentposting",
                column: "billinggroupid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentposting_consumerid",
                schema: "trans",
                table: "paymentposting",
                column: "consumerid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentposting_paymentcollectionid",
                schema: "trans",
                table: "paymentposting",
                column: "paymentcollectionid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentpostingdetail_paymentpostingid",
                schema: "trans",
                table: "paymentpostingdetail",
                column: "paymentpostingid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentpostingdetail_tariffcategoryid",
                schema: "trans",
                table: "paymentpostingdetail",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentpostingdetail_tariffcomponentid",
                schema: "trans",
                table: "paymentpostingdetail",
                column: "tariffcomponentid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentprecedence_tariffcategoryid",
                schema: "master",
                table: "paymentprecedence",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_paymentprecedence_tariffcomponentid",
                schema: "master",
                table: "paymentprecedence",
                column: "tariffcomponentid");

            migrationBuilder.CreateIndex(
                name: "IX_pfrule_tariffcategoryid",
                schema: "master",
                table: "pfrule",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_processcreation_calendaryearid",
                schema: "master",
                table: "processcreation",
                column: "calendaryearid");

            migrationBuilder.CreateIndex(
                name: "IX_processcreation_processtypeid",
                schema: "master",
                table: "processcreation",
                column: "processtypeid");

            migrationBuilder.CreateIndex(
                name: "IX_processcreationdetails_processcreationid",
                schema: "master",
                table: "processcreationdetails",
                column: "processcreationid");

            migrationBuilder.CreateIndex(
                name: "IX_processingcycle_serviceid",
                schema: "master",
                table: "processingcycle",
                column: "serviceid");

            migrationBuilder.CreateIndex(
                name: "IX_rateslabdetails_rateslabid",
                schema: "master",
                table: "rateslabdetails",
                column: "rateslabid");

            migrationBuilder.CreateIndex(
                name: "IX_rebateconsumermapping_consumerid",
                schema: "master",
                table: "rebateconsumermapping",
                column: "consumerid");

            migrationBuilder.CreateIndex(
                name: "IX_rebateconsumermapping_rebateid",
                schema: "master",
                table: "rebateconsumermapping",
                column: "rebateid");

            migrationBuilder.CreateIndex(
                name: "IX_rebateconsumermapping_rebatestartmonthid",
                schema: "master",
                table: "rebateconsumermapping",
                column: "rebatestartmonthid");

            migrationBuilder.CreateIndex(
                name: "IX_rebateslab_rebateid",
                schema: "master",
                table: "rebateslab",
                column: "rebateid");

            migrationBuilder.CreateIndex(
                name: "IX_rebatetariffmapping_rebateid",
                schema: "master",
                table: "rebatetariffmapping",
                column: "rebateid");

            migrationBuilder.CreateIndex(
                name: "IX_rebatetariffmapping_rebatestartmonthid",
                schema: "master",
                table: "rebatetariffmapping",
                column: "rebatestartmonthid");

            migrationBuilder.CreateIndex(
                name: "IX_rebatetariffmapping_tariffcategoryid",
                schema: "master",
                table: "rebatetariffmapping",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_rebatetariffmapping_tariffcomponentid",
                schema: "master",
                table: "rebatetariffmapping",
                column: "tariffcomponentid");

            migrationBuilder.CreateIndex(
                name: "IX_rebatetariffplanmapping_rebateid",
                schema: "master",
                table: "rebatetariffplanmapping",
                column: "rebateid");

            migrationBuilder.CreateIndex(
                name: "IX_rebatetariffplanmapping_rebatestartmonthid",
                schema: "master",
                table: "rebatetariffplanmapping",
                column: "rebatestartmonthid");

            migrationBuilder.CreateIndex(
                name: "IX_rebatetariffplanmapping_tariffcategoryid",
                schema: "master",
                table: "rebatetariffplanmapping",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "roleid_userid_ukkey",
                schema: "security",
                table: "role",
                column: "roleid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_schedulelog_processcraetiondetailid",
                schema: "job",
                table: "schedulelog",
                column: "processcraetiondetailid");

            migrationBuilder.CreateIndex(
                name: "IX_section_divisionid",
                schema: "master",
                table: "section",
                column: "divisionid");

            migrationBuilder.CreateIndex(
                name: "IX_section_subdivisionid",
                schema: "master",
                table: "section",
                column: "subdivisionid");

            migrationBuilder.CreateIndex(
                name: "IX_service_companyid",
                schema: "master",
                table: "service",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "IX_service_utilityid",
                schema: "master",
                table: "service",
                column: "utilityid");

            migrationBuilder.CreateIndex(
                name: "IX_state_countryid",
                schema: "master",
                table: "state",
                column: "countryid");

            migrationBuilder.CreateIndex(
                name: "IX_supplytype_serviceid",
                schema: "master",
                table: "supplytype",
                column: "serviceid");

            migrationBuilder.CreateIndex(
                name: "IX_tariffcategorytariffcomponent_tariffcategoryid",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_tariffcategorytariffcomponent_tariffcomponentid",
                schema: "master",
                table: "tariffcategorytariffcomponent",
                column: "tariffcomponentid");

            migrationBuilder.CreateIndex(
                name: "IX_tariffcomponentcategoryrateslab_rateslabid",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                column: "rateslabid");

            migrationBuilder.CreateIndex(
                name: "IX_tariffcomponentcategoryrateslab_tariffcategoryid",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_tariffcomponentcategoryrateslab_tariffcomponentid",
                schema: "master",
                table: "tariffcomponentcategoryrateslab",
                column: "tariffcomponentid");

            migrationBuilder.CreateIndex(
                name: "IX_tariffplancomponentwiseminpayamount_tariffcategoryid",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_tariffplancomponentwiseminpayamount_tariffcomponentid",
                schema: "master",
                table: "tariffplancomponentwiseminpayamount",
                column: "tariffcomponentid");

            migrationBuilder.CreateIndex(
                name: "IX_tariffplanwiseminpayamount_tariffcategoryid",
                schema: "master",
                table: "tariffplanwiseminpayamount",
                column: "tariffcategoryid");

            migrationBuilder.CreateIndex(
                name: "IX_todmeterconfigdetail_Todmeterconfigid",
                schema: "master",
                table: "todmeterconfigdetail",
                column: "Todmeterconfigid");

            migrationBuilder.CreateIndex(
                name: "IX_usermenu_menuid",
                schema: "security",
                table: "usermenu",
                column: "menuid");

            migrationBuilder.CreateIndex(
                name: "IX_usermenu_userid",
                schema: "security",
                table: "usermenu",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "usermenuid__ukkey",
                schema: "security",
                table: "usermenu",
                column: "usermenuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usermodule_moduleid",
                schema: "security",
                table: "usermodule",
                column: "moduleid");

            migrationBuilder.CreateIndex(
                name: "IX_usermodule_userid",
                schema: "security",
                table: "usermodule",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "usermoduleid__ukkey",
                schema: "security",
                table: "usermodule",
                column: "usermoduleid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_userrole_roleid",
                schema: "security",
                table: "userrole",
                column: "roleid");

            migrationBuilder.CreateIndex(
                name: "IX_userrole_userid",
                schema: "security",
                table: "userrole",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "userrole__ukkey",
                schema: "security",
                table: "userrole",
                column: "userroleid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "adminhierarchycontact",
                schema: "master");

            migrationBuilder.DropTable(
                name: "applicantaddress",
                schema: "ncms");

            migrationBuilder.DropTable(
                name: "applicationdocument",
                schema: "ncms");

            migrationBuilder.DropTable(
                name: "applicationpayment",
                schema: "master");

            migrationBuilder.DropTable(
                name: "applicationstatus",
                schema: "ncms");

            migrationBuilder.DropTable(
                name: "billingcycle",
                schema: "master");

            migrationBuilder.DropTable(
                name: "billinggroupmapping",
                schema: "master");

            migrationBuilder.DropTable(
                name: "billvalidationsetupdetail",
                schema: "master");

            migrationBuilder.DropTable(
                name: "city",
                schema: "master");

            migrationBuilder.DropTable(
                name: "consumerimportvalidationinfo",
                schema: "master");

            migrationBuilder.DropTable(
                name: "consumermeterinstallationinfo",
                schema: "master");

            migrationBuilder.DropTable(
                name: "consumersupplyinfo",
                schema: "master");

            migrationBuilder.DropTable(
                name: "consumertariffcategorysupplytype",
                schema: "master");

            migrationBuilder.DropTable(
                name: "consumerwisemeter",
                schema: "master");

            migrationBuilder.DropTable(
                name: "datacounter",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "errorloginfos",
                schema: "public");

            migrationBuilder.DropTable(
                name: "finyearsetup",
                schema: "master");

            migrationBuilder.DropTable(
                name: "generatebillrebatedetail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "generatebillslabdetail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "holidaycalendar",
                schema: "master");

            migrationBuilder.DropTable(
                name: "language",
                schema: "master");

            migrationBuilder.DropTable(
                name: "ledger",
                schema: "master");

            migrationBuilder.DropTable(
                name: "lookups",
                schema: "master");

            migrationBuilder.DropTable(
                name: "meterdataparser",
                schema: "job");

            migrationBuilder.DropTable(
                name: "meterimportdump",
                schema: "master");

            migrationBuilder.DropTable(
                name: "meterreading",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "meterreadingarchival",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "meterreadingsinglephase",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "meterreadingthreephase",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "monthlypaymentprocessarchival",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "monthlypaymentprocessdetail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "monthlypaymentprocessdetailarchival",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "networkadminhierarchy",
                schema: "master");

            migrationBuilder.DropTable(
                name: "newconsumerkycdetails",
                schema: "master");

            migrationBuilder.DropTable(
                name: "paymentcollectiondetail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "paymentcollectiondetailarchival",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "paymentpostingdetail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "paymentprecedence",
                schema: "master");

            migrationBuilder.DropTable(
                name: "pfrule",
                schema: "master");

            migrationBuilder.DropTable(
                name: "processingcycle",
                schema: "master");

            migrationBuilder.DropTable(
                name: "rateslabdetails",
                schema: "master");

            migrationBuilder.DropTable(
                name: "rebateconsumermapping",
                schema: "master");

            migrationBuilder.DropTable(
                name: "rebateslab",
                schema: "master");

            migrationBuilder.DropTable(
                name: "rebatetariffmapping",
                schema: "master");

            migrationBuilder.DropTable(
                name: "rebatetariffplanmapping",
                schema: "master");

            migrationBuilder.DropTable(
                name: "schedulelog",
                schema: "job");

            migrationBuilder.DropTable(
                name: "section",
                schema: "master");

            migrationBuilder.DropTable(
                name: "t_field_inspection",
                schema: "ncms");

            migrationBuilder.DropTable(
                name: "t_service_verification",
                schema: "ncms");

            migrationBuilder.DropTable(
                name: "tariffarchival",
                schema: "master");

            migrationBuilder.DropTable(
                name: "tariffcategorytariffcomponent",
                schema: "master");

            migrationBuilder.DropTable(
                name: "tariffcomponentcategoryrateslab",
                schema: "master");

            migrationBuilder.DropTable(
                name: "tariffplancomponentwiseminpayamount",
                schema: "master");

            migrationBuilder.DropTable(
                name: "tariffplanwiseminpayamount",
                schema: "master");

            migrationBuilder.DropTable(
                name: "temptransbill",
                schema: "tmp");

            migrationBuilder.DropTable(
                name: "temptransbillarchival",
                schema: "tmp");

            migrationBuilder.DropTable(
                name: "todmeterconfigdetail",
                schema: "master");

            migrationBuilder.DropTable(
                name: "usermenu",
                schema: "security");

            migrationBuilder.DropTable(
                name: "usermodule",
                schema: "security");

            migrationBuilder.DropTable(
                name: "userrole",
                schema: "security");

            migrationBuilder.DropTable(
                name: "application",
                schema: "ncms");

            migrationBuilder.DropTable(
                name: "billvalidationsetup",
                schema: "master");

            migrationBuilder.DropTable(
                name: "billvalidationtypedetail",
                schema: "master");

            migrationBuilder.DropTable(
                name: "state",
                schema: "master");

            migrationBuilder.DropTable(
                name: "consumerimportdump",
                schema: "master");

            migrationBuilder.DropTable(
                name: "billingclass",
                schema: "master");

            migrationBuilder.DropTable(
                name: "supplytype",
                schema: "master");

            migrationBuilder.DropTable(
                name: "meter",
                schema: "master");

            migrationBuilder.DropTable(
                name: "generatebilldetail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "monthlypaymentprocess",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "networkhierarchynomenclature",
                schema: "master");

            migrationBuilder.DropTable(
                name: "newconsumer",
                schema: "master");

            migrationBuilder.DropTable(
                name: "paymentcollectionarchival",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "paymentposting",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "rebatemaster",
                schema: "master");

            migrationBuilder.DropTable(
                name: "processcreationdetails",
                schema: "master");

            migrationBuilder.DropTable(
                name: "division",
                schema: "master");

            migrationBuilder.DropTable(
                name: "subdivision",
                schema: "master");

            migrationBuilder.DropTable(
                name: "rateslab",
                schema: "master");

            migrationBuilder.DropTable(
                name: "todmeterconfig",
                schema: "master");

            migrationBuilder.DropTable(
                name: "menu",
                schema: "security");

            migrationBuilder.DropTable(
                name: "role",
                schema: "security");

            migrationBuilder.DropTable(
                name: "loginuser",
                schema: "security");

            migrationBuilder.DropTable(
                name: "applicant",
                schema: "ncms");

            migrationBuilder.DropTable(
                name: "billvalidationtype",
                schema: "master");

            migrationBuilder.DropTable(
                name: "country",
                schema: "master");

            migrationBuilder.DropTable(
                name: "generatebillhdr",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "tariffcomponent",
                schema: "master");

            migrationBuilder.DropTable(
                name: "paymentcollection",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "processcreation",
                schema: "master");

            migrationBuilder.DropTable(
                name: "module",
                schema: "security");

            migrationBuilder.DropTable(
                name: "adminhierarchy",
                schema: "master");

            migrationBuilder.DropTable(
                name: "billinggroup",
                schema: "master");

            migrationBuilder.DropTable(
                name: "consumer",
                schema: "master");

            migrationBuilder.DropTable(
                name: "financialyeardetail",
                schema: "master");

            migrationBuilder.DropTable(
                name: "tariffcategory",
                schema: "master");

            migrationBuilder.DropTable(
                name: "filedetails",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "calendaryearmaster",
                schema: "master");

            migrationBuilder.DropTable(
                name: "processtype",
                schema: "master");

            migrationBuilder.DropTable(
                name: "hierarchynomenclature",
                schema: "master");

            migrationBuilder.DropTable(
                name: "person",
                schema: "master");

            migrationBuilder.DropTable(
                name: "financialyear",
                schema: "master");

            migrationBuilder.DropTable(
                name: "service",
                schema: "master");

            migrationBuilder.DropTable(
                name: "company",
                schema: "master");

            migrationBuilder.DropTable(
                name: "utility",
                schema: "master");

            migrationBuilder.DropTable(
                name: "currency",
                schema: "master");
        }
    }
}
