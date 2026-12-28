using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class orfffk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_NewBattery_BatteryId",
                table: "Order");

            migrationBuilder.DropIndex(
                name: "IX_Order_BatteryId",
                table: "Order");

            migrationBuilder.AddColumn<int>(
                name: "NewBatteryId",
                table: "Order",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Order_NewBatteryId",
                table: "Order",
                column: "NewBatteryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_NewBattery_NewBatteryId",
                table: "Order",
                column: "NewBatteryId",
                principalTable: "NewBattery",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_NewBattery_NewBatteryId",
                table: "Order");

            migrationBuilder.DropIndex(
                name: "IX_Order_NewBatteryId",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "NewBatteryId",
                table: "Order");

            migrationBuilder.CreateIndex(
                name: "IX_Order_BatteryId",
                table: "Order",
                column: "BatteryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_NewBattery_BatteryId",
                table: "Order",
                column: "BatteryId",
                principalTable: "NewBattery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
