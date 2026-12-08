using System.ComponentModel.DataAnnotations;

namespace MN2LManagementSystem.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = string.Empty;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

       
        public ICollection<FacilityRequest> Requests { get; set; }
            = new List<FacilityRequest>();
    }
}