using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Categories
        public async Task<IActionResult> Index(string searchString)
        {
            var categories = _context.Categories.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                categories = categories.Where(c =>
                    c.CategoryName.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            var result = await categories
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            return View(result);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            category.CategoryName = category.CategoryName?.Trim() ?? "";

            if (await _context.Categories.AnyAsync(c =>
                c.CategoryName.ToLower() == category.CategoryName.ToLower()))
            {
                ModelState.AddModelError(
                    "CategoryName",
                    "This category already exists.");
            }

            if (ModelState.IsValid)
            {
                category.IsActive = true;

                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Category added successfully.";

                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.CategoryId)
            {
                return NotFound();
            }

            category.CategoryName = category.CategoryName?.Trim() ?? "";

            if (await _context.Categories.AnyAsync(c =>
                c.CategoryId != id &&
                c.CategoryName.ToLower() == category.CategoryName.ToLower()))
            {
                ModelState.AddModelError(
                    "CategoryName",
                    "Another category already uses this name.");
            }

            if (ModelState.IsValid)
            {
                var existingCategory = await _context.Categories.FindAsync(id);

                if (existingCategory == null)
                {
                    return NotFound();
                }

                existingCategory.CategoryName = category.CategoryName;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Category updated successfully.";

                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        // POST: Categories/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            category.IsActive = false;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Category deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // POST: Categories/Reactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            category.IsActive = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Category reactivated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}