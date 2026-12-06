using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    public class FacilitiesController : Controller
    {
        // TEMPORARY FACILITIES REQUEST RECORDS

        private static readonly List<FacilityRequest> requests =
            new List<FacilityRequest>
        {
            new FacilityRequest
            {
                Id = 1,
                ReferenceNumber = "REQ-001",
                RequesterName = "Latoya Brown",
                Department = "ICT",
                Title = "Air conditioning not working",
                Category = "Electrical",
                Description = "The air conditioning unit is not working.",
                Location = "Computer Lab 2",
                Priority = "High",
                Status = "Received",
                AssignedTo = "",
                Comments = "",
                DateSubmitted = DateTime.Now
            },

            new FacilityRequest
            {
                Id = 2,
                ReferenceNumber = "REQ-002",
                RequesterName = "Monique Miller",
                Department = "Administration",
                Title = "Leaking pipe",
                Category = "Plumbing",
                Description = "A pipe in the staff bathroom is leaking.",
                Location = "Staff Bathroom",
                Priority = "High",
                Status = "Assigned",
                AssignedTo = "Plumbing Technician",
                Comments = "",
                DateSubmitted = DateTime.Now
            },

            new FacilityRequest
            {
                Id = 3,
                ReferenceNumber = "REQ-003",
                RequesterName = "Naomi Gordon",
                Department = "Business",
                Title = "Drinking water needed",
                Category = "Resource",
                Description = "Drinking water needs to be replenished.",
                Location = "Staff Room",
                Priority = "Normal",
                Status = "In Progress",
                AssignedTo = "Facilities Assistant",
                Comments = "",
                DateSubmitted = DateTime.Now
            }
        };

        // PROVIDE REQUEST RECORDS TO DASHBOARD CONTROLLER

        internal static IReadOnlyList<FacilityRequest> GetRequests()
        {
            return requests.AsReadOnly();
        }

        // AVAILABLE FACILITIES PERSONNEL

        private static readonly string[] personnel =
        {
            "Electrical Technician",
            "Plumbing Technician",
            "Maintenance Technician",
            "Facilities Assistant",
            "IT Technician"
        };

        // 1. MANAGE REQUESTS AND FILTER BY STATUS

        [HttpGet]
        public IActionResult ManageRequests(string? status)
        {
            string[] validStatuses =
            {
                "All",
                "Received",
                "Assigned",
                "In Progress",
                "Completed"
            };

            if (string.IsNullOrWhiteSpace(status) ||
                !validStatuses.Contains(status))
            {
                status = "All";
            }

            ViewBag.SelectedStatus = status;

            var filteredRequests = requests.AsEnumerable();

            if (status != "All")
            {
                filteredRequests = filteredRequests
                    .Where(r => r.Status == status);
            }

            return View(filteredRequests.ToList());
        }

        // 2. VIEW REQUEST DETAILS

        [HttpGet]
        public IActionResult RequestDetails(int id)
        {
            var request = requests
                .FirstOrDefault(r => r.Id == id);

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
            var request = requests
                .FirstOrDefault(r => r.Id == id);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status == "Completed")
            {
                return BadRequest(
                    "Completed requests cannot be reassigned.");
            }

            ViewBag.Personnel = personnel;

            return View(request);
        }

        // 4. SAVE REQUEST ASSIGNMENT

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignRequest(
            int id, string assignedTo)
        {
            var request = requests
                .FirstOrDefault(r => r.Id == id);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status == "Completed")
            {
                return BadRequest(
                    "Completed requests cannot be reassigned.");
            }

            if (string.IsNullOrWhiteSpace(assignedTo) ||
                !personnel.Contains(assignedTo))
            {
                ModelState.AddModelError(
                    "AssignedTo",
                    "Please select valid facilities personnel.");

                ViewBag.Personnel = personnel;

                return View(request);
            }

            request.AssignedTo = assignedTo;

            // Change Received requests to Assigned

            if (request.Status == "Received")
            {
                request.Status = "Assigned";
            }

            TempData["Success"] =
                "Request assigned successfully.";

            return RedirectToAction("ManageRequests");
        }

        // 5. DISPLAY UPDATE STATUS PAGE

        [HttpGet]
        public IActionResult UpdateStatus(int id)
        {
            var request = requests
                .FirstOrDefault(r => r.Id == id);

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

        // 6. SAVE STATUS AND PROGRESS COMMENTS

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(
            int id, string status, string? comments)
        {
            var request = requests
                .FirstOrDefault(r => r.Id == id);

            if (request == null)
            {
                return NotFound();
            }

            // Ensure personnel have been assigned

            if (string.IsNullOrWhiteSpace(request.AssignedTo))
            {
                ModelState.AddModelError(
                    "",
                    "The request must be assigned before updating.");

                return View(request);
            }

            // Validate request status progression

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

            // Ensure progress comments are provided

            if (string.IsNullOrWhiteSpace(comments))
            {
                ModelState.AddModelError(
                    "Comments",
                    "Please enter progress comments.");

                return View(request);
            }

            // Save updated status and comments

            request.Status = status;
            request.Comments = comments.Trim();

            // Automatically record completion date

            if (status == "Completed")
            {
                request.DateCompleted = DateTime.Now;
            }

            TempData["Success"] =
                "Request status updated successfully.";

            return RedirectToAction("ManageRequests");
        }

        // 7. MAINTENANCE RECORDS
        // 8. FILTER COMPLETED AND OUTSTANDING REQUESTS

        [HttpGet]
        [Route("Facilities/MaintenanceRecords")]
        public IActionResult MaintenanceRecords(string? filter)
        {
            var records = requests
                .OrderByDescending(r => r.DateSubmitted)
                .ToList();

            // Overall request statistics

            ViewBag.TotalRecords = records.Count;

            ViewBag.Received = records
                .Count(r => r.Status == "Received");

            ViewBag.Assigned = records
                .Count(r => r.Status == "Assigned");

            ViewBag.InProgress = records
                .Count(r => r.Status == "In Progress");

            ViewBag.Completed = records
                .Count(r => r.Status == "Completed");

            ViewBag.Outstanding = records
                .Count(r => r.Status != "Completed");

            // Validate selected filter

            if (filter != "Completed" &&
                filter != "Outstanding")
            {
                filter = "All";
            }

            ViewBag.SelectedFilter = filter;

            // Display completed records only

            if (filter == "Completed")
            {
                records = records
                    .Where(r => r.Status == "Completed")
                    .ToList();
            }

            // Display outstanding records only

            else if (filter == "Outstanding")
            {
                records = records
                    .Where(r => r.Status != "Completed")
                    .ToList();
            }

            // Return maintenance records page

            return View(
                "~/Views/Facilities/MaintenanceRecords.cshtml",
                records);
        }
    }
}