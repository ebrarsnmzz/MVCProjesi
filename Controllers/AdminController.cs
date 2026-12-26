using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCProjesi.Models;
using MVCProjesi.Raporlar;
using ClosedXML.Excel;
using QuestPDF.Fluent;

namespace MVCProjesi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly UygulamaDbContext _context;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            UygulamaDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        //kullanıcıları listele
        public async Task<IActionResult> Index()
        {
            var kullanicilar = _userManager.Users.ToList();

            ViewBag.KullaniciRolleri = new Dictionary<string, IList<string>>();

            foreach (var kullanici in kullanicilar)
            {
                var roller = await _userManager.GetRolesAsync(kullanici);
                ViewBag.KullaniciRolleri[kullanici.Id] = roller;

            }

            // Araçları da getir
            ViewBag.Araclar = await _context.Araclar
                .Include(x => x.AracTuru)
                .Include(x => x.StatusLookup)
                .Where(x => !x.IsDeleted)
                .ToListAsync();

            return View(kullanicilar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolDegistir(string id, string yeniRol)
        {
            if (yeniRol != "Admin" && yeniRol != "User")
                return BadRequest();

            var kullanici = await _userManager.FindByIdAsync(id);

            if (kullanici == null)
                return NotFound();

            var mevcutRoller = await _userManager.GetRolesAsync(kullanici);

            if (mevcutRoller.Contains("Admin") && yeniRol == "User"
                && User.Identity?.Name == kullanici.UserName)
            {
                TempData["Hata"] = "Kendi Admin yetkinizi kaldıramazsınız.";
                return RedirectToAction("Index");
            }

            if (mevcutRoller.Any())
                await _userManager.RemoveFromRolesAsync(kullanici, mevcutRoller);

            await _userManager.AddToRoleAsync(kullanici, yeniRol);

            TempData["Mesaj"] = "Kullanıcı rolü güncellendi.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnayDurumuDegistir(string id, string durum)
        {
            if (durum != "Onaylandı" && durum != "Reddedildi")
                return BadRequest();

            var kullanici = await _userManager.FindByIdAsync(id);

            if (kullanici == null)
                return NotFound();

            kullanici.OnayDurumu = durum;

            var sonuc = await _userManager.UpdateAsync(kullanici);

            if (!sonuc.Succeeded)
            {
                TempData["Hata"] = string.Join(", ",
                    sonuc.Errors.Select(x => x.Description));

                return RedirectToAction("Index");
            }

            TempData["Mesaj"] = "Kullanıcı onay durumu güncellendi.";

            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AracDurumuDegistir(int id, string durum)
        {
            if (durum != "Onaylandı" && durum != "Reddedildi"
                && durum != "İnceleniyor")
            {
                return BadRequest();
            }

            var arac = await _context.Araclar.FindAsync(id);

            if (arac == null)
            {
                return NotFound();
            }

            var yeniDurum = await _context.StatusLookups
                .FirstOrDefaultAsync(x => x.DurumAdi == durum);

            if (yeniDurum == null)
            {
                TempData["Hata"] = "Araç durumu bulunamadı.";
                return RedirectToAction("Index");
            }

            arac.StatusId = yeniDurum.Id;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Araç durumu güncellendi.";

            return RedirectToAction("Index");
        }

        public IActionResult ExcelIndir()
        {
            var araclar = _context.Araclar
                .Include(x => x.AracTuru)
                .Include(x => x.StatusLookup)
                .ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Araç Listesi");

                worksheet.Cell(1, 1).Value = "Araç ID";
                worksheet.Cell(1, 2).Value = "Marka";
                worksheet.Cell(1, 3).Value = "Model";
                worksheet.Cell(1, 4).Value = "Plaka";
                worksheet.Cell(1, 5).Value = "Araç Türü";
                worksheet.Cell(1, 6).Value = "Araç Durumu";

                var baslik = worksheet.Range("A1:F1");
                baslik.Style.Font.Bold = true;
                baslik.Style.Fill.BackgroundColor = XLColor.LightBlue;

                int satir = 2;

                foreach (var arac in araclar)
                {
                    worksheet.Cell(satir, 1).Value = arac.AracId;
                    worksheet.Cell(satir, 2).Value = arac.Marka;
                    worksheet.Cell(satir, 3).Value = arac.Model;
                    worksheet.Cell(satir, 4).Value = arac.Plaka;
                    worksheet.Cell(satir, 5).Value = arac.AracTuru?.AracTuruAdi ?? "";
                    worksheet.Cell(satir, 6).Value = arac.StatusLookup?.DurumAdi ?? "";

                    satir++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    var dosyaAdi = "AracListesi_" +
                        DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";

                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        dosyaAdi);
                }
            }
        }

        public IActionResult PdfIndir()
        {
            var araclar = _context.Araclar
                .Include(x => x.AracTuru)
                .Include(x => x.StatusLookup)
                .ToList();

            int belgeSayisi = _context.Belgeler.Count();

            var rapor = new AracRaporu(araclar, belgeSayisi);

            var pdfDosyasi = rapor.GeneratePdf();

            string dosyaAdi = "AracRaporu_" +
                DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";

            return File(
                pdfDosyasi,
                "application/pdf",
                dosyaAdi
            );
        }
    }
}