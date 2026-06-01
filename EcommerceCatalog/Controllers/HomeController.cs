using EcommerceCatalog.Models; // Kendi model namespace'in
using ETicaretKatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Include komutu için bunu ekledik
using System.Diagnostics;

namespace EcommerceCatalog.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context; // Veritabanı köprümüzü ekledik

        // Constructor: Proje başlarken hem Logger'ı hem de Veritabanını (DbContext) ileri alıyoruz
        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            // VIEWDATA KULLANIMI: View'a başlık veya ufak notlar göndermek için
            ViewData["Title"] = "Ana Sayfa";
            ViewData["KampanyaMesaji"] = "Bahar Fırsatları Başladı! Tüm ürünlerde %20 indirim.";

            // Sadece aktif olan ve stokta bulunan ilk 8 ürünü vitrin için ekiyoruz
            var vitrinUrunleri = _context.Products
                                         .Include(p => p.Brand)
                                         .Where(p => p.IsActive && p.StockQuantity > 0)
                                         .Take(8)
                                         .ToList();

            return View(vitrinUrunleri); // Verileri View'a gönderdik
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}