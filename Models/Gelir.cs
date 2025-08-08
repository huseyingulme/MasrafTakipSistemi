using System.ComponentModel.DataAnnotations;

namespace MasrafTakipSistemi.Models
{
    public class Gelir
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Tutar alanı zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalıdır")]
        [Display(Name = "Tutar")]
        public decimal Tutar { get; set; }
        
        [Required(ErrorMessage = "Açıklama alanı zorunludur")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla {1} karakter olabilir")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Tarih alanı zorunludur")]
        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        public DateTime Tarih { get; set; } = DateTime.Today;
        
        [StringLength(100, ErrorMessage = "Kategori en fazla {1} karakter olabilir")]
        [Display(Name = "Kategori")]
        public string Kategori { get; set; } = string.Empty;
        
        public int KullaniciId { get; set; }
        public virtual Kullanici Kullanici { get; set; } = null!;
        
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}
