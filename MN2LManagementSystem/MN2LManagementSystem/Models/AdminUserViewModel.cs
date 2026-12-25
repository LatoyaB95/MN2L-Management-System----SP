using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MN2LManagementSystem.Models
{
    public class AdminUserViewModel
    {
        public int UserID { get; set; }

        [Required, StringLength(30)]
        [Display(Name = "Staff ID")]
        public string StaffID { get; set; } = "";

        [Required, StringLength(60)]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = "";

        [Required, StringLength(60)]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = "";

        [Required, EmailAddress, StringLength(120)]
        public string Email { get; set; } = "";

        [Phone, StringLength(30)]
        [Display(Name = "Phone number")]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        [Display(Name = "Job title")]
        public string? JobTitle { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentID { get; set; }

        [Required]
        public int RoleID { get; set; }

        [Required, StringLength(100, MinimumLength = 8)]
        public string? Password { get; set; }

        public bool IsActive { get; set; } = true;
        public List<SelectListItem> Departments { get; set; } = new();
        public List<SelectListItem> Roles { get; set; } = new();
        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
