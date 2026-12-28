using System;

namespace MN2LManagementSystem.Models
{
    public class FacilityRequest
    {
        public int Id { get; set; }

        public int RequesterId { get; set; }

        public int CategoryId { get; set; }

        public int PriorityId { get; set; }

        public int StatusId { get; set; }

        public int? AssignedToUserId { get; set; }

        public string ReferenceNumber { get; set; } = "";

        public string RequesterName { get; set; } = "";

        public string Department { get; set; } = "";

        public string Title { get; set; } = "";

        public string Category { get; set; } = "";

        public string Description { get; set; } = "";

        public bool HasAttachment { get; set; }

        public string Location { get; set; } = "";

        public string Priority { get; set; } = "Normal";

        public string Status { get; set; } = "Pending";

        public string AssignedTo { get; set; } = "";

        public string Comments { get; set; } = "";

        public string CompletionRemarks { get; set; } = "";

        public DateTime DateSubmitted { get; set; } = DateTime.Now;

        public DateTime? RequiredByDate { get; set; }

        public DateTime LastUpdated { get; set; }

        public DateTime? DateCompleted { get; set; }
    }
}