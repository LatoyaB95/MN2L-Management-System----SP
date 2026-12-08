using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

   
        public async Task<IActionResult> Index()
        {
            var inventory = await _context.InventoryItems
                .OrderBy(i => i.ItemName)
                .ToListAsync();

            return View(inventory);
        }

   
        public IActionResult Create()
        {
            return View();
        }

     
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inventory inventory)
        {
            if (ModelState.IsValid)
            {
                _context.InventoryItems.Add(inventory);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Inventory item added successfully.";

                return RedirectToAction(nameof(Index));
            }

            return View(inventory);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inventory = await _context.InventoryItems
                .FindAsync(id);

            if (inventory == null)
            {
                return NotFound();
            }

            return View(inventory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Inventory inventory)
        {
            if (id != inventory.InventoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inventory);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Inventory item updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.InventoryItems.Any(
                        i => i.InventoryId == inventory.InventoryId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(inventory);
        }
    }
}