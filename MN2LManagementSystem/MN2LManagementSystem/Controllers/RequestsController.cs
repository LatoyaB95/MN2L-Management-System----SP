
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
        private readonly IWebHostEnvironment _environment;

        public RequestsController(MySqlDataSource dataSource, IWebHostEnvironment environment)
        {
            _dataSource = dataSource;
            _environment = environment;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Display the new request form
        [HttpGet]
        [Authorize(Roles = "Requester,Admin")]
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

            // Check that the required-by date is not in the past
            if (model.RequiredByDate.HasValue &&
                model.RequiredByDate.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError("RequiredByDate",
                    "The required-by date cannot be in the past.");
            }

            // Validate the optional image attachment
            if (model.Attachment != null)
            {
                string extension = Path.GetExtension(
                    model.Attachment.FileName).ToLowerInvariant();

                string[] allowedExtensions =
                    { ".jpg", ".jpeg", ".png" };

                if (model.Attachment.Length == 0)
                {
                    ModelState.AddModelError("Attachment",
                        "The selected image is empty.");
                }
                else if (model.Attachment.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("Attachment",
                        "The image must not exceed 5 MB.");
                }
                else if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("Attachment",
                        "Only JPG, JPEG and PNG images are allowed.");
                }
                else if (!IsValidImage(model.Attachment, extension))
                {
                    ModelState.AddModelError("Attachment",
                        "Please select a valid image file.");
                }
            }

            // Validate the form
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Save the request and optional attachment
string? savedFileName = null;
bool commitStarted = false;

try
{
    using (MySqlConnection connection =
        _dataSource.CreateConnection())
    {
        connection.Open();

        using (MySqlTransaction transaction =
            connection.BeginTransaction())
        {
            long requestID;

            string query = @"INSERT INTO requests
                    (RequesterID, CategoryID,
                    StatusID, PriorityID,
                    RequestTitle, Description,
                    Location, RequiredByDate)
                    VALUES
                    (@RequesterID, @CategoryID,
                    @StatusID, @PriorityID,
                    @RequestTitle, @Description,
                    @Location, @RequiredByDate)";

            using (MySqlCommand command =
                new MySqlCommand(query, connection,
                    transaction))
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

                command.Parameters.AddWithValue(
                    "@RequiredByDate",
                    model.RequiredByDate.GetValueOrDefault().Date);

                command.ExecuteNonQuery();

                // Retrieve the newly created RequestID
                requestID = command.LastInsertedId;
            }

            // Save the optional image attachment
            if (model.Attachment != null)
            {
                savedFileName =
                    SaveAttachment(model.Attachment);

                string attachmentQuery =
                    @"INSERT INTO request_attachments
                    (RequestID, FileName, FilePath)
                    VALUES
                    (@RequestID, @FileName, @FilePath)";

                using (MySqlCommand attachmentCommand =
                    new MySqlCommand(attachmentQuery,
                        connection, transaction))
                {
                    attachmentCommand.Parameters.AddWithValue(
                        "@RequestID", requestID);

                    attachmentCommand.Parameters.AddWithValue(
                        "@FileName", savedFileName);

                    attachmentCommand.Parameters.AddWithValue(
                        "@FilePath", savedFileName);

                    attachmentCommand.ExecuteNonQuery();
                }
            }

            // Confirm all database changes
            commitStarted = true;
            transaction.Commit();
        }
    }
}
catch (Exception)
{
    // Remove the saved image if saving failed before commit
    if (!commitStarted && savedFileName != null)
    {
        DeleteAttachment(savedFileName);
    }

    ModelState.AddModelError("",
        "The request could not be confirmed. " +
        "Please check My Requests before trying again.");

    return View(model);
}

            // Display confirmation message
            TempData["SuccessMessage"] =
                "Your request was submitted successfully.";

            return RedirectToAction("Create");
        }

        // Check the uploaded image file signature
        private bool IsValidImage(IFormFile file, string extension)
        {
            using (BinaryReader reader =
                new BinaryReader(file.OpenReadStream()))
            {
                byte[] header = reader.ReadBytes(8);

                if (extension == ".jpg" || extension == ".jpeg")
                {
                    return header.Length >= 3 &&
                           header[0] == 0xFF &&
                           header[1] == 0xD8 &&
                           header[2] == 0xFF;
                }

                if (extension == ".png")
                {
                    byte[] pngSignature =
                    {
                0x89, 0x50, 0x4E, 0x47,
                0x0D, 0x0A, 0x1A, 0x0A
            };

                    return header.SequenceEqual(pngSignature);
                }

                return false;
            }
        }

        // Save the uploaded image in a private folder
        private string SaveAttachment(IFormFile attachment)
        {
            string uploadFolder = Path.Combine(
                _environment.ContentRootPath,
                "PrivateUploads",
                "RequestAttachments");

            Directory.CreateDirectory(uploadFolder);

            string extension = Path.GetExtension(
                attachment.FileName).ToLowerInvariant();

            string fileName =
                Guid.NewGuid().ToString() + extension;

            string filePath = Path.Combine(
                uploadFolder, fileName);

            using (FileStream stream =
     new FileStream(filePath, FileMode.CreateNew))
            {
                try
                {
                    attachment.CopyTo(stream);
                }
                catch
                {
                    stream.Dispose();
                    DeleteAttachment(fileName);
                    throw;
                }
            }

            return fileName;
        }

        // Remove an attachment when saving fails
        private void DeleteAttachment(string fileName)
        {
            string filePath = Path.Combine(
                _environment.ContentRootPath,
                "PrivateUploads",
                "RequestAttachments",
                fileName);

            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch (IOException)
            {
                // File cleanup may need to be performed manually
            }
            catch (UnauthorizedAccessException)
            {
                // File cleanup may need to be performed manually
            }
        }

        // Retrieve an authorized request attachment
        [HttpGet]
        [Authorize(Roles = "Requester,Facilities,Admin")]
        public IActionResult ViewAttachment(int id)
        {
            string userID =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            string fileName = "";

            using (MySqlConnection connection =
                _dataSource.CreateConnection())
            {
                connection.Open();

                string query = @"SELECT a.FilePath
                         FROM request_attachments a
                         INNER JOIN requests r
                         ON a.RequestID = r.RequestID
                         WHERE a.RequestID = @RequestID";

                // Requesters can only access their own attachments
                if (User.IsInRole("Requester"))
                {
                    query += " AND r.RequesterID = @UserID";
                }

                query += " ORDER BY a.AttachmentID DESC LIMIT 1";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@RequestID", id);

                    if (User.IsInRole("Requester"))
                    {
                        command.Parameters.AddWithValue(
                            "@UserID", userID);
                    }

                    object? result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return NotFound();
                    }

                    fileName = result.ToString() ?? "";
                }
            }

            // Validate the stored filename
            string extension =
                Path.GetExtension(fileName).ToLowerInvariant();

            if (!Guid.TryParseExact(
                Path.GetFileNameWithoutExtension(fileName),
                "D", out _) ||
                fileName != Path.GetFileName(fileName))
            {
                return NotFound();
            }

            string contentType;

            if (extension == ".jpg" || extension == ".jpeg")
            {
                contentType = "image/jpeg";
            }
            else if (extension == ".png")
            {
                contentType = "image/png";
            }
            else
            {
                return NotFound();
            }

            string filePath = Path.Combine(
                _environment.ContentRootPath,
                "PrivateUploads",
                "RequestAttachments",
                fileName);

            // Check that the image exists
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Headers["Cache-Control"] = "no-store";

            return PhysicalFile(filePath, contentType);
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

        // Display requests belonging to the logged-in requester
        [Authorize(Roles = "Requester")]
        public IActionResult MyRequests()
        {
            string userID =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            List<MyRequestViewModel> requests =
                new List<MyRequestViewModel>();

            using (MySqlConnection connection =
                _dataSource.CreateConnection())
            {
                connection.Open();

                string query = @"SELECT r.RequestID,
                         r.RequestTitle,
                         c.CategoryName,
                         p.PriorityName,
                         s.StatusName,
                         r.DateSubmitted,
                         r.RequiredByDate
                         FROM requests r
                         INNER JOIN request_categories c
                         ON r.CategoryID = c.CategoryID
                         INNER JOIN priorities p
                         ON r.PriorityID = p.PriorityID
                         INNER JOIN request_statuses s
                         ON r.StatusID = s.StatusID
                         WHERE r.RequesterID = @UserID
                         ORDER BY r.DateSubmitted DESC,
                         r.RequestID DESC";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MyRequestViewModel request =
                                new MyRequestViewModel();

                            request.RequestID =
                                Convert.ToInt32(reader["RequestID"]);

                            request.RequestTitle =
                                reader["RequestTitle"].ToString() ?? "";

                            request.CategoryName =
                                reader["CategoryName"].ToString() ?? "";

                            request.PriorityName =
                                reader["PriorityName"].ToString() ?? "";

                            request.StatusName =
                                reader["StatusName"].ToString() ?? "";

                            request.DateSubmitted =
                                Convert.ToDateTime(reader["DateSubmitted"]);

                            if (reader["RequiredByDate"] != DBNull.Value)
                            {
                                request.RequiredByDate =
                                    Convert.ToDateTime(reader["RequiredByDate"]);
                            }

                            requests.Add(request);
                        }
                    }
                }
            }

            return View(requests);
        }

        // Display information for the selected request
        [Authorize(Roles = "Requester")]
        public IActionResult Details(int id)
        {
            string userID =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            RequestDetailsViewModel model =
                new RequestDetailsViewModel();

            using (MySqlConnection connection =
                _dataSource.CreateConnection())
            {
                connection.Open();

                // Retrieve the selected request
                string query = @"SELECT r.RequestID,
                         r.RequestTitle,
                         r.Description,
                         EXISTS (
                            SELECT 1
                            FROM request_attachments ra
                            WHERE ra.RequestID = r.RequestID
                         ) AS HasAttachment,
                         r.Location,
                         r.StatusID,
                         r.DateSubmitted,
                         r.RequiredByDate,
                         r.LastUpdated,
                         r.DateCompleted,
                         r.CompletionRemarks,
                         u.FirstName,
                         u.LastName,
                         d.DepartmentName,
                         c.CategoryName,
                         p.PriorityName,
                         s.StatusName,
                         CONCAT(a.FirstName, ' ',
                         a.LastName) AS AssignedTo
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
                         WHERE r.RequestID = @RequestID
                         AND r.RequesterID = @UserID";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@RequestID", id);

                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.RequestID =
                                Convert.ToInt32(reader["RequestID"]);

                            model.RequestTitle =
                                reader["RequestTitle"].ToString() ?? "";

                            model.RequesterName =
                                reader["FirstName"].ToString()
                                + " " +
                                reader["LastName"].ToString();

                            model.DepartmentName =
                                reader["DepartmentName"].ToString() ?? "";

                            model.CategoryName =
                                reader["CategoryName"].ToString() ?? "";

                            model.Location =
                                reader["Location"].ToString() ?? "";

                            model.PriorityName =
                                reader["PriorityName"].ToString() ?? "";

                            model.StatusID =
                                Convert.ToInt32(reader["StatusID"]);

                            model.StatusName =
                                reader["StatusName"].ToString() ?? "";

                            model.Description =
                                reader["Description"].ToString() ?? "";

                            model.HasAttachment =
                                Convert.ToBoolean(reader["HasAttachment"]);

                            model.DateSubmitted =
                                Convert.ToDateTime(reader["DateSubmitted"]);

                            if (reader["RequiredByDate"] != DBNull.Value)
                            {
                                model.RequiredByDate =
                                    Convert.ToDateTime(reader["RequiredByDate"]);
                            }

                            model.LastUpdated =
                                Convert.ToDateTime(reader["LastUpdated"]);

                            if (reader["AssignedTo"] == DBNull.Value)
                            {
                                model.AssignedTo = "Not yet assigned";
                            }
                            else
                            {
                                model.AssignedTo =
                                    reader["AssignedTo"].ToString() ?? "";
                            }

                            if (reader["DateCompleted"] != DBNull.Value)
                            {
                                model.DateCompleted =
                                    Convert.ToDateTime(
                                        reader["DateCompleted"]);
                            }

                            model.CompletionRemarks =
                                reader["CompletionRemarks"].ToString() ?? "";
                        }
                        else
                        {
                            return NotFound();
                        }
                    }
                }

                // Retrieve request activity history
                string historyQuery = @"SELECT h.DateUpdated,
                                h.Remarks,
                                s.StatusName,
                                u.FirstName,
                                u.LastName
                                FROM request_history h
                                INNER JOIN users u
                                ON h.UpdatedByUserID = u.UserID
                                LEFT JOIN request_statuses s
                                ON h.NewStatusID = s.StatusID
                                WHERE h.RequestID = @RequestID
                                ORDER BY h.DateUpdated DESC,
                                h.HistoryID DESC";

                using (MySqlCommand command =
                    new MySqlCommand(historyQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@RequestID", id);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RequestActivity activity =
                                new RequestActivity();

                            activity.StatusName =
                                reader["StatusName"].ToString() ?? "";

                            activity.UpdatedBy =
                                reader["FirstName"].ToString()
                                + " " +
                                reader["LastName"].ToString();

                            activity.Remarks =
                                reader["Remarks"].ToString() ?? "";

                            activity.DateUpdated =
                                Convert.ToDateTime(
                                    reader["DateUpdated"]);

                            model.Activities.Add(activity);
                        }
                    }
                }
            }

            return View(model);
        }
    }
}
