using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.ViewModels;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                FeaturedProducts = await _db.Products.Include(p => p.Category)
                                        .Where(p => p.IsFeatured).Take(4).ToListAsync(),
                NewArrivals = await _db.Products.Include(p => p.Category)
                                        .Where(p => p.IsNew).Take(8).ToListAsync(),
                Categories = await _db.Categories.ToListAsync()
            };
            return View(vm);
        }

        public IActionResult About() => View();

        public IActionResult Contact() => View();

        public IActionResult SizeGuide() => View();

        public IActionResult ShippingReturns() => View();

        public IActionResult Faq() => View();

        public IActionResult StoreLocator() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string name, string email, string message)
        {
            TempData["ContactSuccess"] = "Thank you! We'll be in touch soon.";
            return RedirectToAction("Contact");
        }
    }
}