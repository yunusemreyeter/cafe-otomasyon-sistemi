using System.ComponentModel.DataAnnotations;

namespace CafeSiparisSistemi.Models
{
    public class Masa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MasaNo { get; set; } // Örn: Masa-1, Bahçe-3

        public bool DoluMu { get; set; } = false;

        // O anki masaya ait aktif siparişlerin listesi olabilir
    }
}
