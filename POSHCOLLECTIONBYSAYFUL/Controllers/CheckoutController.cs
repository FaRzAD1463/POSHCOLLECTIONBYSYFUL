using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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
        private readonly ILogger<CheckoutController> _logger;

        public CheckoutController(
            ApplicationDbContext db,
            IHttpContextAccessor http,
            EmailService email,
            ILogger<CheckoutController> logger)
        {
            _db = db;
            _http = http;
            _email = email;
            _logger = logger;
        }

        // ── Session cart ID (single source of truth — shared with CartController via session key) ──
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

            if (!items.Any())
                return RedirectToAction("Index", "Cart");

            var subtotal = items.Sum(i => i.Product.Price * i.Quantity);
            var shipping = subtotal >= 5000 ? 0m : 150m;

            // These are server-calculated and set here for the view.
            // [BindNever] on the ViewModel ensures they cannot be overwritten by POST.
            return View(new CheckoutViewModel
            {
                Subtotal = subtotal,
                Shipping = shipping,
                Total = subtotal + shipping,
                DeliveryOption = "standard"
            });
        }

        // ── ApplyDiscount changed from GET to POST (was a GET before — financial logic on GET is wrong) ──
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyDiscount(string code, decimal subtotal)
        {
            if (string.IsNullOrEmpty(code))
                return Json(new { success = false, message = "Please enter a discount code." });

            var discount = await _db.DiscountCodes
                .FirstOrDefaultAsync(d => d.Code.ToLower() == code.ToLower() && d.IsActive);

            if (discount == null)
                return Json(new { success = false, message = "Invalid discount code." });

            if (discount.ExpiryDate.HasValue && discount.ExpiryDate < DateTime.UtcNow)
                return Json(new { success = false, message = "This code has expired." });

            if (discount.UsageLimit > 0 && discount.UsedCount >= discount.UsageLimit)
                return Json(new { success = false, message = "This code has reached its usage limit." });

            if (subtotal < discount.MinOrder)
                return Json(new
                {
                    success = false,
                    message = $"Minimum order of ৳{discount.MinOrder:N0} required for this code."
                });

            var amount = discount.Type == "percentage"
                ? Math.Round(subtotal * discount.Value / 100, 0)
                : discount.Value;

            amount = Math.Min(amount, subtotal);

            return Json(new
            {
                success = true,
                message = $"Code applied! You save ৳{amount:N0}.",
                discountAmount = amount
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("checkout")] // LOW FIX #1 — max 5 orders per 5 minutes per IP
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate server-side fields before returning the view
                await RepopulateCheckoutTotals(vm);
                return View("Index", vm);
            }

            var items = await _db.CartItems
                .Include(c => c.Product)
                .Where(c => c.SessionId == SessionId)
                .ToListAsync();

            if (!items.Any())
                return RedirectToAction("Index", "Cart");

            // ── Always recalculate server-side — never trust vm.Subtotal / vm.Total ──
            var subtotal = items.Sum(i => i.Product.Price * i.Quantity);

            // ── Shipping ──
            decimal shipping = vm.DeliveryOption switch
            {
                "express" => subtotal >= 5000 ? 100m : 300m,
                "pickup" => 0m,
                _ => subtotal >= 5000 ? 0m : 150m
            };

            // ── Shipping address ──
            var shippingAddress = vm.DeliveryOption == "pickup"
                ? "PICK UP FROM SHOP — Posh Collection By Syful, Dhaka"
                : $"{vm.Address}, {vm.City}, {vm.PostalCode}";

            // ── User ID ──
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
                    guestId = "guest-" + Guid.NewGuid();
                    _http.HttpContext.Session.SetString("GuestId", guestId);
                }

                userId = guestId;
            }

            // ── Discount ──
            decimal discount = 0;

            if (!string.IsNullOrEmpty(vm.DiscountCode))
            {
                var code = await _db.DiscountCodes
                    .FirstOrDefaultAsync(d =>
                        d.Code.ToLower() == vm.DiscountCode.ToLower()
                        && d.IsActive);

                if (code != null &&
                    (!code.ExpiryDate.HasValue || code.ExpiryDate >= DateTime.UtcNow) &&
                    (code.UsageLimit == 0 || code.UsedCount < code.UsageLimit) &&
                    subtotal >= code.MinOrder)
                {
                    discount = code.Type == "percentage"
                        ? Math.Round(subtotal * code.Value / 100, 0)
                        : code.Value;

                    discount = Math.Min(discount, subtotal);
                    code.UsedCount++;
                }
            }

            var orderTotal = Math.Max(0, subtotal + shipping - discount);

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Total = orderTotal,
                Status = "Pending",
                ShippingAddress = shippingAddress,
                CustomerEmail = vm.Email,
                CustomerName = $"{vm.FirstName} {vm.LastName}",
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

            // ── Stock update — batch load all products in ONE query (not N+1) ──
            var productIds = items.Select(i => i.ProductId).ToList();
            var products = await _db.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();
            var productMap = products.ToDictionary(p => p.Id);

            foreach (var item in items)
            {
                if (productMap.TryGetValue(item.ProductId, out var product))
                    product.Stock = Math.Max(0, product.Stock - item.Quantity);
            }

            await _db.SaveChangesAsync();

            // ── Confirmation email ──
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
                // ILogger captures this in production — Console.WriteLine did not
                _logger.LogError(ex, "Order confirmation email failed for order {OrderId}", order.Id);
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
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // ── Helper: repopulate server-side totals when returning the view on error ──
        private async Task RepopulateCheckoutTotals(CheckoutViewModel vm)
        {
            var items = await _db.CartItems
                .Include(c => c.Product)
                .Where(c => c.SessionId == SessionId)
                .ToListAsync();

            var subtotal = items.Sum(i => i.Product.Price * i.Quantity);
            vm.Subtotal = subtotal;
            vm.Shipping = subtotal >= 5000 ? 0m : 150m;
            vm.Total = vm.Subtotal + vm.Shipping;
        }
    }
}