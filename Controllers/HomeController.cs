using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProjesi.Models;
using System.Diagnostics;

namespace MVCProjesi.Controllers
{
    public class HomeController : Controller
    {
        private readonly UygulamaDbContext _context;

        public HomeController(UygulamaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                ToplamAracSayisi = _context.Araclar.Count(),

                ToplamAracTuruSayisi = _context.AracTurleri.Count(),

                ToplamBelgeSayisi = _context.Belgeler.Count(),

                SonEklenenAraclar = _context.Araclar
                    .Include(x => x.AracTuru)
                    .Include(x => x.StatusLookup)
                    .OrderByDescending(x => x.AracId)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}