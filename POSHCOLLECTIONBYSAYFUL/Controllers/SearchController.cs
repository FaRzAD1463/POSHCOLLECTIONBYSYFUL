using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.ViewModels;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SearchController(ApplicationDbContext db) => _db = db;

        [EnableRateLimiting("search")] // LOW FIX #1 — max 30 searches per minute per IP
        public async Task<IActionResult> Index(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return View(new SearchViewModel { Query = q });

            // Length guard — prevents extremely long LIKE queries hammering the DB
            if (q.Length > 100)
                q = q[..100];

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