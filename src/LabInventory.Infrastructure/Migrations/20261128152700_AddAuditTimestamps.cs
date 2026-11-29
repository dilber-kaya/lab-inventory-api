using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LabInventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditTimestamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "StockBatches",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now')");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "StockBatches",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now')");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Chemicals",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now')");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Chemicals",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "StockBatches");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "StockBatches");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Chemicals");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Chemicals");
        }
    }
}
