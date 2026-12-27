using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class dtaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Delivery_Employee_DeliveryStaffId",
                table: "Delivery");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_Employee_DeliveryStaffId",
                table: "Order");

            migrationBuilder.DropTable(
                name: "Employee");

            migrationBuilder.CreateTable(
                name: "DeliveryStaff",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FeePerDelivery = table.Column<int>(type: "int", nullable: true),
                    OvertimeFeePerDelivery = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryStaff", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Delivery_DeliveryStaff_DeliveryStaffId",
                table: "Delivery",
                column: "DeliveryStaffId",
                principalTable: "DeliveryStaff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Order_DeliveryStaff_DeliveryStaffId",
                table: "Order",
                column: "DeliveryStaffId",
                principalTable: "DeliveryStaff",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Delivery_DeliveryStaff_DeliveryStaffId",
                table: "Delivery");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_DeliveryStaff_DeliveryStaffId",
                table: "Order");

            migrationBuilder.DropTable(
                name: "DeliveryStaff");

            migrationBuilder.CreateTable(
                name: "Employee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeType = table.Column<int>(type: "int", nullable: false),
                    FeePerdelivery = table.Column<int>(type: "int", nullable: true),
                    FixedSalary = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OvertimeFeePerDelivery = table.Column<int>(type: "int", nullable: true),
                    Stafftype = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Delivery_Employee_DeliveryStaffId",
                table: "Delivery",
                column: "DeliveryStaffId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Employee_DeliveryStaffId",
                table: "Order",
                column: "DeliveryStaffId",
                principalTable: "Employee",
                principalColumn: "Id");
        }
    }
}
