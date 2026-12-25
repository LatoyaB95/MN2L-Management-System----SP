namespace MN2LManagementSystem.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int TotalRequests { get; set; }
        public int ActiveCategories { get; set; }
        public List<AdminRecentRequest> RecentRequests { get; set; } = new();
    }

    public class AdminRecentRequest
    {
        public int RequestID { get; set; }
        public string RequestTitle { get; set; } = "";
        public string RequesterName { get; set; } = "";
        public string StatusName { get; set; } = "";
        public DateTime DateSubmitted { get; set; }
    }
}
