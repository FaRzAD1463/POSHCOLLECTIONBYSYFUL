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
        // ── Fixed: now requires BOTH order ID AND customer email to view an order.
        //    Previously any order ID alone was enough — a privacy violation since
        //    IDs are sequential integers (1, 2, 3...) and trivial to guess.
        //    Also added [ValidateAntiForgeryToken] which was the only missing POST in the project.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(int orderId, string email)
        {
            if (orderId <= 0)
            {
                ViewBag.Error = "Please enter a valid order ID.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Please enter the email address used for this order.";
                return View();
            }

            var order = await _db.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o =>
                    o.Id == orderId &&
                    o.CustomerEmail != null &&
                    o.CustomerEmail.ToLower() == email.Trim().ToLower());

            if (order == null)
            {
                // Deliberately vague — don't reveal whether the order ID exists
                ViewBag.Error = "No order found. Please check your order ID and email address.";
                return View();
            }

            return View("Result", order);
        }
    }
}