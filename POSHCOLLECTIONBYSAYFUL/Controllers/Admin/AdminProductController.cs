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

            // Save images
            var image1 = await SaveImage(vm.ImageFile);
            var image2 = await SaveImage(vm.ImageFile2);
            var image3 = await SaveImage(vm.ImageFile3);
            var image4 = await SaveImage(vm.ImageFile4);

            var product = new Product
            {
                Name = vm.Name,
                Description = vm.Description,
                Price = vm.Price,
                Color = vm.Color,
                Sizes = vm.Sizes,
                Stock = vm.Stock,
                CategoryId = vm.CategoryId,
                IsNew = vm.IsNew,
                IsFeatured = vm.IsFeatured,

                // Main image (fallback)
                ImageUrl = image1 ?? "/images/products/placeholder.jpg",

                // Extra images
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

            // Update basic fields
            product.Name = vm.Name;
            product.Description = vm.Description;
            product.Price = vm.Price;
            product.Color = vm.Color;
            product.Sizes = vm.Sizes;
            product.Stock = vm.Stock;
            product.CategoryId = vm.CategoryId;
            product.IsNew = vm.IsNew;
            product.IsFeatured = vm.IsFeatured;

            // Update images only if new ones uploaded
            if (vm.ImageFile != null)
            {
                var img1 = await SaveImage(vm.ImageFile);
                if (img1 != null) product.ImageUrl = img1;
            }

            if (vm.ImageFile2 != null)
            {
                var img2 = await SaveImage(vm.ImageFile2);
                if (img2 != null) product.Image2Url = img2;
            }

            if (vm.ImageFile3 != null)
            {
                var img3 = await SaveImage(vm.ImageFile3);
                if (img3 != null) product.Image3Url = img3;
            }

            if (vm.ImageFile4 != null)
            {
                var img4 = await SaveImage(vm.ImageFile4);
                if (img4 != null) product.Image4Url = img4;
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

        // ===================== IMAGE SAVE =====================
        private async Task<string?> SaveImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var folder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return "/images/products/" + fileName;
        }
    }
}