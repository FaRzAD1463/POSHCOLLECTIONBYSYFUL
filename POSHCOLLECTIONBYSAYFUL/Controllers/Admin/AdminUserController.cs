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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAdminUserViewModel form)
        {
            if (!ModelState.IsValid)
            {
                // Reload user list and return with errors
                var users = await _userManager.Users.ToListAsync();
                var vm = new AdminUserListViewModel { CreateForm = form };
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

            // Check if email already exists
            var existing = await _userManager.FindByEmailAsync(form.Email);
            if (existing != null)
            {
                TempData["Error"] = $"{form.Email} already exists.";
                return RedirectToAction("Index");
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
            }
            else
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
            }

            return RedirectToAction("Index");
        }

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