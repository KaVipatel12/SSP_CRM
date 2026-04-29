using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBranchTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Branch",
                schema: "cust");

            migrationBuilder.DropColumn(
                name: "BranchID",
                schema: "cust",
                table: "Address");

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 877, DateTimeKind.Local).AddTicks(964), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(5472) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7472), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7475) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7477), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7481) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7482), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7482) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7483), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7483) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7484), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7485) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7486), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7487) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7488), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7489) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7490), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7491) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7492), new DateTime(2026, 4, 24, 14, 31, 45, 878, DateTimeKind.Local).AddTicks(7492) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3910), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3912) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(4839), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(4841) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(5816), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(5819) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8113), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8115) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8167), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8168) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8170), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8171) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8173), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8174) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8175), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8176) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8178), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8178) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8187), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8187) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8189), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8189) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8193), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8193) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 11,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8195), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8195) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 12,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8197), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8197) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 13,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8199), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8200) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 14,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8201), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8202) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 15,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8204), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8204) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 16,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8206), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8207) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 17,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8209), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8209) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 18,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8227), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8228) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 19,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8230), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8230) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 20,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8232), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8232) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 21,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8234), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8235) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 22,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8237), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8237) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 23,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8239), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8239) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 24,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8241), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8242) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 25,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8552), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8554) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 26,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8557), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8557) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 27,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8559), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8560) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 28,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8562), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8563) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 29,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8565), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8565) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 30,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8567), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(8567) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(2413), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(2423) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3078), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3081) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3082), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3083) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3084), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3085) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3086), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3087) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3088), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3088) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3089), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3090) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3091), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3094) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3095), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3095) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3096), new DateTime(2026, 4, 24, 14, 31, 45, 880, DateTimeKind.Local).AddTicks(3097) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BranchID",
                schema: "cust",
                table: "Address",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Branch",
                schema: "cust",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    BranchName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDT = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedUserID = table.Column<int>(type: "int", nullable: true),
                    UpdDT = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdUserID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branch", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Branch_Customers_CustomerID",
                        column: x => x.CustomerID,
                        principalSchema: "cust",
                        principalTable: "Customers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 504, DateTimeKind.Local).AddTicks(2370), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(6772) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7948), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7950) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7952), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7952) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7953), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7953) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7955), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7956) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7956), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7957) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7958), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7958) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7959), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7960) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7961), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7961) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7962), new DateTime(2026, 4, 23, 15, 55, 40, 505, DateTimeKind.Local).AddTicks(7963) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(2670), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(2672) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(3685), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(3688) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(4643), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(4645) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7029), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7031) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7036), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7036) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7039), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7039) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7041), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7042) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7043), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7044) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7047), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7047) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7049), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7049) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7051), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7052) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7053), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7054) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 11,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7056), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7056) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 12,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7058), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7058) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 13,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7100), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7100) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 14,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7102), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7103) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 15,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7105), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7106) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 16,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7108), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7108) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 17,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7110), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7111) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 18,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7112), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7113) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 19,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7115), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7116) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 20,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7118), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7118) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 21,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7120), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7121) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 22,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7122), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7123) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 23,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7125), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7126) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 24,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7127), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7128) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 25,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7446), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7449) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 26,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7452), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7453) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 27,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7456), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7456) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 28,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7459), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7459) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 29,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7461), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7462) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 30,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7464), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(7466) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(853), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(862) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1701), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1704) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1706), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1707) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1708), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1709) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1710), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1710) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1711), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1712) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1714), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1714) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1715), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1715) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1717), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1717) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1774), new DateTime(2026, 4, 23, 15, 55, 40, 508, DateTimeKind.Local).AddTicks(1775) });

            migrationBuilder.CreateIndex(
                name: "IX_Branch_CustomerID",
                schema: "cust",
                table: "Branch",
                column: "CustomerID");
        }
    }
}
