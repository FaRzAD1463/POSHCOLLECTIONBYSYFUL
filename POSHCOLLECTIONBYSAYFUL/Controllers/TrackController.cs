using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class TrackController : Controller
    {
        private readonly ApplicationDbContext _db;

        public TrackController(ApplicationDbContext db) => _db = db;

        // GET: /Track
        public IActionResult Index() => View();

        // POST: /Track
        [HttpPost]
        public async Task<IActionResult> Index(int orderId)
        {
            if (orderId <= 0)
            {
                ViewBag.Error = "Please enter a valid order ID.";
                return View();
            }

            var order = await _db.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                ViewBag.Error = $"No order found with ID #{orderId}. Please check and try again.";
                return View();
            }

            return View("Result", order);
        }
    }
}