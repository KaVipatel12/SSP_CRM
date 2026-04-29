using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NormalizedUserName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "Remark",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "OtherPurpose",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "OtherNatureOfBusiness",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "OtherHearAboutUs",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NatureOfBusiness",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "HearAboutUs",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Calllogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "CompanyName",
                table: "Calllogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Remark",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OtherPurpose",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OtherNatureOfBusiness",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OtherHearAboutUs",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NatureOfBusiness",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HearAboutUs",
                table: "Calllogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Calllogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CompanyName",
                table: "Calllogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedUserName",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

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

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }
    }
}
