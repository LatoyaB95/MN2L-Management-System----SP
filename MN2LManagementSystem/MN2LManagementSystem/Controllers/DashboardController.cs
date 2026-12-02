using Microsoft.AspNetCore.Mvc;

namespace MN2LManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Requester()
        {
            return View();
        }
        public IActionResult Facilities()
        {
            return View();
        }

        public IActionResult Admin()
        {
            return View();
        }

    }
}
