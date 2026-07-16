using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class transtablenamechange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_paymentcollectiondetail_paymentcollection_paymentcollection~",
                schema: "trans",
                table: "paymentcollectiondetail");

            migrationBuilder.DropForeignKey(
                name: "FK_paymentcollectiondetail_paymentcollectionarchival_Paymentco~",
                schema: "trans",
                table: "paymentcollectiondetail");

            migrationBuilder.RenameTable(
                name: "paymentpostingdetail",
                schema: "trans",
                newName: "payment_posting_detail",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "paymentposting",
                schema: "trans",
                newName: "payment_posting",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "paymentcollectiondetailarchival",
                schema: "trans",
                newName: "payment_collection_detail_archival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "paymentcollectiondetail",
                schema: "trans",
                newName: "payment_collection_detail",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "paymentcollectionarchival",
                schema: "trans",
                newName: "payment_collection_archival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "paymentcollection",
                schema: "trans",
                newName: "payment_collection",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "monthlypaymentprocessdetailarchival",
                schema: "trans",
                newName: "monthly_payment_process_detail_archival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "monthlypaymentprocessdetail",
                schema: "trans",
                newName: "monthly_payment_process_detail",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "monthlypaymentprocessarchival",
                schema: "trans",
                newName: "monthly_payment_process_archival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "monthlypaymentprocess",
                schema: "trans",
                newName: "monthly_payment_process",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "meterreadingthreephase",
                schema: "trans",
                newName: "meter_reading_three_phase",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "meterreadingsinglephase",
                schema: "trans",
                newName: "meter_reading_single_phase",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "meterreadingarchival",
                schema: "trans",
                newName: "meter_reading_archival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "meterreading",
                schema: "trans",
                newName: "meter_reading",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "filedetails",
                schema: "trans",
                newName: "file_details",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "datacounter",
                schema: "trans",
                newName: "data_counter",
                newSchema: "trans");

            migrationBuilder.RenameIndex(
                name: "IX_login_user_company_id",
                schema: "security",
                table: "login_user",
                newName: "idx_login_user_company_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "serialno",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "serial_no");

            migrationBuilder.RenameColumn(
                name: "refpaymentpostingserialno",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "ref_payment_posting_serialno");

            migrationBuilder.RenameColumn(
                name: "refpaymentpostingdetailid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "ref_payment_posting_detail_id");

            migrationBuilder.RenameColumn(
                name: "paymentpostingid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "payment_posting_id");

            migrationBuilder.RenameColumn(
                name: "parentledgerid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "parent_ledger_id");

            migrationBuilder.RenameColumn(
                name: "ledgerid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "amtdr",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "amt_dr");

            migrationBuilder.RenameColumn(
                name: "amtcr",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "amt_cr");

            migrationBuilder.RenameColumn(
                name: "paymentpostingdetailid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "payment_posting_detail_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentpostingdetail_tariffcomponentid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "IX_payment_posting_detail_tariff_component_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentpostingdetail_tariffcategoryid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "IX_payment_posting_detail_tariff_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentpostingdetail_paymentpostingid",
                schema: "trans",
                table: "payment_posting_detail",
                newName: "IX_payment_posting_detail_payment_posting_id");

            migrationBuilder.RenameColumn(
                name: "voucherno",
                schema: "trans",
                table: "payment_posting",
                newName: "voucher_no");

            migrationBuilder.RenameColumn(
                name: "voucherdate",
                schema: "trans",
                table: "payment_posting",
                newName: "voucher_date");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "payment_posting",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "payment_posting",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "transactiontype",
                schema: "trans",
                table: "payment_posting",
                newName: "transaction_type");

            migrationBuilder.RenameColumn(
                name: "subdivisionid",
                schema: "trans",
                table: "payment_posting",
                newName: "sub_division_id");

            migrationBuilder.RenameColumn(
                name: "refvoucherno",
                schema: "trans",
                table: "payment_posting",
                newName: "ref_voucher_no");

            migrationBuilder.RenameColumn(
                name: "refaccountpostingid",
                schema: "trans",
                table: "payment_posting",
                newName: "ref_account_posting_id");

            migrationBuilder.RenameColumn(
                name: "prefixtype",
                schema: "trans",
                table: "payment_posting",
                newName: "prefix_type");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionid",
                schema: "trans",
                table: "payment_posting",
                newName: "payment_collection_id");

            migrationBuilder.RenameColumn(
                name: "isreveralentry",
                schema: "trans",
                table: "payment_posting",
                newName: "is_reveral_entry");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "payment_posting",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "payment_posting",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyr",
                schema: "trans",
                table: "payment_posting",
                newName: "fin_yr");

            migrationBuilder.RenameColumn(
                name: "dramount",
                schema: "trans",
                table: "payment_posting",
                newName: "dr_amount");

            migrationBuilder.RenameColumn(
                name: "divisionid",
                schema: "trans",
                table: "payment_posting",
                newName: "division_id");

            migrationBuilder.RenameColumn(
                name: "deletereason",
                schema: "trans",
                table: "payment_posting",
                newName: "delete_reason");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "payment_posting",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "payment_posting",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "cramount",
                schema: "trans",
                table: "payment_posting",
                newName: "cr_amount");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "trans",
                table: "payment_posting",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "billingyear",
                schema: "trans",
                table: "payment_posting",
                newName: "billing_year");

            migrationBuilder.RenameColumn(
                name: "billingmonth",
                schema: "trans",
                table: "payment_posting",
                newName: "billing_month");

            migrationBuilder.RenameColumn(
                name: "billinggroupid",
                schema: "trans",
                table: "payment_posting",
                newName: "billing_group_id");

            migrationBuilder.RenameColumn(
                name: "paymentpostingid",
                schema: "trans",
                table: "payment_posting",
                newName: "payment_posting_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentposting_paymentcollectionid",
                schema: "trans",
                table: "payment_posting",
                newName: "IX_payment_posting_payment_collection_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentposting_consumerid",
                schema: "trans",
                table: "payment_posting",
                newName: "IX_payment_posting_consumer_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentposting_billinggroupid",
                schema: "trans",
                table: "payment_posting",
                newName: "IX_payment_posting_billing_group_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "trasactionno",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "trasaction_no");

            migrationBuilder.RenameColumn(
                name: "trasactiondate",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "trasaction_date");

            migrationBuilder.RenameColumn(
                name: "paymentreceiptno",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "payment_receipt_no");

            migrationBuilder.RenameColumn(
                name: "paymentmode",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "payment_mode");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionyear",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "payment_collection_year");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionstatus",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "payment_collection_status");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionmonth",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "payment_collectio_nmonth");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionid",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "payment_collection_id");

            migrationBuilder.RenameColumn(
                name: "paymentcollectiondetailid",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "payment_collection_detail_id");

            migrationBuilder.RenameColumn(
                name: "paymentcollectiondate",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "payment_collection_date");

            migrationBuilder.RenameColumn(
                name: "payableamount",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "payable_amount");

            migrationBuilder.RenameColumn(
                name: "paidamount",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "paid_amount");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "dueamount",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "due_amount");

            migrationBuilder.RenameColumn(
                name: "draweebank",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "drawee_bank");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "chequeno",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "cheque_no");

            migrationBuilder.RenameColumn(
                name: "chequedate",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "cheque_date");

            migrationBuilder.RenameColumn(
                name: "cancelreasonid",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "cancel_reason_id");

            migrationBuilder.RenameColumn(
                name: "cancelreason",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "cancel_reason");

            migrationBuilder.RenameColumn(
                name: "cancelotherreason",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "cancel_other_reason");

            migrationBuilder.RenameColumn(
                name: "billrefid",
                schema: "trans",
                table: "payment_collection_detail_archival",
                newName: "bill_refid");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "trasactionno",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "trasaction_no");

            migrationBuilder.RenameColumn(
                name: "trasactiondate",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "trasaction_date");

            migrationBuilder.RenameColumn(
                name: "paymentreceiptno",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "payment_receipt_no");

            migrationBuilder.RenameColumn(
                name: "paymentmode",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "payment_mode");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionyear",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "payment_collection_year");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionstatus",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "payment_collection_status");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionmonth",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "payment_collection_month");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionid",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "payment_collection_id");

            migrationBuilder.RenameColumn(
                name: "paymentcollectiondate",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "payment_collection_date");

            migrationBuilder.RenameColumn(
                name: "payableamount",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "payable_amount");

            migrationBuilder.RenameColumn(
                name: "paidamount",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "paid_amount");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "dueamount",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "due_amount");

            migrationBuilder.RenameColumn(
                name: "draweebank",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "drawee_bank");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "chequeno",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "cheque_no");

            migrationBuilder.RenameColumn(
                name: "chequedate",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "cheque_date");

            migrationBuilder.RenameColumn(
                name: "cancelreasonid",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "cancel_reason_id");

            migrationBuilder.RenameColumn(
                name: "cancelreason",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "cancel_reason");

            migrationBuilder.RenameColumn(
                name: "cancelotherreason",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "cancel_other_reason");

            migrationBuilder.RenameColumn(
                name: "billrefid",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "bill_refid");

            migrationBuilder.RenameColumn(
                name: "paymentcollectiondetailid",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "payment_collection_detail_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentcollectiondetail_paymentcollectionid",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "IX_payment_collection_detail_payment_collection_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentcollectiondetail_PaymentcollectionArchivalId",
                schema: "trans",
                table: "payment_collection_detail",
                newName: "IX_payment_collection_detail_PaymentcollectionArchivalId");

            migrationBuilder.RenameColumn(
                name: "utilitytype",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "utility_type");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "trasactionno",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "trasaction_no");

            migrationBuilder.RenameColumn(
                name: "trasactiondate",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "trasaction_date");

            migrationBuilder.RenameColumn(
                name: "subdivisionid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "sub_division_id");

            migrationBuilder.RenameColumn(
                name: "sectionid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "section_id");

            migrationBuilder.RenameColumn(
                name: "regionid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "region_id");

            migrationBuilder.RenameColumn(
                name: "receiptrefno",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "receipt_ref_no");

            migrationBuilder.RenameColumn(
                name: "prvconsumerid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "prv_consumer_id");

            migrationBuilder.RenameColumn(
                name: "paymentmode",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "payment_mode");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionyear",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "payment_collection_year");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionstatus",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "payment_collection_status");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionmonth",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "payment_collection_month");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "payment_collection_id");

            migrationBuilder.RenameColumn(
                name: "paymentcollectiondate",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "payment_collection_date");

            migrationBuilder.RenameColumn(
                name: "payableamount",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "payable_amount");

            migrationBuilder.RenameColumn(
                name: "paidamount",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "paid_amount");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "iscancelled",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "is_cancelled");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "dueamount",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "due_amount");

            migrationBuilder.RenameColumn(
                name: "draweebank",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "drawee_bank");

            migrationBuilder.RenameColumn(
                name: "divisionid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "division_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "circleid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "circle_id");

            migrationBuilder.RenameColumn(
                name: "chequeno",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "cheque_no");

            migrationBuilder.RenameColumn(
                name: "chequedate",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "cheque_date");

            migrationBuilder.RenameColumn(
                name: "cancelreasonid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "cancel_reason_id");

            migrationBuilder.RenameColumn(
                name: "cancelreason",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "cancel_reason");

            migrationBuilder.RenameColumn(
                name: "cancelotherreason",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "cancel_other_reason");

            migrationBuilder.RenameColumn(
                name: "cancelledby",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "cancelled_by");

            migrationBuilder.RenameColumn(
                name: "billrefid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "bill_refid");

            migrationBuilder.RenameColumn(
                name: "billinggroupid",
                schema: "trans",
                table: "payment_collection_archival",
                newName: "billing_group_id");

            migrationBuilder.RenameColumn(
                name: "utilitytype",
                schema: "trans",
                table: "payment_collection",
                newName: "utility_type");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "payment_collection",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "payment_collection",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "trasactionno",
                schema: "trans",
                table: "payment_collection",
                newName: "trasaction_no");

            migrationBuilder.RenameColumn(
                name: "trasactiondate",
                schema: "trans",
                table: "payment_collection",
                newName: "trasaction_date");

            migrationBuilder.RenameColumn(
                name: "subdivisionid",
                schema: "trans",
                table: "payment_collection",
                newName: "sub_division_id");

            migrationBuilder.RenameColumn(
                name: "sectionid",
                schema: "trans",
                table: "payment_collection",
                newName: "section_id");

            migrationBuilder.RenameColumn(
                name: "regionid",
                schema: "trans",
                table: "payment_collection",
                newName: "region_id");

            migrationBuilder.RenameColumn(
                name: "receiptrefno",
                schema: "trans",
                table: "payment_collection",
                newName: "receipt_refno");

            migrationBuilder.RenameColumn(
                name: "prvconsumerid",
                schema: "trans",
                table: "payment_collection",
                newName: "prv_consumer_id");

            migrationBuilder.RenameColumn(
                name: "paymentmode",
                schema: "trans",
                table: "payment_collection",
                newName: "payment_mode");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionyear",
                schema: "trans",
                table: "payment_collection",
                newName: "payment_collection_year");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionstatus",
                schema: "trans",
                table: "payment_collection",
                newName: "payment_collection_status");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionmonth",
                schema: "trans",
                table: "payment_collection",
                newName: "payment_collection_month");

            migrationBuilder.RenameColumn(
                name: "paymentcollectiondate",
                schema: "trans",
                table: "payment_collection",
                newName: "payment_collection_date");

            migrationBuilder.RenameColumn(
                name: "payableamount",
                schema: "trans",
                table: "payment_collection",
                newName: "payable_amount");

            migrationBuilder.RenameColumn(
                name: "paidamount",
                schema: "trans",
                table: "payment_collection",
                newName: "paid_amount");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "payment_collection",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "payment_collection",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "trans",
                table: "payment_collection",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "trans",
                table: "payment_collection",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "dueamount",
                schema: "trans",
                table: "payment_collection",
                newName: "due_amount");

            migrationBuilder.RenameColumn(
                name: "draweebank",
                schema: "trans",
                table: "payment_collection",
                newName: "drawee_bank");

            migrationBuilder.RenameColumn(
                name: "divisionid",
                schema: "trans",
                table: "payment_collection",
                newName: "division_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "payment_collection",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "payment_collection",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "trans",
                table: "payment_collection",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "circleid",
                schema: "trans",
                table: "payment_collection",
                newName: "circle_id");

            migrationBuilder.RenameColumn(
                name: "chequeno",
                schema: "trans",
                table: "payment_collection",
                newName: "cheque_no");

            migrationBuilder.RenameColumn(
                name: "chequedate",
                schema: "trans",
                table: "payment_collection",
                newName: "cheque_date");

            migrationBuilder.RenameColumn(
                name: "cancelreasonid",
                schema: "trans",
                table: "payment_collection",
                newName: "cancel_reason_id");

            migrationBuilder.RenameColumn(
                name: "cancelreason",
                schema: "trans",
                table: "payment_collection",
                newName: "cancel_reason");

            migrationBuilder.RenameColumn(
                name: "cancelotherreason",
                schema: "trans",
                table: "payment_collection",
                newName: "cancel_other_reason");

            migrationBuilder.RenameColumn(
                name: "billrefid",
                schema: "trans",
                table: "payment_collection",
                newName: "bill_refid");

            migrationBuilder.RenameColumn(
                name: "billinggroupid",
                schema: "trans",
                table: "payment_collection",
                newName: "billing_group_id");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionid",
                schema: "trans",
                table: "payment_collection",
                newName: "payment_collection_id");

            migrationBuilder.RenameIndex(
                name: "IX_paymentcollection_fileid",
                schema: "trans",
                table: "payment_collection",
                newName: "IX_payment_collection_fileid");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "totaladjustmentamount",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "total_adjustment_amount");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentid",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionid",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "payment_collection_id");

            migrationBuilder.RenameColumn(
                name: "paymentadjustmentdate",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "payment_adjustment_date");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessid",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "monthly_payment_process_id");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessdetailid",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "monthly_payment_process_detail_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "iscancelled",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "is_cancelled");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "componentpaidamount",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "component_paid_amount");

            migrationBuilder.RenameColumn(
                name: "componentdueamount",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "component_due_amount");

            migrationBuilder.RenameColumn(
                name: "componentamount",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "component_amount");

            migrationBuilder.RenameColumn(
                name: "cancelreasonid",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "cancel_reason_id");

            migrationBuilder.RenameColumn(
                name: "cancelreason",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "cancel_reason");

            migrationBuilder.RenameColumn(
                name: "cancelledby",
                schema: "trans",
                table: "monthly_payment_process_detail_archival",
                newName: "cancelled_by");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "totaladjustmentamount",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "total_adjustment_amount");

            migrationBuilder.RenameColumn(
                name: "tariffcomponentid",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "tariff_component_id");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "paymentprocessstatus",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "payment_process_status");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionid",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "payment_collection_id");

            migrationBuilder.RenameColumn(
                name: "paymentadjustmentdate",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "payment_adjustment_date");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessid",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "monthly_payment_process_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "componentpaidamount",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "component_paid_amount");

            migrationBuilder.RenameColumn(
                name: "componentdueamount",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "component_due_amount");

            migrationBuilder.RenameColumn(
                name: "componentamount",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "component_amount");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessdetailid",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "monthly_payment_process_detail_id");

            migrationBuilder.RenameIndex(
                name: "IX_monthlypaymentprocessdetail_monthlypaymentprocessid",
                schema: "trans",
                table: "monthly_payment_process_detail",
                newName: "IX_monthly_payment_process_detail_monthly_payment_process_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "totaladjustmentamount",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "total_adjustment_amount");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "subdivisionid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "sub_division_id");

            migrationBuilder.RenameColumn(
                name: "sectionid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "section_id");

            migrationBuilder.RenameColumn(
                name: "regionid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "region_id");

            migrationBuilder.RenameColumn(
                name: "paymentprocessstatus",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "payment_process_status");

            migrationBuilder.RenameColumn(
                name: "paymentprocessdate",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "payment_process_date");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "payment_collection_id");

            migrationBuilder.RenameColumn(
                name: "payableamount",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "payable_amount");

            migrationBuilder.RenameColumn(
                name: "paidamount",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "paid_amount");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessyear",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "monthly_payment_process_year");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessmonth",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "monthly_payment_process_month");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "monthly_payment_process_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "iscancelled",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "is_cancelled");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "dueamount",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "due_amount");

            migrationBuilder.RenameColumn(
                name: "divisionid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "division_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "circleid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "circle_id");

            migrationBuilder.RenameColumn(
                name: "cancelreasonid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "cancel_reason_id");

            migrationBuilder.RenameColumn(
                name: "cancelreason",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "cancel_reason");

            migrationBuilder.RenameColumn(
                name: "cancelledby",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "cancelled_by");

            migrationBuilder.RenameColumn(
                name: "billinggroupid",
                schema: "trans",
                table: "monthly_payment_process_archival",
                newName: "billing_group_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "totaladjustmentamount",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "total_adjustment_amount");

            migrationBuilder.RenameColumn(
                name: "tariffcategoryid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "tariff_category_id");

            migrationBuilder.RenameColumn(
                name: "subdivisionid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "sub_division_id");

            migrationBuilder.RenameColumn(
                name: "sectionid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "section_id");

            migrationBuilder.RenameColumn(
                name: "regionid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "region_id");

            migrationBuilder.RenameColumn(
                name: "paymentprocessstatus",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "payment_process_status");

            migrationBuilder.RenameColumn(
                name: "paymentprocessdate",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "payment_process_date");

            migrationBuilder.RenameColumn(
                name: "paymentcollectionid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "payment_collection_id");

            migrationBuilder.RenameColumn(
                name: "payableamount",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "payable_amount");

            migrationBuilder.RenameColumn(
                name: "paidamount",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "paid_amount");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessyear",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "monthly_payment_process_year");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessmonth",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "monthly_payment_process_month");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "dueamount",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "due_amount");

            migrationBuilder.RenameColumn(
                name: "divisionid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "division_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "consumerid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "consumer_id");

            migrationBuilder.RenameColumn(
                name: "circleid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "circle_id");

            migrationBuilder.RenameColumn(
                name: "billinggroupid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "billing_group_id");

            migrationBuilder.RenameColumn(
                name: "monthlypaymentprocessid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "monthly_payment_process_id");

            migrationBuilder.RenameIndex(
                name: "IX_monthlypaymentprocess_paymentcollectionid",
                schema: "trans",
                table: "monthly_payment_process",
                newName: "IX_monthly_payment_process_payment_collection_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "meterserialno",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "meter_serial_no");

            migrationBuilder.RenameColumn(
                name: "mdkwimpts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_impts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp8ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp8ts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp8",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp8");

            migrationBuilder.RenameColumn(
                name: "mdkwimp7ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp7ts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp7",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp7");

            migrationBuilder.RenameColumn(
                name: "mdkwimp6ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp6ts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp6",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp6");

            migrationBuilder.RenameColumn(
                name: "mdkwimp5ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp5ts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp5",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp5");

            migrationBuilder.RenameColumn(
                name: "mdkwimp4ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp4ts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp4",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp4");

            migrationBuilder.RenameColumn(
                name: "mdkwimp3ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp3ts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp3",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp3");

            migrationBuilder.RenameColumn(
                name: "mdkwimp2ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp2ts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp2",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp2");

            migrationBuilder.RenameColumn(
                name: "mdkwimp1ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp1ts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp1",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp1");

            migrationBuilder.RenameColumn(
                name: "mdkwimp",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_imp");

            migrationBuilder.RenameColumn(
                name: "mdkwexpts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_expts");

            migrationBuilder.RenameColumn(
                name: "mdkwexp",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkw_exp");

            migrationBuilder.RenameColumn(
                name: "mdkvaimpts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_impts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp8ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp8ts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp8",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp8");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp7ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp7ts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp7",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp7");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp6ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp6ts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp6",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp6");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp5ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp5ts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp5",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp5");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp4ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp4ts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp4",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp4");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp3ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp3ts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp3",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp3");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp2ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp2ts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp2",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp2");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp1ts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp1ts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp1",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp1");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_imp");

            migrationBuilder.RenameColumn(
                name: "mdkvaexpts",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_expts");

            migrationBuilder.RenameColumn(
                name: "mdkvaexp",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "mdkva_exp");

            migrationBuilder.RenameColumn(
                name: "kwhvalueactualpwr",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_value_actual_pwr");

            migrationBuilder.RenameColumn(
                name: "kwhimp8",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_imp8");

            migrationBuilder.RenameColumn(
                name: "kwhimp7",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_imp7");

            migrationBuilder.RenameColumn(
                name: "kwhimp6",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_imp6");

            migrationBuilder.RenameColumn(
                name: "kwhimp5",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_imp5");

            migrationBuilder.RenameColumn(
                name: "kwhimp4",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_imp4");

            migrationBuilder.RenameColumn(
                name: "kwhimp3",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_imp3");

            migrationBuilder.RenameColumn(
                name: "kwhimp2",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_imp2");

            migrationBuilder.RenameColumn(
                name: "kwhimp1",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_imp1");

            migrationBuilder.RenameColumn(
                name: "kwhimp",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_imp");

            migrationBuilder.RenameColumn(
                name: "kwhexp",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kwh_exp");

            migrationBuilder.RenameColumn(
                name: "kvarhq4",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvar_hq4");

            migrationBuilder.RenameColumn(
                name: "kvarhq3",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvar_hq3");

            migrationBuilder.RenameColumn(
                name: "kvarhq2",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvar_hq2");

            migrationBuilder.RenameColumn(
                name: "kvarhq1",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvar_hq1");

            migrationBuilder.RenameColumn(
                name: "kvahvalueapparentpwr",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_value_apparent_pwr");

            migrationBuilder.RenameColumn(
                name: "kvahimp8",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_imp8");

            migrationBuilder.RenameColumn(
                name: "kvahimp7",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_imp7");

            migrationBuilder.RenameColumn(
                name: "kvahimp6",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_imp6");

            migrationBuilder.RenameColumn(
                name: "kvahimp5",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_imp5");

            migrationBuilder.RenameColumn(
                name: "kvahimp4",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_imp4");

            migrationBuilder.RenameColumn(
                name: "kvahimp3",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_imp3");

            migrationBuilder.RenameColumn(
                name: "kvahimp2",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_imp2");

            migrationBuilder.RenameColumn(
                name: "kvahimp1",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_imp1");

            migrationBuilder.RenameColumn(
                name: "kvahimp",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_imp");

            migrationBuilder.RenameColumn(
                name: "kvahexp",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "kvah_exp");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "meterreadingthreephaseid",
                schema: "trans",
                table: "meter_reading_three_phase",
                newName: "meter_reading_three_phase_id");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "meterserialno",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "meter_serial_no");

            migrationBuilder.RenameColumn(
                name: "mdkwimpts",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "mdkw_impts");

            migrationBuilder.RenameColumn(
                name: "mdkwimp",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "mdkw_imp");

            migrationBuilder.RenameColumn(
                name: "mdkwexpts",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "mdkw_expts");

            migrationBuilder.RenameColumn(
                name: "mdkwexp",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "mdkw_exp");

            migrationBuilder.RenameColumn(
                name: "mdkvaimpts",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "mdkva_impts");

            migrationBuilder.RenameColumn(
                name: "mdkvaimp",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "mdkva_imp");

            migrationBuilder.RenameColumn(
                name: "mdkvaexpts",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "mdkva_expts");

            migrationBuilder.RenameColumn(
                name: "mdkvaexp",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "mdkva_exp");

            migrationBuilder.RenameColumn(
                name: "kwhvalueactualpwr",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_value_actual_pwr");

            migrationBuilder.RenameColumn(
                name: "kwhimp8",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_imp8");

            migrationBuilder.RenameColumn(
                name: "kwhimp7",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_imp7");

            migrationBuilder.RenameColumn(
                name: "kwhimp6",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_imp6");

            migrationBuilder.RenameColumn(
                name: "kwhimp5",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_imp5");

            migrationBuilder.RenameColumn(
                name: "kwhimp4",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_imp4");

            migrationBuilder.RenameColumn(
                name: "kwhimp3",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_imp3");

            migrationBuilder.RenameColumn(
                name: "kwhimp2",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_imp2");

            migrationBuilder.RenameColumn(
                name: "kwhimp1",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_imp1");

            migrationBuilder.RenameColumn(
                name: "kwhimp",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_imp");

            migrationBuilder.RenameColumn(
                name: "kwhexp",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kwh_exp");

            migrationBuilder.RenameColumn(
                name: "kvahvalueapparentpwr",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_value_apparent_pwr");

            migrationBuilder.RenameColumn(
                name: "kvahimp8",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_imp8");

            migrationBuilder.RenameColumn(
                name: "kvahimp7",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_imp7");

            migrationBuilder.RenameColumn(
                name: "kvahimp6",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_imp6");

            migrationBuilder.RenameColumn(
                name: "kvahimp5",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_imp5");

            migrationBuilder.RenameColumn(
                name: "kvahimp4",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_imp4");

            migrationBuilder.RenameColumn(
                name: "kvahimp3",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_imp3");

            migrationBuilder.RenameColumn(
                name: "kvahimp2",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_imp2");

            migrationBuilder.RenameColumn(
                name: "kvahimp1",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_imp1");

            migrationBuilder.RenameColumn(
                name: "kvahimp",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_imp");

            migrationBuilder.RenameColumn(
                name: "kvahexp",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "kvah_exp");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "meterreadingsinglephaseid",
                schema: "trans",
                table: "meter_reading_single_phase",
                newName: "meter_reading_single_phase_id");

            migrationBuilder.RenameColumn(
                name: "validationstatus",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "validation_status");

            migrationBuilder.RenameColumn(
                name: "validationmessage",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "validation_message");

            migrationBuilder.RenameColumn(
                name: "validationdate",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "validation_date");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "servicetype",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "service_type");

            migrationBuilder.RenameColumn(
                name: "reliabilityindex",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "reliability_index");

            migrationBuilder.RenameColumn(
                name: "prvkvahimp",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "prvkvah_imp");

            migrationBuilder.RenameColumn(
                name: "powerfactorrefvalue",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "power_factor_ref_value");

            migrationBuilder.RenameColumn(
                name: "minthresholdlimit",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "min_threshold_limit");

            migrationBuilder.RenameColumn(
                name: "meterreadingyear",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_reading_year");

            migrationBuilder.RenameColumn(
                name: "meterreadingprocessdate",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_reading_process_date");

            migrationBuilder.RenameColumn(
                name: "meterreadingmonth",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_reading_month");

            migrationBuilder.RenameColumn(
                name: "meterphasetype",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_phase_type");

            migrationBuilder.RenameColumn(
                name: "meterpastreadingdate",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_past_reading_date");

            migrationBuilder.RenameColumn(
                name: "meterpastreading",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_past_reading");

            migrationBuilder.RenameColumn(
                name: "meterid",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_id");

            migrationBuilder.RenameColumn(
                name: "metercurrreading",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_curr_reading");

            migrationBuilder.RenameColumn(
                name: "metercurrentreadingddate",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_current_reading_ddate");

            migrationBuilder.RenameColumn(
                name: "meterconsumeunits",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_consume_units");

            migrationBuilder.RenameColumn(
                name: "maxthresholdlimit",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "max_threshold_limit");

            migrationBuilder.RenameColumn(
                name: "kwhvalueactualpwr",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kwh_value_actual_pwr");

            migrationBuilder.RenameColumn(
                name: "kwhimp8",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kwh_imp8");

            migrationBuilder.RenameColumn(
                name: "kwhimp7",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kwh_imp7");

            migrationBuilder.RenameColumn(
                name: "kwhimp6",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kwh_imp6");

            migrationBuilder.RenameColumn(
                name: "kwhimp5",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kwh_imp5");

            migrationBuilder.RenameColumn(
                name: "kwhimp4",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kwh_imp4");

            migrationBuilder.RenameColumn(
                name: "kwhimp3",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kwh_imp3");

            migrationBuilder.RenameColumn(
                name: "kwhimp2",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kwh_imp2");

            migrationBuilder.RenameColumn(
                name: "kwhimp1",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kwh_imp1");

            migrationBuilder.RenameColumn(
                name: "kvahvalueapparentpwr",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_value_apparent_pwr");

            migrationBuilder.RenameColumn(
                name: "kvahimp8",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_imp8");

            migrationBuilder.RenameColumn(
                name: "kvahimp7",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_imp7");

            migrationBuilder.RenameColumn(
                name: "kvahimp6",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_imp6");

            migrationBuilder.RenameColumn(
                name: "kvahimp5",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_imp5");

            migrationBuilder.RenameColumn(
                name: "kvahimp4",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_imp4");

            migrationBuilder.RenameColumn(
                name: "kvahimp3",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_imp3");

            migrationBuilder.RenameColumn(
                name: "kvahimp2",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_imp2");

            migrationBuilder.RenameColumn(
                name: "kvahimp1",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_imp1");

            migrationBuilder.RenameColumn(
                name: "kvahimp",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "kvah_imp");

            migrationBuilder.RenameColumn(
                name: "ismodification",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "is_modification");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "iscancelled",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "is_cancelled");

            migrationBuilder.RenameColumn(
                name: "isassessment",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "is_assessment");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "isaccept",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "is_accept");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "cancelreasonid",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "cancel_reason_id");

            migrationBuilder.RenameColumn(
                name: "cancelreason",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "cancel_reason");

            migrationBuilder.RenameColumn(
                name: "cancelledby",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "cancelled_by");

            migrationBuilder.RenameColumn(
                name: "avgmeterreading",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "avg_meter_reading");

            migrationBuilder.RenameColumn(
                name: "meterreadingid",
                schema: "trans",
                table: "meter_reading_archival",
                newName: "meter_reading_id");

            migrationBuilder.RenameColumn(
                name: "validationstatus",
                schema: "trans",
                table: "meter_reading",
                newName: "validation_status");

            migrationBuilder.RenameColumn(
                name: "validationmessage",
                schema: "trans",
                table: "meter_reading",
                newName: "validation_message");

            migrationBuilder.RenameColumn(
                name: "validationdate",
                schema: "trans",
                table: "meter_reading",
                newName: "validation_date");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "meter_reading",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "meter_reading",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "reliabilityindex",
                schema: "trans",
                table: "meter_reading",
                newName: "reliability_index");

            migrationBuilder.RenameColumn(
                name: "readingobservation",
                schema: "trans",
                table: "meter_reading",
                newName: "reading_observation");

            migrationBuilder.RenameColumn(
                name: "prvkvahimp",
                schema: "trans",
                table: "meter_reading",
                newName: "prvkvah_imp");

            migrationBuilder.RenameColumn(
                name: "powerfactorrefvalue",
                schema: "trans",
                table: "meter_reading",
                newName: "power_factor_ref_value");

            migrationBuilder.RenameColumn(
                name: "minthresholdlimit",
                schema: "trans",
                table: "meter_reading",
                newName: "min_threshold_limit");

            migrationBuilder.RenameColumn(
                name: "meterreadingyear",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_reading_year");

            migrationBuilder.RenameColumn(
                name: "meterreadingprocessdate",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_reading_process_date");

            migrationBuilder.RenameColumn(
                name: "meterreadingmonth",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_reading_month");

            migrationBuilder.RenameColumn(
                name: "meterphasetype",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_phase_type");

            migrationBuilder.RenameColumn(
                name: "meterpastreadingdate",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_past_reading_date");

            migrationBuilder.RenameColumn(
                name: "meterpastreading",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_past_reading");

            migrationBuilder.RenameColumn(
                name: "meterid",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_id");

            migrationBuilder.RenameColumn(
                name: "metercurrreading",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_current_reading");

            migrationBuilder.RenameColumn(
                name: "metercurrentreadingddate",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_current_reading_date");

            migrationBuilder.RenameColumn(
                name: "meterconsumeunits",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_consume_units");

            migrationBuilder.RenameColumn(
                name: "maxthresholdlimit",
                schema: "trans",
                table: "meter_reading",
                newName: "max_threshold_limit");

            migrationBuilder.RenameColumn(
                name: "kwhvalueactualpwr",
                schema: "trans",
                table: "meter_reading",
                newName: "kwh_value_actual_pwr");

            migrationBuilder.RenameColumn(
                name: "kwhimp8",
                schema: "trans",
                table: "meter_reading",
                newName: "kwh_imp8");

            migrationBuilder.RenameColumn(
                name: "kwhimp7",
                schema: "trans",
                table: "meter_reading",
                newName: "kwh_imp7");

            migrationBuilder.RenameColumn(
                name: "kwhimp6",
                schema: "trans",
                table: "meter_reading",
                newName: "kwh_imp6");

            migrationBuilder.RenameColumn(
                name: "kwhimp5",
                schema: "trans",
                table: "meter_reading",
                newName: "kwh_imp5");

            migrationBuilder.RenameColumn(
                name: "kwhimp4",
                schema: "trans",
                table: "meter_reading",
                newName: "kwh_imp4");

            migrationBuilder.RenameColumn(
                name: "kwhimp3",
                schema: "trans",
                table: "meter_reading",
                newName: "kwh_imp3");

            migrationBuilder.RenameColumn(
                name: "kwhimp2",
                schema: "trans",
                table: "meter_reading",
                newName: "kwh_imp2");

            migrationBuilder.RenameColumn(
                name: "kwhimp1",
                schema: "trans",
                table: "meter_reading",
                newName: "kwh_imp1");

            migrationBuilder.RenameColumn(
                name: "kvahvalueapparentpwr",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_value_apparent_pwr");

            migrationBuilder.RenameColumn(
                name: "kvahimp8",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_imp8");

            migrationBuilder.RenameColumn(
                name: "kvahimp7",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_imp7");

            migrationBuilder.RenameColumn(
                name: "kvahimp6",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_imp6");

            migrationBuilder.RenameColumn(
                name: "kvahimp5",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_imp5");

            migrationBuilder.RenameColumn(
                name: "kvahimp4",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_imp4");

            migrationBuilder.RenameColumn(
                name: "kvahimp3",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_imp3");

            migrationBuilder.RenameColumn(
                name: "kvahimp2",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_imp2");

            migrationBuilder.RenameColumn(
                name: "kvahimp1",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_imp1");

            migrationBuilder.RenameColumn(
                name: "kvahimp",
                schema: "trans",
                table: "meter_reading",
                newName: "kvah_imp");

            migrationBuilder.RenameColumn(
                name: "ismodification",
                schema: "trans",
                table: "meter_reading",
                newName: "is_modification");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "meter_reading",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isassessment",
                schema: "trans",
                table: "meter_reading",
                newName: "is_assessment");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "meter_reading",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "isaccept",
                schema: "trans",
                table: "meter_reading",
                newName: "is_accept");

            migrationBuilder.RenameColumn(
                name: "finyearid",
                schema: "trans",
                table: "meter_reading",
                newName: "finyear_id");

            migrationBuilder.RenameColumn(
                name: "finyeardetailid",
                schema: "trans",
                table: "meter_reading",
                newName: "finyear_detail_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "meter_reading",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "meter_reading",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "avgmeterreading",
                schema: "trans",
                table: "meter_reading",
                newName: "avg_meter_reading");

            migrationBuilder.RenameColumn(
                name: "meterreadingid",
                schema: "trans",
                table: "meter_reading",
                newName: "meter_reading_id");

            migrationBuilder.RenameIndex(
                name: "IX_meterreading_meterid_metercurrentreadingddate",
                schema: "trans",
                table: "meter_reading",
                newName: "IX_meter_reading_meter_id_meter_current_reading_date");

            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "trans",
                table: "file_details",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "trans",
                table: "file_details",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "originalfilename",
                schema: "trans",
                table: "file_details",
                newName: "original_file_name");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "trans",
                table: "file_details",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "trans",
                table: "file_details",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "filesize",
                schema: "trans",
                table: "file_details",
                newName: "file_size");

            migrationBuilder.RenameColumn(
                name: "filename",
                schema: "trans",
                table: "file_details",
                newName: "file_name");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "file_details",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "file_details",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "fileid",
                schema: "trans",
                table: "file_details",
                newName: "file_id");

            migrationBuilder.RenameColumn(
                name: "maxid",
                schema: "trans",
                table: "data_counter",
                newName: "max_id");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "trans",
                table: "data_counter",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "trans",
                table: "data_counter",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "datacounterid",
                schema: "trans",
                table: "data_counter",
                newName: "data_counter_id");

            migrationBuilder.CreateIndex(
                name: "idx_schedule_log_customer_id",
                schema: "job",
                table: "schedule_log",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "idx_schedule_log_is_processed",
                schema: "job",
                table: "schedule_log",
                column: "is_processed");

            migrationBuilder.CreateIndex(
                name: "idx_schedule_job_status",
                schema: "job",
                table: "schedule_job",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_schedule_job_type",
                schema: "job",
                table: "schedule_job",
                column: "job_type");

            migrationBuilder.AddForeignKey(
                name: "FK_payment_collection_detail_payment_collection_archival_Payme~",
                schema: "trans",
                table: "payment_collection_detail",
                column: "PaymentcollectionArchivalId",
                principalSchema: "trans",
                principalTable: "payment_collection_archival",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_payment_collection_id",
                schema: "trans",
                table: "payment_collection_detail",
                column: "payment_collection_id",
                principalSchema: "trans",
                principalTable: "payment_collection",
                principalColumn: "payment_collection_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_payment_collection_detail_payment_collection_archival_Payme~",
                schema: "trans",
                table: "payment_collection_detail");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_collection_id",
                schema: "trans",
                table: "payment_collection_detail");

            migrationBuilder.DropIndex(
                name: "idx_schedule_log_customer_id",
                schema: "job",
                table: "schedule_log");

            migrationBuilder.DropIndex(
                name: "idx_schedule_log_is_processed",
                schema: "job",
                table: "schedule_log");

            migrationBuilder.DropIndex(
                name: "idx_schedule_job_status",
                schema: "job",
                table: "schedule_job");

            migrationBuilder.DropIndex(
                name: "idx_schedule_job_type",
                schema: "job",
                table: "schedule_job");

            migrationBuilder.RenameTable(
                name: "payment_posting_detail",
                schema: "trans",
                newName: "paymentpostingdetail",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "payment_posting",
                schema: "trans",
                newName: "paymentposting",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "payment_collection_detail_archival",
                schema: "trans",
                newName: "paymentcollectiondetailarchival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "payment_collection_detail",
                schema: "trans",
                newName: "paymentcollectiondetail",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "payment_collection_archival",
                schema: "trans",
                newName: "paymentcollectionarchival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "payment_collection",
                schema: "trans",
                newName: "paymentcollection",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "monthly_payment_process_detail_archival",
                schema: "trans",
                newName: "monthlypaymentprocessdetailarchival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "monthly_payment_process_detail",
                schema: "trans",
                newName: "monthlypaymentprocessdetail",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "monthly_payment_process_archival",
                schema: "trans",
                newName: "monthlypaymentprocessarchival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "monthly_payment_process",
                schema: "trans",
                newName: "monthlypaymentprocess",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "meter_reading_three_phase",
                schema: "trans",
                newName: "meterreadingthreephase",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "meter_reading_single_phase",
                schema: "trans",
                newName: "meterreadingsinglephase",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "meter_reading_archival",
                schema: "trans",
                newName: "meterreadingarchival",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "meter_reading",
                schema: "trans",
                newName: "meterreading",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "file_details",
                schema: "trans",
                newName: "filedetails",
                newSchema: "trans");

            migrationBuilder.RenameTable(
                name: "data_counter",
                schema: "trans",
                newName: "datacounter",
                newSchema: "trans");

            migrationBuilder.RenameIndex(
                name: "idx_login_user_company_id",
                schema: "security",
                table: "login_user",
                newName: "IX_login_user_company_id");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "tariff_component_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "serial_no",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "serialno");

            migrationBuilder.RenameColumn(
                name: "ref_payment_posting_serialno",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "refpaymentpostingserialno");

            migrationBuilder.RenameColumn(
                name: "ref_payment_posting_detail_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "refpaymentpostingdetailid");

            migrationBuilder.RenameColumn(
                name: "payment_posting_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "paymentpostingid");

            migrationBuilder.RenameColumn(
                name: "parent_ledger_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "parentledgerid");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "ledgerid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "amt_dr",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "amtdr");

            migrationBuilder.RenameColumn(
                name: "amt_cr",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "amtcr");

            migrationBuilder.RenameColumn(
                name: "payment_posting_detail_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "paymentpostingdetailid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_posting_detail_tariff_component_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "IX_paymentpostingdetail_tariffcomponentid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_posting_detail_tariff_category_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "IX_paymentpostingdetail_tariffcategoryid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_posting_detail_payment_posting_id",
                schema: "trans",
                table: "paymentpostingdetail",
                newName: "IX_paymentpostingdetail_paymentpostingid");

            migrationBuilder.RenameColumn(
                name: "voucher_no",
                schema: "trans",
                table: "paymentposting",
                newName: "voucherno");

            migrationBuilder.RenameColumn(
                name: "voucher_date",
                schema: "trans",
                table: "paymentposting",
                newName: "voucherdate");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "paymentposting",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "paymentposting",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "transaction_type",
                schema: "trans",
                table: "paymentposting",
                newName: "transactiontype");

            migrationBuilder.RenameColumn(
                name: "sub_division_id",
                schema: "trans",
                table: "paymentposting",
                newName: "subdivisionid");

            migrationBuilder.RenameColumn(
                name: "ref_voucher_no",
                schema: "trans",
                table: "paymentposting",
                newName: "refvoucherno");

            migrationBuilder.RenameColumn(
                name: "ref_account_posting_id",
                schema: "trans",
                table: "paymentposting",
                newName: "refaccountpostingid");

            migrationBuilder.RenameColumn(
                name: "prefix_type",
                schema: "trans",
                table: "paymentposting",
                newName: "prefixtype");

            migrationBuilder.RenameColumn(
                name: "payment_collection_id",
                schema: "trans",
                table: "paymentposting",
                newName: "paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "is_reveral_entry",
                schema: "trans",
                table: "paymentposting",
                newName: "isreveralentry");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "paymentposting",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "paymentposting",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "fin_yr",
                schema: "trans",
                table: "paymentposting",
                newName: "finyr");

            migrationBuilder.RenameColumn(
                name: "dr_amount",
                schema: "trans",
                table: "paymentposting",
                newName: "dramount");

            migrationBuilder.RenameColumn(
                name: "division_id",
                schema: "trans",
                table: "paymentposting",
                newName: "divisionid");

            migrationBuilder.RenameColumn(
                name: "delete_reason",
                schema: "trans",
                table: "paymentposting",
                newName: "deletereason");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "paymentposting",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "paymentposting",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "cr_amount",
                schema: "trans",
                table: "paymentposting",
                newName: "cramount");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "trans",
                table: "paymentposting",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "billing_year",
                schema: "trans",
                table: "paymentposting",
                newName: "billingyear");

            migrationBuilder.RenameColumn(
                name: "billing_month",
                schema: "trans",
                table: "paymentposting",
                newName: "billingmonth");

            migrationBuilder.RenameColumn(
                name: "billing_group_id",
                schema: "trans",
                table: "paymentposting",
                newName: "billinggroupid");

            migrationBuilder.RenameColumn(
                name: "payment_posting_id",
                schema: "trans",
                table: "paymentposting",
                newName: "paymentpostingid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_posting_payment_collection_id",
                schema: "trans",
                table: "paymentposting",
                newName: "IX_paymentposting_paymentcollectionid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_posting_consumer_id",
                schema: "trans",
                table: "paymentposting",
                newName: "IX_paymentposting_consumerid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_posting_billing_group_id",
                schema: "trans",
                table: "paymentposting",
                newName: "IX_paymentposting_billinggroupid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "trasaction_no",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "trasactionno");

            migrationBuilder.RenameColumn(
                name: "trasaction_date",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "trasactiondate");

            migrationBuilder.RenameColumn(
                name: "payment_receipt_no",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "paymentreceiptno");

            migrationBuilder.RenameColumn(
                name: "payment_mode",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "paymentmode");

            migrationBuilder.RenameColumn(
                name: "payment_collection_year",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "paymentcollectionyear");

            migrationBuilder.RenameColumn(
                name: "payment_collection_status",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "paymentcollectionstatus");

            migrationBuilder.RenameColumn(
                name: "payment_collection_id",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "payment_collection_detail_id",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "paymentcollectiondetailid");

            migrationBuilder.RenameColumn(
                name: "payment_collection_date",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "paymentcollectiondate");

            migrationBuilder.RenameColumn(
                name: "payment_collectio_nmonth",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "paymentcollectionmonth");

            migrationBuilder.RenameColumn(
                name: "payable_amount",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "payableamount");

            migrationBuilder.RenameColumn(
                name: "paid_amount",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "paidamount");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "due_amount",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "dueamount");

            migrationBuilder.RenameColumn(
                name: "drawee_bank",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "draweebank");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "cheque_no",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "chequeno");

            migrationBuilder.RenameColumn(
                name: "cheque_date",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "chequedate");

            migrationBuilder.RenameColumn(
                name: "cancel_reason_id",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "cancelreasonid");

            migrationBuilder.RenameColumn(
                name: "cancel_reason",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "cancelreason");

            migrationBuilder.RenameColumn(
                name: "cancel_other_reason",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "cancelotherreason");

            migrationBuilder.RenameColumn(
                name: "bill_refid",
                schema: "trans",
                table: "paymentcollectiondetailarchival",
                newName: "billrefid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "trasaction_no",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "trasactionno");

            migrationBuilder.RenameColumn(
                name: "trasaction_date",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "trasactiondate");

            migrationBuilder.RenameColumn(
                name: "payment_receipt_no",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "paymentreceiptno");

            migrationBuilder.RenameColumn(
                name: "payment_mode",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "paymentmode");

            migrationBuilder.RenameColumn(
                name: "payment_collection_year",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "paymentcollectionyear");

            migrationBuilder.RenameColumn(
                name: "payment_collection_status",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "paymentcollectionstatus");

            migrationBuilder.RenameColumn(
                name: "payment_collection_month",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "paymentcollectionmonth");

            migrationBuilder.RenameColumn(
                name: "payment_collection_id",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "payment_collection_date",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "paymentcollectiondate");

            migrationBuilder.RenameColumn(
                name: "payable_amount",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "payableamount");

            migrationBuilder.RenameColumn(
                name: "paid_amount",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "paidamount");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "due_amount",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "dueamount");

            migrationBuilder.RenameColumn(
                name: "drawee_bank",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "draweebank");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "cheque_no",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "chequeno");

            migrationBuilder.RenameColumn(
                name: "cheque_date",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "chequedate");

            migrationBuilder.RenameColumn(
                name: "cancel_reason_id",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "cancelreasonid");

            migrationBuilder.RenameColumn(
                name: "cancel_reason",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "cancelreason");

            migrationBuilder.RenameColumn(
                name: "cancel_other_reason",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "cancelotherreason");

            migrationBuilder.RenameColumn(
                name: "bill_refid",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "billrefid");

            migrationBuilder.RenameColumn(
                name: "payment_collection_detail_id",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "paymentcollectiondetailid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_collection_detail_PaymentcollectionArchivalId",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "IX_paymentcollectiondetail_PaymentcollectionArchivalId");

            migrationBuilder.RenameIndex(
                name: "IX_payment_collection_detail_payment_collection_id",
                schema: "trans",
                table: "paymentcollectiondetail",
                newName: "IX_paymentcollectiondetail_paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "utility_type",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "utilitytype");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "trasaction_no",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "trasactionno");

            migrationBuilder.RenameColumn(
                name: "trasaction_date",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "trasactiondate");

            migrationBuilder.RenameColumn(
                name: "sub_division_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "subdivisionid");

            migrationBuilder.RenameColumn(
                name: "section_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "sectionid");

            migrationBuilder.RenameColumn(
                name: "region_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "regionid");

            migrationBuilder.RenameColumn(
                name: "receipt_ref_no",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "receiptrefno");

            migrationBuilder.RenameColumn(
                name: "prv_consumer_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "prvconsumerid");

            migrationBuilder.RenameColumn(
                name: "payment_mode",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "paymentmode");

            migrationBuilder.RenameColumn(
                name: "payment_collection_year",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "paymentcollectionyear");

            migrationBuilder.RenameColumn(
                name: "payment_collection_status",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "paymentcollectionstatus");

            migrationBuilder.RenameColumn(
                name: "payment_collection_month",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "paymentcollectionmonth");

            migrationBuilder.RenameColumn(
                name: "payment_collection_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "payment_collection_date",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "paymentcollectiondate");

            migrationBuilder.RenameColumn(
                name: "payable_amount",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "payableamount");

            migrationBuilder.RenameColumn(
                name: "paid_amount",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "paidamount");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_cancelled",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "iscancelled");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "due_amount",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "dueamount");

            migrationBuilder.RenameColumn(
                name: "drawee_bank",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "draweebank");

            migrationBuilder.RenameColumn(
                name: "division_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "divisionid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "circle_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "circleid");

            migrationBuilder.RenameColumn(
                name: "cheque_no",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "chequeno");

            migrationBuilder.RenameColumn(
                name: "cheque_date",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "chequedate");

            migrationBuilder.RenameColumn(
                name: "cancelled_by",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "cancelledby");

            migrationBuilder.RenameColumn(
                name: "cancel_reason_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "cancelreasonid");

            migrationBuilder.RenameColumn(
                name: "cancel_reason",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "cancelreason");

            migrationBuilder.RenameColumn(
                name: "cancel_other_reason",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "cancelotherreason");

            migrationBuilder.RenameColumn(
                name: "billing_group_id",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "billinggroupid");

            migrationBuilder.RenameColumn(
                name: "bill_refid",
                schema: "trans",
                table: "paymentcollectionarchival",
                newName: "billrefid");

            migrationBuilder.RenameColumn(
                name: "utility_type",
                schema: "trans",
                table: "paymentcollection",
                newName: "utilitytype");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "paymentcollection",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "paymentcollection",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "trasaction_no",
                schema: "trans",
                table: "paymentcollection",
                newName: "trasactionno");

            migrationBuilder.RenameColumn(
                name: "trasaction_date",
                schema: "trans",
                table: "paymentcollection",
                newName: "trasactiondate");

            migrationBuilder.RenameColumn(
                name: "sub_division_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "subdivisionid");

            migrationBuilder.RenameColumn(
                name: "section_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "sectionid");

            migrationBuilder.RenameColumn(
                name: "region_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "regionid");

            migrationBuilder.RenameColumn(
                name: "receipt_refno",
                schema: "trans",
                table: "paymentcollection",
                newName: "receiptrefno");

            migrationBuilder.RenameColumn(
                name: "prv_consumer_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "prvconsumerid");

            migrationBuilder.RenameColumn(
                name: "payment_mode",
                schema: "trans",
                table: "paymentcollection",
                newName: "paymentmode");

            migrationBuilder.RenameColumn(
                name: "payment_collection_year",
                schema: "trans",
                table: "paymentcollection",
                newName: "paymentcollectionyear");

            migrationBuilder.RenameColumn(
                name: "payment_collection_status",
                schema: "trans",
                table: "paymentcollection",
                newName: "paymentcollectionstatus");

            migrationBuilder.RenameColumn(
                name: "payment_collection_month",
                schema: "trans",
                table: "paymentcollection",
                newName: "paymentcollectionmonth");

            migrationBuilder.RenameColumn(
                name: "payment_collection_date",
                schema: "trans",
                table: "paymentcollection",
                newName: "paymentcollectiondate");

            migrationBuilder.RenameColumn(
                name: "payable_amount",
                schema: "trans",
                table: "paymentcollection",
                newName: "payableamount");

            migrationBuilder.RenameColumn(
                name: "paid_amount",
                schema: "trans",
                table: "paymentcollection",
                newName: "paidamount");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "paymentcollection",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "paymentcollection",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "due_amount",
                schema: "trans",
                table: "paymentcollection",
                newName: "dueamount");

            migrationBuilder.RenameColumn(
                name: "drawee_bank",
                schema: "trans",
                table: "paymentcollection",
                newName: "draweebank");

            migrationBuilder.RenameColumn(
                name: "division_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "divisionid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "paymentcollection",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "paymentcollection",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "circle_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "circleid");

            migrationBuilder.RenameColumn(
                name: "cheque_no",
                schema: "trans",
                table: "paymentcollection",
                newName: "chequeno");

            migrationBuilder.RenameColumn(
                name: "cheque_date",
                schema: "trans",
                table: "paymentcollection",
                newName: "chequedate");

            migrationBuilder.RenameColumn(
                name: "cancel_reason_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "cancelreasonid");

            migrationBuilder.RenameColumn(
                name: "cancel_reason",
                schema: "trans",
                table: "paymentcollection",
                newName: "cancelreason");

            migrationBuilder.RenameColumn(
                name: "cancel_other_reason",
                schema: "trans",
                table: "paymentcollection",
                newName: "cancelotherreason");

            migrationBuilder.RenameColumn(
                name: "billing_group_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "billinggroupid");

            migrationBuilder.RenameColumn(
                name: "bill_refid",
                schema: "trans",
                table: "paymentcollection",
                newName: "billrefid");

            migrationBuilder.RenameColumn(
                name: "payment_collection_id",
                schema: "trans",
                table: "paymentcollection",
                newName: "paymentcollectionid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_collection_fileid",
                schema: "trans",
                table: "paymentcollection",
                newName: "IX_paymentcollection_fileid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "total_adjustment_amount",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "totaladjustmentamount");

            migrationBuilder.RenameColumn(
                name: "tariff_component_id",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "payment_collection_id",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "payment_adjustment_date",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "paymentadjustmentdate");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_id",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "monthlypaymentprocessid");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_detail_id",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "monthlypaymentprocessdetailid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_cancelled",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "iscancelled");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "component_paid_amount",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "componentpaidamount");

            migrationBuilder.RenameColumn(
                name: "component_due_amount",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "componentdueamount");

            migrationBuilder.RenameColumn(
                name: "component_amount",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "componentamount");

            migrationBuilder.RenameColumn(
                name: "cancelled_by",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "cancelledby");

            migrationBuilder.RenameColumn(
                name: "cancel_reason_id",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "cancelreasonid");

            migrationBuilder.RenameColumn(
                name: "cancel_reason",
                schema: "trans",
                table: "monthlypaymentprocessdetailarchival",
                newName: "cancelreason");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "total_adjustment_amount",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "totaladjustmentamount");

            migrationBuilder.RenameColumn(
                name: "tariff_component_id",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "tariffcomponentid");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "payment_process_status",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "paymentprocessstatus");

            migrationBuilder.RenameColumn(
                name: "payment_collection_id",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "payment_adjustment_date",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "paymentadjustmentdate");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_id",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "monthlypaymentprocessid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "component_paid_amount",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "componentpaidamount");

            migrationBuilder.RenameColumn(
                name: "component_due_amount",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "componentdueamount");

            migrationBuilder.RenameColumn(
                name: "component_amount",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "componentamount");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_detail_id",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "monthlypaymentprocessdetailid");

            migrationBuilder.RenameIndex(
                name: "IX_monthly_payment_process_detail_monthly_payment_process_id",
                schema: "trans",
                table: "monthlypaymentprocessdetail",
                newName: "IX_monthlypaymentprocessdetail_monthlypaymentprocessid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "total_adjustment_amount",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "totaladjustmentamount");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "sub_division_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "subdivisionid");

            migrationBuilder.RenameColumn(
                name: "section_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "sectionid");

            migrationBuilder.RenameColumn(
                name: "region_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "regionid");

            migrationBuilder.RenameColumn(
                name: "payment_process_status",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "paymentprocessstatus");

            migrationBuilder.RenameColumn(
                name: "payment_process_date",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "paymentprocessdate");

            migrationBuilder.RenameColumn(
                name: "payment_collection_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "payable_amount",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "payableamount");

            migrationBuilder.RenameColumn(
                name: "paid_amount",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "paidamount");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_year",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "monthlypaymentprocessyear");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_month",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "monthlypaymentprocessmonth");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "monthlypaymentprocessid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_cancelled",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "iscancelled");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "due_amount",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "dueamount");

            migrationBuilder.RenameColumn(
                name: "division_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "divisionid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "circle_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "circleid");

            migrationBuilder.RenameColumn(
                name: "cancelled_by",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "cancelledby");

            migrationBuilder.RenameColumn(
                name: "cancel_reason_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "cancelreasonid");

            migrationBuilder.RenameColumn(
                name: "cancel_reason",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "cancelreason");

            migrationBuilder.RenameColumn(
                name: "billing_group_id",
                schema: "trans",
                table: "monthlypaymentprocessarchival",
                newName: "billinggroupid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "total_adjustment_amount",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "totaladjustmentamount");

            migrationBuilder.RenameColumn(
                name: "tariff_category_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "tariffcategoryid");

            migrationBuilder.RenameColumn(
                name: "sub_division_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "subdivisionid");

            migrationBuilder.RenameColumn(
                name: "section_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "sectionid");

            migrationBuilder.RenameColumn(
                name: "region_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "regionid");

            migrationBuilder.RenameColumn(
                name: "payment_process_status",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "paymentprocessstatus");

            migrationBuilder.RenameColumn(
                name: "payment_process_date",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "paymentprocessdate");

            migrationBuilder.RenameColumn(
                name: "payment_collection_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "payable_amount",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "payableamount");

            migrationBuilder.RenameColumn(
                name: "paid_amount",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "paidamount");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_year",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "monthlypaymentprocessyear");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_month",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "monthlypaymentprocessmonth");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "due_amount",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "dueamount");

            migrationBuilder.RenameColumn(
                name: "division_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "divisionid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "consumer_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "consumerid");

            migrationBuilder.RenameColumn(
                name: "circle_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "circleid");

            migrationBuilder.RenameColumn(
                name: "billing_group_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "billinggroupid");

            migrationBuilder.RenameColumn(
                name: "monthly_payment_process_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "monthlypaymentprocessid");

            migrationBuilder.RenameIndex(
                name: "IX_monthly_payment_process_payment_collection_id",
                schema: "trans",
                table: "monthlypaymentprocess",
                newName: "IX_monthlypaymentprocess_paymentcollectionid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "meter_serial_no",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "meterserialno");

            migrationBuilder.RenameColumn(
                name: "mdkw_impts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimpts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp8ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp8ts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp8",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp8");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp7ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp7ts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp7",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp7");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp6ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp6ts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp6",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp6");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp5ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp5ts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp5",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp5");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp4ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp4ts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp4",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp4");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp3ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp3ts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp3",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp3");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp2ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp2ts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp2",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp2");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp1ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp1ts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp1",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp1");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwimp");

            migrationBuilder.RenameColumn(
                name: "mdkw_expts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwexpts");

            migrationBuilder.RenameColumn(
                name: "mdkw_exp",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkwexp");

            migrationBuilder.RenameColumn(
                name: "mdkva_impts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimpts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp8ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp8ts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp8",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp8");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp7ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp7ts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp7",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp7");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp6ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp6ts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp6",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp6");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp5ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp5ts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp5",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp5");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp4ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp4ts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp4",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp4");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp3ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp3ts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp3",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp3");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp2ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp2ts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp2",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp2");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp1ts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp1ts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp1",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp1");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaimp");

            migrationBuilder.RenameColumn(
                name: "mdkva_expts",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaexpts");

            migrationBuilder.RenameColumn(
                name: "mdkva_exp",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "mdkvaexp");

            migrationBuilder.RenameColumn(
                name: "kwh_value_actual_pwr",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhvalueactualpwr");

            migrationBuilder.RenameColumn(
                name: "kwh_imp8",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhimp8");

            migrationBuilder.RenameColumn(
                name: "kwh_imp7",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhimp7");

            migrationBuilder.RenameColumn(
                name: "kwh_imp6",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhimp6");

            migrationBuilder.RenameColumn(
                name: "kwh_imp5",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhimp5");

            migrationBuilder.RenameColumn(
                name: "kwh_imp4",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhimp4");

            migrationBuilder.RenameColumn(
                name: "kwh_imp3",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhimp3");

            migrationBuilder.RenameColumn(
                name: "kwh_imp2",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhimp2");

            migrationBuilder.RenameColumn(
                name: "kwh_imp1",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhimp1");

            migrationBuilder.RenameColumn(
                name: "kwh_imp",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhimp");

            migrationBuilder.RenameColumn(
                name: "kwh_exp",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kwhexp");

            migrationBuilder.RenameColumn(
                name: "kvar_hq4",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvarhq4");

            migrationBuilder.RenameColumn(
                name: "kvar_hq3",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvarhq3");

            migrationBuilder.RenameColumn(
                name: "kvar_hq2",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvarhq2");

            migrationBuilder.RenameColumn(
                name: "kvar_hq1",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvarhq1");

            migrationBuilder.RenameColumn(
                name: "kvah_value_apparent_pwr",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahvalueapparentpwr");

            migrationBuilder.RenameColumn(
                name: "kvah_imp8",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahimp8");

            migrationBuilder.RenameColumn(
                name: "kvah_imp7",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahimp7");

            migrationBuilder.RenameColumn(
                name: "kvah_imp6",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahimp6");

            migrationBuilder.RenameColumn(
                name: "kvah_imp5",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahimp5");

            migrationBuilder.RenameColumn(
                name: "kvah_imp4",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahimp4");

            migrationBuilder.RenameColumn(
                name: "kvah_imp3",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahimp3");

            migrationBuilder.RenameColumn(
                name: "kvah_imp2",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahimp2");

            migrationBuilder.RenameColumn(
                name: "kvah_imp1",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahimp1");

            migrationBuilder.RenameColumn(
                name: "kvah_imp",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahimp");

            migrationBuilder.RenameColumn(
                name: "kvah_exp",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "kvahexp");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "meter_reading_three_phase_id",
                schema: "trans",
                table: "meterreadingthreephase",
                newName: "meterreadingthreephaseid");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "meter_serial_no",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "meterserialno");

            migrationBuilder.RenameColumn(
                name: "mdkw_impts",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "mdkwimpts");

            migrationBuilder.RenameColumn(
                name: "mdkw_imp",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "mdkwimp");

            migrationBuilder.RenameColumn(
                name: "mdkw_expts",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "mdkwexpts");

            migrationBuilder.RenameColumn(
                name: "mdkw_exp",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "mdkwexp");

            migrationBuilder.RenameColumn(
                name: "mdkva_impts",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "mdkvaimpts");

            migrationBuilder.RenameColumn(
                name: "mdkva_imp",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "mdkvaimp");

            migrationBuilder.RenameColumn(
                name: "mdkva_expts",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "mdkvaexpts");

            migrationBuilder.RenameColumn(
                name: "mdkva_exp",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "mdkvaexp");

            migrationBuilder.RenameColumn(
                name: "kwh_value_actual_pwr",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhvalueactualpwr");

            migrationBuilder.RenameColumn(
                name: "kwh_imp8",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhimp8");

            migrationBuilder.RenameColumn(
                name: "kwh_imp7",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhimp7");

            migrationBuilder.RenameColumn(
                name: "kwh_imp6",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhimp6");

            migrationBuilder.RenameColumn(
                name: "kwh_imp5",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhimp5");

            migrationBuilder.RenameColumn(
                name: "kwh_imp4",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhimp4");

            migrationBuilder.RenameColumn(
                name: "kwh_imp3",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhimp3");

            migrationBuilder.RenameColumn(
                name: "kwh_imp2",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhimp2");

            migrationBuilder.RenameColumn(
                name: "kwh_imp1",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhimp1");

            migrationBuilder.RenameColumn(
                name: "kwh_imp",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhimp");

            migrationBuilder.RenameColumn(
                name: "kwh_exp",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kwhexp");

            migrationBuilder.RenameColumn(
                name: "kvah_value_apparent_pwr",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahvalueapparentpwr");

            migrationBuilder.RenameColumn(
                name: "kvah_imp8",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahimp8");

            migrationBuilder.RenameColumn(
                name: "kvah_imp7",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahimp7");

            migrationBuilder.RenameColumn(
                name: "kvah_imp6",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahimp6");

            migrationBuilder.RenameColumn(
                name: "kvah_imp5",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahimp5");

            migrationBuilder.RenameColumn(
                name: "kvah_imp4",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahimp4");

            migrationBuilder.RenameColumn(
                name: "kvah_imp3",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahimp3");

            migrationBuilder.RenameColumn(
                name: "kvah_imp2",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahimp2");

            migrationBuilder.RenameColumn(
                name: "kvah_imp1",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahimp1");

            migrationBuilder.RenameColumn(
                name: "kvah_imp",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahimp");

            migrationBuilder.RenameColumn(
                name: "kvah_exp",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "kvahexp");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "meter_reading_single_phase_id",
                schema: "trans",
                table: "meterreadingsinglephase",
                newName: "meterreadingsinglephaseid");

            migrationBuilder.RenameColumn(
                name: "validation_status",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "validationstatus");

            migrationBuilder.RenameColumn(
                name: "validation_message",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "validationmessage");

            migrationBuilder.RenameColumn(
                name: "validation_date",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "validationdate");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "service_type",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "servicetype");

            migrationBuilder.RenameColumn(
                name: "reliability_index",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "reliabilityindex");

            migrationBuilder.RenameColumn(
                name: "prvkvah_imp",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "prvkvahimp");

            migrationBuilder.RenameColumn(
                name: "power_factor_ref_value",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "powerfactorrefvalue");

            migrationBuilder.RenameColumn(
                name: "min_threshold_limit",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "minthresholdlimit");

            migrationBuilder.RenameColumn(
                name: "meter_reading_year",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "meterreadingyear");

            migrationBuilder.RenameColumn(
                name: "meter_reading_process_date",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "meterreadingprocessdate");

            migrationBuilder.RenameColumn(
                name: "meter_reading_month",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "meterreadingmonth");

            migrationBuilder.RenameColumn(
                name: "meter_phase_type",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "meterphasetype");

            migrationBuilder.RenameColumn(
                name: "meter_past_reading_date",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "meterpastreadingdate");

            migrationBuilder.RenameColumn(
                name: "meter_past_reading",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "meterpastreading");

            migrationBuilder.RenameColumn(
                name: "meter_id",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "meterid");

            migrationBuilder.RenameColumn(
                name: "meter_current_reading_ddate",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "metercurrentreadingddate");

            migrationBuilder.RenameColumn(
                name: "meter_curr_reading",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "metercurrreading");

            migrationBuilder.RenameColumn(
                name: "meter_consume_units",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "meterconsumeunits");

            migrationBuilder.RenameColumn(
                name: "max_threshold_limit",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "maxthresholdlimit");

            migrationBuilder.RenameColumn(
                name: "kwh_value_actual_pwr",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kwhvalueactualpwr");

            migrationBuilder.RenameColumn(
                name: "kwh_imp8",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kwhimp8");

            migrationBuilder.RenameColumn(
                name: "kwh_imp7",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kwhimp7");

            migrationBuilder.RenameColumn(
                name: "kwh_imp6",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kwhimp6");

            migrationBuilder.RenameColumn(
                name: "kwh_imp5",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kwhimp5");

            migrationBuilder.RenameColumn(
                name: "kwh_imp4",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kwhimp4");

            migrationBuilder.RenameColumn(
                name: "kwh_imp3",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kwhimp3");

            migrationBuilder.RenameColumn(
                name: "kwh_imp2",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kwhimp2");

            migrationBuilder.RenameColumn(
                name: "kwh_imp1",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kwhimp1");

            migrationBuilder.RenameColumn(
                name: "kvah_value_apparent_pwr",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahvalueapparentpwr");

            migrationBuilder.RenameColumn(
                name: "kvah_imp8",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahimp8");

            migrationBuilder.RenameColumn(
                name: "kvah_imp7",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahimp7");

            migrationBuilder.RenameColumn(
                name: "kvah_imp6",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahimp6");

            migrationBuilder.RenameColumn(
                name: "kvah_imp5",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahimp5");

            migrationBuilder.RenameColumn(
                name: "kvah_imp4",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahimp4");

            migrationBuilder.RenameColumn(
                name: "kvah_imp3",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahimp3");

            migrationBuilder.RenameColumn(
                name: "kvah_imp2",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahimp2");

            migrationBuilder.RenameColumn(
                name: "kvah_imp1",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahimp1");

            migrationBuilder.RenameColumn(
                name: "kvah_imp",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "kvahimp");

            migrationBuilder.RenameColumn(
                name: "is_modification",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "ismodification");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_cancelled",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "iscancelled");

            migrationBuilder.RenameColumn(
                name: "is_assessment",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "isassessment");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "is_accept",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "isaccept");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "cancelled_by",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "cancelledby");

            migrationBuilder.RenameColumn(
                name: "cancel_reason_id",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "cancelreasonid");

            migrationBuilder.RenameColumn(
                name: "cancel_reason",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "cancelreason");

            migrationBuilder.RenameColumn(
                name: "avg_meter_reading",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "avgmeterreading");

            migrationBuilder.RenameColumn(
                name: "meter_reading_id",
                schema: "trans",
                table: "meterreadingarchival",
                newName: "meterreadingid");

            migrationBuilder.RenameColumn(
                name: "validation_status",
                schema: "trans",
                table: "meterreading",
                newName: "validationstatus");

            migrationBuilder.RenameColumn(
                name: "validation_message",
                schema: "trans",
                table: "meterreading",
                newName: "validationmessage");

            migrationBuilder.RenameColumn(
                name: "validation_date",
                schema: "trans",
                table: "meterreading",
                newName: "validationdate");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "meterreading",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "meterreading",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "reliability_index",
                schema: "trans",
                table: "meterreading",
                newName: "reliabilityindex");

            migrationBuilder.RenameColumn(
                name: "reading_observation",
                schema: "trans",
                table: "meterreading",
                newName: "readingobservation");

            migrationBuilder.RenameColumn(
                name: "prvkvah_imp",
                schema: "trans",
                table: "meterreading",
                newName: "prvkvahimp");

            migrationBuilder.RenameColumn(
                name: "power_factor_ref_value",
                schema: "trans",
                table: "meterreading",
                newName: "powerfactorrefvalue");

            migrationBuilder.RenameColumn(
                name: "min_threshold_limit",
                schema: "trans",
                table: "meterreading",
                newName: "minthresholdlimit");

            migrationBuilder.RenameColumn(
                name: "meter_reading_year",
                schema: "trans",
                table: "meterreading",
                newName: "meterreadingyear");

            migrationBuilder.RenameColumn(
                name: "meter_reading_process_date",
                schema: "trans",
                table: "meterreading",
                newName: "meterreadingprocessdate");

            migrationBuilder.RenameColumn(
                name: "meter_reading_month",
                schema: "trans",
                table: "meterreading",
                newName: "meterreadingmonth");

            migrationBuilder.RenameColumn(
                name: "meter_phase_type",
                schema: "trans",
                table: "meterreading",
                newName: "meterphasetype");

            migrationBuilder.RenameColumn(
                name: "meter_past_reading_date",
                schema: "trans",
                table: "meterreading",
                newName: "meterpastreadingdate");

            migrationBuilder.RenameColumn(
                name: "meter_past_reading",
                schema: "trans",
                table: "meterreading",
                newName: "meterpastreading");

            migrationBuilder.RenameColumn(
                name: "meter_id",
                schema: "trans",
                table: "meterreading",
                newName: "meterid");

            migrationBuilder.RenameColumn(
                name: "meter_current_reading_date",
                schema: "trans",
                table: "meterreading",
                newName: "metercurrentreadingddate");

            migrationBuilder.RenameColumn(
                name: "meter_current_reading",
                schema: "trans",
                table: "meterreading",
                newName: "metercurrreading");

            migrationBuilder.RenameColumn(
                name: "meter_consume_units",
                schema: "trans",
                table: "meterreading",
                newName: "meterconsumeunits");

            migrationBuilder.RenameColumn(
                name: "max_threshold_limit",
                schema: "trans",
                table: "meterreading",
                newName: "maxthresholdlimit");

            migrationBuilder.RenameColumn(
                name: "kwh_value_actual_pwr",
                schema: "trans",
                table: "meterreading",
                newName: "kwhvalueactualpwr");

            migrationBuilder.RenameColumn(
                name: "kwh_imp8",
                schema: "trans",
                table: "meterreading",
                newName: "kwhimp8");

            migrationBuilder.RenameColumn(
                name: "kwh_imp7",
                schema: "trans",
                table: "meterreading",
                newName: "kwhimp7");

            migrationBuilder.RenameColumn(
                name: "kwh_imp6",
                schema: "trans",
                table: "meterreading",
                newName: "kwhimp6");

            migrationBuilder.RenameColumn(
                name: "kwh_imp5",
                schema: "trans",
                table: "meterreading",
                newName: "kwhimp5");

            migrationBuilder.RenameColumn(
                name: "kwh_imp4",
                schema: "trans",
                table: "meterreading",
                newName: "kwhimp4");

            migrationBuilder.RenameColumn(
                name: "kwh_imp3",
                schema: "trans",
                table: "meterreading",
                newName: "kwhimp3");

            migrationBuilder.RenameColumn(
                name: "kwh_imp2",
                schema: "trans",
                table: "meterreading",
                newName: "kwhimp2");

            migrationBuilder.RenameColumn(
                name: "kwh_imp1",
                schema: "trans",
                table: "meterreading",
                newName: "kwhimp1");

            migrationBuilder.RenameColumn(
                name: "kvah_value_apparent_pwr",
                schema: "trans",
                table: "meterreading",
                newName: "kvahvalueapparentpwr");

            migrationBuilder.RenameColumn(
                name: "kvah_imp8",
                schema: "trans",
                table: "meterreading",
                newName: "kvahimp8");

            migrationBuilder.RenameColumn(
                name: "kvah_imp7",
                schema: "trans",
                table: "meterreading",
                newName: "kvahimp7");

            migrationBuilder.RenameColumn(
                name: "kvah_imp6",
                schema: "trans",
                table: "meterreading",
                newName: "kvahimp6");

            migrationBuilder.RenameColumn(
                name: "kvah_imp5",
                schema: "trans",
                table: "meterreading",
                newName: "kvahimp5");

            migrationBuilder.RenameColumn(
                name: "kvah_imp4",
                schema: "trans",
                table: "meterreading",
                newName: "kvahimp4");

            migrationBuilder.RenameColumn(
                name: "kvah_imp3",
                schema: "trans",
                table: "meterreading",
                newName: "kvahimp3");

            migrationBuilder.RenameColumn(
                name: "kvah_imp2",
                schema: "trans",
                table: "meterreading",
                newName: "kvahimp2");

            migrationBuilder.RenameColumn(
                name: "kvah_imp1",
                schema: "trans",
                table: "meterreading",
                newName: "kvahimp1");

            migrationBuilder.RenameColumn(
                name: "kvah_imp",
                schema: "trans",
                table: "meterreading",
                newName: "kvahimp");

            migrationBuilder.RenameColumn(
                name: "is_modification",
                schema: "trans",
                table: "meterreading",
                newName: "ismodification");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "meterreading",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_assessment",
                schema: "trans",
                table: "meterreading",
                newName: "isassessment");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "meterreading",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "is_accept",
                schema: "trans",
                table: "meterreading",
                newName: "isaccept");

            migrationBuilder.RenameColumn(
                name: "finyear_id",
                schema: "trans",
                table: "meterreading",
                newName: "finyearid");

            migrationBuilder.RenameColumn(
                name: "finyear_detail_id",
                schema: "trans",
                table: "meterreading",
                newName: "finyeardetailid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "meterreading",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "meterreading",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "avg_meter_reading",
                schema: "trans",
                table: "meterreading",
                newName: "avgmeterreading");

            migrationBuilder.RenameColumn(
                name: "meter_reading_id",
                schema: "trans",
                table: "meterreading",
                newName: "meterreadingid");

            migrationBuilder.RenameIndex(
                name: "IX_meter_reading_meter_id_meter_current_reading_date",
                schema: "trans",
                table: "meterreading",
                newName: "IX_meterreading_meterid_metercurrentreadingddate");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "trans",
                table: "filedetails",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "trans",
                table: "filedetails",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "original_file_name",
                schema: "trans",
                table: "filedetails",
                newName: "originalfilename");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "trans",
                table: "filedetails",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "trans",
                table: "filedetails",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "file_size",
                schema: "trans",
                table: "filedetails",
                newName: "filesize");

            migrationBuilder.RenameColumn(
                name: "file_name",
                schema: "trans",
                table: "filedetails",
                newName: "filename");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "filedetails",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "filedetails",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "file_id",
                schema: "trans",
                table: "filedetails",
                newName: "fileid");

            migrationBuilder.RenameColumn(
                name: "max_id",
                schema: "trans",
                table: "datacounter",
                newName: "maxid");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "trans",
                table: "datacounter",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "trans",
                table: "datacounter",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "data_counter_id",
                schema: "trans",
                table: "datacounter",
                newName: "datacounterid");

            migrationBuilder.AddForeignKey(
                name: "FK_paymentcollectiondetail_paymentcollection_paymentcollection~",
                schema: "trans",
                table: "paymentcollectiondetail",
                column: "paymentcollectionid",
                principalSchema: "trans",
                principalTable: "paymentcollection",
                principalColumn: "paymentcollectionid");

            migrationBuilder.AddForeignKey(
                name: "FK_paymentcollectiondetail_paymentcollectionarchival_Paymentco~",
                schema: "trans",
                table: "paymentcollectiondetail",
                column: "PaymentcollectionArchivalId",
                principalSchema: "trans",
                principalTable: "paymentcollectionarchival",
                principalColumn: "id");
        }
    }
}
