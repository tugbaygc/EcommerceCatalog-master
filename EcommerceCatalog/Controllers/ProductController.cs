using ETicaretKatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // SelectList (Açılır liste) için gerekli
using Microsoft.EntityFrameworkCore; // Include metodu için gerekli
using System.Linq;

namespace ETicaretKatalog.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LİSTELEME
        public IActionResult Index()
        {
            // INCLUDE KULLANIMI: Sadece ürünleri değil, o ürünün bağlı olduğu Kategori ve Marka tablosunu da SQL'den çek (SQL'deki JOIN işlemi)
            var products = _context.Products
                                   .Include(p => p.Category)
                                   .Include(p => p.Brand)
                                   .ToList();
            return View(products);
        }

        // 2. EKLEME - GET (Formu Açma)
        [HttpGet]
        public IActionResult Create()
        {
            // VIEWBAG KULLANIMI: Veritabanındaki kategori ve markaları çekip, formdaki açılır listelere (Select) doldurmak için View'a taşıyoruz.
            // SelectList(liste, "ArkaPlandaTutulacakDeger", "EkrandaGozukecekYazi")
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name");
            ViewBag.Brands = new SelectList(_context.Brands.ToList(), "Id", "Name");

            return View();
        }

        // 2. EKLEME - POST (Formu Kaydetme)
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction("Index");  //Form kaydedikten sonra Index methoduna geç
            }

            // Eğer formda hata varsa, sayfa yenilendiğinde açılır listelerin içi boşalmasın diye listeleri tekrar dolduruyoruz.
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name", product.CategoryId);
            ViewBag.Brands = new SelectList(_context.Brands.ToList(), "Id", "Name", product.BrandId);

            return View(product);
        }

        // --- 3. SİLME (DELETE) İŞLEMİ ---

        // SİLME - GET (Silmeden önce "Emin misin?" ekranını gösterme)
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();

            // Silerken ekranda ürünün kategorisini ve markasını da görelim diye Include yapıyoruz
            var product = _context.Products
                                  .Include(p => p.Category)
                                  .Include(p => p.Brand)
                                  .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // SİLME - POST (Gerçekten veritabanından silme işlemi)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("Index"); // Sildikten sonra listeye dön (Index methoduna)
        }

        // GÜNCELLEME SAYFASINI AÇMA (GET)
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            // Seçili kategori ve markayı da formdaki açılır listelere gönderiyoruz
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            ViewBag.Brands = new SelectList(_context.Brands, "Id", "Name", product.BrandId);

             return View(product);
        }

        // GÜNCELLEME İŞLEMİNİ KAYDETME (POST)
        [HttpPost]
        public IActionResult Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();

            // İlişkisel tabloların doğrulamaya takılmasını engellemek için:
            ModelState.Remove("Category");
            ModelState.Remove("Brand");

            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // Eğer hata varsa listeleri tekrar doldur ve aynı sayfaya dön
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            ViewBag.Brands = new SelectList(_context.Brands, "Id", "Name", product.BrandId);
            return View(product);
        }
    }
}