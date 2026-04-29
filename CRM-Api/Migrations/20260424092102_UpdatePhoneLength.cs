using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePhoneLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WorkPhone",
                schema: "cust",
                table: "ContactInfo",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HomePhone",
                schema: "cust",
                table: "ContactInfo",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CellPhone",
                schema: "cust",
                table: "ContactInfo",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16,
                oldNullable: true);

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 774, DateTimeKind.Local).AddTicks(1225), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(3984) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4979), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4981) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4983), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4984) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4985), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4985) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4986), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4987) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4988), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4988) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4989), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4990) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4990), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4991) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4992), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4996) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4997), new DateTime(2026, 4, 24, 14, 50, 59, 775, DateTimeKind.Local).AddTicks(4997) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(565), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(567) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(1479), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(1481) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(2672), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(2675) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5035), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5037) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5041), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5042) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5044), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5044) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5046), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5046) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5048), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5048) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5050), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5051) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5053), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5053) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5055), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5055) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5058), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5058) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 11,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5060), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5061) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 12,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5062), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5063) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 13,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5098), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5098) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 14,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5100), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5101) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 15,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5102), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5103) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 16,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5104), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5105) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 17,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5107), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5107) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 18,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5109), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5109) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 19,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5111), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5112) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 20,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5113), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5114) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 21,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5116), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5116) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 22,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5118), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5118) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 23,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5120), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5120) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 24,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5126), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5126) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 25,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5429), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5431) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 26,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5435), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5435) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 27,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5437), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5437) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 28,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5440), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5440) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 29,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5442), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5443) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 30,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5445), new DateTime(2026, 4, 24, 14, 50, 59, 777, DateTimeKind.Local).AddTicks(5445) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(8902), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(8906) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9662), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9664) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9666), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9666) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9667), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9668) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9669), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9669) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9670), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9671) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9672), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9672) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9673), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9674) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9675), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9676) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9712), new DateTime(2026, 4, 24, 14, 50, 59, 776, DateTimeKind.Local).AddTicks(9712) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WorkPhone",
                schema: "cust",
                table: "ContactInfo",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HomePhone",
                schema: "cust",
                table: "ContactInfo",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CellPhone",
                schema: "cust",
                table: "ContactInfo",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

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
    }
}
