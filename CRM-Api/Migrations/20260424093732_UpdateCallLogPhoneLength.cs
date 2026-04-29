using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCallLogPhoneLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MobileNo",
                table: "Calllogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 60, DateTimeKind.Local).AddTicks(4522), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(1425) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6902), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6912) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6917), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6918) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6919), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6920) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6921), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6921) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6922), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6923) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6924), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6925) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6927), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6927) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6929), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6929) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6931), new DateTime(2026, 4, 24, 15, 7, 30, 62, DateTimeKind.Local).AddTicks(6931) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(6795), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(6798) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(7840), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(7843) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(8760), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(8762) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1161), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1164) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1169), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1169) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1173), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1174) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1176), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1177) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1180), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1180) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1183), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1183) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1186), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1186) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1188), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1189) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1191), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1191) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 11,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1193), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1193) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 12,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1195), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1196) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 13,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1242), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1243) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 14,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1245), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1245) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 15,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1247), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1247) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 16,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1249), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1250) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 17,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1252), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1252) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 18,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1254), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1254) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 19,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1256), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1257) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 20,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1259), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1260) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 21,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1327), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1327) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 22,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1330), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1330) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 23,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1332), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1333) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 24,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1334), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1335) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 25,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1662), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1664) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 26,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1668), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1669) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 27,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1671), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1671) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 28,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1674), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1675) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 29,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1677), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1678) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 30,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1680), new DateTime(2026, 4, 24, 15, 7, 30, 65, DateTimeKind.Local).AddTicks(1680) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5227), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5232) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5891), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5893) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5895), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5896) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5897), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5898) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5910), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5910) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5911), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5912) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5913), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5913) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5914), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5915) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5916), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5917) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5958), new DateTime(2026, 4, 24, 15, 7, 30, 64, DateTimeKind.Local).AddTicks(5958) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MobileNo",
                table: "Calllogs",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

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
    }
}
