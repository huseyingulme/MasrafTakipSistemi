using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MasrafTakipSistemi.Data;

namespace MasrafTakipSistemi.Pages
{
    public class IslemSilModel : PageModel
    {
        private readonly MasrafTakipContext _context;

        public IslemSilModel(MasrafTakipContext context)
        {
            _context = context;
        }

        public string Mesaj { get; set; } = string.Empty;
        public bool Basarili { get; set; } = true;

        public async Task<IActionResult> OnGetAsync(int id, string tur)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue)
            {
                return RedirectToPage("/Giris");
            }

            if (id <= 0 || string.IsNullOrEmpty(tur))
            {
                Mesaj = "Geçersiz işlem parametreleri.";
                Basarili = false;
                return Page();
            }

            try
            {
                if (tur == "Gelir")
                {
                    var gelir = await _context.Gelirler
                        .FirstOrDefaultAsync(g => g.Id == id && g.KullaniciId == kullaniciId.Value);
                    
                    if (gelir != null)
                    {
                        _context.Gelirler.Remove(gelir);
                        await _context.SaveChangesAsync();
                        Mesaj = "Gelir başarıyla silindi.";
                    }
                    else
                    {
                        Mesaj = "Gelir bulunamadı.";
                        Basarili = false;
                    }
                }
                else if (tur == "Gider")
                {
                    var gider = await _context.Giderler
                        .FirstOrDefaultAsync(g => g.Id == id && g.KullaniciId == kullaniciId.Value);
                    
                    if (gider != null)
                    {
                        _context.Giderler.Remove(gider);
                        await _context.SaveChangesAsync();
                        Mesaj = "Gider başarıyla silindi.";
                    }
                    else
                    {
                        Mesaj = "Gider bulunamadı.";
                        Basarili = false;
                    }
                }
                else
                {
                    Mesaj = "Geçersiz işlem türü.";
                    Basarili = false;
                }
            }
            catch (Exception ex)
            {
                Mesaj = "İşlem silinirken bir hata oluştu: " + ex.Message;
                Basarili = false;
            }

            // Başarılı ise işlemler sayfasına yönlendir, değilse hata mesajını göster
            if (Basarili)
            {
                return RedirectToPage("/Islemler");
            }
            else
            {
                return Page();
            }
        }
    }
}
