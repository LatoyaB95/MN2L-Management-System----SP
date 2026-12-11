
using System.ComponentModel.DataAnnotations;

namespace MN2LManagementSystem.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [StringLength(50)]
        public string? Unit { get; set; }

        [StringLength(100)]
        [Display(Name = "Location")]
        public string? Location { get; set; }
    }
}
