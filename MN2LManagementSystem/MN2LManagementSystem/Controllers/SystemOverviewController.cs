
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.ViewModels;

namespace MN2LManagementSystem.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class SystemOverviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SystemOverviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var overview = new SystemOverview
            {
                TotalUsers = await _context.Users.CountAsync(),

                TotalCategories = await _context.Categories.CountAsync(),

                TotalRequests = await _context.Requests.CountAsync(),

                PendingRequests = await _context.Requests
                    .CountAsync(r => r.Status == "Pending"),

                CompletedRequests = await _context.Requests
                    .CountAsync(r => r.Status == "Completed"),

                TotalInventoryItems = await _context.InventoryItems
                    .CountAsync(),

                TotalInventoryQuantity =
                    await _context.InventoryItems
                        .SumAsync(i => (int?)i.Quantity) ?? 0
            };

            return View(overview);
        }
    }
}
