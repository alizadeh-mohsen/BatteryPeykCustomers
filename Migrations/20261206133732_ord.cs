using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class ord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsedBattery_Battery_BatteryId",
                table: "UsedBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_UsedBattery_Branch_BranchId",
                table: "UsedBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_Warranty_Amper_AmperId",
                table: "Warranty");

            migrationBuilder.DropForeignKey(
                name: "FK_Warranty_Brand_BrandId",
                table: "Warranty");

            migrationBuilder.DropTable(
                name: "UsedHistory");

            migrationBuilder.DropIndex(
                name: "IX_Warranty_AmperId",
                table: "Warranty");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsedBattery",
                table: "UsedBattery");

            migrationBuilder.DropIndex(
                name: "IX_UsedBattery_BatteryId",
                table: "UsedBattery");

            migrationBuilder.DropIndex(
                name: "IX_UsedBattery_BranchId_BatteryId",
                table: "UsedBattery");

            migrationBuilder.DropColumn(
                name: "AmperId",
                table: "Warranty");

            migrationBuilder.DropColumn(
                name: "BatteryId",
                table: "UsedBattery");

            migrationBuilder.RenameTable(
                name: "UsedBattery",
                newName: "ReferbishedBattery");

            migrationBuilder.RenameColumn(
                name: "BrandId",
                table: "Warranty",
                newName: "BatteryId");

            migrationBuilder.RenameIndex(
                name: "IX_Warranty_BrandId",
                table: "Warranty",
                newName: "IX_Warranty_BatteryId");

            migrationBuilder.RenameColumn(
                name: "Sms",
                table: "Order",
                newName: "InvoiceNumber");

            migrationBuilder.RenameColumn(
                name: "BrandId",
                table: "Movement",
                newName: "OrderId");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Reason",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeliveryStaffId",
                table: "Order",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SmsSent",
                table: "Order",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "BatteryCategory",
                table: "Movement",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReferbishedBattery",
                table: "ReferbishedBattery",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Order_DeliveryStaffId",
                table: "Order",
                column: "DeliveryStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Movement_OrderId",
                table: "Movement",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferbishedBattery_BranchId",
                table: "ReferbishedBattery",
                column: "BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movement_Order_OrderId",
                table: "Movement",
                column: "OrderId",
                principalTable: "Order",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Employee_DeliveryStaffId",
                table: "Order",
                column: "DeliveryStaffId",
                principalTable: "Employee",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReferbishedBattery_Branch_BranchId",
                table: "ReferbishedBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Warranty_Battery_BatteryId",
                table: "Warranty",
                column: "BatteryId",
                principalTable: "Battery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movement_Order_OrderId",
                table: "Movement");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_Employee_DeliveryStaffId",
                table: "Order");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferbishedBattery_Branch_BranchId",
                table: "ReferbishedBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_Warranty_Battery_BatteryId",
                table: "Warranty");

            migrationBuilder.DropIndex(
                name: "IX_Order_DeliveryStaffId",
                table: "Order");

            migrationBuilder.DropIndex(
                name: "IX_Movement_OrderId",
                table: "Movement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReferbishedBattery",
                table: "ReferbishedBattery");

            migrationBuilder.DropIndex(
                name: "IX_ReferbishedBattery_BranchId",
                table: "ReferbishedBattery");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Reason");

            migrationBuilder.DropColumn(
                name: "DeliveryStaffId",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "SmsSent",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "BatteryCategory",
                table: "Movement");

            migrationBuilder.RenameTable(
                name: "ReferbishedBattery",
                newName: "UsedBattery");

            migrationBuilder.RenameColumn(
                name: "BatteryId",
                table: "Warranty",
                newName: "BrandId");

            migrationBuilder.RenameIndex(
                name: "IX_Warranty_BatteryId",
                table: "Warranty",
                newName: "IX_Warranty_BrandId");

            migrationBuilder.RenameColumn(
                name: "InvoiceNumber",
                table: "Order",
                newName: "Sms");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "Movement",
                newName: "BrandId");

            migrationBuilder.AddColumn<int>(
                name: "AmperId",
                table: "Warranty",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BatteryId",
                table: "UsedBattery",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsedBattery",
                table: "UsedBattery",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "UsedHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    Amper = table.Column<int>(type: "int", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsedHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsedHistory_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Warranty_AmperId",
                table: "Warranty",
                column: "AmperId");

            migrationBuilder.CreateIndex(
                name: "IX_UsedBattery_BatteryId",
                table: "UsedBattery",
                column: "BatteryId");

            migrationBuilder.CreateIndex(
                name: "IX_UsedBattery_BranchId_BatteryId",
                table: "UsedBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsedHistory_CustomerId",
                table: "UsedHistory",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_UsedBattery_Battery_BatteryId",
                table: "UsedBattery",
                column: "BatteryId",
                principalTable: "Battery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsedBattery_Branch_BranchId",
                table: "UsedBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Warranty_Amper_AmperId",
                table: "Warranty",
                column: "AmperId",
                principalTable: "Amper",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Warranty_Brand_BrandId",
                table: "Warranty",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
