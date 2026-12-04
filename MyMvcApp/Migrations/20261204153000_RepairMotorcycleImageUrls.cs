using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MyMvcApp.Data;

#nullable disable

namespace MyMvcApp.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261204153000_RepairMotorcycleImageUrls")]
public sealed class RepairMotorcycleImageUrls : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(MotorcycleImageCatalog.RepairSql);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Keep the repaired image URLs when rolling back unrelated schema changes.
    }
}
