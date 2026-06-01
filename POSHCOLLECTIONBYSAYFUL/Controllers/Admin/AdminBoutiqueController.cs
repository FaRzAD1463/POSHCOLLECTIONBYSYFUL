using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminBoutiqueController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public AdminBoutiqueController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // GET: /AdminBoutique
        public async Task<IActionResult> Index()
        {
            var videos = await _db.BoutiqueMedia
                .Where(m => m.Type == "video")
                .OrderBy(m => m.Order)
                .ToListAsync();

            var menImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "men")
                .FirstOrDefaultAsync();

            var womenImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "women")
                .FirstOrDefaultAsync();

            var newArrivalsimage = await _db.BoutiqueMedia
                .Where(m => m.Type == "newarrivals")
                .FirstOrDefaultAsync();

            // GRID IMAGES
            var gridMenImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "grid-men")
                .FirstOrDefaultAsync();

            var gridWomenImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "grid-women")
                .FirstOrDefaultAsync();

            var gridNewArrivalsImage = await _db.BoutiqueMedia
                .Where(m => m.Type == "grid-newarrivals")
                .FirstOrDefaultAsync();

            ViewBag.Videos = videos;
            ViewBag.MenImage = menImage;
            ViewBag.WomenImage = womenImage;
            ViewBag.NewArrivalsImage = newArrivalsimage;

            // GRID VIEWBAGS
            ViewBag.GridMenImage = gridMenImage;
            ViewBag.GridWomenImage = gridWomenImage;
            ViewBag.GridNewArrivalsImage = gridNewArrivalsImage;

            return View("~/Views/Admin/AdminBoutique/Index.cshtml");
        }

        // POST: Upload video
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadVideo(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please select a video file.";
                return RedirectToAction("Index");
            }

            var allowed = new[] { ".mp4", ".webm", ".mov" };
            var ext = Path.GetExtension(file.FileName).ToLower();

            if (!allowed.Contains(ext))
            {
                TempData["Error"] = "Only MP4, WebM, or MOV files allowed.";
                return RedirectToAction("Index");
            }

            if (file.Length > 50 * 1024 * 1024)
            {
                TempData["Error"] = "Video must be under 50MB.";
                return RedirectToAction("Index");
            }

            var folder = Path.Combine(_env.WebRootPath, "uploads", "boutique");
            Directory.CreateDirectory(folder);

            var fileName = $"video_{Guid.NewGuid()}{ext}";
            var path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var maxOrder = await _db.BoutiqueMedia
                .Where(m => m.Type == "video")
                .MaxAsync(m => (int?)m.Order) ?? 0;

            _db.BoutiqueMedia.Add(new BoutiqueMedia
            {
                Type = "video",
                Url = $"/uploads/boutique/{fileName}",
                Order = maxOrder + 1,
                IsActive = true
            });

            await _db.SaveChangesAsync();

            TempData["Success"] = "Video uploaded successfully.";
            return RedirectToAction("Index");
        }

        // POST: Upload image
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImage(IFormFile file, string type)
        {
            if (file == null || file.Length == 0 ||
                (type != "men" &&
                 type != "women" &&
                 type != "newarrivals" &&
                 type != "grid-men" &&
                 type != "grid-women" &&
                 type != "grid-newarrivals"))
            {
                TempData["Error"] = "Invalid request.";
                return RedirectToAction("Index");
            }

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLower();

            if (!allowed.Contains(ext))
            {
                TempData["Error"] = "Only JPG, PNG or WebP images allowed.";
                return RedirectToAction("Index");
            }

            var folder = Path.Combine(_env.WebRootPath, "uploads", "boutique");
            Directory.CreateDirectory(folder);

            var fileName = $"{type}_{Guid.NewGuid()}{ext}";
            var path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Remove old image of same type
            var old = await _db.BoutiqueMedia
                .Where(m => m.Type == type)
                .ToListAsync();

            foreach (var o in old)
            {
                var oldPath = Path.Combine(_env.WebRootPath, o.Url.TrimStart('/'));

                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }

                _db.BoutiqueMedia.Remove(o);
            }

            _db.BoutiqueMedia.Add(new BoutiqueMedia
            {
                Type = type,
                Url = $"/uploads/boutique/{fileName}",
                IsActive = true
            });

            await _db.SaveChangesAsync();

            string label =
                type == "men" ? "Men's" :
                type == "women" ? "Women's" :
                type == "newarrivals" ? "New Arrivals" :
                type == "grid-men" ? "Grid Men's" :
                type == "grid-women" ? "Grid Women's" :
                "Grid New Arrivals";

            TempData["Success"] = $"{label} image updated.";

            return RedirectToAction("Index");
        }

        // POST: Delete video
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVideo(int id)
        {
            var media = await _db.BoutiqueMedia.FindAsync(id);

            if (media != null)
            {
                var filePath = Path.Combine(_env.WebRootPath, media.Url.TrimStart('/'));

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _db.BoutiqueMedia.Remove(media);

                await _db.SaveChangesAsync();

                TempData["Success"] = "Video deleted.";
            }

            return RedirectToAction("Index");
        }

        // POST: Toggle video active/inactive
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleVideo(int id)
        {
            var media = await _db.BoutiqueMedia.FindAsync(id);

            if (media != null)
            {
                media.IsActive = !media.IsActive;

                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}