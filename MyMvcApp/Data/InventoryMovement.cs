namespace MyMvcApp.Data;

public sealed class InventoryMovement
{
    public int Id { get; set; }
    public required string ReceiptNumber { get; set; }
    public required string BranchName { get; set; }
    public required string MovementType { get; set; }
    public int MotorcycleId { get; set; }
    public Motorcycle Motorcycle { get; set; } = null!;
    public int Quantity { get; set; }
    public string? Note { get; set; }
    public required string CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
