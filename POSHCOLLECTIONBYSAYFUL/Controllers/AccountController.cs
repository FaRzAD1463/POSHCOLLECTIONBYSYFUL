using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using POSHCOLLECTIONBYSYFUL.Models;
using POSHCOLLECTIONBYSYFUL.Services;
using POSHCOLLECTIONBYSYFUL.ViewModels;

namespace POSHCOLLECTIONBYSYFUL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly EmailService _emailService;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            EmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        // ── LOGIN GET ──
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // ── LOGIN POST ──
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            // Check email confirmed before attempting sign in
            // Check email confirmed — skip this check for admins
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null
                && !await _userManager.IsEmailConfirmedAsync(user)
                && !await _userManager.IsInRoleAsync(user, "Admin"))
            {
                ModelState.AddModelError(string.Empty,
                    "Please confirm your email before logging in. Check your inbox.");
                return View(model);
            }

            // lockoutOnFailure: true — activates the 5-attempt lockout from Program.cs
            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
                return LocalRedirect(returnUrl ?? "/");

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty,
                    "Account locked due to too many failed attempts. Please try again in 10 minutes.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        // ── REGISTER GET ──
        public IActionResult Register() => View();

        // ── REGISTER POST ──
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Customer");

                // Generate confirmation token and encode it
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                token = System.Web.HttpUtility.UrlEncode(token);

                var confirmationLink = Url.Action(
                    "ConfirmEmail", "Account",
                    new { userId = user.Id, token = token },
                    protocol: Request.Scheme
                );

                // Send confirmation email
                try
                {
                    await _emailService.SendEmailConfirmationAsync(
                        toEmail: user.Email,
                        customerName: model.FirstName,
                        confirmationLink: confirmationLink!
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Confirmation email failed: {ex.Message}");
                }

                // Don't sign in yet — show check your email page
                return RedirectToAction("RegisterConfirmation");
            }

            foreach (var e in result.Errors)
                ModelState.AddModelError(string.Empty, e.Description);
            return View(model);
        }

        // ── REGISTER CONFIRMATION PAGE ──
        public IActionResult RegisterConfirmation() => View();

        // ── CONFIRM EMAIL ──
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Invalid confirmation link.";
                return RedirectToAction("Login");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Login");
            }

            // Decode token in case URL encoding mangled special characters
            token = Uri.UnescapeDataString(token);

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                TempData["Success"] = "Email confirmed! Welcome to Posh Collection By Syful.";
                return RedirectToAction("Index", "Home");
            }

            TempData["Error"] = "Confirmation link is invalid or has expired.";
            return RedirectToAction("Login");
        }

        // ── LOGOUT ──
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}