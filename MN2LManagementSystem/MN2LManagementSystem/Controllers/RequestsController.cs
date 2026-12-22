using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Data;
using MN2LManagementSystem.Models;
namespace MN2LManagementSystem.Controllers;
[Authorize]
public class RequestsController : Controller
{
 private readonly ApplicationDbContext _db;private readonly UserManager<UsersModel> _users;
 public RequestsController(ApplicationDbContext db,UserManager<UsersModel> users){_db=db;_users=users;}
 [Authorize(Roles="Administrator")] public async Task<IActionResult> Index()=>View(await _db.Requests.Include(r=>r.Category).Include(r=>r.Requester).OrderByDescending(r=>r.RequestId).ToListAsync());
 [Authorize(Roles="Requester"),HttpGet] public async Task<IActionResult> MyRequests(){var id=_users.GetUserId(User);return View(await _db.Requests.Include(r=>r.Category).Where(r=>r.RequesterId==id).OrderByDescending(r=>r.RequestId).ToListAsync());}
 [Authorize(Roles="Requester"),HttpGet] public async Task<IActionResult> Create(){await LoadCategories();return View();}
 [Authorize(Roles="Requester"),HttpPost,ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(FacilityRequest request){ModelState.Remove(nameof(request.RequesterId));ModelState.Remove(nameof(request.Requester));if(!ModelState.IsValid){await LoadCategories();return View(request);}request.RequesterId=_users.GetUserId(User);request.Status="Pending";_db.Requests.Add(request);await _db.SaveChangesAsync();TempData["Success"]="Your request was submitted.";return RedirectToAction(nameof(MyRequests));}
 [Authorize(Roles="Administrator"),HttpPost,ValidateAntiForgeryToken]
 public async Task<IActionResult> UpdateStatus(int id,string status){if(!new[]{"Pending","In Progress","Completed","Rejected"}.Contains(status))return BadRequest();var r=await _db.Requests.FindAsync(id);if(r==null)return NotFound();r.Status=status;await _db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Administrator"),HttpPost,ValidateAntiForgeryToken]
 public async Task<IActionResult> Delete(int id){var r=await _db.Requests.FindAsync(id);if(r!=null){_db.Requests.Remove(r);await _db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
 private async Task LoadCategories()=>ViewBag.Categories=new SelectList(await _db.Categories.Where(c=>c.IsActive).OrderBy(c=>c.CategoryName).ToListAsync(),"CategoryId","CategoryName");
}
