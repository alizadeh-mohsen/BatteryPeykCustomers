using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class tests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "OldBattery");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Delivery",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Delivery");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "OldBattery",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
