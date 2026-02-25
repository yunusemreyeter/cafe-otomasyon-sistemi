using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CafeSiparisSistemi.Data;
using CafeSiparisSistemi.Models;

namespace CafeSiparisSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrunlerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UrunlerController(ApplicationDbContext context)
        {
            _context = context;
        }
         
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Urun>>> GetUrunler()
        {
            return await _context.Urunler
                                 .Include(u => u.Kategori) 
                                 .ToListAsync();
        }
 
        [HttpGet("{id}")]
        public async Task<ActionResult<Urun>> GetUrun(int id)
        {
            var urun = await _context.Urunler.FindAsync(id);

            if (urun == null)
            {
                return NotFound();
            }

            return urun;
        }
 
        [HttpGet("Kategori/{kategoriId}")]
        public async Task<ActionResult<IEnumerable<Urun>>> GetUrunlerByKategori(int kategoriId)
        {
            return await _context.Urunler
                                 .Where(u => u.KategoriId == kategoriId)
                                 .ToListAsync();
        }
 
        [HttpPost]
        public async Task<ActionResult<Urun>> PostUrun(Urun urun)
        {
            _context.Urunler.Add(urun);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUrun), new { id = urun.Id }, urun);
        }
    }
}