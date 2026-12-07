using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class ords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Profit",
                table: "Battery");

            migrationBuilder.AddColumn<int>(
                name: "WarrantyType",
                table: "Brand",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WarrantyType",
                table: "Brand");

            migrationBuilder.AddColumn<int>(
                name: "Profit",
                table: "Battery",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
