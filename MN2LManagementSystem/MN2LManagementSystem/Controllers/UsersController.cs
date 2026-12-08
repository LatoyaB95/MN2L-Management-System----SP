using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.Models;
using MN2LManagementSystem.ViewModels;

namespace MN2LManagementSystem.Controllers;

public class UsersController : Controller
{
    private readonly ApplicationDbContext db;

    public UsersController(ApplicationDbContext context)
    {
        db = context;
    }

    // DISPLAY ALL USERS
    public async Task<IActionResult> Index(string? search)
    {
        var query = db.Users
            .Include(x => x.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.FullName.Contains(search) ||
                x.Email.Contains(search));
        }

        ViewBag.Search = search;

        return View(
            await query.OrderBy(x => x.FullName).ToListAsync()
        );
    }

    // DISPLAY CREATE PAGE
    public async Task<IActionResult> Create()
    {
        var model = new UserFormViewModel();

        await PopulateRoles(model);

        return View(model);
    }

    // SAVE NEW USER
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        UserFormViewModel model)
    {
        if (await db.Users.AnyAsync(
            x => x.Email == model.Email))
        {
            ModelState.AddModelError(
                "Email",
                "Email already exists."
            );
        }

        if (!ModelState.IsValid)
        {
            await PopulateRoles(model);
            return View(model);
        }

        var user = new User
        {
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim(),
            RoleId = model.RoleId,
            IsActive = true
        };

        db.Users.Add(user);

        await db.SaveChangesAsync();

        TempData["Success"] = "User added successfully.";

        return RedirectToAction(nameof(Index));
    }

    // DISPLAY EDIT PAGE
    public async Task<IActionResult> Edit(int id)
    {
        var user = await db.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        var model = new UserFormViewModel
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            RoleId = user.RoleId,
            IsActive = user.IsActive
        };

        await PopulateRoles(model);

        return View(model);
    }

    // SAVE EDITED USER
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UserFormViewModel model)
    {
        if (id != model.UserId)
            return BadRequest();

        if (await db.Users.AnyAsync(
            x => x.Email == model.Email &&
                 x.UserId != id))
        {
            ModelState.AddModelError(
                "Email",
                "Email already exists."
            );
        }

        if (!ModelState.IsValid)
        {
            await PopulateRoles(model);
            return View(model);
        }

        var user = await db.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        user.FullName = model.FullName.Trim();
        user.Email = model.Email.Trim();
        user.RoleId = model.RoleId;
        user.IsActive = model.IsActive;

        await db.SaveChangesAsync();

        TempData["Success"] = "User updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // DEACTIVATE USER
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var user = await db.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        user.IsActive = false;

        await db.SaveChangesAsync();

        TempData["Success"] = "User deactivated.";

        return RedirectToAction(nameof(Index));
    }

    // REACTIVATE USER
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(int id)
    {
        var user = await db.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        user.IsActive = true;

        await db.SaveChangesAsync();

        TempData["Success"] = "User reactivated.";

        return RedirectToAction(nameof(Index));
    }

    // LOAD ROLE DROPDOWN
    private async Task PopulateRoles(
        UserFormViewModel model)
    {
        model.Roles = await db.Roles
            .OrderBy(x => x.RoleName)
            .Select(x => new SelectListItem(
                x.RoleName,
                x.RoleId.ToString()
            ))
            .ToListAsync();
    }
}