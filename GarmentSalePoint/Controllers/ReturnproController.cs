using GarmentSalePoint.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GarmentSalePoint.Controllers
{
    public class ReturnproController : Controller
    {
        private readonly GsDbContext _DB;

        public ReturnproController(GsDbContext context)
        {
            _DB = context;
        }

        // ✅ Show all returns
        public async Task<IActionResult> GetReturnprodact()
        {
            var returns = await _DB.ProductReturns
                .Include(r => r.InvoiceItem)
                .ToListAsync();
            return View(returns);
        }

        // ✅ GET: Create Return
        [HttpGet]
        public IActionResult Create()
        {
            // 🟢 FIX: use SelectListItem instead of anonymous type
            ViewBag.InvoiceItems = _DB.InvoiceItems
                .Select(i => new SelectListItem
                {
                    Value = i.Id.ToString(),
                    Text = "Invoice Item #" + i.Id
                })
                .ToList();

            return View();
        }

        // ✅ POST: Create Return
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductReturn productReturn)
        {
            if (ModelState.IsValid)
            {
                _DB.ProductReturns.Add(productReturn);
                await _DB.SaveChangesAsync();
                return RedirectToAction(nameof(GetReturnprodact));
            }

            // 🟢 FIX: reload dropdown properly if validation fails
            ViewBag.InvoiceItems = _DB.InvoiceItems
                .Select(i => new SelectListItem
                {
                    Value = i.Id.ToString(),
                    Text = "Invoice Item #" + i.Id
                })
                .ToList();

            return View(productReturn);
        }

        // ✅ GET: Edit Return
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var productReturn = await _DB.ProductReturns.FindAsync(id);
            if (productReturn == null)
                return NotFound();

            ViewBag.InvoiceItems = _DB.InvoiceItems
                .Select(i => new SelectListItem
                {
                    Value = i.Id.ToString(),
                    Text = "Invoice Item #" + i.Id
                })
                .ToList();

            return View(productReturn);
        }
        // ✅ POST: Edit Return
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductReturn productReturn)
        {
            if (id != productReturn.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    _DB.Update(productReturn);
                    await _DB.SaveChangesAsync();
                    return RedirectToAction(nameof(GetReturnprodact));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_DB.ProductReturns.Any(e => e.Id == id))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewBag.InvoiceItems = _DB.InvoiceItems
                .Select(i => new SelectListItem
                {
                    Value = i.Id.ToString(),
                    Text = "Invoice Item #" + i.Id
                })
                .ToList();

            return View(productReturn);
        }
        // ✅ DELETE (simple direct)
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var productReturn = await _DB.ProductReturns.FindAsync(id);
            if (productReturn == null)
                return NotFound();

            _DB.ProductReturns.Remove(productReturn);
            await _DB.SaveChangesAsync();

            return RedirectToAction(nameof(GetReturnprodact));
        }
    }
}
