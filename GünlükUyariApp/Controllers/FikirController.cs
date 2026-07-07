using GünlükUyariApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace GünlükUyariApp.Controllers
{
    public class FikirController : Controller
        
    {
        private readonly AppDbContext _context;
        public FikirController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var fikr=_context.Fikirler.ToList();
            return View(fikr);
        }
        [HttpGet]
        public IActionResult Ekle() { 
        
        return View();
        }
        [HttpPost]
        public IActionResult Ekle(Fikir f)
        {
            _context.Fikirler.Add(f);

            _context.SaveChanges();

           return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Sil(int id)
        {
            var ogesilinecek=_context.Fikirler.Find(id);
            _context.Fikirler.Remove(ogesilinecek);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Guncelle(int id)
        {
            var fikir = _context.Fikirler.Find(id);


            return View(fikir);
        }
        [HttpPost]
        public IActionResult Guncelle(Fikir f)
        {
            _context.Fikirler.Update(f);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
