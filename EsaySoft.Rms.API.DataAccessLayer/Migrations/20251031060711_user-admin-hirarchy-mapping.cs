using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class useradminhirarchymapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "loginuser_adminhierarchyid_fkey",
                schema: "security",
                table: "login_user");

            migrationBuilder.DropIndex(
                name: "IX_login_user_admin_hierarchy_id",
                schema: "security",
                table: "login_user");

            migrationBuilder.DropColumn(
                name: "admin_hierarchy_id",
                schema: "security",
                table: "login_user");

            migrationBuilder.CreateTable(
                name: "user_wise_admin_hierarchy",
                schema: "security",
                columns: table => new
                {
                    UserWiseAdminHierarchyId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    admin_hierarchy_id = table.Column<int>(type: "integer", nullable: false),
                    effective_from = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    effective_to = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by = table.Column<int>(type: "integer", nullable: true),
                    updated_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_wise_admin_hierarchy", x => x.UserWiseAdminHierarchyId);
                    table.ForeignKey(
                        name: "fk_user_wise_admin_hierarchy_admin_hierarchy",
                        column: x => x.admin_hierarchy_id,
                        principalSchema: "master",
                        principalTable: "adminhierarchy",
                        principalColumn: "adminhierarchyid");
                    table.ForeignKey(
                        name: "fk_user_wise_admin_hierarchy_user",
                        column: x => x.user_id,
                        principalSchema: "security",
                        principalTable: "login_user",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_user_wise_admin_hierarchy_admin_hierarchy_id",
                schema: "security",
                table: "user_wise_admin_hierarchy",
                column: "admin_hierarchy_id");

            migrationBuilder.CreateIndex(
                name: "uk_user_admin_hierarchy",
                schema: "security",
                table: "user_wise_admin_hierarchy",
                columns: new[] { "user_id", "admin_hierarchy_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_wise_admin_hierarchy",
                schema: "security");

            migrationBuilder.AddColumn<int>(
                name: "admin_hierarchy_id",
                schema: "security",
                table: "login_user",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "security",
                table: "login_user",
                keyColumn: "user_id",
                keyValue: 1,
                column: "admin_hierarchy_id",
                value: null);

            migrationBuilder.UpdateData(
                schema: "security",
                table: "login_user",
                keyColumn: "user_id",
                keyValue: 2,
                column: "admin_hierarchy_id",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_login_user_admin_hierarchy_id",
                schema: "security",
                table: "login_user",
                column: "admin_hierarchy_id");

            migrationBuilder.AddForeignKey(
                name: "loginuser_adminhierarchyid_fkey",
                schema: "security",
                table: "login_user",
                column: "admin_hierarchy_id",
                principalSchema: "master",
                principalTable: "adminhierarchy",
                principalColumn: "adminhierarchyid");
        }
    }
}
