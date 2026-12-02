using Microsoft.AspNetCore.Mvc;

namespace MN2LManagementSystem.Controllers
{
    public class RequestsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
        public IActionResult MyRequests()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }
    }
}
