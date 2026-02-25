using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CafeSiparisSistemi.Data;
using CafeSiparisSistemi.Models;

namespace CafeSiparisSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategorilerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public KategorilerController(ApplicationDbContext context)
        {
            _context = context;
        }
         
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Kategori>>> GetKategoriler()
        {
            return await _context.Kategoriler.ToListAsync();
        }
        
        [HttpPost]
        public async Task<ActionResult<Kategori>> PostKategori(Kategori kategori)
        {
            _context.Kategoriler.Add(kategori);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetKategoriler), new { id = kategori.Id }, kategori);
        }
    }
}