using Microsoft.AspNetCore.Mvc;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Controllers
{
    public class InventoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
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
        public IActionResult Edit(int id)
            //retrieve the item using it's id
        {
            return View();
        }

        [HttpGet]
        public IActionResult StockMovement()
        {
            return View();
        }
        [HttpPost]
        public IActionResult StockMovement(Inventory inventory)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }
            { 
            return View(inventory);
            }
        }
    }
}
