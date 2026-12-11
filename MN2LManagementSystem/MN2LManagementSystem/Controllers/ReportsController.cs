
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.ViewModels;

namespace MN2LManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var report = new Reports();

            report.TotalRequests = await _context.Requests.CountAsync();

            report.PendingRequests = await _context.Requests
                .CountAsync(r => r.Status == "Pending");

            report.InProgressRequests = await _context.Requests
                .CountAsync(r => r.Status == "In Progress");

            report.ApprovedRequests = await _context.Requests
                .CountAsync(r => r.Status == "Approved");

            report.CompletedRequests = await _context.Requests
                .CountAsync(r => r.Status == "Completed");

            report.RejectedRequests = await _context.Requests
                .CountAsync(r => r.Status == "Rejected");

            report.TotalInventoryItems =
                await _context.InventoryItems.CountAsync();

            report.TotalInventoryQuantity =
                await _context.InventoryItems
                    .SumAsync(i => (int?)i.Quantity) ?? 0;

            
            report.ByCategory = await _context.Requests
                .Where(r => r.Category != null)
                .GroupBy(r => r.Category!.CategoryName)
                .Select(g => new CategoryReportRow
                {
                    CategoryName = g.Key,
                    Total = g.Count()
                })
                .ToListAsync();

            return View(report);
        }
    }
}
