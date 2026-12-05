namespace MN2LManagementSystem.Models
{
    public class InventoryTransaction
    {
        public int TransactionId { get; set; }

        public string TransactionName { get; set; } = string.Empty;

        public string TransactionType { get; set; } = string.Empty;

        public int Quantity { get; set; } 

        public DateTime TansactionDate { get; set; }


    }
}
