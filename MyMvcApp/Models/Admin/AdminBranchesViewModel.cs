using MyMvcApp.Data;

namespace MyMvcApp.Models;

public sealed class AdminBranchesViewModel
{
    public IReadOnlyList<AdminBranchSummary> Branches { get; init; } = Array.Empty<AdminBranchSummary>();
    public int ActiveBranchCount { get; init; }
    public int TotalReceiptCount { get; init; }
}

public sealed record AdminBranchSummary(InventoryBranch Branch, int ReceiptCount);
