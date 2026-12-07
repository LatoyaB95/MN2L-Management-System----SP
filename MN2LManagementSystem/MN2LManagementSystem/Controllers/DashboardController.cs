using System.Linq;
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
        [Authorize(Roles = "Admin")]
        public IActionResult Admin()
        {
            return View();
        }
    }
}