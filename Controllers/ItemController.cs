using Microsoft.AspNetCore.Mvc;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Controllers
{
    public class ItemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Item
        public async Task<IActionResult> Index()
        {
            var items = await _context.Items.Include(i => i.Category).ToListAsync();
            return View(items);
        }

        // GET: /Item/Create
        public IActionResult Create()
        {
            PopulateCategories();
            return View();
        }

        // POST: /Item/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Item item)
        {
            if (ModelState.IsValid)
            {
                _context.Items.Add(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Item added successfully!";
                return RedirectToAction(nameof(Index));
            }

            PopulateCategories(); // repopulate dropdown if validation fails
            return View(item);
        }

        // GET: /Item/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
                return NotFound();

            PopulateCategories();
            return View(item);
        }

        // POST: /Item/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Item item)
        {
            if (ModelState.IsValid)
            {
                _context.Items.Update(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Item updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            PopulateCategories(); // repopulate dropdown if validation fails
            return View(item);
        }

        // GET: /Item/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Items.Include(i => i.Category)
                                           .FirstOrDefaultAsync(i => i.Id == id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: /Item/DeleteConfirmed
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item != null)
            {
                _context.Items.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Item deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        // Helper method to populate dropdown safely
        private void PopulateCategories()
        {
            ViewBag.Categories = _context.Categories?.ToList() ?? new List<Category>();
        }
    }
}
