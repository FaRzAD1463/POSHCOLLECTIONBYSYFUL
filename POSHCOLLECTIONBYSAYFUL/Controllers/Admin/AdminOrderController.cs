using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.Models;
using POSHCOLLECTIONBYSYFUL.Services;
using POSHCOLLECTIONBYSYFUL.ViewModels.Admin;

namespace POSHCOLLECTIONBYSYFUL.Controllers.Admin
{
    public class AdminOrderController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<AdminOrderController> _logger;

        // ── Whitelist of valid order statuses ──
        // UpdateStatus only accepts these values — any other string is rejected.
        private static readonly string[] AllowedStatuses =
            { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" };

        public AdminOrderController(
            ApplicationDbContext db,
            ILogger<AdminOrderController> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? status)
        {
            // ── Only filter by status if it's a known valid value ──
            if (status != null && !AllowedStatuses.Contains(status))
                status = null;

            var query = _db.Orders.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(o => o.Status == status);

            return View("~/Views/Admin/Orders/Index.cshtml", new AdminOrderViewModel
            {
                Orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync(),
                FilterStatus = status
            });
        }

        public async Task<IActionResult> Detail(int id)
        {
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                        .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View("~/Views/Admin/Orders/Detail.cshtml", order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id,
            string status,
            [FromServices] EmailService emailService)
        {
            // ── Validate status against whitelist before saving to DB ──
            if (!AllowedStatuses.Contains(status))
            {
                TempData["Error"] = "Invalid order status.";
                return RedirectToAction("Index");
            }

            var order = await _db.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order != null)
            {
                order.Status = status;
                await _db.SaveChangesAsync();

                // ── Send email only if CustomerEmail was saved at checkout ──
                if (!string.IsNullOrEmpty(order.CustomerEmail))
                {
                    try
                    {
                        if (status == "Shipped")
                        {
                            await emailService.SendShippedEmailAsync(
                                toEmail: order.CustomerEmail,
                                toName: order.CustomerName ?? "Customer",
                                orderId: order.Id,
                                total: order.Total,
                                shippingAddress: order.ShippingAddress
                            );
                        }
                        else if (status == "Delivered")
                        {
                            var emailItems = order.OrderItems.Select(i => (
                                ProductName: i.Product.Name,
                                Size: i.SelectedSize,
                                Qty: i.Quantity,
                                Price: i.UnitPrice
                            )).ToList();

                            await emailService.SendDeliveredEmailAsync(
                                toEmail: order.CustomerEmail,
                                toName: order.CustomerName ?? "Customer",
                                orderId: order.Id,
                                total: order.Total,
                                shippingAddress: order.ShippingAddress,
                                items: emailItems
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        // ILogger captures in production — Console.WriteLine did not
                        _logger.LogError(ex,
                            "Status email failed for order {OrderId} → {Status}", id, status);
                    }
                }

                TempData["Success"] = $"Order #{id} updated to {status}.";
            }

            return RedirectToAction("Index");
        }
    }
}