using Microsoft.AspNetCore.Mvc;

namespace MN2LManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
