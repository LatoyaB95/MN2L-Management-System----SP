
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString)
        {
            var categories = _context.Categories.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                categories = categories.Where(c =>
                    c.CategoryName.Contains(searchString));
            }

            ViewData["SearchString"] = searchString;

            return View(await categories
                .OrderBy(c => c.CategoryName)
                .ToListAsync());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (await _context.Categories.AnyAsync(c =>
                c.CategoryName == category.CategoryName))
            {
                ModelState.AddModelError(
                    "CategoryName",
                    "This category already exists.");
            }

            if (!ModelState.IsValid)
                return View(category);

            category.IsActive = true;

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Category created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.CategoryId)
                return NotFound();

            if (await _context.Categories.AnyAsync(c =>
                c.CategoryName == category.CategoryName &&
                c.CategoryId != id))
            {
                ModelState.AddModelError(
                    "CategoryName",
                    "This category already exists.");
            }

            if (!ModelState.IsValid)
                return View(category);

            var existingCategory =
                await _context.Categories.FindAsync(id);

            if (existingCategory == null)
                return NotFound();

            existingCategory.CategoryName = category.CategoryName;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Category updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            category.IsActive = false;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Category deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            category.IsActive = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Category reactivated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
