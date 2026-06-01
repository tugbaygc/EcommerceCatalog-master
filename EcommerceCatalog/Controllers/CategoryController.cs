using ETicaretKatalog.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq; // LINQ sorguları için gerekli

namespace ETicaretKatalog.Controllers
{
    public class CategoryController : Controller
    {
        // Veritabanı bağlamımızı (DbContext) tutacak değişken
        private readonly AppDbContext _context;

        // Constructor (Yapıcı Metot): Dependency Injection (Bağımlılık Enjeksiyonu)
        // Program.cs'de kaydettiğimiz veritabanı ayarlarını buraya otomatik olarak çekiyoruz.
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LİSTELEME (READ)
        public IActionResult Index()
        {
            // LINQ kullanarak veritabanındaki tüm kategorileri bir liste olarak çekiyoruz
            var categories = _context.Categories.ToList();

            // Çektiğimiz bu "categories" listesini, ekranda gösterilmesi için View'a gönderiyoruz
            return View(categories);
        }

        // 2. EKLEME - GET (Form Ekranını Açma)
        // Kullanıcı "Yeni Kategori Ekle" butonuna bastığında sadece boş formu gösterir
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 2. EKLEME - POST (Formu Veritabanına Kaydetme)
        // Kullanıcı formda "Kaydet"e bastığında veriler buraya gelir
        [HttpPost]
        public IActionResult Create(Category category)
        {
            // ModelState.IsValid: Category.cs modelinde yazdığımız [Required], [StringLength] gibi 
            // Veri Doğrulama (Data Annotations) kurallarına uyulmuş mu diye kontrol eder.
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category); // Hafızaya ekle
                _context.SaveChanges(); // Gerçek SQL veritabanına kaydet

                return RedirectToAction("Index"); // İşlem başarılıysa liste sayfasına (Index) geri dön
            }

            // Eğer kurallara uyulmamışsa (örneğin isim boş bırakılmışsa), 
            // girdiği verilerle birlikte aynı sayfayı tekrar aç ve hata mesajlarını göster
            return View(category);
        }

        // --- 3. GÜNCELLEME (UPDATE) ---

        // GÜNCELLEME - GET (Düzenlenecek veriyi forma getirme)
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound(); // Eğer ID gelmemişse "Bulunamadı" hatası ver
            }

            // Veritabanından o ID'ye sahip kategoriyi bul
            var category = _context.Categories.Find(id);

            if (category == null)
            {
                return NotFound(); // Kategori veritabanında yoksa hata ver
            }

            // Bulunan kategoriyi, içindeki verilerle birlikte View'a (Forma) gönder
            return View(category);
        }

        // GÜNCELLEME - POST (Değişiklikleri veritabanına kaydetme)
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Update(category); // Değişiklikleri algıla
                _context.SaveChanges(); // SQL'e yansıt
                return RedirectToAction("Index"); // Listeye geri dön
            }
            return View(category); // Hata varsa aynı sayfada hataları göster
        }


        // --- 4. SİLME (DELETE) ---

        // SİLME - GET (Silmeden önce "Emin misin?" ekranını gösterme)
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var category = _context.Categories.Find(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category); // Silinecek veriyi ekrana gönder
        }

        // SİLME - POST (Gerçekten silme işlemi)
        // Not: Metot adını DeleteConfirmed yaptık çünkü GET metoduyla aynı isimde ve aynı parametrede(int id) olamazlar.
        // ActionName("Delete") diyerek, dışarıdan bu metodun "Delete" olarak bilinmesini sağlıyoruz.
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(category); // Hafızadan sil
            _context.SaveChanges(); // SQL'den sil

            return RedirectToAction("Index"); // Listeye geri dön
        }
    }
}