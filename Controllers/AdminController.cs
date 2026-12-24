using IlaydaTechBlog.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IlaydaTechBlog.Controllers
{
    public class AdminController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher<AdminLoginViewModel> _passwordHasher;

        public AdminController(
            IConfiguration configuration,
            IPasswordHasher<AdminLoginViewModel> passwordHasher)
        {
            _configuration = configuration;
            _passwordHasher = passwordHasher;
        }

        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") == "true")
            {
                return RedirectToAction("Index", "AdminPosts");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (IsValidAdmin(model))
            {
                HttpContext.Session.SetString("IsAdminLoggedIn", "true");
                return RedirectToAction("Index", "AdminPosts");
            }

            ViewBag.ErrorMessage = "Kullanıcı adı veya şifre hatalı.";
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdminLoggedIn");
            return RedirectToAction("Login", "Admin");
        }

        // Bilgiler user-secrets veya ortam değişkenlerinden gelir; tanımlı değilse giriş kapalıdır
        private bool IsValidAdmin(AdminLoginViewModel model)
        {
            var username = _configuration["Admin:Username"];
            var passwordHash = _configuration["Admin:PasswordHash"];

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(passwordHash))
                return false;

            return _passwordHasher.VerifyHashedPassword(model, passwordHash, model.Password)
                    != PasswordVerificationResult.Failed
                && model.Username == username;
        }
    }
}