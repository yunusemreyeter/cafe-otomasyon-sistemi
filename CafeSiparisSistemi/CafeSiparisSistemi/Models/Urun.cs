using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeSiparisSistemi.Models
{
    public class Urun
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; } 

        public decimal Fiyat { get; set; }

        public string? ResimUrl { get; set; }  

        public int KategoriId { get; set; }

        [ForeignKey("KategoriId")]
        public virtual Kategori Kategori { get; set; }
    }
}
