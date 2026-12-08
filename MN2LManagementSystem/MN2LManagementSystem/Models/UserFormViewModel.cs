using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MN2LManagementSystem.ViewModels;

public class UserFormViewModel
{
    public int UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = "";

    [Required]
    public int RoleId { get; set; }

    public bool IsActive { get; set; } = true;

    public IEnumerable<SelectListItem> Roles { get; set; }
        = Enumerable.Empty<SelectListItem>();
}