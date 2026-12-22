using System.ComponentModel.DataAnnotations;
namespace MN2LManagementSystem.Models;
public class FacilityRequest
{
 public int RequestId { get; set; }
 [Required] public int CategoryId { get; set; }
 public Category? Category { get; set; }
 [StringLength(450)] public string? RequesterId { get; set; }
 public UsersModel? Requester { get; set; }
 [Required,StringLength(30)] public string Status { get; set; }="Pending";
}
