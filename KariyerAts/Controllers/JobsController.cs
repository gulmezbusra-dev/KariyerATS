using Microsoft.AspNetCore.Mvc;
using System.Linq;
using KariyerAts.Models;
using Fluent.Infrastructure.FluentModel;

namespace KariyerAts.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. LİSTELE (Kayıtlı ilanları ekrana getirir)
        public IActionResult Index()
        {
            var ilanlar = _context.Jobs.ToList();
            return View(ilanlar);
        }

        // 2. EKLE (Yeni ilan ekleme sayfasını açar ve kaydeder)
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Job job)
        {
            _context.Jobs.Add(job);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // 3. SİL (Seçilen ilanı veritabanından siler)
        public IActionResult Delete(int id)
        {
            var job = _context.Jobs.Find(id);
            if (job != null)
            {
                _context.Jobs.Remove(job);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // 4. GÜNCELLE (İlan bilgilerini değiştirir)
        public IActionResult Edit(int id)
        {
            var job = _context.Jobs.Find(id);
            return View(job);
        }

        [HttpPost]
        public IActionResult Edit(Job job)
        {
            _context.Jobs.Update(job);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
