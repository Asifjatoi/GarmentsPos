using GarmentSalePoint.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GarmentSalePoint.Controllers
{
    public class AccountController : Controller
    {
        private readonly GsDbContext _context;

        public AccountController(GsDbContext context)
        {
            _context = context;
        }
        public IActionResult getUser()
        {
            var getuser = _context.Users.ToList();
            return View(getuser);
        }
        // ===== REGISTER =====
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            if (ModelState.IsValid)
            {
                var existing = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
                if (existing != null)
                {
                    ViewBag.Error = "Email already registered.";
                    return View(user);
                }

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(user);
        }
        // ✅ Edit user (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User user)
        {
            if (id != user.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(getUser));
            }
            return View(user);
        }
        
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }

            // Redirect to GetUser after delete
            return RedirectToAction("getUser");
        }

        // ===== LOGIN =====
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("UserName", user.Name);

            return RedirectToAction("Dashbord", "Account");
        }
        // ===== LOGOUT =====
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        public IActionResult Dashbord(User user, Invoice invoice, Product product,InvoiceItem item, ProductReturn productReturn)
        {
           // var totalprodact = await _db.Products.CountAsync();
           // ViewBag.Totalprodact = totalprodact;
           var total = _context.Products.Count();
            ViewBag.Total = total;
            var totalinvoice = _context.Invoices.Count();
            ViewBag.Totalinvoice = totalinvoice;
            var totaluser = _context.Users.Count();
            ViewBag.Totaluser = totaluser;
            var totalreturn = _context.ProductReturns.Count();
            ViewBag.Totalsreturn = totalreturn;
            var topsale = _context.InvoiceItems.Max(i => i.ProductName);
            ViewBag.topsale = topsale;
            // ✅ Total Amount from InvoiceItem SubTotal
            // Make sure SubTotal = Quantity * Price (if not, adjust below)
            var totalAmount = _context.InvoiceItems.Sum(i => i.Price * i.Quantity);
            ViewBag.TotalAmount = totalAmount;
            var returnammount = _context.ProductReturns.Sum(r => r.ReturnPrice * r.ReturnQuantity);
            ViewBag.Returnammount = returnammount;
            var grossammount = totalAmount - returnammount;
            ViewBag.gross = grossammount;
            return View();
        }
        
    }
}
