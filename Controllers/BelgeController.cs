using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCProjesi.Models;

namespace MVCProjesi.Controllers
{
    [Authorize]
    public class BelgeController : Controller
    {
        private readonly UygulamaDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BelgeController(
            UygulamaDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var kullanici = await _userManager.GetUserAsync(User);

            if (kullanici.OnayDurumu != "Onaylandı")
            {
                TempData["Hata"] = "Belge yüklemek için hesabınızın onaylanması gerekiyor.";
                return RedirectToAction("Index", "Home");
            }

            var belgeler = await _context.Belgeler
                .Where(x => x.KullaniciId == kullanici.Id)
                .ToListAsync();

            return View(belgeler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Yukle(IFormFile dosya)
        {
            var kullanici = await _userManager.GetUserAsync(User);

            if (kullanici == null || kullanici.OnayDurumu != "Onaylandı")
                return Forbid();

            if (dosya == null || dosya.Length == 0)
            {
                TempData["Hata"] = "Lütfen bir dosya seçin.";
                return RedirectToAction("Index");
            }

            if (dosya.Length > 5 * 1024 * 1024)
            {
                TempData["Hata"] = "Dosya boyutu 5 MB'dan büyük olamaz.";
                return RedirectToAction("Index");
            }

            var izinVerilenUzantilar = new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".png" };
            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();

            if (!izinVerilenUzantilar.Contains(uzanti))
            {
                TempData["Hata"] = "Bu dosya türüne izin verilmiyor.";
                return RedirectToAction("Index");
            }

            var klasor = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "Uploads",
                "Documents");

            Directory.CreateDirectory(klasor);

            var yeniDosyaAdi = Guid.NewGuid().ToString() + uzanti;
            var tamYol = Path.Combine(klasor, yeniDosyaAdi);

            using (var stream = new FileStream(tamYol, FileMode.Create))
            {
                await dosya.CopyToAsync(stream);
            }

            var belge = new Belge
            {
                DosyaAdi = Path.GetFileName(dosya.FileName),
                DosyaYolu = "/Uploads/Documents/" + yeniDosyaAdi,
                YuklemeTarihi = DateTime.Now,
                KullaniciId = kullanici.Id
            };

            _context.Belgeler.Add(belge);
            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Belge başarıyla yüklendi.";

            return RedirectToAction("Index");
        }
    }
}