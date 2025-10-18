using GarmentSalePoint.Models;
using Microsoft.AspNetCore.Mvc;
using MySalePoint.Helpers;

namespace GarmentSalePoint.Controllers
{
    public class CartController : Controller
    {
        private readonly GsDbContext _db;
        private const string CART_KEY = "Cart";
        public CartController(GsDbContext db) => _db = db;
        // Add to cart action
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int qty = 1)
        {
            var product = await _db.Products.FindAsync(productId);
            if (product == null) return NotFound("Product not found");
            if (qty <= 0) qty = 1;
            if (product.StockQty < qty) return BadRequest("Not enough stock");

            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var existing = cart.FirstOrDefault(c => c.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = qty
                });
            }

            HttpContext.Session.SetObject(CART_KEY, cart);
            return RedirectToAction("Index", "Products");
        }
        // Show cart
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            return View(cart);
        }
        // Remove item
        public IActionResult Remove(int productId)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null) cart.Remove(item);
            HttpContext.Session.SetObject(CART_KEY, cart);
            return RedirectToAction(nameof(Index));
        }
        // Clear cart
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CART_KEY);
            return RedirectToAction(nameof(Index));
        }
       
    }
}
