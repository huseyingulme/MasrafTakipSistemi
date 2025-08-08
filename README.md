# Masraf Takip Sistemi (Expense Tracking System)

## 📋 Proje Hakkında

Masraf Takip Sistemi, kullanıcıların gelir ve giderlerini takip edebilecekleri, kategorize edebilecekleri ve raporlayabilecekleri modern bir web uygulamasıdır. ASP.NET Core 8.0 ve Entity Framework Core kullanılarak geliştirilmiştir.

## ✨ Özellikler

### 🔐 Kullanıcı Yönetimi

- Kullanıcı kaydı ve giriş sistemi
- Güvenli şifre yönetimi
- Oturum yönetimi
- Şifre değiştirme ve sıfırlama

### 💰 Gelir ve Gider Yönetimi

- Gelir ekleme, düzenleme ve silme
- Gider ekleme, düzenleme ve silme
- Kategori bazlı sınıflandırma
- Tarih bazlı filtreleme

### 📊 Raporlama ve Analiz

- Toplam gelir ve gider görüntüleme
- Net durum hesaplama
- Tarih aralığına göre filtreleme
- İşlem geçmişi görüntüleme

### 🎨 Kullanıcı Arayüzü

- Modern ve responsive tasarım
- Bootstrap 5 kullanımı
- Font Awesome ikonları
- Kullanıcı dostu arayüz

## 🛠️ Teknolojiler

### Backend

- **ASP.NET Core 8.0** - Web framework
- **Entity Framework Core** - ORM
- **SQL Server** - Veritabanı
- **Razor Pages** - UI framework

### Frontend

- **Bootstrap 5** - CSS framework
- **Font Awesome** - İkonlar
- **jQuery** - JavaScript kütüphanesi
- **HTML5/CSS3** - Markup ve styling

### Veritabanı

- **SQL Server** - Ana veritabanı
- **Entity Framework Core** - Code-first yaklaşımı

## 🚀 Kurulum

### Gereksinimler

- .NET 8.0 SDK
- SQL Server (LocalDB veya SQL Server Express)
- Visual Studio 2022 veya Visual Studio Code

### Adımlar

1. **Projeyi klonlayın**

   ```bash
   git clone [repository-url]
   cd MasrafTakipSistemi
   ```

2. **Veritabanı bağlantısını yapılandırın**

   - `appsettings.json` dosyasındaki `DefaultConnection` string'ini güncelleyin

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MasrafTakipDB;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Veritabanını oluşturun**

   **Seçenek 1: Entity Framework Migrations (Önerilen)**

   ```bash
   dotnet ef database update
   ```

   **Seçenek 2: Manuel SQL Script**

   ```bash
   # SQL Server Management Studio'da Data/DatabaseSchema.sql dosyasını çalıştırın
   ```

4. **Örnek verileri ekleyin (isteğe bağlı)**

   ```bash
   # SQL Server Management Studio'da Data/SampleData.sql dosyasını çalıştırın
   ```

5. **Uygulamayı çalıştırın**

   ```bash
   dotnet run
   ```

6. **Tarayıcıda açın**
   ```
   https://localhost:5001
   ```

## 📁 Proje Yapısı

```
MasrafTakipSistemi/
├── Data/                          # Veritabanı katmanı
│   ├── MasrafTakipContext.cs     # DbContext sınıfı
│   ├── Migrations/               # Entity Framework migrations
│   │   ├── 20241201000000_InitialCreate.cs
│   │   └── 20241201000000_InitialCreate.Designer.cs
│   ├── DatabaseSchema.sql        # Veritabanı şema scripti
│   ├── SampleData.sql            # Örnek veriler
│   └── README.md                 # Veritabanı kurulum rehberi
├── Models/                       # Veri modelleri
│   ├── Gelir.cs                 # Gelir modeli
│   ├── Gider.cs                 # Gider modeli
│   ├── IslemOzeti.cs            # İşlem özeti modeli
│   └── Kullanici.cs             # Kullanıcı modeli
├── Pages/                       # Razor Pages
│   ├── Index.cshtml             # Ana sayfa
│   ├── Giris.cshtml             # Giriş sayfası
│   ├── Kayit.cshtml             # Kayıt sayfası
│   ├── Islemler.cshtml          # İşlemler listesi
│   ├── GelirEkle.cshtml         # Gelir ekleme
│   ├── GiderEkle.cshtml         # Gider ekleme
│   ├── IslemDuzenle.cshtml      # İşlem düzenleme
│   ├── IslemSil.cshtml          # İşlem silme
│   └── Shared/                  # Paylaşılan layout'lar
├── wwwroot/                     # Statik dosyalar
│   ├── css/                     # CSS dosyaları
│   ├── js/                      # JavaScript dosyaları
│   └── lib/                     # Kütüphane dosyaları
├── Program.cs                   # Uygulama başlangıç noktası
├── appsettings.json            # Uygulama ayarları
└── README.md                   # Bu dosya
```

## 🗄️ Veritabanı Şeması

### Kullanici Tablosu

- `Id` (int, Primary Key)
- `Ad` (nvarchar(50))
- `Soyad` (nvarchar(50))
- `Email` (nvarchar(100), Unique)
- `Sifre` (nvarchar(100))
- `OlusturmaTarihi` (datetime)

### Gelir Tablosu

- `Id` (int, Primary Key)
- `Tutar` (decimal(18,2))
- `Aciklama` (nvarchar(500))
- `Tarih` (datetime)
- `Kategori` (nvarchar(100))
- `KullaniciId` (int, Foreign Key)
- `OlusturmaTarihi` (datetime)

### Gider Tablosu

- `Id` (int, Primary Key)
- `Tutar` (decimal(18,2))
- `Aciklama` (nvarchar(500))
- `Tarih` (datetime)
- `Kategori` (nvarchar(100))
- `KullaniciId` (int, Foreign Key)
- `OlusturmaTarihi` (datetime)

## 🔧 Kullanım

### Kullanıcı Kaydı ve Giriş

1. Ana sayfada "Kayıt Ol" butonuna tıklayın
2. Gerekli bilgileri doldurun ve kayıt olun
3. "Giriş Yap" butonu ile sisteme giriş yapın

### Gelir/Gider Ekleme

1. Giriş yaptıktan sonra "Gelir Ekle" veya "Gider Ekle" butonlarına tıklayın
2. Gerekli bilgileri doldurun (tutar, açıklama, tarih, kategori)
3. "Kaydet" butonuna tıklayın

### İşlem Yönetimi

1. "İşlemler" sayfasından tüm işlemlerinizi görüntüleyin
2. "Düzenle" butonu ile işlemleri düzenleyin
3. "Sil" butonu ile işlemleri silin
4. Tarih aralığı ve tür filtrelerini kullanın

### Migration Komutları

```bash
# Yeni migration oluştur
dotnet ef migrations add MigrationAdi

# Migration'ları uygula
dotnet ef database update

# Migration'ları geri al
dotnet ef database update PreviousMigrationName

# Migration'ları kaldır
dotnet ef migrations remove

# Veritabanını sıfırla
dotnet ef database drop
dotnet ef database update
```

## 👨‍💻 Geliştirici

**Hüseyin** - [GitHub](https://github.com/huseyingulme)
