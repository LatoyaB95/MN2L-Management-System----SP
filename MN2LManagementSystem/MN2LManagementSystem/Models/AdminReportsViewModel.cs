namespace MN2LManagementSystem.Models
{
    public class AdminReportsViewModel
    {
        public int TotalRequests { get; set; }
        public int OpenRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int TotalUsers { get; set; }
        public List<ReportStatusRow> StatusBreakdown { get; set; } = new();
        public List<ReportCategoryRow> CategoryBreakdown { get; set; } = new();
    }

    public class ReportStatusRow
    {
        public string StatusName { get; set; } = "";
        public int RequestCount { get; set; }
    }

    public class ReportCategoryRow
    {
        public string CategoryName { get; set; } = "";
        public int RequestCount { get; set; }
    }
}
