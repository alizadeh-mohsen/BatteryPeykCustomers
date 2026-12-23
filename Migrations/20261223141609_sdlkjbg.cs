using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class sdlkjbg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "Debt",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Debt_CustomerId",
                table: "Debt",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Debt_Customer_CustomerId",
                table: "Debt",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debt_Customer_CustomerId",
                table: "Debt");

            migrationBuilder.DropIndex(
                name: "IX_Debt_CustomerId",
                table: "Debt");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "Debt");
        }
    }
}
