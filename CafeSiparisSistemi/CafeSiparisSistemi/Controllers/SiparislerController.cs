using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore; // ToListAsync için gerekli
using CafeSiparisSistemi.Data;
using CafeSiparisSistemi.Hubs;
using CafeSiparisSistemi.Models;

namespace CafeSiparisSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiparislerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<SiparisHub> _hubContext;

        public SiparislerController(ApplicationDbContext context, IHubContext<SiparisHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }
         
        [HttpPost]
        public async Task<IActionResult> PostSiparis(SiparisDto siparisDto)
        { 
            var yeniSiparis = new Siparis
            {
                MasaId = siparisDto.MasaId,
                Tarih = DateTime.Now,
                OdendiMi = false,
                SiparisDetaylari = new List<SiparisDetay>()
            };
             
            foreach (var urunId in siparisDto.UrunIds)
            {
                var urun = await _context.Urunler.FindAsync(urunId);
                if (urun != null)
                {
                    yeniSiparis.SiparisDetaylari.Add(new SiparisDetay
                    {
                        UrunId = urunId,
                        Adet = 1,
                        Fiyat = urun.Fiyat
                    });
                }
            }

            _context.Siparisler.Add(yeniSiparis);
            await _context.SaveChangesAsync();
             
            var urunAdlari = await _context.SiparisDetaylari
                                           .Where(sd => sd.SiparisId == yeniSiparis.Id)
                                           .Select(sd => sd.Urun.Ad)
                                           .ToListAsync();

            string mesaj = $"{siparisDto.MasaId} Nolu Masa: {string.Join(", ", urunAdlari)}";

            await _hubContext.Clients.All.SendAsync("ReceiveSiparis", mesaj);

            return Ok(new { message = "Sipariş alındı", id = yeniSiparis.Id });
        } 
        [HttpPost("GarsonCagir/{masaId}")]
        public async Task<IActionResult> GarsonCagir(int masaId)
        {
            string mesaj = $"🔔 DİKKAT: {masaId} Nolu Masa Garson Çağırıyor!";
             
            await _hubContext.Clients.All.SendAsync("ReceiveGarson", mesaj);

            return Ok(new { message = "Garson çağrıldı" });
        }
    }
  

    }
 