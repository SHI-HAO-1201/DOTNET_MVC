using MyMvcApp.Data;

namespace MyMvcApp.Models;

public sealed class AdminInventoryReceiptsViewModel
{
    public IReadOnlyList<InventoryMovement> Receipts { get; init; } = Array.Empty<InventoryMovement>();
    public IReadOnlyList<Motorcycle> Products { get; init; } = Array.Empty<Motorcycle>();
    public IReadOnlyList<InventoryBranch> Branches { get; init; } = Array.Empty<InventoryBranch>();
    public IReadOnlyList<AdminBranchInventorySummary> BranchSummaries { get; init; } = Array.Empty<AdminBranchInventorySummary>();
    public int ReceiptsToday { get; init; }
    public int TotalImported { get; init; }
    public int TotalExported { get; init; }
    public int? SelectedMotorcycleId { get; init; }
    public int? SelectedBranchId { get; init; }
}

public sealed record AdminBranchInventorySummary(string BranchName, int ProductCount, int UnitCount, bool IsActive);
