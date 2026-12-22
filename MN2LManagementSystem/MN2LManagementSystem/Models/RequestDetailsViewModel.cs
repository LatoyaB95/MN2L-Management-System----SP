
namespace MN2LManagementSystem.Models
{
    public class RequestDetailsViewModel
    {
        public int RequestID { get; set; }

        public string RequestTitle { get; set; } = "";

        public string RequesterName { get; set; } = "";

        public string DepartmentName { get; set; } = "";

        public string CategoryName { get; set; } = "";

        public string Location { get; set; } = "";

        public string PriorityName { get; set; } = "";

        public int StatusID { get; set; }

        public string StatusName { get; set; } = "";

        public string Description { get; set; } = "";

        public bool HasAttachment { get; set; }

        public string AssignedTo { get; set; } = "";

        public DateTime DateSubmitted { get; set; }

        public DateTime? RequiredByDate { get; set; }

        public DateTime LastUpdated { get; set; }

        public DateTime? DateCompleted { get; set; }

        public string CompletionRemarks { get; set; } = "";

        public List<RequestActivity> Activities { get; set; }
            = new List<RequestActivity>();
    }

    public class RequestActivity
    {
        public string StatusName { get; set; } = "";

        public string UpdatedBy { get; set; } = "";

        public string Remarks { get; set; } = "";

        public DateTime DateUpdated { get; set; }
    }
}
