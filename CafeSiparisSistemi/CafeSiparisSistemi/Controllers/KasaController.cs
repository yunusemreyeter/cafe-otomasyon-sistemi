using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CafeSiparisSistemi.Data;
using CafeSiparisSistemi.Models;

namespace CafeSiparisSistemi.Controllers
{
    public class KasaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KasaController(ApplicationDbContext context)
        {
            _context = context;
        }

    
        public async Task<IActionResult> Index()
        {
            var masalar = await _context.Masalar.ToListAsync();
            var kasaListesi = new List<KasaMasaViewModel>();

            foreach (var masa in masalar)
            { 
                decimal tutar = 0;
                 
                var aktifSiparisler = await _context.Siparisler
                    .Include(s => s.SiparisDetaylari)
                    .Where(s => s.MasaId == masa.Id && !s.OdendiMi)
                    .ToListAsync();
                 
                foreach (var siparis in aktifSiparisler)
                {
                    tutar += siparis.SiparisDetaylari.Sum(sd => sd.Fiyat * sd.Adet);
                }

                kasaListesi.Add(new KasaMasaViewModel
                {
                    MasaId = masa.Id,
                    MasaNo = masa.MasaNo,
                    DoluMu = tutar > 0,  
                    ToplamTutar = tutar
                });
            }

            return View(kasaListesi);
        }
         
        [HttpPost]
        public async Task<IActionResult> OdemeAl(int masaId)
        { 
            var siparisler = await _context.Siparisler
                .Where(s => s.MasaId == masaId && !s.OdendiMi)
                .ToListAsync();
             
            foreach (var siparis in siparisler)
            {
                siparis.OdendiMi = true;
            }
             
            var masa = await _context.Masalar.FindAsync(masaId);
            if (masa != null)
            {
                masa.DoluMu = false;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}