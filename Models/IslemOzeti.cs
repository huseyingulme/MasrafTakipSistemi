namespace MasrafTakipSistemi.Models
{
    public class IslemOzeti
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; } = string.Empty;
        public decimal Tutar { get; set; }
        public string Tur { get; set; } = string.Empty;
    }
}
