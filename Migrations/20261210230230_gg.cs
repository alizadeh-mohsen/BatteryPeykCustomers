using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class gg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WarehouseMovement_Branch_BranchId",
                table: "WarehouseMovement");

            migrationBuilder.DropIndex(
                name: "IX_WarehouseMovement_BranchId",
                table: "WarehouseMovement");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "WarehouseMovement");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "WarehouseMovement",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DestinationBranchId",
                table: "WarehouseMovement",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SourceBranchId",
                table: "WarehouseMovement",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseMovement_DestinationBranchId",
                table: "WarehouseMovement",
                column: "DestinationBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseMovement_SourceBranchId",
                table: "WarehouseMovement",
                column: "SourceBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_WarehouseMovement_Branch_DestinationBranchId",
                table: "WarehouseMovement",
                column: "DestinationBranchId",
                principalTable: "Branch",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WarehouseMovement_Branch_SourceBranchId",
                table: "WarehouseMovement",
                column: "SourceBranchId",
                principalTable: "Branch",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WarehouseMovement_Branch_DestinationBranchId",
                table: "WarehouseMovement");

            migrationBuilder.DropForeignKey(
                name: "FK_WarehouseMovement_Branch_SourceBranchId",
                table: "WarehouseMovement");

            migrationBuilder.DropIndex(
                name: "IX_WarehouseMovement_DestinationBranchId",
                table: "WarehouseMovement");

            migrationBuilder.DropIndex(
                name: "IX_WarehouseMovement_SourceBranchId",
                table: "WarehouseMovement");

            migrationBuilder.DropColumn(
                name: "DestinationBranchId",
                table: "WarehouseMovement");

            migrationBuilder.DropColumn(
                name: "SourceBranchId",
                table: "WarehouseMovement");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "WarehouseMovement",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "WarehouseMovement",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseMovement_BranchId",
                table: "WarehouseMovement",
                column: "BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_WarehouseMovement_Branch_BranchId",
                table: "WarehouseMovement",
                column: "BranchId",
                principalTable: "Branch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
