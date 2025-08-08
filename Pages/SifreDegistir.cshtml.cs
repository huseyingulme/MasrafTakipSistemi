using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MasrafTakipSistemi.Data;
using MasrafTakipSistemi.Models;

namespace MasrafTakipSistemi.Pages
{
    public class SifreDegistirModel : PageModel
    {
        private readonly MasrafTakipContext _context;

        public SifreDegistirModel(MasrafTakipContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string MevcutSifre { get; set; } = string.Empty;

        [BindProperty]
        public string YeniSifre { get; set; } = string.Empty;

        [BindProperty]
        public string YeniSifreTekrar { get; set; } = string.Empty;

        public string Mesaj { get; set; } = string.Empty;
        public bool Basarili { get; set; }

        public IActionResult OnGet()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue)
            {
                return RedirectToPage("/Giris");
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

            // Validasyonlar
            if (string.IsNullOrEmpty(MevcutSifre))
            {
                Mesaj = "Mevcut şifre gereklidir.";
                Basarili = false;
                return Page();
            }

            if (string.IsNullOrEmpty(YeniSifre))
            {
                Mesaj = "Yeni şifre gereklidir.";
                Basarili = false;
                return Page();
            }

            if (YeniSifre.Length < 6)
            {
                Mesaj = "Yeni şifre en az 6 karakter olmalıdır.";
                Basarili = false;
                return Page();
            }

            if (YeniSifre != YeniSifreTekrar)
            {
                Mesaj = "Yeni şifreler eşleşmiyor.";
                Basarili = false;
                return Page();
            }

            try
            {
                // Kullanıcıyı bul
                var kullanici = await _context.Kullanicilar.FirstOrDefaultAsync(k => k.Id == kullaniciId.Value);
                if (kullanici == null)
                {
                    Mesaj = "Kullanıcı bulunamadı.";
                    Basarili = false;
                    return Page();
                }

                // Mevcut şifreyi kontrol et
                if (kullanici.Sifre != MevcutSifre)
                {
                    Mesaj = "Mevcut şifre yanlış.";
                    Basarili = false;
                    return Page();
                }

                // Şifreyi güncelle
                kullanici.Sifre = YeniSifre;
                await _context.SaveChangesAsync();

                Mesaj = "Şifreniz başarıyla değiştirildi.";
                Basarili = true;

                // Form alanlarını temizle
                MevcutSifre = string.Empty;
                YeniSifre = string.Empty;
                YeniSifreTekrar = string.Empty;
            }
            catch (Exception ex)
            {
                Mesaj = "Şifre değiştirilirken bir hata oluştu: " + ex.Message;
                Basarili = false;
            }

            return Page();
        }
    }
}
