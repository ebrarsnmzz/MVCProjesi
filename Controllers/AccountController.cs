using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MVCProjesi.Models;

namespace MVCProjesi.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // Kayıt sayfası
        public IActionResult Register()
        {
            return View();
        }

        // Kayıt işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string ad, string soyad, string email, string sifre, string sifreTekrar)
        {
            if (sifre != sifreTekrar)
            {
                ViewBag.Hata = "Şifreler eşleşmiyor!";
                return View();
            }

            var kullanici = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Ad = ad,
                Soyad = soyad,
                OnayDurumu = "Beklemede"
            };

            var sonuc = await _userManager.CreateAsync(kullanici, sifre);

            if (sonuc.Succeeded)
            {
                await _userManager.AddToRoleAsync(kullanici, "User");
                return RedirectToAction("Login");
            }

            ViewBag.Hata = string.Join(", ", sonuc.Errors.Select(e => e.Description));
            return View();
        }

        // Giriş sayfası
        public IActionResult Login()
        {
            return View();
        }

        // Giriş işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            var sonuc = await _signInManager.PasswordSignInAsync(
                email, sifre, false, false);

            if (sonuc.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "E-posta veya şifre hatalı!";
            return View();
        }

        // Çıkış işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}