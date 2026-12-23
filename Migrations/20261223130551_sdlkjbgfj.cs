using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class sdlkjbgfj : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BranchId_BatteryCategory",
                table: "OldBattery");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Battery",
                newName: "Profit");

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BranchId",
                table: "OldBattery",
                column: "BranchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BranchId",
                table: "OldBattery");

            migrationBuilder.RenameColumn(
                name: "Profit",
                table: "Battery",
                newName: "Price");

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BranchId_BatteryCategory",
                table: "OldBattery",
                columns: new[] { "BranchId", "BatteryCategory" },
                unique: true);
        }
    }
}
