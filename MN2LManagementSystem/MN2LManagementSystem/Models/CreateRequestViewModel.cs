
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;

namespace MN2LManagementSystem.Models
{
    public class CreateRequestViewModel
    {
        // Requester information
        public string RequesterName { get; set; } = "";

        public string Department { get; set; } = "";

        // Request information
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a request category.")]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Please enter a request title.")]
        [StringLength(100)]
        public string RequestTitle { get; set; } = "";

        [Required(ErrorMessage = "Please enter a location.")]
        [StringLength(150)]
        public string Location { get; set; } = "";

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a priority level.")]
        public int PriorityID { get; set; } = 2;

        [Required(ErrorMessage = "Please select the required-by date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Required By Date")]
        public DateTime? RequiredByDate { get; set; }

        [Required(ErrorMessage = "Please enter a description.")]
        public string Description { get; set; } = "";

        // Optional image attachment
        [Display(Name = "Attach Image")]
        public IFormFile? Attachment { get; set; }

        // Dropdown lists
        public List<SelectListItem> Categories { get; set; }
            = new List<SelectListItem>();

        public List<SelectListItem> Priorities { get; set; }
            = new List<SelectListItem>();
    }
}
