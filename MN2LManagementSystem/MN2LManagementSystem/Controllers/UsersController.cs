using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MN2LManagementSystem.Models;
using MN2LManagementSystem.ViewModels;
namespace MN2LManagementSystem.Controllers;
[Authorize(Roles="Administrator")]
public class UsersController : Controller
{
 private readonly UserManager<UsersModel> _users; private readonly RoleManager<IdentityRole> _roles;
 public UsersController(UserManager<UsersModel> users,RoleManager<IdentityRole> roles){_users=users;_roles=roles;}
 public async Task<IActionResult> Index(string? searchString)
 {
  var list=await _users.GetUsersInRoleAsync("Requester");
  var q=list.AsQueryable(); if(!string.IsNullOrWhiteSpace(searchString))q=q.Where(u=>(u.FullName??"").Contains(searchString,StringComparison.OrdinalIgnoreCase)||(u.Email??"").Contains(searchString,StringComparison.OrdinalIgnoreCase));
  ViewData["SearchString"]=searchString;return View(q.OrderBy(u=>u.FullName).ToList());
 }
 [HttpGet] public IActionResult Create()=>View(new UserFormViewModel());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(UserFormViewModel model)
 {
  if(!ModelState.IsValid)return View(model);
  if(await _users.FindByEmailAsync(model.Email)!=null){ModelState.AddModelError(nameof(model.Email),"This email address is already registered.");return View(model);}
  if(!await _roles.RoleExistsAsync("Requester")){var rr=await _roles.CreateAsync(new IdentityRole("Requester"));if(!rr.Succeeded){foreach(var e in rr.Errors)ModelState.AddModelError("",e.Description);return View(model);}}
  var user=new UsersModel{UserName=model.Email.Trim(),Email=model.Email.Trim(),FullName=model.FullName.Trim(),IsActive=true,EmailConfirmed=true};
  var created=await _users.CreateAsync(user,model.TemporaryPassword);if(!created.Succeeded){foreach(var e in created.Errors)ModelState.AddModelError("",e.Description);return View(model);}
  var assigned=await _users.AddToRoleAsync(user,"Requester");if(!assigned.Succeeded){await _users.DeleteAsync(user);foreach(var e in assigned.Errors)ModelState.AddModelError("",e.Description);return View(model);}
  TempData["Success"]="Requester account created successfully.";return RedirectToAction(nameof(Index));
 }
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Deactivate(string id)=>await SetActive(id,false);
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Reactivate(string id)=>await SetActive(id,true);
 private async Task<IActionResult> SetActive(string id,bool active){var user=await _users.FindByIdAsync(id);if(user==null||!await _users.IsInRoleAsync(user,"Requester"))return NotFound();user.IsActive=active;var r=await _users.UpdateAsync(user);TempData[r.Succeeded?"Success":"Error"]=r.Succeeded?(active?"Requester reactivated.":"Requester deactivated."):string.Join(" ",r.Errors.Select(e=>e.Description));return RedirectToAction(nameof(Index));}
}
