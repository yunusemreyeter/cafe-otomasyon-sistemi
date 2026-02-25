using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CafeSiparisSistemi.Data;

namespace CafeSiparisSistemi.Controllers
{
    public class MutfakController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MutfakController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var siparisler = await _context.Siparisler
                                           .Include(s => s.SiparisDetaylari)  
                                           .ThenInclude(sd => sd.Urun)       
                                           .OrderByDescending(s => s.Tarih)
                                           .ToListAsync();
            return View(siparisler);
        }
    }
}