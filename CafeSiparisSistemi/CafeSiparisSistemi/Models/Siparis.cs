using System.ComponentModel.DataAnnotations;

namespace CafeSiparisSistemi.Models
{
    public class Siparis
    {
        [Key]
        public int Id { get; set; }

        public int MasaId { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        public bool OdendiMi { get; set; } = false;

      
        public virtual ICollection<SiparisDetay> SiparisDetaylari { get; set; }
    }
}
