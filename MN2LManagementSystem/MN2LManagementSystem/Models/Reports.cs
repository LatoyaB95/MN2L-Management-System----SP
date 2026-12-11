

namespace MN2LManagementSystem.ViewModels
{
    public class Reports
    {
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int InProgressRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int RejectedRequests { get; set; }

        public int TotalInventoryItems { get; set; }
        public int TotalInventoryQuantity { get; set; }

        public List<CategoryReportRow> ByCategory { get; set; } = new();
    }

    public class CategoryReportRow
    {
        public string CategoryName { get; set; } = string.Empty;
        public int Total { get; set; }
    }
}
