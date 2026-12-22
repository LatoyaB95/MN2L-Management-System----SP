using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MN2LManagementSystem.Models;
using MN2LManagementSystem.ViewModels;
namespace MN2LManagementSystem.Controllers;
public class AccountController : Controller
{
 private readonly SignInManager<UsersModel> _signInManager;
 private readonly UserManager<UsersModel> _userManager;
 public AccountController(SignInManager<UsersModel> signInManager, UserManager<UsersModel> userManager)
 { _signInManager=signInManager; _userManager=userManager; }
 [HttpGet] public IActionResult Login(string? returnUrl=null){ViewData["ReturnUrl"]=returnUrl;return View(new LoginViewModel());}
 [HttpPost,ValidateAntiForgeryToken]
 public async Task<IActionResult> Login(LoginViewModel model,string? returnUrl=null)
 {
  ViewData["ReturnUrl"]=returnUrl; if(!ModelState.IsValid)return View(model);
  var user=await _userManager.FindByEmailAsync(model.Email);
  if(user==null||!user.IsActive){ModelState.AddModelError("","Invalid login attempt or account is inactive.");return View(model);}
  var result=await _signInManager.PasswordSignInAsync(user,model.Password,model.RememberMe,true);
  if(result.Succeeded){if(!string.IsNullOrEmpty(returnUrl)&&Url.IsLocalUrl(returnUrl))return LocalRedirect(returnUrl);
   if(await _userManager.IsInRoleAsync(user,"Administrator"))return RedirectToAction("Index","Admin");
   return RedirectToAction("Requester","Dashboard");}
  ModelState.AddModelError("",result.IsLockedOut?"Your account is temporarily locked.":"Invalid login attempt."); return View(model);
 }
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Logout(){await _signInManager.SignOutAsync();return RedirectToAction(nameof(Login));}
 public IActionResult AccessDenied()=>View();
}
