using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;using MN2LManagementSystem.Data;using MN2LManagementSystem.Models;
namespace MN2LManagementSystem.Controllers;
[Authorize(Roles="Administrator")] public class AdminController:Controller
{
 private readonly ApplicationDbContext _db;public AdminController(ApplicationDbContext db)=>_db=db;
 public async Task<IActionResult> Index(){var m=new AdminDashboard{TotalUsers=await _db.Users.CountAsync(),ActiveUsers=await _db.Users.CountAsync(u=>u.IsActive),TotalRequests=await _db.Requests.CountAsync(),PendingRequests=await _db.Requests.CountAsync(r=>r.Status=="Pending"),TotalCategories=await _db.Categories.CountAsync(),ActiveCategories=await _db.Categories.CountAsync(c=>c.IsActive)};return View(m);}
}
