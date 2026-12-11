namespace MN2LManagementSystem.Models
{
    public class AdminDashboard
    {
        public int TotalUsers { get; set; }

        public int ActiveUsers { get; set; }

        public int TotalRequests { get; set; }

        public int PendingRequests { get; set; }

        public int TotalCategories { get; set; }

        public int ActiveCategories { get; set; }
    }
}
