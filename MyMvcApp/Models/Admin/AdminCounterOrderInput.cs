using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models;

public sealed class AdminCounterOrderInput
{
    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, Phone, StringLength(32)]
    public string Phone { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(320)]
    public string Email { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Address { get; set; }

    [Range(1, int.MaxValue)]
    public int MotorcycleId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;
}
