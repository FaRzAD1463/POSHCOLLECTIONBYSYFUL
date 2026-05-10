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
            if (imageFile == null || imageFile.Length == 0)
            {
                TempData["Error"] = "Please select an image.";
                return RedirectToAction("Index");
            }

            // Default label if empty
            if (string.IsNullOrWhiteSpace(label))
                label = category == "men" ? "Men's Collection" : "Women's Collection";

            var folder = Path.Combine(_env.WebRootPath, "images", "hero");
            Directory.CreateDirectory(folder);

            var ext = Path.GetExtension(imageFile.FileName);
            var fileName = $"{category.ToLower()}{ext}";
            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            var existing = await _db.SliderImages
                .FirstOrDefaultAsync(s => s.Category == category);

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
                    Category = category,
                    Label = label,
                    IsActive = true,
                    Order = category == "men" ? 1 : 2
                });
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = $"{category} slider image updated.";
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
                // Delete file from disk
                var filePath = Path.Combine(_env.WebRootPath,
                    slide.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                _db.SliderImages.Remove(slide);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Slide deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}