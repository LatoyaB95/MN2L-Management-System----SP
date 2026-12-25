using System.ComponentModel.DataAnnotations;

namespace MN2LManagementSystem.Models
{
    public class AdminCategoryViewModel
    {
        public int CategoryID { get; set; }

        [Required, StringLength(80)]
        [Display(Name = "Category name")]
        public string CategoryName { get; set; } = "";

        public bool IsActive { get; set; } = true;
    }
}
