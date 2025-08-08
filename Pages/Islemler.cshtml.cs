using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MasrafTakipSistemi.Data;
using MasrafTakipSistemi.Models;

namespace MasrafTakipSistemi.Pages
{
    public class IslemlerModel : PageModel
    {
        private readonly MasrafTakipContext _context;

        public IslemlerModel(MasrafTakipContext context)
        {
            _context = context;
        }

        public List<IslemOzeti> Islemler { get; set; } = new List<IslemOzeti>();
        public decimal ToplamGelir { get; set; }
        public decimal ToplamGider { get; set; }
        public decimal NetDurum { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? BaslangicTarihi { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? BitisTarihi { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Tur { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            // Kullanıcı girişi kontrolü
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue)
            {
                return RedirectToPage("/Giris");
            }

            // Filtreleri uygula
            var gelirQuery = _context.Gelirler.Where(g => g.KullaniciId == kullaniciId.Value);
            var giderQuery = _context.Giderler.Where(g => g.KullaniciId == kullaniciId.Value);

            if (BaslangicTarihi.HasValue)
            {
                gelirQuery = gelirQuery.Where(g => g.Tarih >= BaslangicTarihi.Value);
                giderQuery = giderQuery.Where(g => g.Tarih >= BaslangicTarihi.Value);
            }

            if (BitisTarihi.HasValue)
            {
                gelirQuery = gelirQuery.Where(g => g.Tarih <= BitisTarihi.Value);
                giderQuery = giderQuery.Where(g => g.Tarih <= BitisTarihi.Value);
            }

            // Gelirleri al
            var gelirler = new List<IslemOzeti>();
            if (string.IsNullOrEmpty(Tur) || Tur == "Gelir")
            {
                gelirler = await gelirQuery
                    .OrderByDescending(g => g.Tarih)
                    .Select(g => new IslemOzeti
                    {
                        Id = g.Id,
                        Tarih = g.Tarih,
                        Aciklama = g.Aciklama,
                        Tutar = g.Tutar,
                        Tur = "Gelir"
                    })
                    .ToListAsync();
            }

            // Giderleri al
            var giderler = new List<IslemOzeti>();
            if (string.IsNullOrEmpty(Tur) || Tur == "Gider")
            {
                giderler = await giderQuery
                    .OrderByDescending(g => g.Tarih)
                    .Select(g => new IslemOzeti
                    {
                        Id = g.Id,
                        Tarih = g.Tarih,
                        Aciklama = g.Aciklama,
                        Tutar = g.Tutar,
                        Tur = "Gider"
                    })
                    .ToListAsync();
            }

            // İşlemleri birleştir ve sırala
            Islemler = gelirler.Concat(giderler)
                .OrderByDescending(i => i.Tarih)
                .ToList();

            // Toplamları hesapla
            ToplamGelir = gelirler.Sum(g => g.Tutar);
            ToplamGider = giderler.Sum(g => g.Tutar);
            NetDurum = ToplamGelir - ToplamGider;

            return Page();
        }
    }
}
