using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models;

public sealed class AdminBranchInput
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Address { get; set; }
}
