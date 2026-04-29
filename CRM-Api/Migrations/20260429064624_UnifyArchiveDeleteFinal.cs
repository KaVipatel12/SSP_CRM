using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_Api.Migrations
{
    /// <inheritdoc />
    public partial class UnifyArchiveDeleteFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "cust",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                schema: "dbo",
                table: "DynamicFieldMasters",
                newName: "IsArchived");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                schema: "cust",
                table: "CustomerServices",
                newName: "IsArchived");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                schema: "cust",
                table: "CustomerRelationships",
                newName: "IsArchived");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                schema: "cust",
                table: "CustomerNotes",
                newName: "IsArchived");

            migrationBuilder.AlterColumn<bool>(
                name: "IsArchived",
                schema: "cust",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 194, DateTimeKind.Local).AddTicks(4852), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(7295) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8234), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8237) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8238), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8239) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8240), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8240) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8241), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8242) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8242), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8243) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8244), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8245) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8245), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8246) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8247), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8247) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "CustomerType",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8248), new DateTime(2026, 4, 29, 12, 16, 20, 195, DateTimeKind.Local).AddTicks(8249) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(5930), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(5933) });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "FSNoteMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(7028), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(7031) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(7943), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(7946) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(136), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(138) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(142), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(142) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(145), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(145) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(147), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(148) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(195), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(195) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(197), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(197) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(199), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(200) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(202), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(202) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(204), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(204) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 11,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(206), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(207) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 12,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(209), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(209) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 13,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(211), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(211) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 14,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(213), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(214) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 15,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(215), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(216) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 16,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(218), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(218) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 17,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(220), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(220) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 18,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(222), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(222) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 19,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(224), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(225) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 20,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(242), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(242) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 21,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(244), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(245) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 22,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(246), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(247) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 23,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(249), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(249) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 24,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(251), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(251) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 25,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(549), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(552) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 26,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(555), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(555) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 27,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(644), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(644) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 28,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(647), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(647) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 29,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(649), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(650) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "FormMaster",
                keyColumn: "ID",
                keyValue: 30,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(651), new DateTime(2026, 4, 29, 12, 16, 20, 198, DateTimeKind.Local).AddTicks(652) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4284), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4289) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4941), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4944) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4946), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4946) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4947), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4948) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4949), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4950) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4951), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4951) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4959), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4960) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4961), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4962) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4963), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4964) });

            migrationBuilder.UpdateData(
                schema: "cust",
                table: "ServiceMaster",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "CreatedDT", "UpdDT" },
                values: new object[] { new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4965), new DateTime(2026, 4, 29, 12, 16, 20, 197, DateTimeKind.Local).AddTicks(4965) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsArchived",
                schema: "dbo",
                table: "DynamicFieldMasters",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "IsArchived",
                schema: "cust",
                table: "CustomerServices",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "IsArchived",
                schema: "cust",
                table: "CustomerRelationships",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "IsArchived",
                schema: "cust",
                table: "CustomerNotes",
                newName: "IsDeleted");

            migrationBuilder.AlterColumn<bool>(
                name: "IsArchived",
                schema: "cust",
                table: "Customers",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "cust",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false);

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
        }
    }
}
