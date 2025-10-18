using GarmentSalePoint.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GarmentSalePoint.Controllers
{
    public class invoiceitemController : Controller
    {
        private readonly GsDbContext _db;
        public invoiceitemController(GsDbContext context)
        {
            this._db = context;
        }
        [HttpGet]
        public async Task<IActionResult> getinvoiceitem()
        {
            var items = await _db.InvoiceItems.Include(i => i.Invoice).ToListAsync();
            return View(items);
        }
        // GET: Edit Invoice Item
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var invoiceItem = await _db.InvoiceItems.FindAsync(id);
            if (invoiceItem == null)
                return NotFound();

            return View(invoiceItem);
        }

        // POST: Edit Invoice Item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InvoiceItem invoiceItem)
        {
            if (id != invoiceItem.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(invoiceItem);
                    await _db.SaveChangesAsync();
                    TempData["Success"] = "Invoice item updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvoiceItemExists(invoiceItem.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(getinvoiceitem));
            }

            return View(invoiceItem);
        }

        private bool InvoiceItemExists(int id)
        {
            return _db.InvoiceItems.Any(e => e.Id == id);
        }
        public async Task<IActionResult> Delete(int id)
        {
            var invoiceitem = await _db.InvoiceItems.FindAsync(id);
            if (invoiceitem == null)
                return NotFound();

            _db.InvoiceItems.Remove(invoiceitem);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(getinvoiceitem));
        }
    }
}
