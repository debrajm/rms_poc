using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class billingrelatedtables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "generatebillrebatedetail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "generatebillslabdetail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "generatebilldetail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "generatebillhdr",
                schema: "trans");

            migrationBuilder.CreateTable(
                name: "billing_header",
                schema: "trans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    bill_no = table.Column<long>(type: "bigint", nullable: true),
                    consumer_id = table.Column<int>(type: "integer", nullable: false),
                    tariff_category_id = table.Column<int>(type: "integer", nullable: true),
                    division_id = table.Column<int>(type: "integer", nullable: true),
                    sub_division_id = table.Column<int>(type: "integer", nullable: true),
                    billing_group_id = table.Column<long>(type: "bigint", nullable: true),
                    section_id = table.Column<int>(type: "integer", nullable: true),
                    finyear_id = table.Column<int>(type: "integer", nullable: true),
                    finyear_detail_id = table.Column<int>(type: "integer", nullable: true),
                    total_consumtion_unit = table.Column<decimal>(type: "numeric", nullable: true),
                    total_bill_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    total_rebate_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    total_tax_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    total_payable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    bill_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    year_month = table.Column<string>(type: "text", nullable: true),
                    bill_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    bill_due_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancel_reason = table.Column<string>(type: "text", nullable: true),
                    cancel_other_reason = table.Column<string>(type: "text", nullable: true),
                    cancel_reason_id = table.Column<int>(type: "integer", nullable: true),
                    is_mmfc_add = table.Column<bool>(type: "boolean", nullable: true),
                    is_amfc_add = table.Column<bool>(type: "boolean", nullable: true),
                    service_id = table.Column<int>(type: "integer", nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billing_header_id", x => x.id);
                    table.ForeignKey(
                        name: "billing_header_billinggroupid_fkey",
                        column: x => x.billing_group_id,
                        principalSchema: "master",
                        principalTable: "billinggroup",
                        principalColumn: "billinggroupid");
                    table.ForeignKey(
                        name: "billing_header_consumerid_fkey",
                        column: x => x.consumer_id,
                        principalSchema: "master",
                        principalTable: "consumer",
                        principalColumn: "consumerid");
                    table.ForeignKey(
                        name: "billing_header_finyeardetailid_fkey",
                        column: x => x.finyear_detail_id,
                        principalSchema: "master",
                        principalTable: "financialyeardetail",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "billing_header_finyearid_fkey",
                        column: x => x.finyear_id,
                        principalSchema: "master",
                        principalTable: "financialyear",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "billing_header_tariffcategoryid_fkey",
                        column: x => x.tariff_category_id,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                });

            migrationBuilder.CreateTable(
                name: "billing_detail",
                schema: "trans",
                columns: table => new
                {
                    bill_detail_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    bill_header_id = table.Column<long>(type: "bigint", nullable: false),
                    bill_no = table.Column<long>(type: "bigint", nullable: true),
                    tariff_category_id = table.Column<int>(type: "integer", nullable: true),
                    tariff_component_id = table.Column<long>(type: "bigint", nullable: true),
                    slab_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    unit_percent = table.Column<decimal>(type: "numeric", nullable: true),
                    component_rebate_id = table.Column<int>(type: "integer", nullable: true),
                    total_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    component_rebate_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    calculated_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    bill_status = table.Column<string>(type: "text", nullable: true),
                    unit_consume = table.Column<decimal>(type: "numeric", nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billing_detail_id", x => x.bill_detail_id);
                    table.ForeignKey(
                        name: "generatebilldetail_billhdrid_fkey",
                        column: x => x.bill_header_id,
                        principalSchema: "trans",
                        principalTable: "billing_header",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "generatebilldetail_tariffcategoryid_fkey",
                        column: x => x.tariff_category_id,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                    table.ForeignKey(
                        name: "generatebilldetail_tariffcomponentid_fkey",
                        column: x => x.tariff_component_id,
                        principalSchema: "master",
                        principalTable: "tariffcomponent",
                        principalColumn: "tariffcomponentid");
                });

            migrationBuilder.CreateTable(
                name: "billing_relate_detail",
                schema: "trans",
                columns: table => new
                {
                    rebate_detail_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    rebate_id = table.Column<long>(type: "bigint", nullable: true),
                    billing_header_id = table.Column<long>(type: "bigint", nullable: true),
                    bill_no = table.Column<long>(type: "bigint", nullable: true),
                    tariff_category_id = table.Column<int>(type: "integer", nullable: true),
                    rebate_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billing_relate_detail_id", x => x.rebate_detail_id);
                    table.ForeignKey(
                        name: "generatebillrebatedetail_billhdrid_fkey",
                        column: x => x.billing_header_id,
                        principalSchema: "trans",
                        principalTable: "billing_header",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "generatebillrebatedetail_rebateid_fkey",
                        column: x => x.rebate_id,
                        principalSchema: "master",
                        principalTable: "rebatemaster",
                        principalColumn: "rebatemasterid");
                    table.ForeignKey(
                        name: "generatebillrebatedetail_tariffcategoryid_fkey",
                        column: x => x.tariff_category_id,
                        principalSchema: "master",
                        principalTable: "tariffcategory",
                        principalColumn: "tariffcategoryid");
                });

            migrationBuilder.CreateTable(
                name: "billing_slab_detail",
                schema: "trans",
                columns: table => new
                {
                    slab_detail_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    bill_detail_id = table.Column<long>(type: "bigint", nullable: true),
                    billing_header_id = table.Column<long>(type: "bigint", nullable: true),
                    bill_no = table.Column<long>(type: "bigint", nullable: true),
                    min_unit = table.Column<decimal>(type: "numeric", nullable: true),
                    max_unit = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    consume_unit = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billing_slab_detail_id", x => x.slab_detail_id);
                    table.ForeignKey(
                        name: "generatebillslabdetail_billdetailid_fkey",
                        column: x => x.bill_detail_id,
                        principalSchema: "trans",
                        principalTable: "billing_detail",
                        principalColumn: "bill_detail_id");
                    table.ForeignKey(
                        name: "generatebillslabdetail_billhdrid_fkey",
                        column: x => x.billing_header_id,
                        principalSchema: "trans",
                        principalTable: "billing_header",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_billhdrid_tariffcatid_tariffcompid",
                schema: "trans",
                table: "billing_detail",
                columns: new[] { "bill_header_id", "tariff_category_id", "tariff_component_id" });

            migrationBuilder.CreateIndex(
                name: "IX_billing_detail_tariff_category_id",
                schema: "trans",
                table: "billing_detail",
                column: "tariff_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_billing_detail_tariff_component_id",
                schema: "trans",
                table: "billing_detail",
                column: "tariff_component_id");

            migrationBuilder.CreateIndex(
                name: "IX_billing_header_billing_group_id",
                schema: "trans",
                table: "billing_header",
                column: "billing_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_header_consumer_tariff_billinggroup_finyearid_finyeardetail",
                schema: "trans",
                table: "billing_header",
                columns: new[] { "consumer_id", "tariff_category_id", "billing_group_id", "finyear_id", "finyear_detail_id" });

            migrationBuilder.CreateIndex(
                name: "IX_billing_header_finyear_detail_id",
                schema: "trans",
                table: "billing_header",
                column: "finyear_detail_id");

            migrationBuilder.CreateIndex(
                name: "IX_billing_header_finyear_id",
                schema: "trans",
                table: "billing_header",
                column: "finyear_id");

            migrationBuilder.CreateIndex(
                name: "IX_billing_header_tariff_category_id",
                schema: "trans",
                table: "billing_header",
                column: "tariff_category_id");

            migrationBuilder.CreateIndex(
                name: "uk_billno_consumerid",
                schema: "trans",
                table: "billing_header",
                columns: new[] { "bill_no", "consumer_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_billing_relate_detail_billing_header_id",
                schema: "trans",
                table: "billing_relate_detail",
                column: "billing_header_id");

            migrationBuilder.CreateIndex(
                name: "IX_billing_relate_detail_tariff_category_id",
                schema: "trans",
                table: "billing_relate_detail",
                column: "tariff_category_id");

            migrationBuilder.CreateIndex(
                name: "ix_rebateid_billhdrid_tariffcatid",
                schema: "trans",
                table: "billing_relate_detail",
                columns: new[] { "rebate_id", "billing_header_id", "tariff_category_id" });

            migrationBuilder.CreateIndex(
                name: "ix_billdetailid_billhdrid",
                schema: "trans",
                table: "billing_slab_detail",
                columns: new[] { "bill_detail_id", "billing_header_id" });

            migrationBuilder.CreateIndex(
                name: "IX_billing_slab_detail_billing_header_id",
                schema: "trans",
                table: "billing_slab_detail",
                column: "billing_header_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "billing_relate_detail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "billing_slab_detail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "billing_detail",
                schema: "trans");

            migrationBuilder.DropTable(
                name: "billing_header",
                schema: "trans");

            migrationBuilder.CreateTable(
                name: "generatebillhdr",
                schema: "trans",
                columns: table => new
                {
                    billhdrid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billinggroupid = table.Column<long>(type: "bigint", nullable: true),
                    consumerid = table.Column<int>(type: "integer", nullable: false),
                    finyeardetailid = table.Column<int>(type: "integer", nullable: true),
                    finyearid = table.Column<int>(type: "integer", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    billdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    billduedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    billno = table.Column<long>(type: "bigint", nullable: true),
                    billstatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    cancelotherreason = table.Column<string>(type: "text", nullable: true),
                    cancelreason = table.Column<string>(type: "text", nullable: true),
                    cancelreasonid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    divisionid = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    isamfcadd = table.Column<bool>(type: "boolean", nullable: true),
                    ismmfcadd = table.Column<bool>(type: "boolean", nullable: true),
                    sectionid = table.Column<int>(type: "integer", nullable: true),
                    serviceid = table.Column<int>(type: "integer", nullable: true),
                    subdivisionid = table.Column<int>(type: "integer", nullable: true),
                    totalbillamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totalconsumtionunit = table.Column<decimal>(type: "numeric", nullable: true),
                    totalpayableamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totalrebateamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    totaltaxamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    yearmonth = table.Column<string>(type: "text", nullable: true)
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
                name: "generatebilldetail",
                schema: "trans",
                columns: table => new
                {
                    billdetailid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billhdrid = table.Column<long>(type: "bigint", nullable: false),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    tariffcomponentid = table.Column<long>(type: "bigint", nullable: true),
                    billno = table.Column<long>(type: "bigint", nullable: true),
                    billstatus = table.Column<string>(type: "text", nullable: true),
                    calculatedamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    componentrebateamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    componentrebateid = table.Column<int>(type: "integer", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    slabtype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    totalprice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    unitconsume = table.Column<decimal>(type: "numeric", nullable: true),
                    unitpercent = table.Column<decimal>(type: "numeric", nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true)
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
                    billhdrid = table.Column<long>(type: "bigint", nullable: true),
                    rebateid = table.Column<long>(type: "bigint", nullable: true),
                    tariffcategoryid = table.Column<int>(type: "integer", nullable: true),
                    billno = table.Column<long>(type: "bigint", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    rebateamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true)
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
                name: "generatebillslabdetail",
                schema: "trans",
                columns: table => new
                {
                    slabdetailid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    billdetailid = table.Column<long>(type: "bigint", nullable: true),
                    billhdrid = table.Column<long>(type: "bigint", nullable: true),
                    billno = table.Column<long>(type: "bigint", nullable: true),
                    consumeunit = table.Column<decimal>(type: "numeric", nullable: true),
                    createdon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    maxunit = table.Column<decimal>(type: "numeric", nullable: true),
                    minunit = table.Column<decimal>(type: "numeric", nullable: true),
                    unitamount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    unitprice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    updateddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true)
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
        }
    }
}
