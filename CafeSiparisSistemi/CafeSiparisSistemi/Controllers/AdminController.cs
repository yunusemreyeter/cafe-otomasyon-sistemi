using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CafeSiparisSistemi.Data;
using CafeSiparisSistemi.Models;
using Microsoft.AspNetCore.Mvc.Rendering;  

namespace CafeSiparisSistemi.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
         
        public async Task<IActionResult> Index()
        {
            var urunler = await _context.Urunler.Include(u => u.Kategori).ToListAsync();
            return View(urunler);
        }
         
        public IActionResult UrunEkle()
        { 
            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "Id", "Ad");
            return View();
        }
         
        [HttpPost]
        public async Task<IActionResult> UrunEkle(Urun urun)
        {
            _context.Urunler.Add(urun);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index)); // Listeye geri dön
        }
 
        public async Task<IActionResult> UrunSil(int id)
        {
            var urun = await _context.Urunler.FindAsync(id);
            if (urun != null)
            {
                _context.Urunler.Remove(urun);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
      
        public async Task<IActionResult> Masalar()
        {
            var masalar = await _context.Masalar.OrderBy(m => m.Id).ToListAsync();
            return View(masalar);
        }
         
        [HttpPost]
        public async Task<IActionResult> MasaEkle(string masaNo)
        {
            if (!string.IsNullOrEmpty(masaNo))
            {
                var yeniMasa = new Masa
                {
                    MasaNo = masaNo,
                    DoluMu = false
                };
                _context.Masalar.Add(yeniMasa);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Masalar));
        }

      
        public async Task<IActionResult> MasaSil(int id)
        {
            var masa = await _context.Masalar.FindAsync(id);
            if (masa != null)
            {
                _context.Masalar.Remove(masa);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Masalar));
        }
    }
}