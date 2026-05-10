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

        public AdminOrderController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? status)
        {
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
                        Console.WriteLine($"Status email failed: {ex.Message}");
                    }
                }

                TempData["Success"] = $"Order #{id} updated to {status}.";
            }

            return RedirectToAction("Index");
        }
    }
}