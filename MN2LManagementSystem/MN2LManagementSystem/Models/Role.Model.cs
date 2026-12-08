using System.ComponentModel.DataAnnotations;

namespace MN2LManagementSystem.Models;

public class Role
{
    public int RoleId { get; set; }

    [Required]
    [StringLength(50)]
    public string RoleName { get; set; } = "";

    public ICollection<User> Users { get; set; }
        = new List<User>();
}