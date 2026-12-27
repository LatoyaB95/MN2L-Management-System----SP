
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly MySqlDataSource _dataSource;

        public UsersController(MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        private void LoadLookups(AdminUserViewModel model)
        {
            using var connection = _dataSource.OpenConnection();

            using (var command = new MySqlCommand(
                "SELECT DepartmentID, DepartmentName FROM departments ORDER BY DepartmentName",
                connection))
            using (var reader = command.ExecuteReader())
            {
                model.Departments = new List<SelectListItem>();

                while (reader.Read())
                {
                    model.Departments.Add(new SelectListItem(
                        reader["DepartmentName"].ToString(),
                        reader["DepartmentID"].ToString()));
                }
            }

            using (var command = new MySqlCommand(
                "SELECT RoleID, RoleName FROM roles ORDER BY RoleName",
                connection))
            using (var reader = command.ExecuteReader())
            {
                model.Roles = new List<SelectListItem>();

                while (reader.Read())
                {
                    model.Roles.Add(new SelectListItem(
                        reader["RoleName"].ToString(),
                        reader["RoleID"].ToString()));
                }
            }
        }

        // Display and search users
        [HttpGet]
        public IActionResult Index(string? searchTerm)
        {
            var users = new List<AdminUserViewModel>();

            using var connection = _dataSource.OpenConnection();

            const string sql = @"
                SELECT u.UserID, u.StaffID, u.FirstName, u.LastName,
                       u.Email, u.PhoneNumber, u.JobTitle, u.IsActive,
                       d.DepartmentName, r.RoleName
                FROM users u
                INNER JOIN departments d
                    ON d.DepartmentID = u.DepartmentID
                INNER JOIN roles r
                    ON r.RoleID = u.RoleID
                WHERE
                    @SearchTerm = ''
                    OR u.StaffID LIKE @SearchPattern
                    OR u.FirstName LIKE @SearchPattern
                    OR u.LastName LIKE @SearchPattern
                    OR CONCAT(u.FirstName, ' ', u.LastName) LIKE @SearchPattern
                    OR u.Email LIKE @SearchPattern
                ORDER BY u.LastName, u.FirstName";

            string search = searchTerm?.Trim() ?? "";

            using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue("@SearchTerm", search);
            command.Parameters.AddWithValue(
                "@SearchPattern", "%" + search + "%");

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new AdminUserViewModel
                {
                    UserID = Convert.ToInt32(reader["UserID"]),
                    StaffID = reader["StaffID"].ToString() ?? "",
                    FirstName = reader["FirstName"].ToString() ?? "",
                    LastName = reader["LastName"].ToString() ?? "",
                    Email = reader["Email"].ToString() ?? "",
                    PhoneNumber = reader["PhoneNumber"] as string,
                    JobTitle = reader["JobTitle"] as string,
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }

            ViewBag.UserRoles = GetUserLabels("RoleName");
            ViewBag.UserDepartments = GetUserLabels("DepartmentName");
            ViewBag.SearchTerm = search;

            return View(users);
        }

        private Dictionary<int, string> GetUserLabels(string column)
        {
            var labels = new Dictionary<int, string>();

            string join = column == "RoleName"
                ? "JOIN roles x ON x.RoleID = u.RoleID"
                : "JOIN departments x ON x.DepartmentID = u.DepartmentID";

            using var connection = _dataSource.OpenConnection();

            using var command = new MySqlCommand(
                $"SELECT u.UserID, x.{column} AS Label FROM users u {join}",
                connection);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                labels[Convert.ToInt32(reader["UserID"])] =
                    reader["Label"].ToString() ?? "";
            }

            return labels;
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new AdminUserViewModel();

            LoadLookups(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AdminUserViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password) ||
                model.Password.Length < 8)
            {
                ModelState.AddModelError(
                    nameof(model.Password),
                    "Enter a temporary password with at least 8 characters.");
            }

            LoadLookups(model);

            if (!model.Departments.Any(
                x => x.Value == model.DepartmentID.ToString()))
            {
                ModelState.AddModelError(
                    nameof(model.DepartmentID),
                    "Select a valid department.");
            }

            if (!model.Roles.Any(
                x => x.Value == model.RoleID.ToString()))
            {
                ModelState.AddModelError(
                    nameof(model.RoleID),
                    "Select a valid role.");
            }

            if (!ModelState.IsValid)
                return View(model);

            using var connection = _dataSource.OpenConnection();

            using var check = new MySqlCommand(
                "SELECT COUNT(*) FROM users WHERE Email = @Email OR StaffID = @StaffID",
                connection);

            check.Parameters.AddWithValue("@Email", model.Email.Trim());
            check.Parameters.AddWithValue("@StaffID", model.StaffID.Trim());

            if (Convert.ToInt32(check.ExecuteScalar()) > 0)
            {
                ModelState.AddModelError(
                    "",
                    "A user with this email address or Staff ID already exists.");

                return View(model);
            }

            var hasher = new PasswordHasher<string>();

            string hash = hasher.HashPassword(
                model.StaffID.Trim(),
                model.Password!);

            const string sql = @"INSERT INTO users
                (StaffID, FirstName, LastName, Email, PasswordHash, PhoneNumber,
                 JobTitle, DepartmentID, RoleID, IsActive, DateCreated)
                VALUES (@StaffID, @FirstName, @LastName, @Email, @PasswordHash,
                        @PhoneNumber, @JobTitle, @DepartmentID, @RoleID, @IsActive, NOW())";

            using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue("@StaffID", model.StaffID.Trim());
            command.Parameters.AddWithValue("@FirstName", model.FirstName.Trim());
            command.Parameters.AddWithValue("@LastName", model.LastName.Trim());
            command.Parameters.AddWithValue("@Email", model.Email.Trim());
            command.Parameters.AddWithValue("@PasswordHash", hash);
            command.Parameters.AddWithValue(
                "@PhoneNumber", (object?)model.PhoneNumber ?? DBNull.Value);
            command.Parameters.AddWithValue(
                "@JobTitle", (object?)model.JobTitle ?? DBNull.Value);
            command.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
            command.Parameters.AddWithValue("@RoleID", model.RoleID);
            command.Parameters.AddWithValue("@IsActive", model.IsActive);

            command.ExecuteNonQuery();

            TempData["SuccessMessage"] =
                "User account created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = new AdminUserViewModel();

            using var connection = _dataSource.OpenConnection();

            const string sql = @"SELECT UserID, StaffID, FirstName, LastName, Email,
                                        PhoneNumber, JobTitle, DepartmentID, RoleID, IsActive
                                 FROM users WHERE UserID = @UserID";

            using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue("@UserID", id);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return NotFound();

            model.UserID = Convert.ToInt32(reader["UserID"]);
            model.StaffID = reader["StaffID"].ToString() ?? "";
            model.FirstName = reader["FirstName"].ToString() ?? "";
            model.LastName = reader["LastName"].ToString() ?? "";
            model.Email = reader["Email"].ToString() ?? "";
            model.PhoneNumber = reader["PhoneNumber"] as string;
            model.JobTitle = reader["JobTitle"] as string;
            model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
            model.RoleID = Convert.ToInt32(reader["RoleID"]);
            model.IsActive = Convert.ToBoolean(reader["IsActive"]);

            reader.Close();

            LoadLookups(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AdminUserViewModel model)
        {
            ModelState.Remove(nameof(model.Password));

            if (!string.IsNullOrWhiteSpace(model.Password) &&
                model.Password.Length < 8)
            {
                ModelState.AddModelError(
                    nameof(model.Password),
                    "Password must contain at least 8 characters.");
            }

            LoadLookups(model);

            if (!model.Departments.Any(
                x => x.Value == model.DepartmentID.ToString()))
            {
                ModelState.AddModelError(
                    nameof(model.DepartmentID),
                    "Select a valid department.");
            }

            if (!model.Roles.Any(
                x => x.Value == model.RoleID.ToString()))
            {
                ModelState.AddModelError(
                    nameof(model.RoleID),
                    "Select a valid role.");
            }

            if (int.TryParse(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                out int currentUserId) &&
                currentUserId == model.UserID)
            {
                if (!model.IsActive)
                {
                    ModelState.AddModelError(
                        nameof(model.IsActive),
                        "You cannot deactivate your own administrator account.");
                }

                var selectedRole = model.Roles.FirstOrDefault(
                    x => x.Value == model.RoleID.ToString())?.Text;

                if (!string.Equals(
                    selectedRole, "Admin",
                    StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(
                        nameof(model.RoleID),
                        "You cannot remove your own administrator role.");
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            using var connection = _dataSource.OpenConnection();

            using var duplicate = new MySqlCommand(
                @"SELECT COUNT(*) FROM users
                  WHERE (Email = @Email OR StaffID = @StaffID)
                  AND UserID <> @UserID",
                connection);

            duplicate.Parameters.AddWithValue("@Email", model.Email.Trim());
            duplicate.Parameters.AddWithValue("@StaffID", model.StaffID.Trim());
            duplicate.Parameters.AddWithValue("@UserID", model.UserID);

            if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
            {
                ModelState.AddModelError(
                    "",
                    "Another account already uses this email address or Staff ID.");

                return View(model);
            }

            string sql = @"UPDATE users SET
                           StaffID=@StaffID,
                           FirstName=@FirstName,
                           LastName=@LastName,
                           Email=@Email,
                           PhoneNumber=@PhoneNumber,
                           JobTitle=@JobTitle,
                           DepartmentID=@DepartmentID,
                           RoleID=@RoleID,
                           IsActive=@IsActive
                           WHERE UserID=@UserID";

            using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue("@StaffID", model.StaffID.Trim());
            command.Parameters.AddWithValue("@FirstName", model.FirstName.Trim());
            command.Parameters.AddWithValue("@LastName", model.LastName.Trim());
            command.Parameters.AddWithValue("@Email", model.Email.Trim());
            command.Parameters.AddWithValue(
                "@PhoneNumber", (object?)model.PhoneNumber ?? DBNull.Value);
            command.Parameters.AddWithValue(
                "@JobTitle", (object?)model.JobTitle ?? DBNull.Value);
            command.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
            command.Parameters.AddWithValue("@RoleID", model.RoleID);
            command.Parameters.AddWithValue("@IsActive", model.IsActive);
            command.Parameters.AddWithValue("@UserID", model.UserID);

            command.ExecuteNonQuery();

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var hasher = new PasswordHasher<string>();

                string hash = hasher.HashPassword(
                    model.StaffID.Trim(),
                    model.Password);

                using var passwordCommand = new MySqlCommand(
                    "UPDATE users SET PasswordHash=@Hash WHERE UserID=@UserID",
                    connection);

                passwordCommand.Parameters.AddWithValue("@Hash", hash);
                passwordCommand.Parameters.AddWithValue("@UserID", model.UserID);

                passwordCommand.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] =
                "User account updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
