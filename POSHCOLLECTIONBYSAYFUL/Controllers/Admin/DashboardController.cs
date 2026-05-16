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
            var vm = new DashboardViewModel
            {
                TotalProducts = await _db.Products.CountAsync(),
                TotalOrders = await _db.Orders.CountAsync(),
                PendingOrders = await _db.Orders.CountAsync(o => o.Status == "Pending"),
                TotalRevenue = await _db.Orders.SumAsync(o => o.Total),
                TotalCustomers = await _db.Users.CountAsync(),
                RecentOrders = await _db.Orders
                    .OrderByDescending(o => o.OrderDate)
                    .Take(8)
                    .Select(o => new RecentOrder
                    {
                        Id = o.Id,
                        CustomerName = o.CustomerName ?? "Guest",
                        Total = o.Total,
                        Status = o.Status,
                        OrderDate = o.OrderDate
                    }).ToListAsync()
            };

            return View("~/Views/Admin/Dashboard/Index.cshtml", vm);
        }
    }
}