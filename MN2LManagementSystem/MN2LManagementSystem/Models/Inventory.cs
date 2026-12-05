using System.ComponentModel.DataAnnotations;

namespace MN2LManagementSystem.Models
{
    public class Inventory
    {
        public int Id { get; set; }
        [Required]
        public string ItemName { get; set; } = string.Empty;
        [Required]
        public string ItemCode { get; set; } = string.Empty;
        public string? Category { get; set; }
        [Required]
        public int Quantity { get; set; }
        public string? Unit {  get; set; } 
        public int MinimumStockLevel { get; set; }

    }
}
