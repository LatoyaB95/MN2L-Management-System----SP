namespace MN2LManagementSystem.Models
{
    public class ProfileViewModel
    {
        public string StaffID { get; set; } = "";

        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        public string JobTitle { get; set; } = "";

        public string DepartmentName { get; set; } = "";

        public string RoleName { get; set; } = "";

        public bool IsActive { get; set; }

        public DateTime DateCreated { get; set; }
    }
}