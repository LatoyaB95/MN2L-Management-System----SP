using System.ComponentModel.DataAnnotations;

//namespace MN2LManagementSystem.Models
//{
//    public class InventoryTransaction
//    {
//        public int TransactionId { get; set; }

//        public int InventoryId { get; set; } 

//        public string TransactionType { get; set; } = string.Empty;

//        public int Quantity { get; set; } 

//        public DateTime TransactionDate { get; set; }


//    }
//}


namespace MN2LManagementSystem.Models
{
    public class InventoryTransaction
    {
        public int TransactionID { get; set; }

        [Range(1, int.MaxValue)]
        public int ItemID { get; set; }

        public int? RequestID { get; set; }

        public int ProcessedByUserID { get; set; }

        [Required]
        [RegularExpression("^(IN|OUT)$")]
        public string TransactionType { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public DateTime TransactionDate { get; set; }

        public string? Remarks { get; set; }

        public string? ItemName { get; set; }
    }
}