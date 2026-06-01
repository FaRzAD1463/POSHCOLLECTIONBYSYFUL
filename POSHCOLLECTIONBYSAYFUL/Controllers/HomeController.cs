using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.ViewModels;
using POSHCOLLECTIONBYSYFUL.Services;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly EmailService _email;

        public HomeController(ApplicationDbContext db, EmailService email)
        {
            _db = db;
            _email = email;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                FeaturedProducts = await _db.Products
                    .Include(p => p.Category)
                    .Where(p => p.IsFeatured)
                    .Take(4)
                    .ToListAsync(),

                NewArrivals = await _db.Products
                    .Include(p => p.Category)
                    .Where(p => p.IsNew)
                    .Take(8)
                    .ToListAsync(),

                Categories = await _db.Categories.ToListAsync()
            };

            ViewBag.SliderImages = await _db.SliderImages
                .OrderBy(s => s.Order)
                .ToListAsync();

            return View(vm);
        }

        public async Task<IActionResult> Boutique()
        {
            var vm = new HomeViewModel
            {
                FeaturedProducts = await _db.Products
                    .Include(p => p.Category)
                    .Where(p => p.IsFeatured)
                    .Take(6)
                    .ToListAsync(),

                NewArrivals = await _db.Products
                    .Include(p => p.Category)
                    .Where(p => p.IsNew)
                    .Take(4)
                    .ToListAsync(),

                Categories = await _db.Categories.ToListAsync()
            };

            // Boutique Videos
            ViewBag.BoutiqueVideos = await _db.BoutiqueMedia
                .Where(m => m.Type == "video" && m.IsActive)
                .OrderBy(m => m.Order)
                .ToListAsync();

            // Main Section Images
            ViewBag.MenImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "men" && m.IsActive)
                .FirstOrDefaultAsync();

            ViewBag.WomenImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "women" && m.IsActive)
                .FirstOrDefaultAsync();

            ViewBag.NewArrivalsImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "newarrivals" && m.IsActive)
                .FirstOrDefaultAsync();

            // Grid Images
            ViewBag.GridMenImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "grid-men" && m.IsActive)
                .FirstOrDefaultAsync();

            ViewBag.GridWomenImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "grid-women" && m.IsActive)
                .FirstOrDefaultAsync();

            ViewBag.GridNewArrivalsImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "grid-newarrivals" && m.IsActive)
                .FirstOrDefaultAsync();

            return View(vm);
        }

        public IActionResult About() => View();

        public IActionResult SizeGuide() => View();

        public IActionResult ShippingReturns() => View();

        public IActionResult Faq() => View();

        public IActionResult StoreLocator() => View();

        public IActionResult PrivacyPolicy() => View();

        public IActionResult Contact()
        {
            return View(new ContactViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                await _email.SendContactEmailAsync(
                    fromName: vm.Name,
                    fromEmail: vm.Email,
                    subject: vm.Subject,
                    message: vm.Message
                );

                TempData["ContactSuccess"] =
                    "Your message has been sent! We'll get back to you soon.";

                return RedirectToAction("Contact");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Contact email failed: {ex.Message}");

                ModelState.AddModelError("",
                    "Failed to send message. Please try again or WhatsApp us directly.");

                return View(vm);
            }
        }
    }
}