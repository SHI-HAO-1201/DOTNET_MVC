using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers;

public class HomeController(AppDbContext database) : Controller
{
    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;
        ViewData["Offers"] = await database.Promotions.AsNoTracking()
            .Where(promotion => promotion.IsActive && promotion.StartsAtUtc <= now && promotion.EndsAtUtc >= now)
            .OrderBy(promotion => promotion.EndsAtUtc).Take(3).ToListAsync();
        ViewData["Reviews"] = await database.Reviews.AsNoTracking().Include(review => review.Motorcycle)
            .Where(review => review.IsVisible).OrderByDescending(review => review.CreatedAtUtc).Take(3).ToListAsync();
        return View(await database.Motorcycles.AsNoTracking().Where(product => product.IsActive)
            .OrderByDescending(product => product.StockQuantity > 0).ThenBy(product => product.Id).Take(6).ToListAsync());
    }

    public IActionResult Collections() => View();

    public IActionResult Magazine() => View();

    public async Task<IActionResult> Offers()
    {
        var now = DateTime.UtcNow;
        return View(await database.Promotions.AsNoTracking()
            .Where(promotion => promotion.IsActive && promotion.StartsAtUtc <= now && promotion.EndsAtUtc >= now)
            .OrderBy(promotion => promotion.EndsAtUtc)
            .ToListAsync());
    }

    public IActionResult Privacy() => View();

    public IActionResult About() => View();

    public IActionResult Showroom() => View();

    public IActionResult Contact() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(string name, string email, string message)
    {
        ViewData["Submitted"] = true;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
