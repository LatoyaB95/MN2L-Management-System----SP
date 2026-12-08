using System.ComponentModel.DataAnnotations;

namespace MN2LManagementSystem.Models
{
    public class Inventory
    {
        public int ItemID { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryID { get; set; }

        [Required]
        public string ItemName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, int.MaxValue)]
        public int QuantityInStock { get; set; }

        [Required]
        public string UnitOfMeasure { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int ReorderLevel { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime LastUpdated { get; set; }

        public string? CategoryName { get; set; }
    }
}

