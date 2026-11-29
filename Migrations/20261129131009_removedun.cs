using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class removedun : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Battery_Brand_BrandId",
                table: "Battery");

            migrationBuilder.DropForeignKey(
                name: "FK_NewBattery_Branch_BranchId",
                table: "NewBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_OldBattery_Branch_BranchId",
                table: "OldBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_Sale_Transaction_TransactionId1",
                table: "Sale");

            migrationBuilder.DropForeignKey(
                name: "FK_UsedBattery_Branch_BranchId",
                table: "UsedBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyBattery_Branch_BranchId",
                table: "WarrantyBattery");

            migrationBuilder.DropIndex(
                name: "IX_WarrantyBattery_BranchId_BatteryId",
                table: "WarrantyBattery");

            migrationBuilder.DropIndex(
                name: "IX_UsedBattery_BranchId_BatteryId",
                table: "UsedBattery");

            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BranchId_BatteryId",
                table: "OldBattery");

            migrationBuilder.DropIndex(
                name: "IX_NewBattery_BranchId_BatteryId",
                table: "NewBattery");

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "WarrantyBattery",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "UsedBattery",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TransactionId1",
                table: "Sale",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "OldBattery",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "NewBattery",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Expense",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "OvertimeFeePerDelivery",
                table: "Employee",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Employee",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<int>(
                name: "FixedSalary",
                table: "Employee",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FeePerdelivery",
                table: "Employee",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Debt",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Customer",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Credit",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "BrandId",
                table: "Battery",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "BankAccount",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "AccountNumber",
                table: "BankAccount",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyBattery_BranchId_BatteryId",
                table: "WarrantyBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsedBattery_BranchId_BatteryId",
                table: "UsedBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BranchId_BatteryId",
                table: "OldBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NewBattery_BranchId_BatteryId",
                table: "NewBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Battery_Brand_BrandId",
                table: "Battery",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NewBattery_Branch_BranchId",
                table: "NewBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OldBattery_Branch_BranchId",
                table: "OldBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sale_Transaction_TransactionId1",
                table: "Sale",
                column: "TransactionId1",
                principalTable: "Transaction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsedBattery_Branch_BranchId",
                table: "UsedBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyBattery_Branch_BranchId",
                table: "WarrantyBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Battery_Brand_BrandId",
                table: "Battery");

            migrationBuilder.DropForeignKey(
                name: "FK_NewBattery_Branch_BranchId",
                table: "NewBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_OldBattery_Branch_BranchId",
                table: "OldBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_Sale_Transaction_TransactionId1",
                table: "Sale");

            migrationBuilder.DropForeignKey(
                name: "FK_UsedBattery_Branch_BranchId",
                table: "UsedBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyBattery_Branch_BranchId",
                table: "WarrantyBattery");

            migrationBuilder.DropIndex(
                name: "IX_WarrantyBattery_BranchId_BatteryId",
                table: "WarrantyBattery");

            migrationBuilder.DropIndex(
                name: "IX_UsedBattery_BranchId_BatteryId",
                table: "UsedBattery");

            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BranchId_BatteryId",
                table: "OldBattery");

            migrationBuilder.DropIndex(
                name: "IX_NewBattery_BranchId_BatteryId",
                table: "NewBattery");

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "WarrantyBattery",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "UsedBattery",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "TransactionId1",
                table: "Sale",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "OldBattery",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "NewBattery",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Expense",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "OvertimeFeePerDelivery",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Employee",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "FixedSalary",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FeePerdelivery",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Debt",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Customer",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Credit",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BrandId",
                table: "Battery",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "BankAccount",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AccountNumber",
                table: "BankAccount",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyBattery_BranchId_BatteryId",
                table: "WarrantyBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true,
                filter: "[BranchId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UsedBattery_BranchId_BatteryId",
                table: "UsedBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true,
                filter: "[BranchId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BranchId_BatteryId",
                table: "OldBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true,
                filter: "[BranchId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NewBattery_BranchId_BatteryId",
                table: "NewBattery",
                columns: new[] { "BranchId", "BatteryId" },
                unique: true,
                filter: "[BranchId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Battery_Brand_BrandId",
                table: "Battery",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NewBattery_Branch_BranchId",
                table: "NewBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OldBattery_Branch_BranchId",
                table: "OldBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sale_Transaction_TransactionId1",
                table: "Sale",
                column: "TransactionId1",
                principalTable: "Transaction",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsedBattery_Branch_BranchId",
                table: "UsedBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyBattery_Branch_BranchId",
                table: "WarrantyBattery",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id");
        }
    }
}
