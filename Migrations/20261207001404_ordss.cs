using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class ordss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movement_Branch_BranchId",
                table: "Movement");

            migrationBuilder.DropForeignKey(
                name: "FK_Movement_Order_OrderId",
                table: "Movement");

            migrationBuilder.DropForeignKey(
                name: "FK_OldBattery_Battery_BatteryId",
                table: "OldBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferbishedBattery_Branch_BranchId",
                table: "ReferbishedBattery");

            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BatteryId",
                table: "OldBattery");

            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BranchId_BatteryId",
                table: "OldBattery");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReferbishedBattery",
                table: "ReferbishedBattery");

            migrationBuilder.DropIndex(
                name: "IX_ReferbishedBattery_BranchId",
                table: "ReferbishedBattery");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Movement",
                table: "Movement");

            migrationBuilder.DropColumn(
                name: "BatteryType",
                table: "WarrantyBattery");

            migrationBuilder.DropColumn(
                name: "BatteryId",
                table: "OldBattery");

            migrationBuilder.DropColumn(
                name: "Guaranty",
                table: "Battery");

            migrationBuilder.DropColumn(
                name: "LifeExpectancy",
                table: "Battery");

            migrationBuilder.RenameTable(
                name: "ReferbishedBattery",
                newName: "UsedBattery");

            migrationBuilder.RenameTable(
                name: "Movement",
                newName: "WarehouseMovement");

            migrationBuilder.RenameColumn(
                name: "BatteryType",
                table: "UsedBattery",
                newName: "Amperage");

            migrationBuilder.RenameIndex(
                name: "IX_Movement_OrderId",
                table: "WarehouseMovement",
                newName: "IX_WarehouseMovement_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_Movement_BranchId",
                table: "WarehouseMovement",
                newName: "IX_WarehouseMovement_BranchId");

            migrationBuilder.AddColumn<int>(
                name: "BatteryType",
                table: "Order",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte>(
                name: "Amperage",
                table: "OldBattery",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AlterColumn<int>(
                name: "BatteryCategory",
                table: "WarehouseMovement",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "BatteryType",
                table: "WarehouseMovement",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsedBattery",
                table: "UsedBattery",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WarehouseMovement",
                table: "WarehouseMovement",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Delivery",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    DeliveryStaffId = table.Column<int>(type: "int", nullable: false),
                    DeliveryPersonId = table.Column<int>(type: "int", nullable: true),
                    Overtime = table.Column<bool>(type: "bit", nullable: false),
                    DeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Delivery", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Delivery_Employee_DeliveryPersonId",
                        column: x => x.DeliveryPersonId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Delivery_Order_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Order",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BranchId_BatteryType",
                table: "OldBattery",
                columns: new[] { "BranchId", "BatteryType" },
                unique: true,
                filter: "[BatteryType] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UsedBattery_BranchId_Amperage",
                table: "UsedBattery",
                columns: new[] { "BranchId", "Amperage" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Delivery_DeliveryPersonId",
                table: "Delivery",
                column: "DeliveryPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Delivery_OrderId",
                table: "Delivery",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_UsedBattery_Branch_BranchId",
                table: "UsedBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarehouseMovement_Branch_BranchId",
                table: "WarehouseMovement",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarehouseMovement_Order_OrderId",
                table: "WarehouseMovement",
                column: "OrderId",
                principalTable: "Order",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsedBattery_Branch_BranchId",
                table: "UsedBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_WarehouseMovement_Branch_BranchId",
                table: "WarehouseMovement");

            migrationBuilder.DropForeignKey(
                name: "FK_WarehouseMovement_Order_OrderId",
                table: "WarehouseMovement");

            migrationBuilder.DropTable(
                name: "Delivery");

            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BranchId_BatteryType",
                table: "OldBattery");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WarehouseMovement",
                table: "WarehouseMovement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsedBattery",
                table: "UsedBattery");

            migrationBuilder.DropIndex(
                name: "IX_UsedBattery_BranchId_Amperage",
                table: "UsedBattery");

            migrationBuilder.DropColumn(
                name: "BatteryType",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Amperage",
                table: "OldBattery");

            migrationBuilder.DropColumn(
                name: "BatteryType",
                table: "WarehouseMovement");

            migrationBuilder.RenameTable(
                name: "WarehouseMovement",
                newName: "Movement");

            migrationBuilder.RenameTable(
                name: "UsedBattery",
                newName: "ReferbishedBattery");

            migrationBuilder.RenameIndex(
                name: "IX_WarehouseMovement_OrderId",
                table: "Movement",
                newName: "IX_Movement_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_WarehouseMovement_BranchId",
                table: "Movement",
                newName: "IX_Movement_BranchId");

            migrationBuilder.RenameColumn(
                name: "Amperage",
                table: "ReferbishedBattery",
                newName: "BatteryType");

            migrationBuilder.AddColumn<int>(
                name: "BatteryType",
                table: "WarrantyBattery",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BatteryId",
                table: "OldBattery",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Guaranty",
                table: "Battery",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LifeExpectancy",
                table: "Battery",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "BatteryCategory",
                table: "Movement",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Movement",
                table: "Movement",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReferbishedBattery",
                table: "ReferbishedBattery",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BatteryId",
                table: "OldBattery",
                column: "BatteryId");

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BranchId_BatteryId",
                table: "OldBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReferbishedBattery_BranchId",
                table: "ReferbishedBattery",
                column: "BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movement_Branch_BranchId",
                table: "Movement",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Movement_Order_OrderId",
                table: "Movement",
                column: "OrderId",
                principalTable: "Order",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OldBattery_Battery_BatteryId",
                table: "OldBattery",
                column: "BatteryId",
                principalTable: "Battery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReferbishedBattery_Branch_BranchId",
                table: "ReferbishedBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
