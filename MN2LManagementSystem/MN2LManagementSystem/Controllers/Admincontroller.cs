
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.ViewModels;

namespace MN2LManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = new AdminDashboard
            {
                TotalUsers = await _context.Users.CountAsync(),

                ActiveUsers = await _context.Users
                    .CountAsync(u => u.IsActive),

                TotalRequests = await _context.Requests.CountAsync(),

                PendingRequests = await _context.Requests
                    .CountAsync(r => r.Status == "Pending"),

                TotalCategories = await _context.Categories.CountAsync(),

                ActiveCategories = await _context.Categories
                    .CountAsync(c => c.IsActive)
            };

            return View(dashboard);
        }
    }
}
