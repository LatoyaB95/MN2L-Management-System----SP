
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MN2LManagementSystem.Models
{
    public class UsersModel : IdentityUser
    {
        [Required]
        [StringLength(150)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
