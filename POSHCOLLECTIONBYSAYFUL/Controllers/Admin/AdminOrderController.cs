using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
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

        // ── NEW: Order detail ──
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
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Order #{id} updated to {status}.";
            }
            return RedirectToAction("Index");
        }
    }
}