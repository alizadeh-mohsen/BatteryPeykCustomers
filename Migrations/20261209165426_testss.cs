using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class testss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UsedBattery_BranchId_Amperage",
                table: "UsedBattery");

            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BranchId_BatteryType",
                table: "OldBattery");

            migrationBuilder.DropColumn(
                name: "BatteryType",
                table: "NewBattery");

            migrationBuilder.CreateIndex(
                name: "IX_UsedBattery_BranchId",
                table: "UsedBattery",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BranchId",
                table: "OldBattery",
                column: "BranchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UsedBattery_BranchId",
                table: "UsedBattery");

            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BranchId",
                table: "OldBattery");

            migrationBuilder.AddColumn<int>(
                name: "BatteryType",
                table: "NewBattery",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UsedBattery_BranchId_Amperage",
                table: "UsedBattery",
                columns: new[] { "BranchId", "Amperage" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BranchId_BatteryType",
                table: "OldBattery",
                columns: new[] { "BranchId", "BatteryType" },
                unique: true,
                filter: "[BatteryType] IS NOT NULL");
        }
    }
}
