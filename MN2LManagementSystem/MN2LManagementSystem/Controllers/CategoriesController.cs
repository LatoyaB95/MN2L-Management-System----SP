using Microsoft.AspNetCore.Mvc;

namespace MN2LManagementSystem.Controllers
{
    public class CategoriesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
