using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MasrafTakipSistemi.Data;
using MasrafTakipSistemi.Models;
using System.ComponentModel.DataAnnotations;

namespace MasrafTakipSistemi.Pages
{
    public class SifremiUnuttumModel : PageModel
    {
        private readonly MasrafTakipContext _context;

        public SifremiUnuttumModel(MasrafTakipContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        public string Mesaj { get; set; } = string.Empty;
        public bool Basarili { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Email))
            {
                Mesaj = "E-posta adresi gereklidir.";
                Basarili = false;
                return Page();
            }

            // E-posta adresinin geçerli olup olmadığını kontrol et
            var emailAttribute = new EmailAddressAttribute();
            if (!emailAttribute.IsValid(Email))
            {
                Mesaj = "Geçerli bir e-posta adresi giriniz.";
                Basarili = false;
                return Page();
            }

            // Kullanıcıyı bul
            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(k => k.Email == Email && k.Aktif);

            if (kullanici == null)
            {
                Mesaj = "Bu e-posta adresi ile kayıtlı kullanıcı bulunamadı.";
                Basarili = false;
                return Page();
            }

            // Basit şifre sıfırlama (gerçek uygulamada e-posta gönderimi yapılır)
            // Bu örnekte admin kullanıcısı için şifreyi "1" olarak sıfırlıyoruz
            if (kullanici.Email == "admin@masraftakip.com")
            {
                kullanici.Sifre = "1";
                await _context.SaveChangesAsync();
                
                Mesaj = "Şifreniz başarıyla sıfırlandı. Yeni şifreniz: 1";
                Basarili = true;
            }
            else
            {
                // Diğer kullanıcılar için rastgele şifre oluştur
                var yeniSifre = Guid.NewGuid().ToString("N").Substring(0, 8);
                kullanici.Sifre = yeniSifre;
                await _context.SaveChangesAsync();
                
                Mesaj = $"Şifreniz başarıyla sıfırlandı. Yeni şifreniz: {yeniSifre}";
                Basarili = true;
            }

            return Page();
        }
    }
}
