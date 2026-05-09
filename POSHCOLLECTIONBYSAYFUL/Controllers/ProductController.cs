using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.ViewModels;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ProductController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(
            string? category,
            string? subcategory,
            string sort = "newest")
        {
            var query = _db.Products.Include(p => p.Category).AsQueryable();

            // Filter by category
            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category.Slug == category);

            // Filter by subcategory
            if (!string.IsNullOrEmpty(subcategory))
                query = query.Where(p => p.SubCategory != null &&
                    p.SubCategory.ToLower() == subcategory.ToLower());

            // Sort
            query = sort switch
            {
                "price-asc" => query.OrderBy(p => p.Price),
                "price-desc" => query.OrderByDescending(p => p.Price),
                _ => query.OrderByDescending(p => p.Id)
            };

            var vm = new ProductListViewModel
            {
                Products = await query.ToListAsync(),
                Categories = await _db.Categories.ToListAsync(),
                CurrentCategory = category,
                CurrentSubCategory = subcategory,
                SortBy = sort,
                TotalCount = await query.CountAsync()
            };

            return View(vm);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var product = await _db.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();
            return View(product);
        }
    }
}