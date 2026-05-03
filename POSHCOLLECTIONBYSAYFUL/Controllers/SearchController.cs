using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.ViewModels;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SearchController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return View(new SearchViewModel { Query = q });

            var results = await _db.Products
                .Include(p => p.Category)
                .Where(p => p.Name.Contains(q) ||
                            p.Description.Contains(q) ||
                            p.Category.Name.Contains(q))
                .ToListAsync();

            return View(new SearchViewModel
            {
                Query = q,
                Results = results,
                TotalCount = results.Count
            });
        }
    }
}