
namespace MN2LManagementSystem.ViewModels
{
    public class SystemOverview
    {
        public int TotalUsers { get; set; }
        public int TotalCategories { get; set; }
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int TotalInventoryItems { get; set; }
        public int TotalInventoryQuantity { get; set; }
    }
}
