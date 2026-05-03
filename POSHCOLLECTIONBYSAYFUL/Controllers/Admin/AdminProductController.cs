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

        public async Task<IActionResult> Index()
        {
            var products = await _db.Products.Include(p => p.Category).ToListAsync();
            return View("~/Views/Admin/Products/Index.cshtml", products);  // ← full path
        }

        public async Task<IActionResult> Create()
        {
            return View("~/Views/Admin/Products/Create.cshtml", new AdminProductViewModel  // ← full path
            {
                Categories = await _db.Categories.ToListAsync()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = await _db.Categories.ToListAsync();
                return View("~/Views/Admin/Products/Create.cshtml", vm);  // ← full path
            }

            var imageUrl = await SaveImage(vm.ImageFile);

            await _db.Products.AddAsync(new Product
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
                ImageUrl = imageUrl ?? "/images/products/placeholder.jpg"
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = "Product created successfully.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View("~/Views/Admin/Products/Edit.cshtml", new AdminProductViewModel  // ← full path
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
                Categories = await _db.Categories.ToListAsync()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdminProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = await _db.Categories.ToListAsync();
                return View("~/Views/Admin/Products/Edit.cshtml", vm);  // ← full path
            }

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            if (vm.ImageFile != null)
            {
                var newImage = await SaveImage(vm.ImageFile);
                if (newImage != null) product.ImageUrl = newImage;
            }

            product.Name = vm.Name;
            product.Description = vm.Description;
            product.Price = vm.Price;
            product.Color = vm.Color;
            product.Sizes = vm.Sizes;
            product.Stock = vm.Stock;
            product.CategoryId = vm.CategoryId;
            product.IsNew = vm.IsNew;
            product.IsFeatured = vm.IsFeatured;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction("Index");
        }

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