
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using MySqlConnector;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly MySqlDataSource _dataSource;

        public AccountController(MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        // Display login page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Process login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string userID = "";
            string staffID = "";
            string fullName = "";
            string email = "";
            string passwordHash = "";
            string role = "";

            // Retrieve user from database
            using (MySqlConnection connection =
                _dataSource.CreateConnection())
            {
                connection.Open();

                string query = @"SELECT u.UserID, u.StaffID,
                                 u.FirstName, u.LastName,
                                 u.Email, u.PasswordHash,
                                 r.RoleName
                                 FROM users u
                                 INNER JOIN roles r
                                 ON u.RoleID = r.RoleID
                                 WHERE u.Email = @Email
                                 AND u.IsActive = 1";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Email", model.Email.Trim());

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userID = reader["UserID"].ToString() ?? "";
                            staffID = reader["StaffID"].ToString() ?? "";

                            fullName = reader["FirstName"].ToString()
                                + " " + reader["LastName"].ToString();

                            email = reader["Email"].ToString() ?? "";
                            passwordHash =
                                reader["PasswordHash"].ToString() ?? "";

                            role = reader["RoleName"].ToString() ?? "";
                        }
                    }
                }
            }

            // Check if user exists
            if (userID == "")
            {
                ModelState.AddModelError("",
                    "Invalid email address or password.");

                return View(model);
            }

            // Verify password
            PasswordHasher<string> hasher =
                new PasswordHasher<string>();

            PasswordVerificationResult result =
                hasher.VerifyHashedPassword(
                    staffID, passwordHash, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("",
                    "Invalid email address or password.");

                return View(model);
            }

            // Check for a valid role
            if (role != "Admin" &&
                role != "Facilities" &&
                role != "Requester")
            {
                return RedirectToAction("AccessDenied");
            }

            // Store logged-in user information
            List<Claim> claims = new List<Claim>();

            claims.Add(new Claim(
                ClaimTypes.NameIdentifier, userID));

            claims.Add(new Claim(
                ClaimTypes.Name, fullName));

            claims.Add(new Claim(
                ClaimTypes.Email, email));

            claims.Add(new Claim(
                ClaimTypes.Role, role));

            claims.Add(new Claim("StaffID", staffID));

            ClaimsIdentity identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            ClaimsPrincipal principal =
                new ClaimsPrincipal(identity);

            // Sign in user
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // Redirect user based on role
            if (role == "Admin")
            {
                return RedirectToAction("Admin", "Dashboard");
            }
            else if (role == "Facilities")
            {
                return RedirectToAction("Facilities", "Dashboard");
            }
            else
            {
                return RedirectToAction("Requester", "Dashboard");
            }
        }

        // Display access denied page
        public IActionResult AccessDenied()
        {
            Response.StatusCode = 403;
            return View();
        }

        // Display profile page
        // Display the logged-in user's profile
        [Authorize]
        public IActionResult Profile()
        {
            string userID =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            ProfileViewModel model =
                new ProfileViewModel();

            using (MySqlConnection connection =
                _dataSource.CreateConnection())
            {
                connection.Open();

                string query = @"SELECT u.StaffID,
                         u.FirstName,
                         u.LastName,
                         u.Email,
                         u.PhoneNumber,
                         u.JobTitle,
                         u.IsActive,
                         u.DateCreated,
                         d.DepartmentName,
                         r.RoleName
                         FROM users u
                         INNER JOIN departments d
                         ON u.DepartmentID = d.DepartmentID
                         INNER JOIN roles r
                         ON u.RoleID = r.RoleID
                         WHERE u.UserID = @UserID";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.StaffID =
                                reader["StaffID"].ToString() ?? "";

                            model.FirstName =
                                reader["FirstName"].ToString() ?? "";

                            model.LastName =
                                reader["LastName"].ToString() ?? "";

                            model.FullName =
                                model.FirstName + " " + model.LastName;

                            model.Email =
                                reader["Email"].ToString() ?? "";

                            model.PhoneNumber =
                                reader["PhoneNumber"].ToString() ?? "";

                            model.JobTitle =
                                reader["JobTitle"].ToString() ?? "";

                            model.DepartmentName =
                                reader["DepartmentName"].ToString() ?? "";

                            model.RoleName =
                                reader["RoleName"].ToString() ?? "";

                            model.IsActive =
                                Convert.ToBoolean(reader["IsActive"]);

                            model.DateCreated =
                                Convert.ToDateTime(reader["DateCreated"]);
                        }
                        else
                        {
                            return NotFound();
                        }
                    }
                }
            }

            return View(model);
        }

        // Display Change Password page
        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        // Process password change
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string userID =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            string staffID = "";
            string passwordHash = "";

            // Retrieve the logged-in user's password
            using (MySqlConnection connection =
                _dataSource.CreateConnection())
            {
                connection.Open();

                string query = @"SELECT StaffID, PasswordHash
                         FROM users
                         WHERE UserID = @UserID
                         AND IsActive = 1";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            staffID =
                                reader["StaffID"].ToString() ?? "";

                            passwordHash =
                                reader["PasswordHash"].ToString() ?? "";
                        }
                        else
                        {
                            return Forbid();
                        }
                    }
                }
            }

            // Verify the current password
            PasswordHasher<string> hasher =
                new PasswordHasher<string>();

            PasswordVerificationResult result =
                hasher.VerifyHashedPassword(
                    staffID, passwordHash, model.CurrentPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "CurrentPassword",
                    "Your current password is incorrect.");

                return View(model);
            }

            // Prevent reuse of the current password
            if (model.CurrentPassword == model.NewPassword)
            {
                ModelState.AddModelError(
                    "NewPassword",
                    "Your new password must be different from your current password.");

                return View(model);
            }

            // Securely hash the new password
            string newPasswordHash =
                hasher.HashPassword(staffID, model.NewPassword);

            // Update the password in the database
            using (MySqlConnection connection =
                _dataSource.CreateConnection())
            {
                connection.Open();

                string query = @"UPDATE users
                         SET PasswordHash = @NewPasswordHash
                         WHERE UserID = @UserID
                         AND IsActive = 1
                         AND BINARY PasswordHash = @OldPasswordHash";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@NewPasswordHash", newPasswordHash);

                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    command.Parameters.AddWithValue(
                        "@OldPasswordHash", passwordHash);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected != 1)
                    {
                        ModelState.AddModelError("",
                            "Your password could not be updated. Please try again.");

                        return View(model);
                    }
                }
            }

            // Sign out after successful password change
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            TempData["PasswordSuccess"] =
                "Your password was changed successfully. Please log in again.";

            return RedirectToAction("Login");
        }

        // Log out user
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }
    }
}
