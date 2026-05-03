using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.Models;
using POSHCOLLECTIONBYSYFUL.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class WishlistController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public WishlistController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity!.IsAuthenticated)
            {
                // Guest sees empty wishlist with sign in prompt
                return View(new WishlistViewModel { Items = new List<WishlistItem>() });
            }

            var userId = _userManager.GetUserId(User)!;
            var wishlist = await _db.Wishlists
                .Include(w => w.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            return View(new WishlistViewModel
            {
                Items = wishlist?.Items.ToList() ?? new List<WishlistItem>()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int productId)
        {
            // Guests get a friendly message instead of redirect to login
            if (!User.Identity!.IsAuthenticated)
            {
                return Json(new { added = false, requiresLogin = true });
            }

            var userId = _userManager.GetUserId(User)!;
            var wishlist = await _db.Wishlists
                .Include(w => w.Items)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wishlist == null)
            {
                wishlist = new Wishlist { UserId = userId };
                await _db.Wishlists.AddAsync(wishlist);
                await _db.SaveChangesAsync();
            }

            var existing = wishlist.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existing != null)
            {
                _db.WishlistItems.Remove(existing);
                await _db.SaveChangesAsync();
                return Json(new { added = false });
            }

            await _db.WishlistItems.AddAsync(new WishlistItem
            {
                WishlistId = wishlist.Id,
                ProductId = productId
            });
            await _db.SaveChangesAsync();
            return Json(new { added = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            if (!User.Identity!.IsAuthenticated)
                return RedirectToAction("Index");

            var item = await _db.WishlistItems.FindAsync(id);
            if (item != null)
            {
                _db.WishlistItems.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}