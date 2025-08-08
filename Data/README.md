# Veritabanı Kurulum Rehberi

Bu klasör, Masraf Takip Sistemi'nin veritabanı ile ilgili dosyalarını içerir.

## 📁 Dosya Yapısı

```
Data/
├── MasrafTakipContext.cs          # Entity Framework DbContext
├── Migrations/                    # Entity Framework migrations
│   ├── 20241201000000_InitialCreate.cs
│   └── 20241201000000_InitialCreate.Designer.cs
├── DatabaseSchema.sql             # Veritabanı şema oluşturma scripti
├── SampleData.sql                 # Örnek veriler
└── README.md                      # Bu dosya
```

## 🚀 Kurulum Seçenekleri

### Seçenek 1: Entity Framework Migrations (Önerilen)

 **Veritabanı bağlantısını yapılandırın**

   ```json
   // appsettings.json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MasrafTakipDB;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

 **Migration'ları çalıştırın**

   ```bash
   dotnet ef database update
   ```

 **Veritabanını oluşturun**

   ```bash
   # SQL Server Management Studio'da DatabaseSchema.sql dosyasını çalıştırın
   ```


## 🗄️ Veritabanı Şeması

### Kullanici Tablosu

- `Id` (int, Primary Key, Identity)
- `Ad` (nvarchar(50), NOT NULL)
- `Soyad` (nvarchar(50), NOT NULL)
- `Email` (nvarchar(100), NOT NULL, UNIQUE)
- `Sifre` (nvarchar(100), NOT NULL)
- `OlusturmaTarihi` (datetime2, NOT NULL, DEFAULT GETDATE())

### Gelir Tablosu

- `Id` (int, Primary Key, Identity)
- `Tutar` (decimal(18,2), NOT NULL)
- `Aciklama` (nvarchar(500), NOT NULL)
- `Tarih` (datetime2, NOT NULL)
- `Kategori` (nvarchar(100), NULL)
- `KullaniciId` (int, NOT NULL, Foreign Key)
- `OlusturmaTarihi` (datetime2, NOT NULL, DEFAULT GETDATE())

### Gider Tablosu

- `Id` (int, Primary Key, Identity)
- `Tutar` (decimal(18,2), NOT NULL)
- `Aciklama` (nvarchar(500), NOT NULL)
- `Tarih` (datetime2, NOT NULL)
- `Kategori` (nvarchar(100), NULL)
- `KullaniciId` (int, NOT NULL, Foreign Key)
- `OlusturmaTarihi` (datetime2, NOT NULL, DEFAULT GETDATE())


**Dönen Değerler:**

- `ToplamGelir` (decimal) - Toplam gelir
- `ToplamGider` (decimal) - Toplam gider
- `NetDurum` (decimal) - Net durum (Gelir - Gider)

## 🔧 Veritabanı Yönetimi

### Migration Oluşturma

```bash
dotnet ef migrations add MigrationAdi
```

### Migration'ları Geri Alma

```bash
dotnet ef database update PreviousMigrationName
```

### Migration'ları Kaldırma

```bash
dotnet ef migrations remove
```

### Veritabanını Sıfırlama

```bash
dotnet ef database drop
dotnet ef database update
```

## ⚠️ Önemli Notlar

1. **Güvenlik**: Production ortamında şifreleri hash'leyerek saklayın
2. **Yedekleme**: Düzenli veritabanı yedeklemesi yapın
3. **Performans**: Büyük veri setleri için indeksleri optimize edin
4. **Bağlantı**: Connection string'i güvenli bir şekilde yönetin

## 🆘 Sorun Giderme

### Migration Hatası

```bash
# Migration'ları sıfırlayın
dotnet ef database drop
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Bağlantı Hatası

- SQL Server'ın çalıştığından emin olun
- Connection string'i kontrol edin
- Firewall ayarlarını kontrol edin

### Veri Erişim Hatası

- Kullanıcı yetkilerini kontrol edin
- Veritabanının mevcut olduğundan emin olun
- Tabloların oluşturulduğunu kontrol edin
