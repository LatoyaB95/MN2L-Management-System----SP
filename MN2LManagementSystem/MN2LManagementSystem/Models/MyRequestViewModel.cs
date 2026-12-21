
namespace MN2LManagementSystem.Models
{
    public class MyRequestViewModel
    {
        public int RequestID { get; set; }

        public string RequestTitle { get; set; } = "";

        public string CategoryName { get; set; } = "";

        public string PriorityName { get; set; } = "";

        public string StatusName { get; set; } = "";

        public DateTime DateSubmitted { get; set; }

        public DateTime? RequiredByDate { get; set; }
    }
}
