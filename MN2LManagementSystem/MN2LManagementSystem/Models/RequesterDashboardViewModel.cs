
namespace MN2LManagementSystem.Models
{
    public class RequesterDashboardViewModel
    {
        // Staff information
        public string StaffName { get; set; } = "";

        // Dashboard statistics
        public int TotalRequests { get; set; }

        public int PendingRequests { get; set; }

        public int InProgressRequests { get; set; }

        public int CompletedRequests { get; set; }

        // Recent requests
        public List<RecentRequest> RecentRequests { get; set; }
            = new List<RecentRequest>();
    }

    public class RecentRequest
    {
        public int RequestID { get; set; }

        public string RequestTitle { get; set; } = "";

        public string CategoryName { get; set; } = "";

        public DateTime DateSubmitted { get; set; }

        public string StatusName { get; set; } = "";
    }
}
