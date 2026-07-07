using GünlükUyariApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace GünlükUyariApp.Controllers
{
    public class DersController : Controller
    {
        private readonly AppDbContext _context;
        public DersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var ders=_context.Dersler.ToList();
            return View(ders);
        }
        [HttpGet]
        public IActionResult Ekle() { 
         
            return View();
        
        }
        [HttpPost]
        public IActionResult Ekle(Ders d)
        {
            _context.Dersler.Add(d);
            _context.SaveChanges();

            return RedirectToAction("Index");

        }
        [HttpGet]
        public IActionResult Guncelle(int id)
        {
            var ders=_context.Dersler.Find(id);
            return View(ders);

        }
        [HttpPost]
        public IActionResult Guncelle(Ders d)
        {
            _context.Dersler.Update(d);
            _context.SaveChanges();

            return RedirectToAction("Index");

        }
        [HttpGet]
        public IActionResult Sil(int id)
        {
            var ders = _context.Dersler.Find(id);
            _context.Dersler.Remove(ders);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
    }
}
