using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class testsssds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Delivery_Employee_DeliveryPersonId",
                table: "Delivery");

            migrationBuilder.DropIndex(
                name: "IX_Delivery_DeliveryPersonId",
                table: "Delivery");

            migrationBuilder.DropColumn(
                name: "DeliveryPersonId",
                table: "Delivery");

            migrationBuilder.CreateIndex(
                name: "IX_Delivery_DeliveryStaffId",
                table: "Delivery",
                column: "DeliveryStaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_Delivery_Employee_DeliveryStaffId",
                table: "Delivery",
                column: "DeliveryStaffId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Delivery_Employee_DeliveryStaffId",
                table: "Delivery");

            migrationBuilder.DropIndex(
                name: "IX_Delivery_DeliveryStaffId",
                table: "Delivery");

            migrationBuilder.AddColumn<int>(
                name: "DeliveryPersonId",
                table: "Delivery",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Delivery_DeliveryPersonId",
                table: "Delivery",
                column: "DeliveryPersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Delivery_Employee_DeliveryPersonId",
                table: "Delivery",
                column: "DeliveryPersonId",
                principalTable: "Employee",
                principalColumn: "Id");
        }
    }
}
