using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Api.Migrations
{
    /// <inheritdoc />
    public partial class RestoreUserNameColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 432, DateTimeKind.Local).AddTicks(7935), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1004) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1973), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1976) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1978), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1979) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1980), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1981) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1982), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1982) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1983), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1984) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1984), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1985) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1987), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1987) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1988), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1989) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1990), new DateTime(2026, 4, 27, 11, 17, 18, 434, DateTimeKind.Local).AddTicks(1990) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(7039), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(7042) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(7889), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(7891) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(8727), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(8731) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(773), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(775) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(780), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(780) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(783), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(783) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(785), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(785) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(789), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(789) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(791), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(792) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(794), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(794) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(796), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(797) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(799), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(799) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 11,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(801), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(802) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 12,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(803), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(804) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 13,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(840), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(840) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 14,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(891), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(891) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 15,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(894), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(894) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 16,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(896), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(896) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 17,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(898), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(898) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 18,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(900), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(901) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 19,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(903), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(903) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 20,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(905), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(905) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 21,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(910), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(910) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 22,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(912), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(913) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 23,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(914), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(915) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 24,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(917), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(917) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 25,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1226), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1228) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 26,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1232), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1232) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 27,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1234), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1234) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 28,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1237), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1238) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 29,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1240), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1240) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 30,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1242), new DateTime(2026, 4, 27, 11, 17, 18, 436, DateTimeKind.Local).AddTicks(1243) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(5606), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(5610) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6220), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6222) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6224), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6224) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6225), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6226) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6227), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6227) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6228), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6229) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6230), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6230) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6231), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6232) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6233), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6233) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6274), new DateTime(2026, 4, 27, 11, 17, 18, 435, DateTimeKind.Local).AddTicks(6274) });

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
