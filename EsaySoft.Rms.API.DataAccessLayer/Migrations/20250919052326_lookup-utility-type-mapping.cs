using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EsaySoft.Rms.API.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class lookuputilitytypemapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "updateddate",
                schema: "master",
                table: "lookups",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "updatedby",
                schema: "master",
                table: "lookups",
                newName: "updated_by");

            migrationBuilder.RenameColumn(
                name: "syscode",
                schema: "master",
                table: "lookups",
                newName: "sys_code");

            migrationBuilder.RenameColumn(
                name: "shortdescription",
                schema: "master",
                table: "lookups",
                newName: "short_description");

            migrationBuilder.RenameColumn(
                name: "parentid",
                schema: "master",
                table: "lookups",
                newName: "parent_id");

            migrationBuilder.RenameColumn(
                name: "lookupvalue",
                schema: "master",
                table: "lookups",
                newName: "lookup_value");

            migrationBuilder.RenameColumn(
                name: "lookupcategory",
                schema: "master",
                table: "lookups",
                newName: "lookup_category");

            migrationBuilder.RenameColumn(
                name: "longdescription",
                schema: "master",
                table: "lookups",
                newName: "long_description");

            migrationBuilder.RenameColumn(
                name: "isdeleted",
                schema: "master",
                table: "lookups",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "isdelete",
                schema: "master",
                table: "lookups",
                newName: "is_delete");

            migrationBuilder.RenameColumn(
                name: "isactive",
                schema: "master",
                table: "lookups",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "createdon",
                schema: "master",
                table: "lookups",
                newName: "created_on");

            migrationBuilder.RenameColumn(
                name: "createdby",
                schema: "master",
                table: "lookups",
                newName: "created_by");

            migrationBuilder.AddColumn<string>(
                name: "utility_type",
                schema: "master",
                table: "lookups",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 101,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 102,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 103,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 104,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 105,
                column: "utility_type",
                value: "ENERGY");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 106,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 107,
                column: "utility_type",
                value: "ENERGY");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 201,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 202,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 203,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 204,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 205,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 206,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 207,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 208,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 209,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 210,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 211,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 212,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 221,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 222,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 223,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 224,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 225,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 226,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 227,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 228,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 229,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 230,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 231,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 232,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 233,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 234,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 235,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 236,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 237,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 238,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 251,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 252,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 253,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 301,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 302,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 303,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 304,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 305,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 306,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 320,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 321,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 322,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 323,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 324,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 325,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 326,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 327,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 328,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 329,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 341,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 342,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 345,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 346,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 347,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 351,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 352,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 355,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 356,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 357,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 358,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 401,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 402,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 403,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 404,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 405,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 406,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 425,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 426,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 427,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 434,
                column: "utility_type",
                value: "ENERGY");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 435,
                column: "utility_type",
                value: "ENERGY");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 436,
                column: "utility_type",
                value: "ENERGY");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 437,
                column: "utility_type",
                value: "ENERGY");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 438,
                column: "utility_type",
                value: "GAS");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 439,
                column: "utility_type",
                value: "GAS");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 440,
                column: "utility_type",
                value: "GAS");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 445,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 446,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 448,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 449,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 450,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 451,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 452,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 453,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 454,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 455,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 456,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 457,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 458,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 461,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 462,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 463,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 464,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 465,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 466,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 481,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 482,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 483,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 484,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 485,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 486,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 501,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 502,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 503,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 504,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 505,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 506,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 507,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 508,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 509,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 510,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 521,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 522,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 523,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 524,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 525,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 526,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 600,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 601,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 610,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 611,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 612,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 613,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 614,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 620,
                column: "utility_type",
                value: "GAS");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 621,
                column: "utility_type",
                value: "GAS");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 622,
                column: "utility_type",
                value: "GAS");

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 630,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 631,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 632,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 640,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 641,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 651,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 652,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 653,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 654,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 655,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 656,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 657,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 681,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 682,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 701,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 702,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 721,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 722,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 723,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 724,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 741,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 742,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 743,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 761,
                column: "utility_type",
                value: null);

            migrationBuilder.UpdateData(
                schema: "master",
                table: "lookups",
                keyColumn: "id",
                keyValue: 762,
                column: "utility_type",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "utility_type",
                schema: "master",
                table: "lookups");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                schema: "master",
                table: "lookups",
                newName: "updateddate");

            migrationBuilder.RenameColumn(
                name: "updated_by",
                schema: "master",
                table: "lookups",
                newName: "updatedby");

            migrationBuilder.RenameColumn(
                name: "sys_code",
                schema: "master",
                table: "lookups",
                newName: "syscode");

            migrationBuilder.RenameColumn(
                name: "short_description",
                schema: "master",
                table: "lookups",
                newName: "shortdescription");

            migrationBuilder.RenameColumn(
                name: "parent_id",
                schema: "master",
                table: "lookups",
                newName: "parentid");

            migrationBuilder.RenameColumn(
                name: "lookup_value",
                schema: "master",
                table: "lookups",
                newName: "lookupvalue");

            migrationBuilder.RenameColumn(
                name: "lookup_category",
                schema: "master",
                table: "lookups",
                newName: "lookupcategory");

            migrationBuilder.RenameColumn(
                name: "long_description",
                schema: "master",
                table: "lookups",
                newName: "longdescription");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                schema: "master",
                table: "lookups",
                newName: "isdeleted");

            migrationBuilder.RenameColumn(
                name: "is_delete",
                schema: "master",
                table: "lookups",
                newName: "isdelete");

            migrationBuilder.RenameColumn(
                name: "is_active",
                schema: "master",
                table: "lookups",
                newName: "isactive");

            migrationBuilder.RenameColumn(
                name: "created_on",
                schema: "master",
                table: "lookups",
                newName: "createdon");

            migrationBuilder.RenameColumn(
                name: "created_by",
                schema: "master",
                table: "lookups",
                newName: "createdby");
        }
    }
}
