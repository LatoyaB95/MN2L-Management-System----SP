

using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MN2LManagementSystem.ViewModels
{
    public class Users
    {
        public int UserId { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a role.")]
        [Display(Name = "User Role")]
        public int RoleId { get; set; }

        public bool IsActive { get; set; } = true;

        public IEnumerable<SelectListItem> Roles { get; set; }
            = new List<SelectListItem>();
    }
}

