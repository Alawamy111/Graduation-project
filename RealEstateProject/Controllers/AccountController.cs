using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RealEstateProject.Models;
using System.Threading.Tasks;

namespace RealEstateProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ✅ صفحة تسجيل الدخول
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View("~/Views/Account/Login.cshtml");
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "⚠️ الرجاء إدخال البريد الإلكتروني وكلمة المرور.";
                return View("~/Views/Account/Login.cshtml");
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                ViewBag.Error = "⚠️ لا يوجد مستخدم بهذا البريد الإلكتروني.";
                return View("~/Views/Account/Login.cshtml");
            }

            var result = await _signInManager.PasswordSignInAsync(user, password, false, false);
            if (result.Succeeded)
            {
                // ✅ التوجيه حسب الدور
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return RedirectToAction("Dashboard", "Admin");

                if (await _userManager.IsInRoleAsync(user, "User"))
                    return RedirectToAction("Home", "User");

                return RedirectToAction("Login");
            }

            ViewBag.Error = "❌ البريد الإلكتروني أو كلمة المرور غير صحيحة.";
            return View("~/Views/Account/Login.cshtml");
        }

        // ✅ صفحة التسجيل
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View("~/Views/Account/Register.cshtml");
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "⚠️ الرجاء تعبئة جميع الحقول.";
                return View("~/Views/Account/Register.cshtml");
            }

            var user = new ApplicationUser { UserName = email, Email = email };
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User"); // المستخدم العادي
                await _signInManager.SignInAsync(user, false);
                return RedirectToAction("Home", "User"); // ✅ التوجيه الصحيح بعد التسجيل
            }

            ViewBag.Error = "⚠️ حدث خطأ أثناء إنشاء الحساب. حاول مرة أخرى.";
            return View("~/Views/Account/Register.cshtml");
        }

        // ✅ تسجيل الخروج
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
    }
}