using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MyMvcApp.Data;

#nullable disable

namespace MyMvcApp.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261204180000_AddInventoryMovements")]
public sealed class AddInventoryMovements : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "InventoryMovements",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReceiptNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                BranchName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                MovementType = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                MotorcycleId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryMovements", movement => movement.Id);
                table.ForeignKey(
                    name: "FK_InventoryMovements_XeMays_MotorcycleId",
                    column: movement => movement.MotorcycleId,
                    principalTable: "XeMays",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_InventoryMovements_BranchName_CreatedAtUtc",
            table: "InventoryMovements",
            columns: new[] { "BranchName", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_InventoryMovements_MotorcycleId",
            table: "InventoryMovements",
            column: "MotorcycleId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryMovements_ReceiptNumber",
            table: "InventoryMovements",
            column: "ReceiptNumber",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "InventoryMovements");
    }
}
