using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.Models;
using POSHCOLLECTIONBYSYFUL.ViewModels;
using POSHCOLLECTIONBYSYFUL.Services;
using System.Security.Claims;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _http;
        private readonly EmailService _email;

        public CheckoutController(
            ApplicationDbContext db,
            IHttpContextAccessor http,
            EmailService email)
        {
            _db = db;
            _http = http;
            _email = email;
        }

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

            if (!items.Any()) return RedirectToAction("Index", "Cart");

            var subtotal = items.Sum(i => i.Product.Price * i.Quantity);
            var shipping = subtotal >= 5000 ? 0 : 150;

            return View(new CheckoutViewModel
            {
                Subtotal = subtotal,
                Shipping = shipping,
                Total = subtotal + shipping,
                DeliveryOption = "standard"   // ← default delivery
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel vm)
        {
            if (!ModelState.IsValid) return View("Index", vm);

            var items = await _db.CartItems
                .Include(c => c.Product)
                .Where(c => c.SessionId == SessionId)
                .ToListAsync();

            if (!items.Any()) return RedirectToAction("Index", "Cart");

            var subtotal = items.Sum(i => i.Product.Price * i.Quantity);

            // ── Calculate shipping based on delivery option ──
            decimal shipping = vm.DeliveryOption switch
            {
                "express" => subtotal >= 5000 ? 100 : 300,
                "pickup" => 0,
                _ => subtotal >= 5000 ? 0 : 150   // standard
            };

            // ── Shipping address based on delivery option ──
            var shippingAddress = vm.DeliveryOption == "pickup"
                ? "PICK UP FROM SHOP — Posh Collection By Syful, Dhaka"
                : $"{vm.Address}, {vm.City}, {vm.PostalCode}";

            // ── Determine user ID ──
            string userId;
            if (User.Identity!.IsAuthenticated)
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "guest";
            }
            else
            {
                var guestId = _http.HttpContext!.Session.GetString("GuestId");
                if (string.IsNullOrEmpty(guestId))
                {
                    guestId = "guest-" + Guid.NewGuid().ToString();
                    _http.HttpContext.Session.SetString("GuestId", guestId);
                }
                userId = guestId;
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Total = subtotal + shipping,
                Status = "Pending",
                ShippingAddress = shippingAddress,   // ← uses delivery-aware address
                OrderItems = items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.Product.Price,
                    SelectedSize = i.SelectedSize
                }).ToList()
            };

            await _db.Orders.AddAsync(order);
            _db.CartItems.RemoveRange(items);
            await _db.SaveChangesAsync();

            // ── Send confirmation email (don't crash if it fails) ──
            try
            {
                var emailItems = items.Select(i => (
                    ProductName: i.Product.Name,
                    Size: i.SelectedSize,
                    Qty: i.Quantity,
                    Price: i.Product.Price
                )).ToList();

                await _email.SendOrderConfirmationAsync(
                    toEmail: vm.Email,
                    toName: $"{vm.FirstName} {vm.LastName}",
                    orderId: order.Id,
                    total: order.Total,
                    shippingAddress: order.ShippingAddress,
                    items: emailItems
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email failed: {ex.Message}");
            }

            TempData["OrderId"] = order.Id;
            return RedirectToAction("Confirmation");
        }

        public async Task<IActionResult> Confirmation()
        {
            if (TempData["OrderId"] == null)
                return RedirectToAction("Index", "Home");

            var orderId = (int)TempData["OrderId"]!;
            var order = await _db.Orders
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return NotFound();
            return View(order);
        }
    }
}