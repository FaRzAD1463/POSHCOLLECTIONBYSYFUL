using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Models;
using POSHCOLLECTIONBYSYFUL.ViewModels.Admin;

namespace POSHCOLLECTIONBYSYFUL.Controllers.Admin
{
    public class AdminUserController : AdminBaseController
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminUserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: /Admin/AdminUser
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var vm = new AdminUserListViewModel();

            foreach (var u in users)
            {
                vm.Users.Add(new AdminUserViewModel
                {
                    Id = u.Id,
                    Email = u.Email ?? string.Empty,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Designation = u.Designation,
                    PhoneNumber = u.PhoneNumber ?? string.Empty,
                    IsAdmin = await _userManager.IsInRoleAsync(u, "Admin")
                });
            }

            return View("~/Views/Admin/Users/Index.cshtml", vm);
        }

        // GET: /Admin/AdminUser/Create
        public IActionResult Create()
        {
            return View("~/Views/Admin/Users/Create.cshtml",
                new CreateAdminUserViewModel());
        }

        // POST: /Admin/AdminUser/CreatePost
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(CreateAdminUserViewModel form)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Admin/Users/Create.cshtml", form);

            var existing = await _userManager.FindByEmailAsync(form.Email);
            if (existing != null)
            {
                ModelState.AddModelError("Email", $"{form.Email} already exists.");
                return View("~/Views/Admin/Users/Create.cshtml", form);
            }

            var newUser = new ApplicationUser
            {
                UserName = form.Email,
                Email = form.Email,
                FirstName = form.FirstName,
                LastName = form.LastName,
                Designation = form.Designation,
                PhoneNumber = form.PhoneNumber,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(newUser, form.Password);

            if (result.Succeeded)
            {
                var role = form.IsAdmin ? "Admin" : "Customer";
                await _userManager.AddToRoleAsync(newUser, role);
                TempData["Success"] = $"{form.Email} added as {role} successfully.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View("~/Views/Admin/Users/Create.cshtml", form);
        }

        // POST: /Admin/AdminUser/ToggleAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAdmin(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var currentUserId = _userManager.GetUserId(User);
            if (userId == currentUserId)
            {
                TempData["Error"] = "You cannot change your own role.";
                return RedirectToAction("Index");
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _userManager.RemoveFromRoleAsync(user, "Admin");
                await _userManager.AddToRoleAsync(user, "Customer");
                TempData["Success"] = $"{user.Email} is now a Customer.";
            }
            else
            {
                await _userManager.RemoveFromRoleAsync(user, "Customer");
                await _userManager.AddToRoleAsync(user, "Admin");
                TempData["Success"] = $"{user.Email} is now an Admin.";
            }

            return RedirectToAction("Index");
        }

        // POST: /Admin/AdminUser/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var currentUserId = _userManager.GetUserId(User);
            if (userId == currentUserId)
            {
                TempData["Error"] = "You cannot delete your own account.";
                return RedirectToAction("Index");
            }

            await _userManager.DeleteAsync(user);
            TempData["Success"] = "User deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}