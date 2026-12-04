using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MyMvcApp.Data;

#nullable disable

namespace MyMvcApp.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261204190000_AddInventoryBranches")]
public sealed class AddInventoryBranches : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "InventoryBranches",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_InventoryBranches", branch => branch.Id));

        migrationBuilder.CreateIndex(
            name: "IX_InventoryBranches_Name",
            table: "InventoryBranches",
            column: "Name",
            unique: true);

        migrationBuilder.Sql("""
            INSERT INTO dbo.InventoryBranches (Name, Address, IsActive, CreatedAtUtc)
            SELECT branchNames.Name, NULL, 1, SYSUTCDATETIME()
            FROM (
                SELECT LEFT(LTRIM(RTRIM(StoreLocation)), 120) AS Name
                FROM dbo.StaffMembers
                WHERE NULLIF(LTRIM(RTRIM(StoreLocation)), N'') IS NOT NULL
                UNION
                SELECT LEFT(LTRIM(RTRIM(BranchName)), 120) AS Name
                FROM dbo.InventoryMovements
                WHERE NULLIF(LTRIM(RTRIM(BranchName)), N'') IS NOT NULL
                UNION
                SELECT N'Showroom chính' AS Name
            ) AS branchNames
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.InventoryBranches AS existingBranch WHERE existingBranch.Name = branchNames.Name
            );
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "InventoryBranches");
    }
}
