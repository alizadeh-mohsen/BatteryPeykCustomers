using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class customer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sale_Customer_CustomerId",
                table: "Sale");

            migrationBuilder.DropForeignKey(
                name: "FK_Sale_NewBattery_BatteryId",
                table: "Sale");

            migrationBuilder.DropForeignKey(
                name: "FK_Sale_Vehicle_VehicleId",
                table: "Sale");

            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Sale_OrderId",
                table: "Transaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Sale",
                table: "Sale");

            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                table: "Sale");

            migrationBuilder.RenameTable(
                name: "Sale",
                newName: "Order");

            migrationBuilder.RenameIndex(
                name: "IX_Sale_VehicleId",
                table: "Order",
                newName: "IX_Order_VehicleId");

            migrationBuilder.RenameIndex(
                name: "IX_Sale_CustomerId",
                table: "Order",
                newName: "IX_Order_CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_Sale_BatteryId",
                table: "Order",
                newName: "IX_Order_BatteryId");

            migrationBuilder.AddColumn<int>(
                name: "EmployeeType",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Order",
                table: "Order",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Customer_CustomerId",
                table: "Order",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Order_NewBattery_BatteryId",
                table: "Order",
                column: "BatteryId",
                principalTable: "NewBattery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Vehicle_VehicleId",
                table: "Order",
                column: "VehicleId",
                principalTable: "Vehicle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Order_OrderId",
                table: "Transaction",
                column: "OrderId",
                principalTable: "Order",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_Customer_CustomerId",
                table: "Order");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_NewBattery_BatteryId",
                table: "Order");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_Vehicle_VehicleId",
                table: "Order");

            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Order_OrderId",
                table: "Transaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Order",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "EmployeeType",
                table: "Employee");

            migrationBuilder.RenameTable(
                name: "Order",
                newName: "Sale");

            migrationBuilder.RenameIndex(
                name: "IX_Order_VehicleId",
                table: "Sale",
                newName: "IX_Sale_VehicleId");

            migrationBuilder.RenameIndex(
                name: "IX_Order_CustomerId",
                table: "Sale",
                newName: "IX_Sale_CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_Order_BatteryId",
                table: "Sale",
                newName: "IX_Sale_BatteryId");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                table: "Sale",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Sale",
                table: "Sale",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sale_Customer_CustomerId",
                table: "Sale",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sale_NewBattery_BatteryId",
                table: "Sale",
                column: "BatteryId",
                principalTable: "NewBattery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sale_Vehicle_VehicleId",
                table: "Sale",
                column: "VehicleId",
                principalTable: "Vehicle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Sale_OrderId",
                table: "Transaction",
                column: "OrderId",
                principalTable: "Sale",
                principalColumn: "Id");
        }
    }
}
