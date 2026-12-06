using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace MN2LManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        // Requester Dashboard
        public IActionResult Requester()
        {
            return View();
        }

        // Facilities Management Dashboard
        public IActionResult Facilities()
        {
            var requests = FacilitiesController.GetRequests();

            ViewBag.TotalRequests = requests.Count;

            ViewBag.Received = requests
                .Count(r => r.Status == "Received");

            ViewBag.Assigned = requests
                .Count(r => r.Status == "Assigned");

            ViewBag.InProgress = requests
                .Count(r => r.Status == "In Progress");

            ViewBag.Completed = requests
                .Count(r => r.Status == "Completed");

            // Retrieve the five most recent requests
            var recentRequests = requests
                .OrderByDescending(r => r.DateSubmitted)
                .ThenByDescending(r => r.Id)
                .Take(5)
                .ToList();

            return View(recentRequests);
        }

        // Administrator Dashboard
        public IActionResult Admin()
        {
            return View();
        }
    }
}