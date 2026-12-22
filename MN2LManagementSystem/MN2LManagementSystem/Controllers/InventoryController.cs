
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display inventory items
        public async Task<IActionResult> Index()
        {
            var items = await _context.InventoryItems
                .OrderBy(i => i.ItemName)
                .ToListAsync();

            return View(items);
        }

        // Display Add Item page
        public IActionResult Create()
        {
            return View();
        }

        // Save new item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inventory item)
        {
            if (!ModelState.IsValid)
                return View(item);

            _context.InventoryItems.Add(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Display Edit Item page
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var item = await _context.InventoryItems.FindAsync(id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // Save edited item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Inventory item)
        {
            if (id != item.InventoryId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(item);

            _context.InventoryItems.Update(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Delete item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.InventoryItems.FindAsync(id);

            if (item != null)
            {
                _context.InventoryItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
