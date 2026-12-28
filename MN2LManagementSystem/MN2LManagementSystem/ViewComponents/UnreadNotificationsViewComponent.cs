using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace MN2LManagementSystem.ViewComponents
{
    public class UnreadNotificationsViewComponent
        : ViewComponent
    {
        private readonly MySqlDataSource _dataSource;

        public UnreadNotificationsViewComponent(
            MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public IViewComponentResult Invoke()
        {
            int unreadCount = 0;

            if (UserClaimsPrincipal.IsInRole("Requester") &&
                int.TryParse(
                    UserClaimsPrincipal.FindFirstValue(
                        ClaimTypes.NameIdentifier),
                    out int userId) && userId > 0)
            {
                using var connection =
                    _dataSource.OpenConnection();

                string query = @"
                    SELECT COUNT(*)
                    FROM Notifications
                    WHERE UserID = @UserID
                    AND IsRead = 0";

                using var command =
                    new MySqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@UserID", userId);

                unreadCount =
                    Convert.ToInt32(command.ExecuteScalar());
            }

            return View(unreadCount);
        }
    }
}