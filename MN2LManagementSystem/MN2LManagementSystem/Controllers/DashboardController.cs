using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MySqlConnector;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly MySqlDataSource _dataSource;

        public DashboardController(
            MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        // MEMBER A - REQUESTER DASHBOARD

        [Authorize(Roles = "Requester,Admin")]
        public IActionResult Requester()
        {
            RequesterDashboardViewModel model =
                new RequesterDashboardViewModel();

            string userID = User.FindFirstValue(
                ClaimTypes.NameIdentifier) ?? "";

            model.StaffName =
                User.Identity?.Name ?? "Staff Member";

            using (MySqlConnection connection =
                _dataSource.OpenConnection())
            {
                string statisticsQuery = @"
                    SELECT StatusID,
                           COUNT(*) AS RequestCount
                    FROM requests
                    WHERE RequesterID = @UserID
                    GROUP BY StatusID";

                using (MySqlCommand command =
                    new MySqlCommand(
                        statisticsQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int statusID =
                                reader.GetInt32("StatusID");

                            int count =
                                reader.GetInt32("RequestCount");

                            model.TotalRequests += count;

                            if (statusID == 1)
                            {
                                model.PendingRequests = count;
                            }
                            else if (statusID == 3)
                            {
                                model.InProgressRequests = count;
                            }
                            else if (statusID == 4)
                            {
                                model.CompletedRequests = count;
                            }
                        }
                    }
                }

                string recentQuery = @"
                    SELECT r.RequestID,
                           r.RequestTitle,
                           c.CategoryName,
                           r.DateSubmitted,
                           s.StatusName
                    FROM requests r
                    INNER JOIN request_categories c
                        ON r.CategoryID = c.CategoryID
                    INNER JOIN request_statuses s
                        ON r.StatusID = s.StatusID
                    WHERE r.RequesterID = @UserID
                    ORDER BY r.DateSubmitted DESC,
                             r.RequestID DESC
                    LIMIT 5";

                using (MySqlCommand command =
                    new MySqlCommand(
                        recentQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RecentRequest request =
                                new RecentRequest();

                            request.RequestID =
                                reader.GetInt32("RequestID");

                            request.RequestTitle =
                                reader.GetString("RequestTitle");

                            request.CategoryName =
                                reader.GetString("CategoryName");

                            request.DateSubmitted =
                                reader.GetDateTime("DateSubmitted");

                            request.StatusName =
                                reader.GetString("StatusName");

                            model.RecentRequests.Add(request);
                        }
                    }
                }
            }

            return View(model);
        }

        // MEMBER B - FACILITIES DASHBOARD

        [Authorize(Roles = "Facilities,Admin")]
        public IActionResult Facilities()
        {
            var requests =
                FacilitiesController.GetRequests(
                    _dataSource);

            ViewBag.TotalRequests = requests.Count;

            ViewBag.Pending = requests
                .Count(r => r.Status == "Pending");

            // Maintain existing dashboard compatibility
            ViewBag.Received = ViewBag.Pending;

            ViewBag.Assigned = requests
                .Count(r => r.Status == "Assigned");

            ViewBag.InProgress = requests
                .Count(r => r.Status == "In Progress");

            ViewBag.Completed = requests
                .Count(r => r.Status == "Completed");

            ViewBag.Rejected = requests
                .Count(r => r.Status == "Rejected");

            ViewBag.Cancelled = requests
                .Count(r => r.Status == "Cancelled");

            var recentRequests = requests
                .OrderByDescending(r => r.DateSubmitted)
                .ThenByDescending(r => r.Id)
                .Take(5)
                .ToList();

            return View(recentRequests);
        }

        // ADMIN DASHBOARD

        [Authorize(Roles = "Admin")]
        public IActionResult Admin()
        {
            var model = new AdminDashboardViewModel();

            using (var connection = _dataSource.OpenConnection())
            {
                using (var command = new MySqlCommand(
                    "SELECT COUNT(*) FROM users", connection))
                    model.TotalUsers = Convert.ToInt32(command.ExecuteScalar());

                using (var command = new MySqlCommand(
                    "SELECT COUNT(*) FROM users WHERE IsActive = 1", connection))
                    model.ActiveUsers = Convert.ToInt32(command.ExecuteScalar());

                using (var command = new MySqlCommand(
                    "SELECT COUNT(*) FROM requests", connection))
                    model.TotalRequests = Convert.ToInt32(command.ExecuteScalar());

                using (var command = new MySqlCommand(
                    "SELECT COUNT(*) FROM request_categories WHERE IsActive = 1", connection))
                    model.ActiveCategories = Convert.ToInt32(command.ExecuteScalar());

                const string recentSql = @"SELECT r.RequestID, r.RequestTitle,
                                                  CONCAT(u.FirstName, ' ', u.LastName) AS RequesterName,
                                                  s.StatusName, r.DateSubmitted
                                           FROM requests r
                                           INNER JOIN users u ON u.UserID = r.RequesterID
                                           INNER JOIN request_statuses s ON s.StatusID = r.StatusID
                                           ORDER BY r.DateSubmitted DESC, r.RequestID DESC
                                           LIMIT 6";
                using var commandRecent = new MySqlCommand(recentSql, connection);
                using var reader = commandRecent.ExecuteReader();
                while (reader.Read())
                {
                    model.RecentRequests.Add(new AdminRecentRequest
                    {
                        RequestID = Convert.ToInt32(reader["RequestID"]),
                        RequestTitle = reader["RequestTitle"].ToString() ?? "",
                        RequesterName = reader["RequesterName"].ToString() ?? "",
                        StatusName = reader["StatusName"].ToString() ?? "",
                        DateSubmitted = Convert.ToDateTime(reader["DateSubmitted"])
                    });
                }
            }

            return View(model);
        }
    }
}