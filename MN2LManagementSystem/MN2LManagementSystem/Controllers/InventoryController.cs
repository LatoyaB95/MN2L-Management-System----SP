using Microsoft.AspNetCore.Mvc;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    public class InventoryController : Controller
    {
        //remove 
        private static List<Inventory> inventoryList = new List<Inventory>
{
    new Inventory
    {
        Id = 1,
        ItemName = "HP Laptop",
        ItemCode = "ITM001",
        Category = "Electronics",
        Quantity = 15,
        Unit = "Units",
        MinimumStockLevel = 5
    },

    new Inventory
    {
        Id = 2,
        ItemName = "Printer Paper",
        ItemCode = "ITM002",
        Category = "Stationery",
        Quantity = 3,
        Unit = "Reams",
        MinimumStockLevel = 10
    },

    new Inventory
    {
        Id = 3,
        ItemName = "Office Chair",
        ItemCode = "ITM003",
        Category = "Furniture",
        Quantity = 0,
        Unit = "Units",
        MinimumStockLevel = 2
    }

};
        private static List<InventoryTransaction> transactionList = new List<InventoryTransaction>();

        public IActionResult Index()
        {
            return View(inventoryList);
        }

        //display add new inventory form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //receives  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Inventory inventory)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }
            return View(inventory);
        }
        //public IActionResult Edit(int id)
        //    //retrieve the item using it's id
        //{
        //    return View();
        //}

        public IActionResult Edit(int id)
        {
            var inventory = inventoryList.FirstOrDefault(item => item.Id == id);

            if (inventory == null)
            {
                return NotFound();
            }

            return View(inventory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Inventory inventory)
        {
            if (!ModelState.IsValid)
            {
                return View(inventory);
            }

            var existingInventory = inventoryList
                .FirstOrDefault(item => item.Id == inventory.Id);

            if (existingInventory == null)
            {
                return NotFound();
            }

            int index = inventoryList.IndexOf(existingInventory);

            inventoryList[index] = inventory;

            return RedirectToAction("ViewInventory");
        }


        [HttpGet]
        public IActionResult ViewInventory()
        {
            return View(inventoryList);


        }

        [HttpGet]
        public IActionResult Reports(string reportType = "")
        {
            ViewBag.ReportType = reportType;

            if (reportType == "Inventory" || reportType == "LowStock")
            {
                return View(inventoryList);
            }
            if (reportType == "StockIn")
            {
                ViewBag.Transactions = transactionList
                    .Where(t => t.TransactionType == "Stock In")
                    .ToList();

                return View(inventoryList);
            }

            if (reportType == "StockOut")
            {
                ViewBag.Transactions = transactionList
                    .Where(t => t.TransactionType == "Stock Out")
                    .ToList();

                return View(inventoryList);
            }

            return View(inventoryList);

            
        }
        [HttpGet]
        public IActionResult LowStock()
        {
            return View();
        }

        [HttpGet]
        public IActionResult StockMovement()
        {
            ViewBag.InventoryItems = inventoryList;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult StockMovement(InventoryTransaction transaction)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.InventoryItems = inventoryList;
                return View(transaction);
            }

            var inventory = inventoryList.FirstOrDefault(
                item => item.Id == transaction.InventoryId);

            if (inventory == null)
            {
                return NotFound();
            }

            if (transaction.TransactionType == "Stock Out"
                && transaction.Quantity > inventory.Quantity)
            {
                ModelState.AddModelError("Quantity",
                    "Stock out quantity cannot exceed available stock.");

                ViewBag.InventoryItems = inventoryList;
                return View(transaction);
            }

            if (transaction.TransactionType == "Stock In")
            {
                inventory.Quantity += transaction.Quantity;
            }
            else if (transaction.TransactionType == "Stock Out")
            {
                inventory.Quantity -= transaction.Quantity;
            }

            transactionList.Add(transaction);

            return RedirectToAction("Reports");
        }
    }
}
