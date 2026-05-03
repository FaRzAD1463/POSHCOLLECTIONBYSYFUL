using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.ViewModels.Admin;

namespace POSHCOLLECTIONBYSYFUL.Controllers.Admin
{
    public class DashboardController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;

        public DashboardController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var orders = await _db.Orders.ToListAsync();

            var vm = new DashboardViewModel
            {
                TotalProducts = await _db.Products.CountAsync(),
                TotalOrders = orders.Count,
                PendingOrders = orders.Count(o => o.Status == "Pending"),
                TotalRevenue = orders.Sum(o => o.Total),
                TotalCustomers = await _db.Users.CountAsync(),
                RecentOrders = orders
                    .OrderByDescending(o => o.OrderDate)
                    .Take(8)
                    .Select(o => new RecentOrder
                    {
                        Id = o.Id,
                        UserId = o.UserId,
                        Total = o.Total,
                        Status = o.Status,
                        OrderDate = o.OrderDate
                    }).ToList()
            };

            return View("~/Views/Admin/Dashboard/Index.cshtml", vm);  // ← full path added
        }
    }
}