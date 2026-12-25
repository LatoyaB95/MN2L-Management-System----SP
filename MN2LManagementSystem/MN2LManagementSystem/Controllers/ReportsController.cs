using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly MySqlDataSource _dataSource;

        public ReportsController(MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public IActionResult Index()
        {
            var model = new AdminReportsViewModel();
            using var connection = _dataSource.OpenConnection();

            using (var command = new MySqlCommand(
                "SELECT COUNT(*) FROM requests", connection))
                model.TotalRequests = Convert.ToInt32(command.ExecuteScalar());

            using (var command = new MySqlCommand(
                "SELECT COUNT(*) FROM requests WHERE StatusID NOT IN (4,5,6)", connection))
                model.OpenRequests = Convert.ToInt32(command.ExecuteScalar());

            using (var command = new MySqlCommand(
                "SELECT COUNT(*) FROM requests WHERE StatusID=4", connection))
                model.CompletedRequests = Convert.ToInt32(command.ExecuteScalar());

            using (var command = new MySqlCommand(
                "SELECT COUNT(*) FROM users", connection))
                model.TotalUsers = Convert.ToInt32(command.ExecuteScalar());

            const string statusSql = @"SELECT s.StatusName, COUNT(r.RequestID) AS RequestCount
                                       FROM request_statuses s
                                       LEFT JOIN requests r ON r.StatusID=s.StatusID
                                       GROUP BY s.StatusID, s.StatusName
                                       ORDER BY s.StatusID";
            using (var command = new MySqlCommand(statusSql, connection))
            using (var reader = command.ExecuteReader())
                while (reader.Read())
                    model.StatusBreakdown.Add(new ReportStatusRow
                    {
                        StatusName = reader["StatusName"].ToString() ?? "",
                        RequestCount = Convert.ToInt32(reader["RequestCount"])
                    });

            const string categorySql = @"SELECT c.CategoryName, COUNT(r.RequestID) AS RequestCount
                                          FROM request_categories c
                                          LEFT JOIN requests r ON r.CategoryID=c.CategoryID
                                          GROUP BY c.CategoryID, c.CategoryName
                                          ORDER BY RequestCount DESC, c.CategoryName";
            using (var command = new MySqlCommand(categorySql, connection))
            using (var reader = command.ExecuteReader())
                while (reader.Read())
                    model.CategoryBreakdown.Add(new ReportCategoryRow
                    {
                        CategoryName = reader["CategoryName"].ToString() ?? "",
                        RequestCount = Convert.ToInt32(reader["RequestCount"])
                    });

            return View(model);
        }
    }
}
