using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatteryPeykCustomers.Migrations
{
    /// <inheritdoc />
    public partial class batt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NewBattery_Amper_AmperId",
                table: "NewBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_NewBattery_Brand_BrandId",
                table: "NewBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_OldBattery_Amper_AmperId",
                table: "OldBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_OldBattery_Brand_BrandId",
                table: "OldBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_UsedBattery_Amper_AmperId",
                table: "UsedBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_UsedBattery_Brand_BrandId",
                table: "UsedBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyBattery_Amper_AmperId",
                table: "WarrantyBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyBattery_Brand_BrandId",
                table: "WarrantyBattery");

            migrationBuilder.DropIndex(
                name: "IX_WarrantyBattery_AmperId",
                table: "WarrantyBattery");

            migrationBuilder.DropIndex(
                name: "IX_WarrantyBattery_BranchId_AmperId_BrandId",
                table: "WarrantyBattery");

            migrationBuilder.DropIndex(
                name: "IX_UsedBattery_AmperId",
                table: "UsedBattery");

            migrationBuilder.DropIndex(
                name: "IX_UsedBattery_BranchId_AmperId_BrandId",
                table: "UsedBattery");

            migrationBuilder.DropIndex(
                name: "IX_OldBattery_AmperId",
                table: "OldBattery");

            migrationBuilder.DropIndex(
                name: "IX_OldBattery_BranchId_AmperId_BrandId",
                table: "OldBattery");

            migrationBuilder.DropIndex(
                name: "IX_NewBattery_AmperId",
                table: "NewBattery");

            migrationBuilder.DropIndex(
                name: "IX_NewBattery_BranchId_AmperId_BrandId",
                table: "NewBattery");

            migrationBuilder.DropColumn(
                name: "AmperId",
                table: "WarrantyBattery");

            migrationBuilder.DropColumn(
                name: "AmperId",
                table: "UsedBattery");

            migrationBuilder.DropColumn(
                name: "AmperId",
                table: "OldBattery");

            migrationBuilder.DropColumn(
                name: "AmperId",
                table: "NewBattery");

            migrationBuilder.DropColumn(
                name: "Battery",
                table: "Movement");

            migrationBuilder.RenameColumn(
                name: "BrandId",
                table: "WarrantyBattery",
                newName: "BatteryId");

            migrationBuilder.RenameIndex(
                name: "IX_WarrantyBattery_BrandId",
                table: "WarrantyBattery",
                newName: "IX_WarrantyBattery_BatteryId");

            migrationBuilder.RenameColumn(
                name: "BrandId",
                table: "UsedBattery",
                newName: "BatteryId");

            migrationBuilder.RenameIndex(
                name: "IX_UsedBattery_BrandId",
                table: "UsedBattery",
                newName: "IX_UsedBattery_BatteryId");

            migrationBuilder.RenameColumn(
                name: "BrandId",
                table: "OldBattery",
                newName: "BatteryId");

            migrationBuilder.RenameIndex(
                name: "IX_OldBattery_BrandId",
                table: "OldBattery",
                newName: "IX_OldBattery_BatteryId");

            migrationBuilder.RenameColumn(
                name: "BrandId",
                table: "NewBattery",
                newName: "BatteryId");

            migrationBuilder.RenameIndex(
                name: "IX_NewBattery_BrandId",
                table: "NewBattery",
                newName: "IX_NewBattery_BatteryId");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "Movement",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "BrandId",
                table: "Movement",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Battery",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AmperId = table.Column<int>(type: "int", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: false),
                    BatteryType = table.Column<int>(type: "int", nullable: false),
                    Guaranty = table.Column<int>(type: "int", nullable: false),
                    LifeExpectancy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Battery", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Battery_Amper_AmperId",
                        column: x => x.AmperId,
                        principalTable: "Amper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Battery_Brand_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brand",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_Battery_AmperId_BrandId",
                table: "Battery",
                columns: new[] { "AmperId", "BrandId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Battery_BrandId",
                table: "Battery",
                column: "BrandId");

            migrationBuilder.AddForeignKey(
                name: "FK_NewBattery_Battery_BatteryId",
                table: "NewBattery",
                column: "BatteryId",
                principalTable: "Battery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OldBattery_Battery_BatteryId",
                table: "OldBattery",
                column: "BatteryId",
                principalTable: "Battery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsedBattery_Battery_BatteryId",
                table: "UsedBattery",
                column: "BatteryId",
                principalTable: "Battery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyBattery_Battery_BatteryId",
                table: "WarrantyBattery",
                column: "BatteryId",
                principalTable: "Battery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NewBattery_Battery_BatteryId",
                table: "NewBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_OldBattery_Battery_BatteryId",
                table: "OldBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_UsedBattery_Battery_BatteryId",
                table: "UsedBattery");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyBattery_Battery_BatteryId",
                table: "WarrantyBattery");

            migrationBuilder.DropTable(
                name: "Battery");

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

            migrationBuilder.DropColumn(
                name: "BrandId",
                table: "Movement");

            migrationBuilder.RenameColumn(
                name: "BatteryId",
                table: "WarrantyBattery",
                newName: "BrandId");

            migrationBuilder.RenameIndex(
                name: "IX_WarrantyBattery_BatteryId",
                table: "WarrantyBattery",
                newName: "IX_WarrantyBattery_BrandId");

            migrationBuilder.RenameColumn(
                name: "BatteryId",
                table: "UsedBattery",
                newName: "BrandId");

            migrationBuilder.RenameIndex(
                name: "IX_UsedBattery_BatteryId",
                table: "UsedBattery",
                newName: "IX_UsedBattery_BrandId");

            migrationBuilder.RenameColumn(
                name: "BatteryId",
                table: "OldBattery",
                newName: "BrandId");

            migrationBuilder.RenameIndex(
                name: "IX_OldBattery_BatteryId",
                table: "OldBattery",
                newName: "IX_OldBattery_BrandId");

            migrationBuilder.RenameColumn(
                name: "BatteryId",
                table: "NewBattery",
                newName: "BrandId");

            migrationBuilder.RenameIndex(
                name: "IX_NewBattery_BatteryId",
                table: "NewBattery",
                newName: "IX_NewBattery_BrandId");

            migrationBuilder.AddColumn<int>(
                name: "AmperId",
                table: "WarrantyBattery",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AmperId",
                table: "UsedBattery",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AmperId",
                table: "OldBattery",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AmperId",
                table: "NewBattery",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "Movement",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Battery",
                table: "Movement",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyBattery_AmperId",
                table: "WarrantyBattery",
                column: "AmperId");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyBattery_BranchId_AmperId_BrandId",
                table: "WarrantyBattery",
                columns: new[] { "BranchId", "AmperId", "BrandId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsedBattery_AmperId",
                table: "UsedBattery",
                column: "AmperId");

            migrationBuilder.CreateIndex(
                name: "IX_UsedBattery_BranchId_AmperId_BrandId",
                table: "UsedBattery",
                columns: new[] { "BranchId", "AmperId", "BrandId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_AmperId",
                table: "OldBattery",
                column: "AmperId");

            migrationBuilder.CreateIndex(
                name: "IX_OldBattery_BranchId_AmperId_BrandId",
                table: "OldBattery",
                columns: new[] { "BranchId", "AmperId", "BrandId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NewBattery_AmperId",
                table: "NewBattery",
                column: "AmperId");

            migrationBuilder.CreateIndex(
                name: "IX_NewBattery_BranchId_AmperId_BrandId",
                table: "NewBattery",
                columns: new[] { "BranchId", "AmperId", "BrandId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_NewBattery_Amper_AmperId",
                table: "NewBattery",
                column: "AmperId",
                principalTable: "Amper",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NewBattery_Brand_BrandId",
                table: "NewBattery",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OldBattery_Amper_AmperId",
                table: "OldBattery",
                column: "AmperId",
                principalTable: "Amper",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OldBattery_Brand_BrandId",
                table: "OldBattery",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsedBattery_Amper_AmperId",
                table: "UsedBattery",
                column: "AmperId",
                principalTable: "Amper",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsedBattery_Brand_BrandId",
                table: "UsedBattery",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyBattery_Amper_AmperId",
                table: "WarrantyBattery",
                column: "AmperId",
                principalTable: "Amper",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyBattery_Brand_BrandId",
                table: "WarrantyBattery",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
