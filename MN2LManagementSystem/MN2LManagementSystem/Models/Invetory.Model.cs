using System.ComponentModel.DataAnnotations;

namespace MN2LManagementSystem.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }

        [Required(ErrorMessage = "Item name is required")]
        [StringLength(100)]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        [Required]
        [Range(0, 100000)]
        public int Quantity { get; set; }

        [Required]
        [StringLength(30)]
        public string Unit { get; set; } = string.Empty;

        [Required]
        [Range(0, 1000000)]
        [DataType(DataType.Currency)]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Range(0, 100000)]
        [Display(Name = "Reorder Level")]
        public int ReorderLevel { get; set; }
    }
}