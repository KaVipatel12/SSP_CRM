using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCompanyNameFromCallLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "Calllogs");

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 341, DateTimeKind.Local).AddTicks(7565), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(7209) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9114), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9118) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9121), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9121) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9122), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9123) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9124), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9125) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9126), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9127) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9128), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9128) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9129), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9129) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9130), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9131) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9132), new DateTime(2026, 4, 27, 11, 3, 1, 345, DateTimeKind.Local).AddTicks(9133) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(6254), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(6258) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(7103), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(7105) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(8022), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(8025) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(85), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(87) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(92), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(92) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(94), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(95) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(97), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(97) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(99), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(100) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(101), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(102) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(104), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(104) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(106), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(106) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(108), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(108) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 11,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(110), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(110) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 12,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(112), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(112) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 13,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(153), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(153) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 14,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(155), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(156) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 15,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(158), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(158) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 16,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(160), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(160) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 17,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(162), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(163) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 18,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(164), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(165) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 19,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(167), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(167) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 20,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(169), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(170) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 21,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(171), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(172) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 22,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(173), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(174) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 23,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(176), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(176) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 24,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(178), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(179) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 25,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(462), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(464) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 26,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(468), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(468) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 27,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(470), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(470) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 28,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(473), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(473) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 29,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(481), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(481) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 30,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(483), new DateTime(2026, 4, 27, 11, 3, 1, 348, DateTimeKind.Local).AddTicks(484) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(4722), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(4727) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5350), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5353) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5354), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5355) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5356), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5356) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5357), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5358) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5359), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5360) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5361), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5361) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5363), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5363) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5364), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5365) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5403), new DateTime(2026, 4, 27, 11, 3, 1, 347, DateTimeKind.Local).AddTicks(5403) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "Calllogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 260, DateTimeKind.Local).AddTicks(8296), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(1851) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3273), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3276) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3278), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3279) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3280), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3281) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3282), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3283) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3284), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3285) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3286), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3286) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3288), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3289) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3290), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3290) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3291), new DateTime(2026, 4, 27, 10, 41, 4, 262, DateTimeKind.Local).AddTicks(3292) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(8496), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(8498) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(9382), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(9385) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(252), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(254) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2407), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2410) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2414), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2414) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2417), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2417) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2419), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2420) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2422), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2422) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2424), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2425) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2427), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2427) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2429), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2429) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2431), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2432) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 11,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2434), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2434) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 12,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2436), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2436) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 13,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2476), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2476) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 14,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2479), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2479) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 15,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2481), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2482) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 16,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2483), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2484) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 17,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2486), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2486) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 18,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2488), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2488) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 19,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2490), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2491) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 20,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2492), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2493) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 21,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2498), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2499) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 22,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2502), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2502) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 23,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2504), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2505) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 24,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2506), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2507) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 25,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2810), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2811) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 26,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2815), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2815) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 27,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2817), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2818) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 28,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2821), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2821) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 29,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2823), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2824) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 30,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2913), new DateTime(2026, 4, 27, 10, 41, 4, 264, DateTimeKind.Local).AddTicks(2913) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7000), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7006) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7616), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7618) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7620), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7620) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7621), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7622) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7623), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7624) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7625), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7625) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7627), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7627) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7629), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7629) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7630), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7631) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7677), new DateTime(2026, 4, 27, 10, 41, 4, 263, DateTimeKind.Local).AddTicks(7677) });
        }
    }
}
