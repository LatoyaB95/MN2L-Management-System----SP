using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;

namespace MN2LManagementSystem.Controllers;

public class ReportsController : Controller
{
    private readonly ApplicationDbContext db;

    public ReportsController(ApplicationDbContext context)
    {
        db = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Total =
            await db.Requests.CountAsync();

        ViewBag.Pending =
            await db.Requests.CountAsync(
                x => x.Status == "Pending");

        ViewBag.Approved =
            await db.Requests.CountAsync(
                x => x.Status == "Approved");

        ViewBag.Completed =
            await db.Requests.CountAsync(
                x => x.Status == "Completed");

        ViewBag.Rejected =
            await db.Requests.CountAsync(
                x => x.Status == "Rejected");

        ViewBag.ByCategory = await db.Requests
            .Include(x => x.Category)
            .GroupBy(x => x.Category!.CategoryName)
            .Select(g => new CategoryRow
            {
                CategoryName = g.Key,
                Total = g.Count()
            })
            .OrderBy(x => x.CategoryName)
            .ToListAsync();

        return View();
    }

    public class CategoryRow
    {
        public string CategoryName { get; set; } = "";

        public int Total { get; set; }
    }
}