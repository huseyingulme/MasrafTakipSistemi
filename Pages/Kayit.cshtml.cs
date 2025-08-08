using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MasrafTakipSistemi.Data;
using MasrafTakipSistemi.Models;
using System.ComponentModel.DataAnnotations;

namespace MasrafTakipSistemi.Pages
{
    public class KayitModel : PageModel
    {
        private readonly MasrafTakipContext _context;

        public KayitModel(MasrafTakipContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Ad alanı zorunludur")]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Soyad alanı zorunludur")]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "E-posta alanı zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Şifre alanı zorunludur")]
        [StringLength(100, ErrorMessage = "Şifre en az {2} karakter olmalıdır", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = string.Empty;

        [BindProperty]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre Tekrar")]
        [Compare("Sifre", ErrorMessage = "Şifreler eşleşmiyor")]
        public string SifreTekrar { get; set; } = string.Empty;

        public string Mesaj { get; set; } = string.Empty;
        public bool Basarili { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Mesaj = "Lütfen tüm alanları doğru şekilde doldurunuz.";
                Basarili = false;
                return Page();
            }

            // E-posta adresi daha önce kullanılmış mı kontrol et
            var mevcutKullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(k => k.Email == Email);

            if (mevcutKullanici != null)
            {
                Mesaj = "Bu e-posta adresi zaten kullanılmaktadır.";
                Basarili = false;
                return Page();
            }

            // Yeni kullanıcı oluştur
            var yeniKullanici = new Kullanici
            {
                Ad = Ad,
                Soyad = Soyad,
                Email = Email,
                Sifre = Sifre,
                KayitTarihi = DateTime.Now,
                Aktif = true
            };

            _context.Kullanicilar.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            Mesaj = "Hesabınız başarıyla oluşturuldu. Giriş yapabilirsiniz.";
            Basarili = true;

            // Form alanlarını temizle
            Ad = string.Empty;
            Soyad = string.Empty;
            Email = string.Empty;
            Sifre = string.Empty;
            SifreTekrar = string.Empty;

            return Page();
        }
    }
}
