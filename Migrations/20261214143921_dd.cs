using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class dd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WarehouseMovementId",
                table: "Delivery",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Delivery_WarehouseMovementId",
                table: "Delivery",
                column: "WarehouseMovementId");

            migrationBuilder.AddForeignKey(
                name: "FK_Delivery_WarehouseMovement_WarehouseMovementId",
                table: "Delivery",
                column: "WarehouseMovementId",
                principalTable: "WarehouseMovement",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Delivery_WarehouseMovement_WarehouseMovementId",
                table: "Delivery");

            migrationBuilder.DropIndex(
                name: "IX_Delivery_WarehouseMovementId",
                table: "Delivery");

            migrationBuilder.DropColumn(
                name: "WarehouseMovementId",
                table: "Delivery");
        }
    }
}
