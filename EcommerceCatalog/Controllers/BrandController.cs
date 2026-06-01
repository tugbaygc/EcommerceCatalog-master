using ETicaretKatalog.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ETicaretKatalog.Controllers
{
    public class BrandController : Controller
    {
        private readonly AppDbContext _context;

        public BrandController(AppDbContext context)
        {
            _context = context;
        }

        // LİSTELEME
        public IActionResult Index()
        {
            var brands = _context.Brands.ToList();
            return View(brands);
        }

        // EKLEME - GET
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // EKLEME - POST
        [HttpPost]
        public IActionResult Create(Brand brand)
        {
            if (ModelState.IsValid)
            {
                _context.Brands.Add(brand);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(brand);
        }

        // GÜNCELLEME - GET
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0) return NotFound();
            var brand = _context.Brands.Find(id);
            if (brand == null) return NotFound();
            return View(brand);
        }

        // GÜNCELLEME - POST
        [HttpPost]
        public IActionResult Edit(Brand brand)
        {
            if (ModelState.IsValid)
            {
                _context.Brands.Update(brand);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(brand);
        }

        // SİLME - GET
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();
            var brand = _context.Brands.Find(id);
            if (brand == null) return NotFound();
            return View(brand);
        }

        // SİLME - POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var brand = _context.Brands.Find(id);
            if (brand == null) return NotFound();
            _context.Brands.Remove(brand);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}