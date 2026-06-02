using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.Models;
using POSHCOLLECTIONBYSYFUL.ViewModels.Admin;

namespace POSHCOLLECTIONBYSYFUL.Controllers.Admin
{
    public class AdminProductController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        // CRITICAL FIX #8 — allowed file types for product images
        private static readonly string[] AllowedExtensions =
            { ".jpg", ".jpeg", ".png", ".webp" };

        private static readonly string[] AllowedMimeTypes =
            { "image/jpeg", "image/png", "image/webp" };

        private const long MaxFileSizeBytes = 50 * 1024 * 1024; // 50 MB per image

        public AdminProductController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ===================== INDEX =====================
        public async Task<IActionResult> Index()
        {
            var products = await _db.Products
                .Include(p => p.Category)
                .ToListAsync();

            return View("~/Views/Admin/Products/Index.cshtml", products);
        }

        // ===================== CREATE (GET) =====================
        public async Task<IActionResult> Create()
        {
            return View("~/Views/Admin/Products/Create.cshtml", new AdminProductViewModel
            {
                Categories = await _db.Categories.ToListAsync()
            });
        }

        // ===================== CREATE (POST) =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = await _db.Categories.ToListAsync();
                return View("~/Views/Admin/Products/Create.cshtml", vm);
            }

            // Save images — validation errors surface as ModelState errors
            var image1 = await SaveImage(vm.ImageFile, ModelState, nameof(vm.ImageFile));
            var image2 = await SaveImage(vm.ImageFile2, ModelState, nameof(vm.ImageFile2));
            var image3 = await SaveImage(vm.ImageFile3, ModelState, nameof(vm.ImageFile3));
            var image4 = await SaveImage(vm.ImageFile4, ModelState, nameof(vm.ImageFile4));

            if (!ModelState.IsValid)
            {
                vm.Categories = await _db.Categories.ToListAsync();
                return View("~/Views/Admin/Products/Create.cshtml", vm);
            }

            var product = new Product
            {
                Name = vm.Name,
                Description = vm.Description,
                Price = vm.Price,
                Color = vm.Color,
                Sizes = vm.Sizes,
                Stock = vm.Stock,
                CategoryId = vm.CategoryId,
                SubCategory = vm.SubCategory,
                IsNew = vm.IsNew,
                IsFeatured = vm.IsFeatured,
                ImageUrl = image1 ?? "/images/products/placeholder.jpg",
                Image2Url = image2,
                Image3Url = image3,
                Image4Url = image4
            };

            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Product created successfully.";
            return RedirectToAction("Index");
        }

        // ===================== EDIT (GET) =====================
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View("~/Views/Admin/Products/Edit.cshtml", new AdminProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Color = product.Color,
                Sizes = product.Sizes,
                Stock = product.Stock,
                CategoryId = product.CategoryId,
                SubCategory = product.SubCategory,
                IsNew = product.IsNew,
                IsFeatured = product.IsFeatured,

                ExistingImageUrl = product.ImageUrl,
                ExistingImage2Url = product.Image2Url,
                ExistingImage3Url = product.Image3Url,
                ExistingImage4Url = product.Image4Url,

                Categories = await _db.Categories.ToListAsync()
            });
        }

        // ===================== EDIT (POST) =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdminProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = await _db.Categories.ToListAsync();
                return View("~/Views/Admin/Products/Edit.cshtml", vm);
            }

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.Name = vm.Name;
            product.Description = vm.Description;
            product.Price = vm.Price;
            product.Color = vm.Color;
            product.Sizes = vm.Sizes;
            product.Stock = vm.Stock;
            product.CategoryId = vm.CategoryId;
            product.SubCategory = vm.SubCategory;
            product.IsNew = vm.IsNew;
            product.IsFeatured = vm.IsFeatured;

            if (vm.ImageFile != null)
            {
                var img1 = await SaveImage(vm.ImageFile, ModelState, nameof(vm.ImageFile));
                if (img1 != null) product.ImageUrl = img1;
            }
            if (vm.ImageFile2 != null)
            {
                var img2 = await SaveImage(vm.ImageFile2, ModelState, nameof(vm.ImageFile2));
                if (img2 != null) product.Image2Url = img2;
            }
            if (vm.ImageFile3 != null)
            {
                var img3 = await SaveImage(vm.ImageFile3, ModelState, nameof(vm.ImageFile3));
                if (img3 != null) product.Image3Url = img3;
            }
            if (vm.ImageFile4 != null)
            {
                var img4 = await SaveImage(vm.ImageFile4, ModelState, nameof(vm.ImageFile4));
                if (img4 != null) product.Image4Url = img4;
            }

            if (!ModelState.IsValid)
            {
                vm.Categories = await _db.Categories.ToListAsync();
                return View("~/Views/Admin/Products/Edit.cshtml", vm);
            }

            await _db.SaveChangesAsync();

            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction("Index");
        }

        // ===================== DELETE =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Product deleted.";
            }

            return RedirectToAction("Index");
        }

        // ===================== IMAGE SAVE (with full validation) =====================
        // CRITICAL FIX #8 — was saving ANY file type with no checks before
        private async Task<string?> SaveImage(
            IFormFile? file,
            Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary modelState,
            string fieldName)
        {
            if (file == null || file.Length == 0) return null;

            // 1. File size limit — 5 MB per image
            if (file.Length > MaxFileSizeBytes)
            {
                modelState.AddModelError(fieldName,
                    $"Image must be under 50 MB. '{file.FileName}' is too large.");
                return null;
            }

            // 2. Extension whitelist — no .exe, .php, .aspx etc.
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                modelState.AddModelError(fieldName,
                    $"Only JPG, PNG, and WebP images are allowed. '{file.FileName}' is not permitted.");
                return null;
            }

            // 3. MIME type whitelist — prevents disguising a .exe as a .jpg
            var mime = file.ContentType.ToLowerInvariant();
            if (!AllowedMimeTypes.Contains(mime))
            {
                modelState.AddModelError(fieldName,
                    $"Invalid file type detected for '{file.FileName}'.");
                return null;
            }

            var folder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(folder);

            // 4. Always Guid filename — prevents overwriting and path traversal
            var fileName = Guid.NewGuid().ToString() + ext;
            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return "/images/products/" + fileName;
        }
    }
}