namespace MN2LManagementSystem.Models
{
    public class InventoryTransaction
    {
        public int TransactionId { get; set; }

        public int InventoryId { get; set; } 

        public string TransactionType { get; set; } = string.Empty;

        public int Quantity { get; set; } 

        public DateTime TransactionDate { get; set; }


    }
}
