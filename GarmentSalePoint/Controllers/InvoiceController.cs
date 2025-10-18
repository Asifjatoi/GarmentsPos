using GarmentSalePoint.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySalePoint.Helpers;

namespace GarmentSalePoint.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly GsDbContext _db;
        private const string CART_KEY = "Cart";
        public InvoiceController(GsDbContext db) => _db = db;

        // Checkout: save invoice, update stock
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var cart = HttpContext.Session.GetObject<System.Collections.Generic.List<CartItem>>(CART_KEY);
            if (cart == null || !cart.Any()) return BadRequest("Cart is empty.");

            // Validate stock once more
            foreach (var it in cart)
            {
                var prod = await _db.Products.FindAsync(it.ProductId);
                if (prod == null) return BadRequest($"Product {it.ProductName} not found.");
                if (prod.StockQty < it.Quantity) return BadRequest($"Not enough stock for {it.ProductName}.");
            }

            var invoice = new Invoice
            {
                Date = System.DateTime.Now,
                TotalAmount = cart.Sum(c => c.SubTotal),
                Items = cart.Select(c => new InvoiceItem
                {
                    ProductId = c.ProductId,
                    ProductName = c.ProductName,
                    Price = c.Price,
                    Quantity = c.Quantity
                }).ToList()
            };

            _db.Invoices.Add(invoice);

            // decrement stock
            foreach (var it in cart)
            {
                var prod = await _db.Products.FindAsync(it.ProductId);
                prod.StockQty -= it.Quantity;
                _db.Products.Update(prod);
            }

            await _db.SaveChangesAsync();

            // clear cart
            HttpContext.Session.Remove(CART_KEY);

            return RedirectToAction("Details", new { id = invoice.Id });
        }
        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _db.Invoices
                .Include(i => i.Items)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (invoice == null) return NotFound();
            return View(invoice);
        }
        // GET: Edit Invoice
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var invoice = await _db.Invoices
                .Include(i => i.Items)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null) return NotFound();
            return View(invoice);
        }

        // POST: Update Invoice
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Invoice invoice)
        {
            if (id != invoice.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(invoice);
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(getSale));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_db.Invoices.Any(e => e.Id == invoice.Id))
                        return NotFound();
                    else
                        throw;
                }
            }
            return View(invoice);
        }
        public IActionResult getSale()
        {
            var sale = _db.Invoices.ToList();
            return View(sale);
        }
        // ✅ DELETE (simple direct)
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var deleteinvoice = await _db.Invoices.FindAsync(id);
            if (deleteinvoice == null)
                return NotFound();

            _db.Invoices.Remove(deleteinvoice);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(getSale));
        }

    }
}
