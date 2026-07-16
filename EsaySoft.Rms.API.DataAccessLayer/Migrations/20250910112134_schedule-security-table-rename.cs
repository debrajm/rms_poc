using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class schedulesecuritytablerename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "userrole_pkey",
                schema: "security",
                table: "userrole");

            migrationBuilder.DropIndex(
                name: "IX_userrole_userid",
                schema: "security",
                table: "userrole");

            migrationBuilder.DropPrimaryKey(
                name: "usermoduleid_pkey",
                schema: "security",
                table: "usermodule");

            migrationBuilder.DropIndex(
                name: "IX_usermodule_userid",
                schema: "security",
                table: "usermodule");

            migrationBuilder.DropIndex(
                name: "IX_usermenu_userid",
                schema: "security",
                table: "usermenu");

            migrationBuilder.RenameTable(
                name: "userrole",
                schema: "security",
                newName: "user_role",
                newSchema: "security");

            migrationBuilder.RenameTable(
                name: "usermodule",
                schema: "security",
                newName: "user_module",
                newSchema: "security");

            migrationBuilder.RenameTable(
                name: "usermenu",
                schema: "security",
                newName: "user_menu",
                newSchema: "security");

            migrationBuilder.RenameTable(
                name: "uploadedfiledetails",
                schema: "job",
                newName: "uploaded_file_details",
                newSchema: "job");

            migrationBuilder.RenameTable(
                name: "schedulelog",
                schema: "job",
                newName: "schedule_log",
                newSchema: "job");

            migrationBuilder.RenameTable(
                name: "loginuser",
                schema: "security",
                newName: "login_user",
                newSchema: "security");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "security",
                table: "role",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "security",
                table: "role",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "roletype",
                schema: "security",
                table: "role",
                newName: "role_type");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "security",
                table: "role",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "security",
                table: "role",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "security",
                table: "role",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "security",
                table: "role",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "roleid",
                schema: "security",
                table: "role",
                newName: "role_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "security",
                table: "module",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "security",
                table: "module",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "parentid",
                schema: "security",
                table: "module",
                newName: "parent_id");

            migrationBuilder.RenameColumn(
                name: "orderno",
                schema: "security",
                table: "module",
                newName: "order_no");

            migrationBuilder.RenameColumn(
                name: "moduleroute",
                schema: "security",
                table: "module",
                newName: "module_route");

            migrationBuilder.RenameColumn(
                name: "modulename",
                schema: "security",
                table: "module",
                newName: "module_name");

            migrationBuilder.RenameColumn(
                name: "moduledesc",
                schema: "security",
                table: "module",
                newName: "module_desc");

            migrationBuilder.RenameColumn(
                name: "modulecode",
                schema: "security",
                table: "module",
                newName: "module_code");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "security",
                table: "module",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "security",
                table: "module",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "iconname",
                schema: "security",
                table: "module",
                newName: "icon_name");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "security",
                table: "module",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "security",
                table: "module",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "moduleid",
                schema: "security",
                table: "module",
                newName: "module_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "security",
                table: "menu",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "security",
                table: "menu",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "parentmenuid",
                schema: "security",
                table: "menu",
                newName: "parent_menu_id");

            migrationBuilder.RenameColumn(
                name: "moduleid",
                schema: "security",
                table: "menu",
                newName: "module_id");

            migrationBuilder.RenameColumn(
                name: "menuroute",
                schema: "security",
                table: "menu",
                newName: "menu_route");

            migrationBuilder.RenameColumn(
                name: "menuname",
                schema: "security",
                table: "menu",
                newName: "menu_name");

            migrationBuilder.RenameColumn(
                name: "menucode",
                schema: "security",
                table: "menu",
                newName: "menu_code");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "security",
                table: "menu",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "security",
                table: "menu",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "iconname",
                schema: "security",
                table: "menu",
                newName: "icon_name");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "security",
                table: "menu",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "security",
                table: "menu",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "menuid",
                schema: "security",
                table: "menu",
                newName: "menu_id");

            migrationBuilder.RenameIndex(
                name: "IX_menu_moduleid",
                schema: "security",
                table: "menu",
                newName: "IX_menu_module_id");

            migrationBuilder.RenameColumn(
                name: "userid",
                schema: "security",
                table: "user_role",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "security",
                table: "user_role",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "security",
                table: "user_role",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "roleid",
                schema: "security",
                table: "user_role",
                newName: "role_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "security",
                table: "user_role",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "security",
                table: "user_role",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "security",
                table: "user_role",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "security",
                table: "user_role",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "userroleid",
                schema: "security",
                table: "user_role",
                newName: "user_role_id");

            migrationBuilder.RenameIndex(
                name: "IX_userrole_roleid",
                schema: "security",
                table: "user_role",
                newName: "IX_user_role_role_id");

            migrationBuilder.RenameColumn(
                name: "userid",
                schema: "security",
                table: "user_module",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "security",
                table: "user_module",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "security",
                table: "user_module",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "moduleid",
                schema: "security",
                table: "user_module",
                newName: "module_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "security",
                table: "user_module",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "security",
                table: "user_module",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "security",
                table: "user_module",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "security",
                table: "user_module",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "usermoduleid",
                schema: "security",
                table: "user_module",
                newName: "user_module_id");

            migrationBuilder.RenameIndex(
                name: "IX_usermodule_moduleid",
                schema: "security",
                table: "user_module",
                newName: "IX_user_module_module_id");

            migrationBuilder.RenameColumn(
                name: "userid",
                schema: "security",
                table: "user_menu",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "security",
                table: "user_menu",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "security",
                table: "user_menu",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "menuid",
                schema: "security",
                table: "user_menu",
                newName: "menu_id");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "security",
                table: "user_menu",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "security",
                table: "user_menu",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "security",
                table: "user_menu",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "security",
                table: "user_menu",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "usermenuid",
                schema: "security",
                table: "user_menu",
                newName: "user_menu_id");

            migrationBuilder.RenameIndex(
                name: "IX_usermenu_menuid",
                schema: "security",
                table: "user_menu",
                newName: "IX_user_menu_menu_id");

            migrationBuilder.RenameColumn(
                name: "uploadedat",
                schema: "job",
                table: "uploaded_file_details",
                newName: "uploaded_at");

            migrationBuilder.RenameColumn(
                name: "totalrecord",
                schema: "job",
                table: "uploaded_file_details",
                newName: "total_record");

            migrationBuilder.RenameColumn(
                name: "totalinserted",
                schema: "job",
                table: "uploaded_file_details",
                newName: "total_inserted");

            migrationBuilder.RenameColumn(
                name: "originalfilename",
                schema: "job",
                table: "uploaded_file_details",
                newName: "original_filename");

            migrationBuilder.RenameColumn(
                name: "fileutilitytype",
                schema: "job",
                table: "uploaded_file_details",
                newName: "file_utility_type");

            migrationBuilder.RenameColumn(
                name: "filesize",
                schema: "job",
                table: "uploaded_file_details",
                newName: "file_size");

            migrationBuilder.RenameColumn(
                name: "filepath",
                schema: "job",
                table: "uploaded_file_details",
                newName: "file_path");

            migrationBuilder.RenameColumn(
                name: "filename",
                schema: "job",
                table: "uploaded_file_details",
                newName: "file_name");

            migrationBuilder.RenameColumn(
                name: "resultdata",
                schema: "job",
                table: "schedule_log",
                newName: "result_data");

            migrationBuilder.RenameColumn(
                name: "processedon",
                schema: "job",
                table: "schedule_log",
                newName: "processed_on");

            migrationBuilder.RenameColumn(
                name: "processcraetiondetailid",
                schema: "job",
                table: "schedule_log",
                newName: "process_craetion_detail_id");

            migrationBuilder.RenameColumn(
                name: "postcompletenotifyparams",
                schema: "job",
                table: "schedule_log",
                newName: "post_complete_notify_params");

            migrationBuilder.RenameColumn(
                name: "parentschedulelogid",
                schema: "job",
                table: "schedule_log",
                newName: "parent_schedule_log_id");

            migrationBuilder.RenameColumn(
                name: "methodtype",
                schema: "job",
                table: "schedule_log",
                newName: "method_type");

            migrationBuilder.RenameColumn(
                name: "logmessage",
                schema: "job",
                table: "schedule_log",
                newName: "log_message");

            migrationBuilder.RenameColumn(
                name: "isprocessing",
                schema: "job",
                table: "schedule_log",
                newName: "is_processing");

            migrationBuilder.RenameColumn(
                name: "isprocessed",
                schema: "job",
                table: "schedule_log",
                newName: "is_processed");

            migrationBuilder.RenameColumn(
                name: "iserror",
                schema: "job",
                table: "schedule_log",
                newName: "is_error");

            migrationBuilder.RenameColumn(
                name: "isdiscarded",
                schema: "job",
                table: "schedule_log",
                newName: "is_discarded");

            migrationBuilder.RenameColumn(
                name: "excutionon",
                schema: "job",
                table: "schedule_log",
                newName: "excution_on");

            migrationBuilder.RenameColumn(
                name: "errorlogtrace",
                schema: "job",
                table: "schedule_log",
                newName: "error_log_trace");

            migrationBuilder.RenameColumn(
                name: "customerid",
                schema: "job",
                table: "schedule_log",
                newName: "customer_id");

            migrationBuilder.RenameColumn(
                name: "apiurl",
                schema: "job",
                table: "schedule_log",
                newName: "api_url");

            migrationBuilder.RenameColumn(
                name: "schedulelogid",
                schema: "job",
                table: "schedule_log",
                newName: "schedule_log_id");

            migrationBuilder.RenameIndex(
                name: "IX_schedulelog_processcraetiondetailid",
                schema: "job",
                table: "schedule_log",
                newName: "IX_schedule_log_process_craetion_detail_id");

            migrationBuilder.RenameColumn(
                name: "verificationexpirydate",
                schema: "security",
                table: "login_user",
                newName: "verification_expiry_date");

            migrationBuilder.RenameColumn(
                name: "verificationdate",
                schema: "security",
                table: "login_user",
                newName: "verification_date");

            migrationBuilder.RenameColumn(
                name: "verificationcode",
                schema: "security",
                table: "login_user",
                newName: "verification_code");

            migrationBuilder.RenameColumn(
                name: "username",
                schema: "security",
                table: "login_user",
                newName: "user_name");

            migrationBuilder.RenameColumn(
                name: "updatedon",
                schema: "security",
                table: "login_user",
                newName: "updated_on");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "security",
                table: "login_user",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "refreshtokenexpirytime",
                schema: "security",
                table: "login_user",
                newName: "refresh_token_expiry_time");

            migrationBuilder.RenameColumn(
                name: "refreshtoken",
                schema: "security",
                table: "login_user",
                newName: "refresh_token");

            migrationBuilder.RenameColumn(
                name: "profileimage",
                schema: "security",
                table: "login_user",
                newName: "profile_image");

            migrationBuilder.RenameColumn(
                name: "mobilephone",
                schema: "security",
                table: "login_user",
                newName: "mobile_phone");

            migrationBuilder.RenameColumn(
                name: "lastname",
                schema: "security",
                table: "login_user",
                newName: "last_name");

            migrationBuilder.RenameColumn(
                name: "languagecode",
                schema: "security",
                table: "login_user",
                newName: "language_code");

            migrationBuilder.RenameColumn(
                name: "issystemuser",
                schema: "security",
                table: "login_user",
                newName: "is_system_user");

            migrationBuilder.RenameColumn(
                name: "issuperadmin",
                schema: "security",
                table: "login_user",
                newName: "is_superadmin");

            migrationBuilder.RenameColumn(
                name: "isforcepasswordreset",
                schema: "security",
                table: "login_user",
                newName: "is_force_password_reset");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "security",
                table: "login_user",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "security",
                table: "login_user",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "firstname",
                schema: "security",
                table: "login_user",
                newName: "first_name");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "security",
                table: "login_user",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "security",
                table: "login_user",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "companyid",
                schema: "security",
                table: "login_user",
                newName: "company_id");

            migrationBuilder.RenameColumn(
                name: "adminhierarchyid",
                schema: "security",
                table: "login_user",
                newName: "admin_hierarchy_id");

            migrationBuilder.RenameColumn(
                name: "userid",
                schema: "security",
                table: "login_user",
                newName: "user_id");

            migrationBuilder.RenameIndex(
                name: "IX_loginuser_companyid",
                schema: "security",
                table: "login_user",
                newName: "IX_login_user_company_id");

            migrationBuilder.RenameIndex(
                name: "IX_loginuser_adminhierarchyid",
                schema: "security",
                table: "login_user",
                newName: "IX_login_user_admin_hierarchy_id");

            migrationBuilder.AddColumn<long>(
                name: "category_id",
                schema: "master",
                table: "tariffcategory",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "user_role_pkey",
                schema: "security",
                table: "user_role",
                column: "user_role_id");

            migrationBuilder.AddPrimaryKey(
                name: "user_moduleid_pkey",
                schema: "security",
                table: "user_module",
                column: "user_module_id");

            migrationBuilder.CreateIndex(
                name: "userrole_userid_roleid_ukkey",
                schema: "security",
                table: "user_role",
                columns: new[] { "user_id", "role_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "usermodule_userid_moduleid_ukkey",
                schema: "security",
                table: "user_module",
                columns: new[] { "user_id", "module_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "usermenu_userid_menuid_ukkey",
                schema: "security",
                table: "user_menu",
                columns: new[] { "user_id", "menu_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "user_role_pkey",
                schema: "security",
                table: "user_role");

            migrationBuilder.DropIndex(
                name: "userrole_userid_roleid_ukkey",
                schema: "security",
                table: "user_role");

            migrationBuilder.DropPrimaryKey(
                name: "user_moduleid_pkey",
                schema: "security",
                table: "user_module");

            migrationBuilder.DropIndex(
                name: "usermodule_userid_moduleid_ukkey",
                schema: "security",
                table: "user_module");

            migrationBuilder.DropIndex(
                name: "usermenu_userid_menuid_ukkey",
                schema: "security",
                table: "user_menu");

            migrationBuilder.DropColumn(
                name: "category_id",
                schema: "master",
                table: "tariffcategory");

            migrationBuilder.RenameTable(
                name: "user_role",
                schema: "security",
                newName: "userrole",
                newSchema: "security");

            migrationBuilder.RenameTable(
                name: "user_module",
                schema: "security",
                newName: "usermodule",
                newSchema: "security");

            migrationBuilder.RenameTable(
                name: "user_menu",
                schema: "security",
                newName: "usermenu",
                newSchema: "security");

            migrationBuilder.RenameTable(
                name: "uploaded_file_details",
                schema: "job",
                newName: "uploadedfiledetails",
                newSchema: "job");

            migrationBuilder.RenameTable(
                name: "schedule_log",
                schema: "job",
                newName: "schedulelog",
                newSchema: "job");

            migrationBuilder.RenameTable(
                name: "login_user",
                schema: "security",
                newName: "loginuser",
                newSchema: "security");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "security",
                table: "role",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "security",
                table: "role",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "role_type",
                schema: "security",
                table: "role",
                newName: "roletype");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "security",
                table: "role",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "security",
                table: "role",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "security",
                table: "role",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "security",
                table: "role",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "role_id",
                schema: "security",
                table: "role",
                newName: "roleid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "security",
                table: "module",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "security",
                table: "module",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "parent_id",
                schema: "security",
                table: "module",
                newName: "parentid");

            migrationBuilder.RenameColumn(
                name: "order_no",
                schema: "security",
                table: "module",
                newName: "orderno");

            migrationBuilder.RenameColumn(
                name: "module_route",
                schema: "security",
                table: "module",
                newName: "moduleroute");

            migrationBuilder.RenameColumn(
                name: "module_name",
                schema: "security",
                table: "module",
                newName: "modulename");

            migrationBuilder.RenameColumn(
                name: "module_desc",
                schema: "security",
                table: "module",
                newName: "moduledesc");

            migrationBuilder.RenameColumn(
                name: "module_code",
                schema: "security",
                table: "module",
                newName: "modulecode");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "security",
                table: "module",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "security",
                table: "module",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "icon_name",
                schema: "security",
                table: "module",
                newName: "iconname");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "security",
                table: "module",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "security",
                table: "module",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "module_id",
                schema: "security",
                table: "module",
                newName: "moduleid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "security",
                table: "menu",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "security",
                table: "menu",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "parent_menu_id",
                schema: "security",
                table: "menu",
                newName: "parentmenuid");

            migrationBuilder.RenameColumn(
                name: "module_id",
                schema: "security",
                table: "menu",
                newName: "moduleid");

            migrationBuilder.RenameColumn(
                name: "menu_route",
                schema: "security",
                table: "menu",
                newName: "menuroute");

            migrationBuilder.RenameColumn(
                name: "menu_name",
                schema: "security",
                table: "menu",
                newName: "menuname");

            migrationBuilder.RenameColumn(
                name: "menu_code",
                schema: "security",
                table: "menu",
                newName: "menucode");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "security",
                table: "menu",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "security",
                table: "menu",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "icon_name",
                schema: "security",
                table: "menu",
                newName: "iconname");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "security",
                table: "menu",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "security",
                table: "menu",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "menu_id",
                schema: "security",
                table: "menu",
                newName: "menuid");

            migrationBuilder.RenameIndex(
                name: "IX_menu_module_id",
                schema: "security",
                table: "menu",
                newName: "IX_menu_moduleid");

            migrationBuilder.RenameColumn(
                name: "user_id",
                schema: "security",
                table: "userrole",
                newName: "userid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "security",
                table: "userrole",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "security",
                table: "userrole",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "role_id",
                schema: "security",
                table: "userrole",
                newName: "roleid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "security",
                table: "userrole",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "security",
                table: "userrole",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "security",
                table: "userrole",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "security",
                table: "userrole",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "user_role_id",
                schema: "security",
                table: "userrole",
                newName: "userroleid");

            migrationBuilder.RenameIndex(
                name: "IX_user_role_role_id",
                schema: "security",
                table: "userrole",
                newName: "IX_userrole_roleid");

            migrationBuilder.RenameColumn(
                name: "user_id",
                schema: "security",
                table: "usermodule",
                newName: "userid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "security",
                table: "usermodule",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "security",
                table: "usermodule",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "module_id",
                schema: "security",
                table: "usermodule",
                newName: "moduleid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "security",
                table: "usermodule",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "security",
                table: "usermodule",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "security",
                table: "usermodule",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "security",
                table: "usermodule",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "user_module_id",
                schema: "security",
                table: "usermodule",
                newName: "usermoduleid");

            migrationBuilder.RenameIndex(
                name: "IX_user_module_module_id",
                schema: "security",
                table: "usermodule",
                newName: "IX_usermodule_moduleid");

            migrationBuilder.RenameColumn(
                name: "user_id",
                schema: "security",
                table: "usermenu",
                newName: "userid");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "security",
                table: "usermenu",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "security",
                table: "usermenu",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "menu_id",
                schema: "security",
                table: "usermenu",
                newName: "menuid");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "security",
                table: "usermenu",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "security",
                table: "usermenu",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "security",
                table: "usermenu",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "security",
                table: "usermenu",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "user_menu_id",
                schema: "security",
                table: "usermenu",
                newName: "usermenuid");

            migrationBuilder.RenameIndex(
                name: "IX_user_menu_menu_id",
                schema: "security",
                table: "usermenu",
                newName: "IX_usermenu_menuid");

            migrationBuilder.RenameColumn(
                name: "uploaded_at",
                schema: "job",
                table: "uploadedfiledetails",
                newName: "uploadedat");

            migrationBuilder.RenameColumn(
                name: "total_record",
                schema: "job",
                table: "uploadedfiledetails",
                newName: "totalrecord");

            migrationBuilder.RenameColumn(
                name: "total_inserted",
                schema: "job",
                table: "uploadedfiledetails",
                newName: "totalinserted");

            migrationBuilder.RenameColumn(
                name: "original_filename",
                schema: "job",
                table: "uploadedfiledetails",
                newName: "originalfilename");

            migrationBuilder.RenameColumn(
                name: "file_utility_type",
                schema: "job",
                table: "uploadedfiledetails",
                newName: "fileutilitytype");

            migrationBuilder.RenameColumn(
                name: "file_size",
                schema: "job",
                table: "uploadedfiledetails",
                newName: "filesize");

            migrationBuilder.RenameColumn(
                name: "file_path",
                schema: "job",
                table: "uploadedfiledetails",
                newName: "filepath");

            migrationBuilder.RenameColumn(
                name: "file_name",
                schema: "job",
                table: "uploadedfiledetails",
                newName: "filename");

            migrationBuilder.RenameColumn(
                name: "result_data",
                schema: "job",
                table: "schedulelog",
                newName: "resultdata");

            migrationBuilder.RenameColumn(
                name: "processed_on",
                schema: "job",
                table: "schedulelog",
                newName: "processedon");

            migrationBuilder.RenameColumn(
                name: "process_craetion_detail_id",
                schema: "job",
                table: "schedulelog",
                newName: "processcraetiondetailid");

            migrationBuilder.RenameColumn(
                name: "post_complete_notify_params",
                schema: "job",
                table: "schedulelog",
                newName: "postcompletenotifyparams");

            migrationBuilder.RenameColumn(
                name: "parent_schedule_log_id",
                schema: "job",
                table: "schedulelog",
                newName: "parentschedulelogid");

            migrationBuilder.RenameColumn(
                name: "method_type",
                schema: "job",
                table: "schedulelog",
                newName: "methodtype");

            migrationBuilder.RenameColumn(
                name: "log_message",
                schema: "job",
                table: "schedulelog",
                newName: "logmessage");

            migrationBuilder.RenameColumn(
                name: "is_processing",
                schema: "job",
                table: "schedulelog",
                newName: "isprocessing");

            migrationBuilder.RenameColumn(
                name: "is_processed",
                schema: "job",
                table: "schedulelog",
                newName: "isprocessed");

            migrationBuilder.RenameColumn(
                name: "is_error",
                schema: "job",
                table: "schedulelog",
                newName: "iserror");

            migrationBuilder.RenameColumn(
                name: "is_discarded",
                schema: "job",
                table: "schedulelog",
                newName: "isdiscarded");

            migrationBuilder.RenameColumn(
                name: "excution_on",
                schema: "job",
                table: "schedulelog",
                newName: "excutionon");

            migrationBuilder.RenameColumn(
                name: "error_log_trace",
                schema: "job",
                table: "schedulelog",
                newName: "errorlogtrace");

            migrationBuilder.RenameColumn(
                name: "customer_id",
                schema: "job",
                table: "schedulelog",
                newName: "customerid");

            migrationBuilder.RenameColumn(
                name: "api_url",
                schema: "job",
                table: "schedulelog",
                newName: "apiurl");

            migrationBuilder.RenameColumn(
                name: "schedule_log_id",
                schema: "job",
                table: "schedulelog",
                newName: "schedulelogid");

            migrationBuilder.RenameIndex(
                name: "IX_schedule_log_process_craetion_detail_id",
                schema: "job",
                table: "schedulelog",
                newName: "IX_schedulelog_processcraetiondetailid");

            migrationBuilder.RenameColumn(
                name: "verification_expiry_date",
                schema: "security",
                table: "loginuser",
                newName: "verificationexpirydate");

            migrationBuilder.RenameColumn(
                name: "verification_date",
                schema: "security",
                table: "loginuser",
                newName: "verificationdate");

            migrationBuilder.RenameColumn(
                name: "verification_code",
                schema: "security",
                table: "loginuser",
                newName: "verificationcode");

            migrationBuilder.RenameColumn(
                name: "user_name",
                schema: "security",
                table: "loginuser",
                newName: "username");

            migrationBuilder.RenameColumn(
                name: "updated_on",
                schema: "security",
                table: "loginuser",
                newName: "updatedon");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "security",
                table: "loginuser",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "refresh_token_expiry_time",
                schema: "security",
                table: "loginuser",
                newName: "refreshtokenexpirytime");

            migrationBuilder.RenameColumn(
                name: "refresh_token",
                schema: "security",
                table: "loginuser",
                newName: "refreshtoken");

            migrationBuilder.RenameColumn(
                name: "profile_image",
                schema: "security",
                table: "loginuser",
                newName: "profileimage");

            migrationBuilder.RenameColumn(
                name: "mobile_phone",
                schema: "security",
                table: "loginuser",
                newName: "mobilephone");

            migrationBuilder.RenameColumn(
                name: "last_name",
                schema: "security",
                table: "loginuser",
                newName: "lastname");

            migrationBuilder.RenameColumn(
                name: "language_code",
                schema: "security",
                table: "loginuser",
                newName: "languagecode");

            migrationBuilder.RenameColumn(
                name: "is_system_user",
                schema: "security",
                table: "loginuser",
                newName: "issystemuser");

            migrationBuilder.RenameColumn(
                name: "is_superadmin",
                schema: "security",
                table: "loginuser",
                newName: "issuperadmin");

            migrationBuilder.RenameColumn(
                name: "is_force_password_reset",
                schema: "security",
                table: "loginuser",
                newName: "isforcepasswordreset");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "security",
                table: "loginuser",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "security",
                table: "loginuser",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "first_name",
                schema: "security",
                table: "loginuser",
                newName: "firstname");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "security",
                table: "loginuser",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "security",
                table: "loginuser",
                newName: "createdby");

            migrationBuilder.RenameColumn(
                name: "company_id",
                schema: "security",
                table: "loginuser",
                newName: "companyid");

            migrationBuilder.RenameColumn(
                name: "admin_hierarchy_id",
                schema: "security",
                table: "loginuser",
                newName: "adminhierarchyid");

            migrationBuilder.RenameColumn(
                name: "user_id",
                schema: "security",
                table: "loginuser",
                newName: "userid");

            migrationBuilder.RenameIndex(
                name: "IX_login_user_company_id",
                schema: "security",
                table: "loginuser",
                newName: "IX_loginuser_companyid");

            migrationBuilder.RenameIndex(
                name: "IX_login_user_admin_hierarchy_id",
                schema: "security",
                table: "loginuser",
                newName: "IX_loginuser_adminhierarchyid");

            migrationBuilder.AddPrimaryKey(
                name: "userrole_pkey",
                schema: "security",
                table: "userrole",
                column: "userroleid");

            migrationBuilder.AddPrimaryKey(
                name: "usermoduleid_pkey",
                schema: "security",
                table: "usermodule",
                column: "usermoduleid");

            migrationBuilder.CreateIndex(
                name: "IX_userrole_userid",
                schema: "security",
                table: "userrole",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "IX_usermodule_userid",
                schema: "security",
                table: "usermodule",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "IX_usermenu_userid",
                schema: "security",
                table: "usermenu",
                column: "userid");
        }
    }
}
