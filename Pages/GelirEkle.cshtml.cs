using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MasrafTakipSistemi.Data;
using MasrafTakipSistemi.Models;
using System.ComponentModel.DataAnnotations;

namespace MasrafTakipSistemi.Pages
{
    public class GelirEkleModel : PageModel
    {
        private readonly MasrafTakipContext _context;

        public GelirEkleModel(MasrafTakipContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Tutar alanı zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalıdır")]
        [Display(Name = "Tutar")]
        public decimal Tutar { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Açıklama alanı zorunludur")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla {1} karakter olabilir")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Tarih alanı zorunludur")]
        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        public DateTime Tarih { get; set; } = DateTime.Today;

        public string Mesaj { get; set; } = string.Empty;
        public bool Basarili { get; set; }

        public IActionResult OnGet()
        {
            // Kullanıcı girişi kontrolü
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue)
            {
                return RedirectToPage("/Giris");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Kullanıcı girişi kontrolü
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue)
            {
                return RedirectToPage("/Giris");
            }

            if (!ModelState.IsValid)
            {
                Mesaj = "Lütfen tüm alanları doğru şekilde doldurunuz.";
                Basarili = false;
                return Page();
            }

            try
            {
                var gelir = new Gelir
                {
                    Tutar = Tutar,
                    Aciklama = Aciklama,
                    Tarih = Tarih,
                    KullaniciId = kullaniciId.Value,
                    OlusturmaTarihi = DateTime.Now
                };

                _context.Gelirler.Add(gelir);
                await _context.SaveChangesAsync();

                // Ana sayfaya yönlendir
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                Mesaj = "Gelir eklenirken bir hata oluştu: " + ex.Message;
                Basarili = false;
                return Page();
            }
        }
    }
}
