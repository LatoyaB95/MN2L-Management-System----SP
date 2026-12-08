using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers;

public class RolesController : Controller
{
    private readonly ApplicationDbContext db;

    public RolesController(ApplicationDbContext context)
    {
        db = context;
    }

    // DISPLAY ROLES
    public async Task<IActionResult> Index()
    {
        var roles = await db.Roles
            .Include(x => x.Users)
            .OrderBy(x => x.RoleName)
            .ToListAsync();

        return View(roles);
    }

    // DISPLAY CREATE PAGE
    public IActionResult Create()
    {
        return View();
    }

    // SAVE ROLE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Role role)
    {
        if (await db.Roles.AnyAsync(
            x => x.RoleName == role.RoleName))
        {
            ModelState.AddModelError(
                "RoleName",
                "Role already exists."
            );
        }

        if (!ModelState.IsValid)
            return View(role);

        db.Roles.Add(role);

        await db.SaveChangesAsync();

        TempData["Success"] = "Role added successfully.";

        return RedirectToAction(nameof(Index));
    }
}