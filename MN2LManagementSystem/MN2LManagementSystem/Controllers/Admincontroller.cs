using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;

namespace MN2LManagementSystem.Controllers;

public class AdminController : Controller
{
    private readonly ApplicationDbContext db;

    public AdminController(ApplicationDbContext context)
    {
        db = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalUsers =
            await db.Users.CountAsync();

        ViewBag.ActiveUsers =
            await db.Users.CountAsync(x => x.IsActive);

        ViewBag.TotalRequests =
            await db.Requests.CountAsync();

        ViewBag.PendingRequests =
            await db.Requests.CountAsync(
                x => x.Status == "Pending");

        ViewBag.TotalCategories =
            await db.Categories.CountAsync(
                x => x.IsActive);

        return View();
    }
}