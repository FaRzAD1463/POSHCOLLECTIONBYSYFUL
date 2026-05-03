using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.Models;
using POSHCOLLECTIONBYSYFUL.ViewModels;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _http;

        public OrderController(ApplicationDbContext db, IHttpContextAccessor http)
        {
            _db = db;
            _http = http;
        }

        public async Task<IActionResult> Index()
        {
            List<Order> orders;

            if (User.Identity!.IsAuthenticated)
            {
                // Logged in — show orders by user ID
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                orders = await _db.Orders
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }
            else
            {
                // Guest — show orders by session guest ID
                var guestId = _http.HttpContext!.Session.GetString("GuestId");
                if (string.IsNullOrEmpty(guestId))
                {
                    orders = new List<Order>();
                }
                else
                {
                    orders = await _db.Orders
                        .Where(o => o.UserId == guestId)
                        .OrderByDescending(o => o.OrderDate)
                        .ToListAsync();
                }
            }

            return View(new OrderViewModel { Orders = orders });
        }

        public async Task<IActionResult> Detail(int id)
        {
            Order? order;

            if (User.Identity!.IsAuthenticated)
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                order = await _db.Orders
                    .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
            }
            else
            {
                var guestId = _http.HttpContext!.Session.GetString("GuestId");
                order = await _db.Orders
                    .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(o => o.Id == id && o.UserId == guestId);
            }

            if (order == null) return NotFound();

            return View(new OrderDetailViewModel
            {
                Order = order,
                Items = order.OrderItems.ToList()
            });
        }
    }
}