using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderCreatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Orders",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            // ออเดอร์เก่า: อ่านเวลาที่สร้างจาก Id (Guid v7 เก็บเวลาไว้ใน 12 ตัวแรก)
            migrationBuilder.Sql("""
                UPDATE o
                SET CreatedAt = DATEADD(ms, x.Ms % 1000, DATEADD(s, x.Ms / 1000, CONVERT(datetime2, '1970-01-01')))
                FROM Orders o
                CROSS APPLY (SELECT CONVERT(bigint, CONVERT(varbinary(8),
                    LEFT(REPLACE(CONVERT(char(36), o.Id), '-', ''), 12), 2)) AS Ms) x;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Orders");
        }
    }
}