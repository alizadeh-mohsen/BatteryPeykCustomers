using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class alter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlertQuantity",
                table: "NewBattery");

            migrationBuilder.AddColumn<int>(
                name: "AlertQuantity",
                table: "Battery",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlertQuantity",
                table: "Battery");

            migrationBuilder.AddColumn<int>(
                name: "AlertQuantity",
                table: "NewBattery",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
