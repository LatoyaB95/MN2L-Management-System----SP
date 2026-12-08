using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MN2LManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        [Authorize(Roles = "Requester")]
        public IActionResult Requester()
        {
            return View();
        }
        [Authorize(Roles = "Facilities")]
        public IActionResult Facilities()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Admin()
        {
            return View();
        }

    }
}
