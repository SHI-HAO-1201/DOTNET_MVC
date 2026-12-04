namespace MyMvcApp.Data;

public static class MotorcycleAvailabilityStatus
{
    public const string ForSale = "ForSale";
    public const string Incoming = "Incoming";
}

public sealed class Motorcycle
{
    public Motorcycle() { }

    public Motorcycle(int id, string name, string brand, string type, long price, string engine,
        string power, string gear, string image, string code)
    {
        Id = id;
        Name = name;
        Brand = brand;
        Type = type;
        Price = price;
        Engine = engine;
        Power = power;
        Gear = gear;
        Image = image;
        Code = code;
    }

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public long Price { get; set; }
    public string Engine { get; set; } = string.Empty;
    public string Power { get; set; } = string.Empty;
    public string Gear { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsHiddenByStock
    {
        get => StockQuantity == 0 && !IsActive;
        set { }
    }
    public string AvailabilityStatus
    {
        get => StockQuantity > 0 ? MotorcycleAvailabilityStatus.ForSale : MotorcycleAvailabilityStatus.Incoming;
        set { }
    }
    public bool CanBePurchased => IsActive
        && AvailabilityStatus == MotorcycleAvailabilityStatus.ForSale
        && StockQuantity > 0;

    public string ImageUrl
    {
        get
        {
            var legacyImage = GetReplacementForBrokenCatalogImage();
            if (legacyImage is not null) return legacyImage;

            return Uri.TryCreate(Image, UriKind.Absolute, out var imageUri)
                && (imageUri.Scheme == Uri.UriSchemeHttp || imageUri.Scheme == Uri.UriSchemeHttps)
                    ? Image
                    : Image.StartsWith("photo-", StringComparison.Ordinal)
                        ? $"https://images.unsplash.com/{Image}?auto=format&fit=crop&w=1200&q=85"
                        : "/images/motorcycle-placeholder.svg";
        }
    }

    private string? GetReplacementForBrokenCatalogImage()
    {
        var replacement = Name.Contains("Winner X", StringComparison.OrdinalIgnoreCase)
            ? "https://files01.danhgiaxe.com/x9HeUF6kgQ8BPVY7W5K1tqazmX0%3D/fit-in/2560x0/20240214/gia-xe-honda-winner-x-2024-01-225109.jpeg"
            : Name.Contains("CBR650R", StringComparison.OrdinalIgnoreCase)
                ? "https://images.unsplash.com/photo-1558981403-c5f9899a28bc?auto=format&fit=crop&w=1200&q=85"
                : Name.Contains("Panigale V2", StringComparison.OrdinalIgnoreCase)
                    ? "https://mediahouse.ducati.com/wp-content/uploads/2025/10/7ce46cb2397b6477d8a19981cdbadf6c-m.jpg.webp?t=1791059376"
                    : null;

        return replacement;
    }
}
