using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.Models;
using POSHCOLLECTIONBYSYFUL.ViewModels;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _http;

        public CartController(ApplicationDbContext db, IHttpContextAccessor http)
        {
            _db = db;
            _http = http;
        }

        // ── Stable cart ID stored in session ──
        private string SessionId
        {
            get
            {
                var session = _http.HttpContext!.Session;
                var cartId = session.GetString("CartId");

                if (string.IsNullOrEmpty(cartId))
                {
                    cartId = Guid.NewGuid().ToString();
                    session.SetString("CartId", cartId);
                }

                return cartId;
            }
        }

        public async Task<IActionResult> Index()
        {
            var items = await _db.CartItems
                .Include(c => c.Product)
                .Where(c => c.SessionId == SessionId)
                .ToListAsync();

            return View(new CartViewModel { Items = items });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, string size, int quantity = 1)
        {
            var sessionId = SessionId; // reuse the same property — no more duplicate method

            var product = await _db.Products.FindAsync(productId);
            if (product == null)
                return Json(new { success = false, message = "Product not found." });

            // ── Validate size against the product's actual available sizes ──
            var validSizes = product.Sizes.Split(',', StringSplitOptions.TrimEntries);
            if (!validSizes.Contains(size))
                return Json(new { success = false, message = "Invalid size selected." });

            var maxStock = product.Stock;

            // ── Check if item already exists with same product + size ──
            var existing = await _db.CartItems.FirstOrDefaultAsync(c =>
                c.SessionId == sessionId &&
                c.ProductId == productId &&
                c.SelectedSize == size);

            if (existing != null)
            {
                existing.Quantity = Math.Min(existing.Quantity + quantity, maxStock);
            }
            else
            {
                await _db.CartItems.AddAsync(new CartItem
                {
                    SessionId = sessionId,
                    ProductId = productId,
                    SelectedSize = size,
                    Quantity = Math.Min(quantity, maxStock)
                });
            }

            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var item = await _db.CartItems.FindAsync(id);
            if (item != null && item.SessionId == SessionId)
            {
                _db.CartItems.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int id, int quantity)
        {
            var item = await _db.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item != null && item.SessionId == SessionId)
            {
                if (quantity <= 0)
                {
                    _db.CartItems.Remove(item);
                }
                else
                {
                    // ── Stock check — cap quantity at current stock level ──
                    var maxStock = item.Product?.Stock ?? 1;
                    item.Quantity = Math.Min(quantity, maxStock);
                }
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}