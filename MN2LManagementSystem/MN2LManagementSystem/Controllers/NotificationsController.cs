using System;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MySqlConnector;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    [Authorize(Roles = "Requester")]
    public class NotificationsController : Controller
    {
        private readonly MySqlDataSource _dataSource;

        public NotificationsController(
            MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        // RETRIEVE REQUESTER NOTIFICATIONS

        [HttpGet]
        public IActionResult Index()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int userId) || userId <= 0)
            {
                return Forbid();
            }

            var notifications = new List<Notification>();

            using var connection =
                _dataSource.OpenConnection();

            string query = @"
                SELECT
                    NotificationID,
                    UserID,
                    RequestID,
                    Title,
                    Message,
                    IsRead,
                    DateCreated,
                    DateRead
                FROM Notifications
                WHERE UserID = @UserID
                ORDER BY DateCreated DESC,
                         NotificationID DESC";

            using var command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserID", userId);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                notifications.Add(new Notification
                {
                    NotificationID =
                        reader.GetInt32("NotificationID"),

                    UserID =
                        reader.GetInt32("UserID"),

                    RequestID =
                        reader.IsDBNull(
                            reader.GetOrdinal("RequestID"))
                        ? null
                        : reader.GetInt32("RequestID"),

                    Title =
                        reader.GetString("Title"),

                    Message =
                        reader.GetString("Message"),

                    IsRead =
                        Convert.ToBoolean(reader["IsRead"]),

                    DateCreated =
                        reader.GetDateTime("DateCreated"),

                    DateRead =
                        reader.IsDBNull(
                            reader.GetOrdinal("DateRead"))
                        ? null
                        : reader.GetDateTime("DateRead")
                });
            }

            return View(notifications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAsRead(int id)
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int userId) || userId <= 0)
            {
                return Forbid();
            }

            using var connection = _dataSource.OpenConnection();

            string selectQuery = @"
        SELECT RequestID
        FROM Notifications
        WHERE NotificationID = @NotificationID
        AND UserID = @UserID";

            using var selectCommand =
                new MySqlCommand(selectQuery, connection);

            selectCommand.Parameters.AddWithValue(
                "@NotificationID", id);

            selectCommand.Parameters.AddWithValue(
                "@UserID", userId);

            var requestId = selectCommand.ExecuteScalar();

            if (requestId == null)
            {
                return NotFound();
            }

            string updateQuery = @"
        UPDATE Notifications
        SET IsRead = 1,
            DateRead = DATE_SUB(UTC_TIMESTAMP(), INTERVAL 5 HOUR)
        WHERE NotificationID = @NotificationID
        AND UserID = @UserID
        AND IsRead = 0";

            using var updateCommand =
                new MySqlCommand(updateQuery, connection);

            updateCommand.Parameters.AddWithValue(
                "@NotificationID", id);

            updateCommand.Parameters.AddWithValue(
                "@UserID", userId);

            updateCommand.ExecuteNonQuery();

            if (requestId != DBNull.Value)
            {
                return RedirectToAction(
                    "Details",
                    "Requests",
                    new { id = Convert.ToInt32(requestId) });
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAllAsRead()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int userId) || userId <= 0)
            {
                return Forbid();
            }

            using var connection = _dataSource.OpenConnection();

            string query = @"
        UPDATE Notifications
        SET IsRead = 1,
            DateRead = DATE_SUB(UTC_TIMESTAMP(), INTERVAL 5 HOUR)
        WHERE UserID = @UserID
        AND IsRead = 0";

            using var command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", userId);

            command.ExecuteNonQuery();

            return RedirectToAction("Index");
        }
    }
}