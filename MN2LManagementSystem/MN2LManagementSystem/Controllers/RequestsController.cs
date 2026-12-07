
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using MySqlConnector;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    public class RequestsController : Controller
    {
        private readonly MySqlDataSource _dataSource;

        public RequestsController(MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Display the new request form
        [HttpGet]
        [Authorize(Roles = "Requester")]
        public IActionResult Create()
        {
            CreateRequestViewModel model =
                new CreateRequestViewModel();

            LoadFormData(model);

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Requester")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateRequestViewModel model)
        {
            // Retrieve the logged-in user's ID
            string userID =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            // Reload requester information and dropdown lists
            LoadFormData(model);

            // Check that the selected category is valid
            bool validCategory = false;

            foreach (SelectListItem category in model.Categories)
            {
                if (category.Value == model.CategoryID.ToString())
                {
                    validCategory = true;
                }
            }

            if (!validCategory)
            {
                ModelState.AddModelError("CategoryID",
                    "Please select a valid request category.");
            }

            // Check that the selected priority is valid
            bool validPriority = false;

            foreach (SelectListItem priority in model.Priorities)
            {
                if (priority.Value == model.PriorityID.ToString())
                {
                    validPriority = true;
                }
            }

            if (!validPriority)
            {
                ModelState.AddModelError("PriorityID",
                    "Please select a valid priority level.");
            }

            // Validate the form
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Save the request to the database
            using (MySqlConnection connection =
                _dataSource.CreateConnection())
            {
                connection.Open();

                string query = @"INSERT INTO requests
                        (RequesterID, CategoryID,
                         StatusID, PriorityID,
                         RequestTitle, Description,
                         Location)
                        VALUES
                        (@RequesterID, @CategoryID,
                         @StatusID, @PriorityID,
                         @RequestTitle, @Description,
                         @Location)";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@RequesterID", userID);

                    command.Parameters.AddWithValue(
                        "@CategoryID", model.CategoryID);

                    command.Parameters.AddWithValue(
                        "@StatusID", 1);

                    command.Parameters.AddWithValue(
                        "@PriorityID", model.PriorityID);

                    command.Parameters.AddWithValue(
                        "@RequestTitle", model.RequestTitle.Trim());

                    command.Parameters.AddWithValue(
                        "@Description", model.Description.Trim());

                    command.Parameters.AddWithValue(
                        "@Location", model.Location.Trim());

                    command.ExecuteNonQuery();
                }
            }

            // Display confirmation message
            TempData["SuccessMessage"] =
                "Your request was submitted successfully.";

            return RedirectToAction("Create");
        }


        // Retrieve information needed for the request form
        private void LoadFormData(CreateRequestViewModel model)
        {
            string userID =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            using (MySqlConnection connection =
                _dataSource.CreateConnection())
            {
                connection.Open();

                // Retrieve requester information
                string userQuery = @"SELECT u.FirstName,
                                     u.LastName,
                                     d.DepartmentName
                                     FROM users u
                                     INNER JOIN departments d
                                     ON u.DepartmentID = d.DepartmentID
                                     WHERE u.UserID = @UserID";

                using (MySqlCommand command =
                    new MySqlCommand(userQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.RequesterName =
                                reader["FirstName"].ToString()
                                + " " +
                                reader["LastName"].ToString();

                            model.Department =
                                reader["DepartmentName"].ToString() ?? "";
                        }
                    }
                }

                // Retrieve active request categories
                model.Categories.Clear();

                string categoryQuery = @"SELECT CategoryID,
                                         CategoryName
                                         FROM request_categories
                                         WHERE IsActive = 1
                                         ORDER BY CategoryID";

                using (MySqlCommand command =
                    new MySqlCommand(categoryQuery, connection))
                {
                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SelectListItem category =
                                new SelectListItem();

                            category.Value =
                                reader["CategoryID"].ToString();

                            category.Text =
                                reader["CategoryName"].ToString();

                            model.Categories.Add(category);
                        }
                    }
                }

                // Retrieve priority levels
                model.Priorities.Clear();

                string priorityQuery = @"SELECT PriorityID,
                                         PriorityName
                                         FROM priorities
                                         ORDER BY PriorityID";

                using (MySqlCommand command =
                    new MySqlCommand(priorityQuery, connection))
                {
                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SelectListItem priority =
                                new SelectListItem();

                            priority.Value =
                                reader["PriorityID"].ToString();

                            priority.Text =
                                reader["PriorityName"].ToString();

                            model.Priorities.Add(priority);
                        }
                    }
                }
            }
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
