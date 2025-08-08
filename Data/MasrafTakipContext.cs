using Microsoft.EntityFrameworkCore;
using MasrafTakipSistemi.Models;

namespace MasrafTakipSistemi.Data
{
    public class MasrafTakipContext : DbContext
    {
        public MasrafTakipContext(DbContextOptions<MasrafTakipContext> options)
            : base(options)
        {
        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Gelir> Gelirler { get; set; }
        public DbSet<Gider> Giderler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Kullanıcı tablosu konfigürasyonu
            modelBuilder.Entity<Kullanici>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Ad).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Soyad).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Sifre).IsRequired().HasMaxLength(100);
            });

            // Gelir tablosu konfigürasyonu
            modelBuilder.Entity<Gelir>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Tutar).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Aciklama).IsRequired().HasMaxLength(500);
                entity.HasOne(e => e.Kullanici)
                      .WithMany(k => k.Gelirler)
                      .HasForeignKey(e => e.KullaniciId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Gider tablosu konfigürasyonu
            modelBuilder.Entity<Gider>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Tutar).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Aciklama).IsRequired().HasMaxLength(500);
                entity.HasOne(e => e.Kullanici)
                      .WithMany(k => k.Giderler)
                      .HasForeignKey(e => e.KullaniciId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

           
        }
    }
}
