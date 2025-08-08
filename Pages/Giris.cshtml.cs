using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MasrafTakipSistemi.Data;
using MasrafTakipSistemi.Models;

namespace MasrafTakipSistemi.Pages
{
    public class GirisModel : PageModel
    {
        private readonly MasrafTakipContext _context;

        public GirisModel(MasrafTakipContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Sifre { get; set; } = string.Empty;

        public string Mesaj { get; set; } = string.Empty;
        public bool Basarili { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Sifre))
            {
                Mesaj = "E-posta ve şifre alanları zorunludur.";
                Basarili = false;
                return Page();
            }

            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(k => k.Email == Email && k.Sifre == Sifre && k.Aktif);

            if (kullanici == null)
            {
                Mesaj = "Geçersiz e-posta veya şifre.";
                Basarili = false;
                return Page();
            }

            // Session'a kullanıcı bilgilerini kaydet
            HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
            HttpContext.Session.SetString("KullaniciAdi", $"{kullanici.Ad} {kullanici.Soyad}");
            HttpContext.Session.SetString("KullaniciEmail", kullanici.Email);

            return RedirectToPage("/Index");
        }
    }
}
