using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MySqlConnector;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    [Authorize(Roles = "Facilities,Admin")]
    public class FacilitiesController : Controller
    {
        private readonly MySqlDataSource _dataSource;

        public FacilitiesController(MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        // RETRIEVE REQUESTS FROM THE SHARED DATABASE

        internal static List<FacilityRequest> GetRequests(
            MySqlDataSource dataSource)
        {
            var requests = new List<FacilityRequest>();

            using var connection = dataSource.OpenConnection();

            string query = @"
                SELECT
                    r.RequestID,
                    r.RequesterID,
                    r.CategoryID,
                    r.PriorityID,
                    r.StatusID,
                    r.AssignedToUserID,
                    r.RequestTitle,
                    r.Description,
                    EXISTS (
                        SELECT 1
                        FROM request_attachments ra
                        WHERE ra.RequestID = r.RequestID
                    ) AS HasAttachment,
                    r.Location,
                    r.DateSubmitted,
                    r.RequiredByDate,
                    r.LastUpdated,
                    r.DateCompleted,
                    r.CompletionRemarks,
                    CONCAT(u.FirstName, ' ', u.LastName)
                        AS RequesterName,
                    d.DepartmentName,
                    c.CategoryName,
                    p.PriorityName,
                    s.StatusName,
                    COALESCE(
                        CONCAT(a.FirstName, ' ', a.LastName),
                        ''
                    ) AS AssignedTo,
                    COALESCE(
                        (
                            SELECT h.Remarks
                            FROM request_history h
                            WHERE h.RequestID = r.RequestID
                            AND h.Remarks IS NOT NULL
                            AND h.PreviousStatusID <> h.NewStatusID
                            ORDER BY h.DateUpdated DESC,
                                     h.HistoryID DESC
                            LIMIT 1
                        ),
                        r.CompletionRemarks,
                        ''
                    ) AS Comments
                FROM requests r
                INNER JOIN users u
                    ON r.RequesterID = u.UserID
                INNER JOIN departments d
                    ON u.DepartmentID = d.DepartmentID
                INNER JOIN request_categories c
                    ON r.CategoryID = c.CategoryID
                INNER JOIN priorities p
                    ON r.PriorityID = p.PriorityID
                INNER JOIN request_statuses s
                    ON r.StatusID = s.StatusID
                LEFT JOIN users a
                    ON r.AssignedToUserID = a.UserID
                ORDER BY r.DateSubmitted DESC,
                         r.RequestID DESC";

            using var command =
                new MySqlCommand(query, connection);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                requests.Add(new FacilityRequest
                {
                    Id = reader.GetInt32("RequestID"),

                    RequesterId =
                        reader.GetInt32("RequesterID"),

                    CategoryId =
                        reader.GetInt32("CategoryID"),

                    PriorityId =
                        reader.GetInt32("PriorityID"),

                    StatusId =
                        reader.GetInt32("StatusID"),

                    AssignedToUserId =
                        reader.IsDBNull(
                            reader.GetOrdinal("AssignedToUserID"))
                        ? null
                        : reader.GetInt32("AssignedToUserID"),

                    ReferenceNumber =
                        $"REQ-{reader.GetInt32("RequestID"):D3}",

                    RequesterName =
                        reader.GetString("RequesterName"),

                    Department =
                        reader.GetString("DepartmentName"),

                    Title =
                        reader.GetString("RequestTitle"),

                    Category =
                        reader.GetString("CategoryName"),

                    Description =
                        reader.GetString("Description"),

                    HasAttachment =
                        Convert.ToBoolean(reader["HasAttachment"]),

                    Location =
                        reader.GetString("Location"),

                    Priority =
                        reader.GetString("PriorityName"),

                    Status =
                        reader.GetString("StatusName"),

                    AssignedTo =
                        reader.GetString("AssignedTo"),

                    Comments =
                        reader.GetString("Comments"),

                    DateSubmitted =
                        reader.GetDateTime("DateSubmitted"),

                    RequiredByDate =
                        reader.IsDBNull(
                        reader.GetOrdinal("RequiredByDate"))
                        ? null
                        : reader.GetDateTime("RequiredByDate"),

                    LastUpdated =
                        reader.GetDateTime("LastUpdated"),

                    DateCompleted =
                        reader.IsDBNull(
                            reader.GetOrdinal("DateCompleted"))
                        ? null
                        : reader.GetDateTime("DateCompleted"),

                    CompletionRemarks =
                        reader.IsDBNull(
                            reader.GetOrdinal("CompletionRemarks"))
                        ? ""
                        : reader.GetString("CompletionRemarks")
                });
            }

            return requests;
        }

        // RETRIEVE A SINGLE REQUEST

        private FacilityRequest? GetRequest(int id)
        {
            return GetRequests(_dataSource)
                .FirstOrDefault(r => r.Id == id);
        }

        // RETRIEVE ACTIVE FACILITIES PERSONNEL

        private Dictionary<string, int> GetPersonnel()
        {
            var personnel = new Dictionary<string, int>();

            using var connection =
                _dataSource.OpenConnection();

            string query = @"
                SELECT u.UserID,
                       u.FirstName,
                       u.LastName,
                       u.StaffID,
                       u.JobTitle
                FROM users u
                INNER JOIN roles ro
                    ON u.RoleID = ro.RoleID
                WHERE ro.RoleName = 'Facilities'
                  AND u.IsActive = 1
                ORDER BY u.FirstName, u.LastName";

            using var command =
                new MySqlCommand(query, connection);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                string name =
                    reader.GetString("FirstName") + " " +
                    reader.GetString("LastName");

                string staffId =
                    reader.GetString("StaffID");

                string jobTitle =
                    reader.IsDBNull(
                        reader.GetOrdinal("JobTitle"))
                    ? "Facilities Personnel"
                    : reader.GetString("JobTitle");

                string label =
                    $"{name} - {jobTitle} ({staffId})";

                personnel[label] =
                    reader.GetInt32("UserID");
            }

            return personnel;
        }

        private void LoadPersonnel()
        {
            ViewBag.Personnel =
                GetPersonnel().Keys.ToArray();
        }

        // CHECK WHETHER REQUEST IS OUTSTANDING

        private static bool IsOutstanding(
            FacilityRequest request)
        {
            return request.Status == "Pending" ||
                   request.Status == "Assigned" ||
                   request.Status == "In Progress";
        }

        // GET LOGGED-IN USER ID

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier),
                out userId) && userId > 0;
        }

        // RECORD REQUEST HISTORY

        private void SaveHistory(
            MySqlConnection connection,
            MySqlTransaction transaction,
            int requestId,
            int updatedBy,
            int previousStatus,
            int newStatus,
            int? previousAssignee,
            int? newAssignee,
            string remarks)
        {
            string query = @"
                INSERT INTO request_history
                (
                    RequestID,
                    UpdatedByUserID,
                    PreviousStatusID,
                    NewStatusID,
                    PreviousAssigneeID,
                    NewAssigneeID,
                    Remarks,
                    DateUpdated
                )
                VALUES
                (
                    @RequestID,
                    @UpdatedBy,
                    @PreviousStatus,
                    @NewStatus,
                    @PreviousAssignee,
                    @NewAssignee,
                    @Remarks,
                    NOW()
                )";

            using var command =
                new MySqlCommand(
                    query, connection, transaction);

            command.Parameters.AddWithValue(
                "@RequestID", requestId);

            command.Parameters.AddWithValue(
                "@UpdatedBy", updatedBy);

            command.Parameters.AddWithValue(
                "@PreviousStatus", previousStatus);

            command.Parameters.AddWithValue(
                "@NewStatus", newStatus);

            command.Parameters.AddWithValue(
                "@PreviousAssignee",
                (object?)previousAssignee ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@NewAssignee",
                (object?)newAssignee ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@Remarks", remarks);

            command.ExecuteNonQuery();
        }

        // CREATE REQUESTER NOTIFICATION

        private void SaveNotification(
            MySqlConnection connection,
            MySqlTransaction transaction,
            int requesterId,
            int requestId,
            string requestTitle,
            string newStatus)
        {
            string query = @"
        INSERT INTO Notifications
        (
            UserID,
            RequestID,
            Title,
            Message,
            IsRead,
            DateCreated
        )
        VALUES
        (
            @UserID,
            @RequestID,
            @Title,
            @Message,
            0,
           DATE_SUB(UTC_TIMESTAMP(), INTERVAL 5 HOUR)
        )";

            using var command =
                new MySqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue(
                "@UserID", requesterId);

            command.Parameters.AddWithValue(
                "@RequestID", requestId);

            command.Parameters.AddWithValue(
                "@Title", "Request Status Updated");

            command.Parameters.AddWithValue(
                "@Message",
                $"Your request '{requestTitle}' is now {newStatus}.");

            command.ExecuteNonQuery();
        }

        // 1. MANAGE REQUESTS

        [HttpGet]
        public IActionResult ManageRequests(string? status)
        {
            var requests = GetRequests(_dataSource);

            string[] validStatuses =
            {
                "All",
                "Pending",
                "Assigned",
                "In Progress",
                "Completed",
                "Rejected",
                "Cancelled"
            };

            // Compatibility with existing filter
            if (status == "Received")
            {
                status = "Pending";
            }

            if (string.IsNullOrWhiteSpace(status) ||
                !validStatuses.Contains(status))
            {
                status = "All";
            }

            ViewBag.SelectedStatus = status;

            if (status != "All")
            {
                requests = requests
                    .Where(r => r.Status == status)
                    .ToList();
            }

            return View(requests);
        }

        // 2. REQUEST DETAILS

        [HttpGet]
        public IActionResult RequestDetails(int id)
        {
            var request = GetRequest(id);

            if (request == null)
            {
                return NotFound();
            }

            return View(request);
        }

        // 3. DISPLAY ASSIGN REQUEST PAGE

        [HttpGet]
        public IActionResult AssignRequest(int id)
        {
            var request = GetRequest(id);

            if (request == null)
            {
                return NotFound();
            }

            if (!IsOutstanding(request))
            {
                return BadRequest(
                    "This request cannot be reassigned.");
            }

            LoadPersonnel();

            return View(request);
        }

        // 4. SAVE ASSIGNMENT TO DATABASE

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignRequest(
            int id, string assignedTo)
        {
            if (!TryGetUserId(out int updatedBy))
            {
                return Forbid();
            }

            var request = GetRequest(id);

            if (request == null)
            {
                return NotFound();
            }

            if (!IsOutstanding(request))
            {
                return BadRequest(
                    "This request cannot be reassigned.");
            }

            var personnel = GetPersonnel();

            if (string.IsNullOrWhiteSpace(assignedTo) ||
                !personnel.TryGetValue(
                    assignedTo, out int assignedUserId))
            {
                ModelState.AddModelError(
                    "AssignedTo",
                    "Please select valid facilities personnel.");

                ViewBag.Personnel =
                    personnel.Keys.ToArray();

                return View(request);
            }

            int newStatusId =
                request.StatusId == 1
                ? 2
                : request.StatusId;

            using var connection =
                _dataSource.OpenConnection();

            using var transaction =
                connection.BeginTransaction();

            string query = @"
                UPDATE requests
                SET AssignedToUserID = @AssignedUserID,
                    StatusID = @NewStatusID,
                    LastUpdated = NOW()
                WHERE RequestID = @RequestID
                  AND StatusID = @PreviousStatusID
                  AND AssignedToUserID <=> @PreviousAssignee
                  AND EXISTS
                  (
                      SELECT 1
                      FROM users u
                      INNER JOIN roles ro
                          ON u.RoleID = ro.RoleID
                      WHERE u.UserID = @AssignedUserID
                        AND u.IsActive = 1
                        AND ro.RoleName = 'Facilities'
                  )";

            using var command =
                new MySqlCommand(
                    query, connection, transaction);

            command.Parameters.AddWithValue(
                "@AssignedUserID", assignedUserId);

            command.Parameters.AddWithValue(
                "@NewStatusID", newStatusId);

            command.Parameters.AddWithValue(
                "@RequestID", id);

            command.Parameters.AddWithValue(
                "@PreviousStatusID", request.StatusId);

            command.Parameters.AddWithValue(
                "@PreviousAssignee",
                (object?)request.AssignedToUserId
                    ?? DBNull.Value);

            if (command.ExecuteNonQuery() != 1)
            {
                transaction.Rollback();

                return Conflict(
                    "The request has changed. Refresh and try again.");
            }

            SaveHistory(
                connection,
                transaction,
                id,
                updatedBy,
                request.StatusId,
                newStatusId,
                request.AssignedToUserId,
                assignedUserId,
                "Request assigned to " + assignedTo);

            // Notify requester when the request status changes
            if (request.StatusId != newStatusId)
            {
                SaveNotification(
                    connection,
                    transaction,
                    request.RequesterId,
                    id,
                    request.Title,
                    "Assigned");
            }

            transaction.Commit();

            TempData["Success"] =
                "Request assigned successfully.";

            return RedirectToAction("ManageRequests");
        }

        // 5. DISPLAY UPDATE STATUS PAGE

        [HttpGet]
        public IActionResult UpdateStatus(int id)
        {
            var request = GetRequest(id);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status != "Assigned" &&
                request.Status != "In Progress")
            {
                return BadRequest(
                    "This request is not eligible for a status update.");
            }

            return View(request);
        }

        // 6. SAVE STATUS AND COMMENTS TO DATABASE

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(
            int id, string status, string? comments)
        {
            if (!TryGetUserId(out int updatedBy))
            {
                return Forbid();
            }

            var request = GetRequest(id);

            if (request == null)
            {
                return NotFound();
            }

            if (request.AssignedToUserId == null)
            {
                ModelState.AddModelError(
                    "",
                    "The request must be assigned before updating.");

                return View(request);
            }

            bool validTransition =
                (request.Status == "Assigned" &&
                 status == "In Progress")
                ||
                (request.Status == "In Progress" &&
                 status == "Completed");

            if (!validTransition)
            {
                ModelState.AddModelError(
                    "Status",
                    "Invalid request status change.");

                return View(request);
            }

            if (string.IsNullOrWhiteSpace(comments))
            {
                ModelState.AddModelError(
                    "Comments",
                    "Please enter progress comments.");

                return View(request);
            }

            comments = comments.Trim();

            int newStatusId =
                status == "Completed" ? 4 : 3;

            using var connection =
                _dataSource.OpenConnection();

            using var transaction =
                connection.BeginTransaction();

            string query = @"
                UPDATE requests
                SET StatusID = @NewStatusID,
                    LastUpdated = NOW(),
                    DateCompleted =
                        CASE
                            WHEN @NewStatusID = 4
                            THEN NOW()
                            ELSE DateCompleted
                        END,
                    CompletionRemarks =
                        CASE
                            WHEN @NewStatusID = 4
                            THEN @Comments
                            ELSE CompletionRemarks
                        END
                WHERE RequestID = @RequestID
                  AND StatusID = @PreviousStatusID
                  AND AssignedToUserID = @AssignedUserID";

            using var command =
                new MySqlCommand(
                    query, connection, transaction);

            command.Parameters.AddWithValue(
                "@NewStatusID", newStatusId);

            command.Parameters.AddWithValue(
                "@Comments", comments);

            command.Parameters.AddWithValue(
                "@RequestID", id);

            command.Parameters.AddWithValue(
                "@PreviousStatusID", request.StatusId);

            command.Parameters.AddWithValue(
                "@AssignedUserID",
                request.AssignedToUserId.Value);

            if (command.ExecuteNonQuery() != 1)
            {
                transaction.Rollback();

                return Conflict(
                    "The request has changed. Refresh and try again.");
            }

            SaveHistory(
                connection,
                transaction,
                id,
                updatedBy,
                request.StatusId,
                newStatusId,
                request.AssignedToUserId,
                request.AssignedToUserId,
                comments);

            // Notify requester of the updated status
            if (request.StatusId != newStatusId)
            {
                SaveNotification(
                    connection,
                    transaction,
                    request.RequesterId,
                    id,
                    request.Title,
                    status);
            }

            transaction.Commit();

            TempData["Success"] =
                "Request status updated successfully.";

            return RedirectToAction("ManageRequests");
        }

        // 7. MAINTENANCE RECORDS

        [HttpGet]
        [Route("Facilities/MaintenanceRecords")]
        public IActionResult MaintenanceRecords(
            string? filter)
        {
            var records = GetRequests(_dataSource)
                .OrderByDescending(r => r.DateSubmitted)
                .ToList();

            ViewBag.TotalRecords = records.Count;

            ViewBag.Pending = records
                .Count(r => r.Status == "Pending");

            // Preserve compatibility with existing view
            ViewBag.Received = ViewBag.Pending;

            ViewBag.Assigned = records
                .Count(r => r.Status == "Assigned");

            ViewBag.InProgress = records
                .Count(r => r.Status == "In Progress");

            ViewBag.Completed = records
                .Count(r => r.Status == "Completed");

            ViewBag.Outstanding = records
                .Count(r => IsOutstanding(r));

            if (filter != "Completed" &&
                filter != "Outstanding")
            {
                filter = "All";
            }

            ViewBag.SelectedFilter = filter;

            if (filter == "Completed")
            {
                records = records
                    .Where(r => r.Status == "Completed")
                    .ToList();
            }
            else if (filter == "Outstanding")
            {
                records = records
                    .Where(r => IsOutstanding(r))
                    .ToList();
            }

            return View(
                "~/Views/Facilities/MaintenanceRecords.cshtml",
                records);
        }
    }
}