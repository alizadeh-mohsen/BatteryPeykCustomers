using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class @as : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Debt");

            migrationBuilder.AddColumn<string>(
                name: "Battery",
                table: "Debt",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Battery",
                table: "Debt");

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "Debt",
                type: "datetime2",
                nullable: true);
        }
    }
}
