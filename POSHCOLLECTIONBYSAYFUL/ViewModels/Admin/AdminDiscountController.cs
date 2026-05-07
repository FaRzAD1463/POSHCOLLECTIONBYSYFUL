using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Data;
using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.Controllers.Admin
{
    public class AdminDiscountController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        public AdminDiscountController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var codes = await _db.DiscountCodes
                .OrderByDescending(d => d.Id)
                .ToListAsync();
            return View("~/Views/Admin/Discounts/Index.cshtml", codes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DiscountCode model)
        {
            model.Code = model.Code.ToUpper().Trim();
            await _db.DiscountCodes.AddAsync(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Code {model.Code} created.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id)
        {
            var code = await _db.DiscountCodes.FindAsync(id);
            if (code != null)
            {
                code.IsActive = !code.IsActive;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Code {code.Code} {(code.IsActive ? "activated" : "deactivated")}.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var code = await _db.DiscountCodes.FindAsync(id);
            if (code != null)
            {
                _db.DiscountCodes.Remove(code);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Code deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}