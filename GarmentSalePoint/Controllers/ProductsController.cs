using GarmentSalePoint.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GarmentSalePoint.Controllers
{
    public class ProductsController : Controller
    {
        private readonly GsDbContext _db;
        public ProductsController(GsDbContext db) => _db = db;
        public async Task<IActionResult> getprodact()
        {
            var products = await _db.Products.ToListAsync();
            //var totalprodact = await _db.Products.CountAsync();
           // ViewBag.Totalprodact = totalprodact;
            return View(products);
        }
        public async Task<IActionResult> Index()
        {
            var products = await _db.Products.ToListAsync();
            return View(products);
        }
        // Create product (GET)
        public IActionResult Create() => View();

        // Create product (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid) return View(product);
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(getprodact));
        }
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(product);

            try
            {
                _db.Update(product);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Product updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_db.Products.Any(e => e.Id == product.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(getprodact));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(getprodact));
        }
        
    }
}
