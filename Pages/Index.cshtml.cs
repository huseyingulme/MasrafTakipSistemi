using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MasrafTakipSistemi.Data;
using MasrafTakipSistemi.Models;

namespace MasrafTakipSistemi.Pages
{
    public class IndexModel : PageModel
    {
        private readonly MasrafTakipContext _context;

        public IndexModel(MasrafTakipContext context)
        {
            _context = context;
        }

        public string KullaniciAdi { get; set; } = string.Empty;
        public decimal ToplamGelir { get; set; }
        public decimal ToplamGider { get; set; }
        public decimal NetDurum { get; set; }
        public int BuAyIslemSayisi { get; set; }
        public List<IslemOzeti> SonIslemler { get; set; } = new List<IslemOzeti>();

        public async Task<IActionResult> OnGetAsync()
        {
            // Kullanıcı girişi kontrolü
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue)
            {
                return RedirectToPage("/Giris");
            }

            var kullanici = await _context.Kullanicilar.FindAsync(kullaniciId.Value);
            if (kullanici == null)
            {
                HttpContext.Session.Clear();
                return RedirectToPage("/Giris");
            }

            KullaniciAdi = $"{kullanici.Ad} {kullanici.Soyad}";

            // Toplam gelir ve gider hesapla
            ToplamGelir = await _context.Gelirler
                .Where(g => g.KullaniciId == kullaniciId.Value)
                .SumAsync(g => g.Tutar);

            ToplamGider = await _context.Giderler
                .Where(g => g.KullaniciId == kullaniciId.Value)
                .SumAsync(g => g.Tutar);

            NetDurum = ToplamGelir - ToplamGider;

            // Bu ay işlem sayısı
            var buAyBaslangic = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var buAyBitis = buAyBaslangic.AddMonths(1).AddDays(-1);

            BuAyIslemSayisi = await _context.Gelirler
                .Where(g => g.KullaniciId == kullaniciId.Value && g.Tarih >= buAyBaslangic && g.Tarih <= buAyBitis)
                .CountAsync();

            BuAyIslemSayisi += await _context.Giderler
                .Where(g => g.KullaniciId == kullaniciId.Value && g.Tarih >= buAyBaslangic && g.Tarih <= buAyBitis)
                .CountAsync();

            // Son işlemler
            var sonGelirler = await _context.Gelirler
                .Where(g => g.KullaniciId == kullaniciId.Value)
                .OrderByDescending(g => g.Tarih)
                .Take(5)
                .Select(g => new IslemOzeti
                {
                    Id = g.Id,
                    Tarih = g.Tarih,
                    Aciklama = g.Aciklama,
                    Tutar = g.Tutar,
                    Tur = "Gelir"
                })
                .ToListAsync();

            var sonGiderler = await _context.Giderler
                .Where(g => g.KullaniciId == kullaniciId.Value)
                .OrderByDescending(g => g.Tarih)
                .Take(5)
                .Select(g => new IslemOzeti
                {
                    Id = g.Id,
                    Tarih = g.Tarih,
                    Aciklama = g.Aciklama,
                    Tutar = g.Tutar,
                    Tur = "Gider"
                })
                .ToListAsync();

            SonIslemler = sonGelirler.Concat(sonGiderler)
                .OrderByDescending(i => i.Tarih)
                .Take(10)
                .ToList();

            // Eğer hiç veri yoksa örnek veriler ekle
            if (ToplamGelir == 0 && ToplamGider == 0)
            {
                // Örnek veriler ekle
                var ornekGelir = new Gelir
                {
                    KullaniciId = kullaniciId.Value,
                    Tarih = DateTime.Now.AddDays(-30),
                    Aciklama = "Örnek Gelir",
                    Tutar = 5000,
                    Kategori = "Maaş"
                };

                var ornekGider = new Gider
                {
                    KullaniciId = kullaniciId.Value,
                    Tarih = DateTime.Now.AddDays(-25),
                    Aciklama = "Örnek Gider",
                    Tutar = 3000,
                    Kategori = "Market"
                };

                _context.Gelirler.Add(ornekGelir);
                _context.Giderler.Add(ornekGider);
                await _context.SaveChangesAsync();

                // Verileri tekrar hesapla
                ToplamGelir = await _context.Gelirler
                    .Where(g => g.KullaniciId == kullaniciId.Value)
                    .SumAsync(g => g.Tutar);

                ToplamGider = await _context.Giderler
                    .Where(g => g.KullaniciId == kullaniciId.Value)
                    .SumAsync(g => g.Tutar);

                NetDurum = ToplamGelir - ToplamGider;
            }

            return Page();
        }
    }
}
