using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using MN2LManagementSystem.Models;
using MySqlConnector;
using System.Security.Claims;

namespace MN2LManagementSystem.Controllers
{
    [Authorize]
    public class InventoryController : Controller
    {
        private readonly MySqlDataSource _dataSource;

        public InventoryController(MySqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        // Retrieve inventory items
        private List<Inventory> GetInventoryItems()
        {
            var items = new List<Inventory>();

            using var connection = _dataSource.OpenConnection();

            string sql = @"SELECT i.*, c.CategoryName
               FROM inventory_items i
               LEFT JOIN request_categories c
               ON i.CategoryID = c.CategoryID";

            using var command = new MySqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                items.Add(new Inventory
                {
                    ItemID = Convert.ToInt32(reader["ItemID"]),
                    CategoryID = Convert.ToInt32(reader["CategoryID"]),
                    ItemName = reader["ItemName"].ToString()!,
                    Description = reader["Description"] as string,
                    QuantityInStock = Convert.ToInt32(reader["QuantityInStock"]),
                    UnitOfMeasure = reader["UnitOfMeasure"].ToString()!,
                    ReorderLevel = Convert.ToInt32(reader["ReorderLevel"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    LastUpdated = Convert.ToDateTime(reader["LastUpdated"]),
                    CategoryName = reader["CategoryName"] as string
                });
            }

            return items;
        }

        // Retrieve categories
        private List<SelectListItem> GetCategories()
        {
            var categories = new List<SelectListItem>();

            using var connection = _dataSource.OpenConnection();

            string sql = @"SELECT CategoryID, CategoryName
               FROM request_categories
               WHERE IsActive = 1";

            using var command = new MySqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                categories.Add(new SelectListItem
                {
                    Value = reader["CategoryID"].ToString(),
                    Text = reader["CategoryName"].ToString()
                });
            }

            return categories;
        }

        // Retrieve transactions
        private List<InventoryTransaction> GetTransactions()
        {
            var transactions = new List<InventoryTransaction>();

            using var connection = _dataSource.OpenConnection();

            string sql = @"SELECT t.*, i.ItemName
                           FROM inventory_transactions t
                           JOIN inventory_items i
                           ON t.ItemID = i.ItemID
                           ORDER BY t.TransactionDate DESC";

            using var command = new MySqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                transactions.Add(new InventoryTransaction
                {
                    TransactionID = Convert.ToInt32(reader["TransactionID"]),
                    ItemID = Convert.ToInt32(reader["ItemID"]),
                    RequestID = reader["RequestID"] == DBNull.Value
                        ? null : Convert.ToInt32(reader["RequestID"]),
                    ProcessedByUserID =
                        Convert.ToInt32(reader["ProcessedByUserID"]),
                    ItemName = reader["ItemName"].ToString(),
                    TransactionType = reader["TransactionType"].ToString()!,
                    Quantity = Convert.ToInt32(reader["Quantity"]),
                    TransactionDate =
                        Convert.ToDateTime(reader["TransactionDate"]),
                    Remarks = reader["Remarks"] as string
                });
            }

            return transactions;
        }

        // Inventory Dashboard
        public IActionResult Index()
        {
            ViewBag.Transactions = GetTransactions().Take(5).ToList();

            return View(GetInventoryItems());
        }

        // View Inventory
        [HttpGet]
        public IActionResult ViewInventory()
        {
            return View(GetInventoryItems());
        }

        // Display Add New Item
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = GetCategories();

            return View(new Inventory());
        }

        // Save new inventory item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Inventory inventory)
        {
            var categories = GetCategories();
            ViewBag.Categories = categories;

            if (!categories.Any(c =>
                c.Value == inventory.CategoryID.ToString()))
            {
                ModelState.AddModelError("CategoryID",
                    "Select a valid category.");
            }

            if (!ModelState.IsValid)
            {
                return View(inventory);
            }

            using var connection = _dataSource.OpenConnection();

            string sql = @"INSERT INTO inventory_items
                           (CategoryID, ItemName, Description,
                            QuantityInStock, UnitOfMeasure,
                            ReorderLevel, IsActive)
                           VALUES
                           (@CategoryID, @ItemName, @Description,
                            @QuantityInStock, @UnitOfMeasure,
                            @ReorderLevel, 1)";

            using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue(
                "@CategoryID", inventory.CategoryID);

            command.Parameters.AddWithValue(
                "@ItemName", inventory.ItemName);

            command.Parameters.AddWithValue(
                "@Description",
                (object?)inventory.Description ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@QuantityInStock", inventory.QuantityInStock);

            command.Parameters.AddWithValue(
                "@UnitOfMeasure", inventory.UnitOfMeasure);

            command.Parameters.AddWithValue(
                "@ReorderLevel", inventory.ReorderLevel);

            command.ExecuteNonQuery();

            return RedirectToAction("ViewInventory");
        }

        // Display Edit page
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = GetInventoryItems()
                .FirstOrDefault(i => i.ItemID == id);

            if (item == null)
            {
                return NotFound();
            }

            ViewBag.Categories = GetCategories();

            return View(item);
        }

        // Update inventory item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Inventory inventory)
        {
            var existingItem = GetInventoryItems()
                .FirstOrDefault(i => i.ItemID == inventory.ItemID);

            if (existingItem == null)
            {
                return NotFound();
            }

            var categories = GetCategories();
            ViewBag.Categories = categories;

            if (!categories.Any(c =>
                c.Value == inventory.CategoryID.ToString()))
            {
                ModelState.AddModelError("CategoryID",
                    "Select a valid category.");
            }

            inventory.QuantityInStock = existingItem.QuantityInStock;
            ModelState.Remove("QuantityInStock");

            if (!ModelState.IsValid)
            {
                return View(inventory);
            }

            using var connection = _dataSource.OpenConnection();

            string sql = @"UPDATE inventory_items
                           SET CategoryID = @CategoryID,
                               ItemName = @ItemName,
                               Description = @Description,
                               UnitOfMeasure = @UnitOfMeasure,
                               ReorderLevel = @ReorderLevel,
                               IsActive = @IsActive,
                               LastUpdated = CURRENT_TIMESTAMP
                           WHERE ItemID = @ItemID";

            using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue(
                "@ItemID", inventory.ItemID);

            command.Parameters.AddWithValue(
                "@CategoryID", inventory.CategoryID);

            command.Parameters.AddWithValue(
                "@ItemName", inventory.ItemName);

            command.Parameters.AddWithValue(
                "@Description",
                (object?)inventory.Description ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@UnitOfMeasure", inventory.UnitOfMeasure);

            command.Parameters.AddWithValue(
                "@ReorderLevel", inventory.ReorderLevel);

            command.Parameters.AddWithValue(
                "@IsActive", inventory.IsActive);

            command.ExecuteNonQuery();

            return RedirectToAction("ViewInventory");
        }

        // Display Stock Movement
        [HttpGet]
        public IActionResult StockMovement()
        {
            ViewBag.InventoryItems = GetInventoryItems()
                .Where(i => i.IsActive).ToList();

            return View(new InventoryTransaction());
        }

        // Record Stock Movement
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult StockMovement(
            InventoryTransaction transaction)
        {
            ViewBag.InventoryItems = GetInventoryItems()
                .Where(i => i.IsActive).ToList();

            if (!ModelState.IsValid)
            {
                return View(transaction);
            }

            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int userId) || userId <= 0)
            {
                return Forbid();
            }

            using var connection = _dataSource.OpenConnection();
            using var dbTransaction = connection.BeginTransaction();

            string selectSql = @"SELECT QuantityInStock
                                 FROM inventory_items
                                 WHERE ItemID = @ItemID
                                 AND IsActive = 1
                                 FOR UPDATE";

            using var selectCommand =
                new MySqlCommand(selectSql, connection, dbTransaction);

            selectCommand.Parameters.AddWithValue(
                "@ItemID", transaction.ItemID);

            var result = selectCommand.ExecuteScalar();

            if (result == null || result == DBNull.Value)
            {
                dbTransaction.Rollback();

                ModelState.AddModelError("ItemID",
                    "Item not found.");

                return View(transaction);
            }

            int currentQuantity = Convert.ToInt32(result);
            int newQuantity;

            if (transaction.TransactionType == "OUT")
            {
                if (transaction.Quantity > currentQuantity)
                {
                    dbTransaction.Rollback();

                    ModelState.AddModelError("Quantity",
                        "Stock out cannot exceed available stock.");

                    return View(transaction);
                }

                newQuantity = currentQuantity - transaction.Quantity;
            }
            else
            {
                if (transaction.Quantity >
                    int.MaxValue - currentQuantity)
                {
                    dbTransaction.Rollback();

                    ModelState.AddModelError("Quantity",
                        "Stock quantity is too large.");

                    return View(transaction);
                }

                newQuantity = currentQuantity + transaction.Quantity;
            }

            string updateSql = @"UPDATE inventory_items
                                 SET QuantityInStock = @Quantity,
                                     LastUpdated = CURRENT_TIMESTAMP
                                 WHERE ItemID = @ItemID";

            using var updateCommand =
                new MySqlCommand(updateSql, connection, dbTransaction);

            updateCommand.Parameters.AddWithValue(
                "@Quantity", newQuantity);

            updateCommand.Parameters.AddWithValue(
                "@ItemID", transaction.ItemID);

            updateCommand.ExecuteNonQuery();

            string insertSql = @"INSERT INTO inventory_transactions
                                 (ItemID, RequestID,
                                  ProcessedByUserID, TransactionType,
                                  Quantity, Remarks)
                                 VALUES
                                 (@ItemID, NULL, @UserID,
                                  @TransactionType, @Quantity, @Remarks)";

            using var insertCommand =
                new MySqlCommand(insertSql, connection, dbTransaction);

            insertCommand.Parameters.AddWithValue(
                "@ItemID", transaction.ItemID);

            insertCommand.Parameters.AddWithValue(
                "@UserID", userId);

            insertCommand.Parameters.AddWithValue(
                "@TransactionType", transaction.TransactionType);

            insertCommand.Parameters.AddWithValue(
                "@Quantity", transaction.Quantity);

            insertCommand.Parameters.AddWithValue(
                "@Remarks",
                (object?)transaction.Remarks ?? DBNull.Value);

            insertCommand.ExecuteNonQuery();

            dbTransaction.Commit();

            return RedirectToAction("Reports", new
            {
                reportType = transaction.TransactionType == "IN"
                    ? "StockIn" : "StockOut"
            });
        }

        // Inventory Reports
        [HttpGet]
        public IActionResult Reports(string reportType = "")
        {
            var items = GetInventoryItems();
            var transactions = GetTransactions();

            if (reportType == "StockIn")
            {
                transactions = transactions
                    .Where(t => t.TransactionType == "IN").ToList();
            }
            else if (reportType == "StockOut")
            {
                transactions = transactions
                    .Where(t => t.TransactionType == "OUT").ToList();
            }
            else if (reportType == "LowStock")
            {
                items = items.Where(i => i.IsActive &&
                    i.QuantityInStock <= i.ReorderLevel).ToList();
            }

            ViewBag.ReportType = reportType;
            ViewBag.Transactions = transactions;

            return View(items);
        }

        // Low Stock Notifications
        [HttpGet]
        public IActionResult LowStock()
        {
            return RedirectToAction("Reports",
                new { reportType = "LowStock" });
        }
    }
}