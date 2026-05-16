using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.Controllers.Admin
{
    public class AdminSliderController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        // CRITICAL FIX #9 — allowed file types for slider images
        private static readonly string[] AllowedExtensions =
            { ".jpg", ".jpeg", ".png", ".webp" };

        private static readonly string[] AllowedMimeTypes =
            { "image/jpeg", "image/png", "image/webp" };

        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        // CRITICAL FIX #9 — whitelist of valid categories
        // The old code used the raw `category` POST param in the filename,
        // which allowed path traversal e.g. category=../../../evil
        private static readonly string[] AllowedCategories = { "men", "women" };

        public AdminSliderController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var slides = await _db.SliderImages
                .OrderBy(s => s.Order)
                .ToListAsync();
            return View("~/Views/Admin/Slider/Index.cshtml", slides);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(
            IFormFile imageFile,
            string category,
            string? label)
        {
            // CRITICAL FIX #9a — whitelist category before using it in ANY path or query
            // (was building filename directly from user-supplied category string)
            // Null/whitespace check first so the compiler knows safeCategory is non-null below.
            if (string.IsNullOrWhiteSpace(category) ||
                !AllowedCategories.Contains(category.ToLower()))
            {
                TempData["Error"] = "Invalid category. Only 'men' or 'women' are allowed.";
                return RedirectToAction("Index");
            }

            // Safe to call ToLower() here — null/whitespace already rejected above.
            var safeCategory = category.ToLower();

            if (imageFile == null || imageFile.Length == 0)
            {
                TempData["Error"] = "Please select an image.";
                return RedirectToAction("Index");
            }

            // CRITICAL FIX #9b — file size limit
            if (imageFile.Length > MaxFileSizeBytes)
            {
                TempData["Error"] = "Image must be under 5 MB.";
                return RedirectToAction("Index");
            }

            // CRITICAL FIX #9c — extension whitelist
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                TempData["Error"] = "Only JPG, PNG, and WebP images are allowed.";
                return RedirectToAction("Index");
            }

            // CRITICAL FIX #9d — MIME type whitelist
            var mime = imageFile.ContentType.ToLowerInvariant();
            if (!AllowedMimeTypes.Contains(mime))
            {
                TempData["Error"] = "Invalid file type detected.";
                return RedirectToAction("Index");
            }

            // Default label if empty
            if (string.IsNullOrWhiteSpace(label))
                label = safeCategory == "men" ? "Men's Collection" : "Women's Collection";

            var folder = Path.Combine(_env.WebRootPath, "images", "hero");
            Directory.CreateDirectory(folder);

            // CRITICAL FIX #9e — filename built from whitelisted category only,
            // never from raw user input. Extension is also validated above.
            var fileName = safeCategory + ext;
            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            var existing = await _db.SliderImages
                .FirstOrDefaultAsync(s => s.Category == safeCategory);

            if (existing != null)
            {
                existing.ImageUrl = $"/images/hero/{fileName}";
                existing.Label = label;
                existing.IsActive = true;
            }
            else
            {
                await _db.SliderImages.AddAsync(new SliderImage
                {
                    ImageUrl = $"/images/hero/{fileName}",
                    Category = safeCategory,
                    Label = label,
                    IsActive = true,
                    Order = safeCategory == "men" ? 1 : 2
                });
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = $"{safeCategory} slider image updated.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id)
        {
            var slide = await _db.SliderImages.FindAsync(id);
            if (slide != null)
            {
                slide.IsActive = !slide.IsActive;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Slide {(slide.IsActive ? "activated" : "deactivated")}.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var slide = await _db.SliderImages.FindAsync(id);
            if (slide != null)
            {
                // Delete file from disk safely
                if (!string.IsNullOrEmpty(slide.ImageUrl))
                {
                    var relativePath = slide.ImageUrl.TrimStart('/')
                        .Replace('/', Path.DirectorySeparatorChar);
                    var filePath = Path.Combine(_env.WebRootPath, relativePath);

                    // Safety check: ensure resolved path is still inside wwwroot
                    var wwwRoot = Path.GetFullPath(_env.WebRootPath);
                    var resolvedPath = Path.GetFullPath(filePath);
                    if (resolvedPath.StartsWith(wwwRoot) && System.IO.File.Exists(resolvedPath))
                        System.IO.File.Delete(resolvedPath);
                }

                _db.SliderImages.Remove(slide);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Slide deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}