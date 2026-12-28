using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly MySqlDataSource _dataSource;

        public CategoriesController(MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public IActionResult Index()
        {
            var categories = new List<AdminCategoryViewModel>();
            using var connection = _dataSource.OpenConnection();
            using var command = new MySqlCommand(
                "SELECT CategoryID, CategoryName, IsActive FROM request_categories ORDER BY CategoryName", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
                categories.Add(new AdminCategoryViewModel
                {
                    CategoryID = Convert.ToInt32(reader["CategoryID"]),
                    CategoryName = reader["CategoryName"].ToString() ?? "",
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            return View(categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AdminCategoryViewModel model)
        {
            if (!ModelState.IsValid) return RedirectToAction(nameof(Index));
            using var connection = _dataSource.OpenConnection();
            using var duplicate = new MySqlCommand(
                "SELECT COUNT(*) FROM request_categories WHERE LOWER(CategoryName)=LOWER(@Name)", connection);
            duplicate.Parameters.AddWithValue("@Name", model.CategoryName.Trim());
            if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
            {
                TempData["ErrorMessage"] = "That category already exists.";
                return RedirectToAction(nameof(Index));
            }
            using var command = new MySqlCommand(
                "INSERT INTO request_categories (CategoryName, IsActive) VALUES (@Name, 1)", connection);
            command.Parameters.AddWithValue("@Name", model.CategoryName.Trim());
            command.ExecuteNonQuery();
            TempData["SuccessMessage"] = "Category added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(AdminCategoryViewModel model)
        {
            if (model.CategoryID <= 0 || string.IsNullOrWhiteSpace(model.CategoryName))
                return RedirectToAction(nameof(Index));
            using var connection = _dataSource.OpenConnection();
            using var duplicate = new MySqlCommand(
                "SELECT COUNT(*) FROM request_categories WHERE LOWER(CategoryName)=LOWER(@Name) AND CategoryID<>@ID", connection);
            duplicate.Parameters.AddWithValue("@Name", model.CategoryName.Trim());
            duplicate.Parameters.AddWithValue("@ID", model.CategoryID);
            if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
            {
                TempData["ErrorMessage"] = "Another category already uses that name.";
                return RedirectToAction(nameof(Index));
            }
            using var command = new MySqlCommand(
                "UPDATE request_categories SET CategoryName=@Name WHERE CategoryID=@ID", connection);
            command.Parameters.AddWithValue("@Name", model.CategoryName.Trim());
            command.Parameters.AddWithValue("@ID", model.CategoryID);
            command.ExecuteNonQuery();
            TempData["SuccessMessage"] = "Category updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            using var connection = _dataSource.OpenConnection();
            using var command = new MySqlCommand(
                "UPDATE request_categories SET IsActive = IF(IsActive=1, 0, 1) WHERE CategoryID=@ID", connection);
            command.Parameters.AddWithValue("@ID", id);
            if (command.ExecuteNonQuery() == 1)
                TempData["SuccessMessage"] = "Category status updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}

