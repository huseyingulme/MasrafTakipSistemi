using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MasrafTakipSistemi.Data;
using MasrafTakipSistemi.Models;

namespace MasrafTakipSistemi.Pages
{
    public class IslemDuzenleModel : PageModel
    {
        private readonly MasrafTakipContext _context;

        public IslemDuzenleModel(MasrafTakipContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int Id { get; set; }

        [BindProperty]
        public string Tur { get; set; } = string.Empty;

        [BindProperty]
        public string Aciklama { get; set; } = string.Empty;

        [BindProperty]
        public decimal Tutar { get; set; }

        [BindProperty]
        public DateTime Tarih { get; set; }

        public string Mesaj { get; set; } = string.Empty;
        public bool Basarili { get; set; }

        public async Task<IActionResult> OnGetAsync(int id, string tur)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue)
            {
                return RedirectToPage("/Giris");
            }

            Id = id;
            Tur = tur;

            if (tur == "Gelir")
            {
                var gelir = await _context.Gelirler
                    .FirstOrDefaultAsync(g => g.Id == id && g.KullaniciId == kullaniciId.Value);
                
                if (gelir == null)
                {
                    return RedirectToPage("/Islemler");
                }

                Aciklama = gelir.Aciklama;
                Tutar = gelir.Tutar;
                Tarih = gelir.Tarih;
            }
            else if (tur == "Gider")
            {
                var gider = await _context.Giderler
                    .FirstOrDefaultAsync(g => g.Id == id && g.KullaniciId == kullaniciId.Value);
                
                if (gider == null)
                {
                    return RedirectToPage("/Islemler");
                }

                Aciklama = gider.Aciklama;
                Tutar = gider.Tutar;
                Tarih = gider.Tarih;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue)
            {
                return RedirectToPage("/Giris");
            }

            if (string.IsNullOrEmpty(Aciklama))
            {
                Mesaj = "Açıklama gereklidir.";
                Basarili = false;
                return Page();
            }

            if (Tutar <= 0)
            {
                Mesaj = "Tutar 0'dan büyük olmalıdır.";
                Basarili = false;
                return Page();
            }

            try
            {
                if (Tur == "Gelir")
                {
                    var gelir = await _context.Gelirler
                        .FirstOrDefaultAsync(g => g.Id == Id && g.KullaniciId == kullaniciId.Value);
                    
                    if (gelir == null)
                    {
                        Mesaj = "Gelir bulunamadı.";
                        Basarili = false;
                        return Page();
                    }

                    gelir.Aciklama = Aciklama;
                    gelir.Tutar = Tutar;
                    gelir.Tarih = Tarih;
                }
                else if (Tur == "Gider")
                {
                    var gider = await _context.Giderler
                        .FirstOrDefaultAsync(g => g.Id == Id && g.KullaniciId == kullaniciId.Value);
                    
                    if (gider == null)
                    {
                        Mesaj = "Gider bulunamadı.";
                        Basarili = false;
                        return Page();
                    }

                    gider.Aciklama = Aciklama;
                    gider.Tutar = Tutar;
                    gider.Tarih = Tarih;
                }

                await _context.SaveChangesAsync();
                return RedirectToPage("/Islemler");
            }
            catch (Exception ex)
            {
                Mesaj = "İşlem güncellenirken bir hata oluştu: " + ex.Message;
                Basarili = false;
                return Page();
            }
        }
    }
}
