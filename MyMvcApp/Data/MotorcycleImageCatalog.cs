namespace MyMvcApp.Data;

public static class MotorcycleImageCatalog
{
    public const string RepairSql = """
        UPDATE dbo.XeMays
        SET HinhAnh = N'https://files01.danhgiaxe.com/x9HeUF6kgQ8BPVY7W5K1tqazmX0%3D/fit-in/2560x0/20240214/gia-xe-honda-winner-x-2024-01-225109.jpeg'
        WHERE TenXe LIKE N'%Winner X%';

        UPDATE dbo.XeMays
        SET HinhAnh = N'https://images.unsplash.com/photo-1558981403-c5f9899a28bc?auto=format&fit=crop&w=1200&q=85'
        WHERE TenXe LIKE N'%CBR650R%';

        UPDATE dbo.XeMays
        SET HinhAnh = N'https://mediahouse.ducati.com/wp-content/uploads/2025/10/7ce46cb2397b6477d8a19981cdbadf6c-m.jpg.webp?t=1791059376'
        WHERE TenXe LIKE N'%Panigale V2%';
        """;
}
