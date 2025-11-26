using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartBook.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNumeroComprobanteToVenta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NumeroComprobante",
                table: "Ventas",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 17, 22, 34, 51, 834, DateTimeKind.Utc).AddTicks(6031), new DateTime(2025, 11, 17, 22, 34, 51, 834, DateTimeKind.Utc).AddTicks(5015) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumeroComprobante",
                table: "Ventas");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 17, 2, 15, 47, 874, DateTimeKind.Utc).AddTicks(2729), new DateTime(2025, 11, 17, 2, 15, 47, 874, DateTimeKind.Utc).AddTicks(1494) });
        }
    }
}
