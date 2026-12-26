using Microsoft.AspNetCore.Mvc;
using MVCProjesi.Models;
using Microsoft.EntityFrameworkCore;

namespace MVCProjesi.Controllers
{
    public class AracController : Controller
    {
        private readonly UygulamaDbContext _context;

        public AracController(UygulamaDbContext context)
        {
            _context = context;
        }

        // Araçları listeleme, arama, filtreleme ve sayfalama
        public IActionResult Index(string? arama, int? aracTuruId, int? statusId, string? siralama, int sayfa = 1)
        {
            var sorgu = _context.Araclar
                .Include(x => x.AracTuru)
                .Include(x => x.StatusLookup)
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            // Marka, model veya plakaya göre arama
            if (!string.IsNullOrWhiteSpace(arama))
            {
                sorgu = sorgu.Where(x =>
                    x.Marka.Contains(arama) ||
                    x.Model.Contains(arama) ||
                    x.Plaka.Contains(arama));
            }

            // Araç türüne göre filtreleme
            if (aracTuruId.HasValue)
            {
                sorgu = sorgu.Where(x => x.AracTuruId == aracTuruId.Value);
            }

            // Duruma göre filtreleme
            if (statusId.HasValue)
            {
                sorgu = sorgu.Where(x => x.StatusId == statusId.Value);
            }

            ViewBag.AracTurleri = _context.AracTurleri.ToList();
            ViewBag.Statuslar = _context.StatusLookups.ToList();

            ViewBag.Arama = arama;
            ViewBag.SeciliAracTuru = aracTuruId;
            ViewBag.SeciliStatus = statusId;
            ViewBag.Siralama = siralama;

            // Sıralama
            switch (siralama)
            {
                case "marka":
                    sorgu = sorgu.OrderBy(x => x.Marka);
                    break;

                case "plaka":
                    sorgu = sorgu.OrderBy(x => x.Plaka);
                    break;

                case "yeni":
                    sorgu = sorgu.OrderByDescending(x => x.AracId);
                    break;

                default:
                    sorgu = sorgu.OrderBy(x => x.AracId);
                    break;
            }

            // Toplam filtrelenmiş araç sayısı
            int toplamKayit = sorgu.Count();

            // Bir sayfada gösterilecek araç sayısı
            int sayfaBoyutu = 5;

            // Toplam sayfa sayısı
            int toplamSayfa = (int)Math.Ceiling((double)toplamKayit / sayfaBoyutu);

            // Sayfa numarasının geçerli aralıkta olmasını sağla
            if (toplamSayfa > 0)
            {
                sayfa = Math.Clamp(sayfa, 1, toplamSayfa);
            }
            else
            {
                sayfa = 1;
            }

            // Sayfalama bilgileri
            ViewBag.Sayfa = sayfa;
            ViewBag.ToplamSayfa = toplamSayfa;
            ViewBag.SonucSayisi = toplamKayit;

            // Sadece ilgili sayfanın araçlarını getir
            var araclar = sorgu
                .Skip((sayfa - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToList();

            return View(araclar);
        }

        // Araç ekleme sayfası
        [HttpGet]
        public IActionResult Ekle()
        {
            ViewBag.AracTurleri = _context.AracTurleri.ToList();
            ViewBag.Statuslar = _context.StatusLookups.ToList();

            return View();
        }

        // Araç ekleme işlemi
        [HttpPost]
        public IActionResult Ekle(Arac arac)
        {
            _context.Araclar.Add(arac);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Aracı geçici olarak silme
        public IActionResult Sil(int id)
        {
            var arac = _context.Araclar.Find(id);

            if (arac != null)
            {
                arac.IsDeleted = true;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Çöp kutusundaki araçları listeleme
        public IActionResult CopKutusu()
        {
            var silinenAraclar = _context.Araclar
                .Include(x => x.AracTuru)
                .Include(x => x.StatusLookup)
                .Where(x => x.IsDeleted)
                .ToList();

            return View(silinenAraclar);
        }

        [HttpPost]
        public IActionResult GeriYukle(int id)
        {
            var arac = _context.Araclar.Find(id);

            if (arac != null)
            {
                arac.IsDeleted = false;
                _context.SaveChanges();
            }

            return RedirectToAction("CopKutusu");
        }

        // Araç güncelleme sayfası
        [HttpGet]
        public IActionResult Guncelle(int id)
        {
            var arac = _context.Araclar.Find(id);

            if (arac == null)
            {
                return NotFound();
            }

            ViewBag.AracTurleri = _context.AracTurleri.ToList();
            ViewBag.Statuslar = _context.StatusLookups.ToList();

            return View(arac);
        }

        // Araç güncelleme işlemi
        [HttpPost]
        public IActionResult Guncelle(Arac arac)
        {
            var mevcutArac = _context.Araclar.Find(arac.AracId);

            if (mevcutArac == null)
            {
                return NotFound();
            }

            mevcutArac.Marka = arac.Marka;
            mevcutArac.Model = arac.Model;
            mevcutArac.Plaka = arac.Plaka;
            mevcutArac.AracTuruId = arac.AracTuruId;
            mevcutArac.StatusId = arac.StatusId;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}