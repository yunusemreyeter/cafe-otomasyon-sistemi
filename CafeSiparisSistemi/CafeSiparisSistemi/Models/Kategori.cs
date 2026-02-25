using System.ComponentModel.DataAnnotations;

namespace CafeSiparisSistemi.Models
{
    public class Kategori
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }  
        
        public virtual ICollection<Urun> Urunler { get; set; }
    }
}
