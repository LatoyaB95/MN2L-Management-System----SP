using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    public class RequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all requests
        public async Task<IActionResult> Index()
        {
            var requests = await _context.Requests
                .Include(r => r.Category)
                .ToListAsync();

            return View(requests);
        }

        // Display create request page
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View();
        }

        // Save new request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FacilityRequest request)
        {
            if (ModelState.IsValid)
            {
                request.Status = "Pending";

                _context.Requests.Add(request);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadCategories();
            return View(request);
        }

        // Display edit request page
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var request = await _context.Requests.FindAsync(id);

            if (request == null)
                return NotFound();

            await LoadCategories();
            return View(request);
        }

        // Save request changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FacilityRequest request)
        {
            if (id != request.RequestId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(request);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadCategories();
            return View(request);
        }

        // Delete request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _context.Requests.FindAsync(id);

            if (request != null)
            {
                _context.Requests.Remove(request);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Update request status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var request = await _context.Requests.FindAsync(id);

            if (request == null)
                return NotFound();

            var allowedStatuses = new[]
            {
                "Pending",
                "In Progress",
                "Completed",
                "Rejected"
            };

            if (!allowedStatuses.Contains(status))
                return BadRequest();

            request.Status = status;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCategories()
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories
                    .Where(c => c.IsActive)
                    .ToListAsync(),
                "CategoryId",
                "CategoryName"
            );
        }
    }
}