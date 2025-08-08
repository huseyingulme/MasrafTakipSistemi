-- Masraf Takip Sistemi Veritabanı Şeması
-- Bu dosya veritabanını sıfırdan oluşturmak için kullanılır

-- Veritabanını oluştur
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'MasrafTakipDB')
BEGIN
    CREATE DATABASE MasrafTakipDB;
END
GO

USE MasrafTakipDB;
GO

-- Kullanıcılar tablosu
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Kullanicilar')
BEGIN
    CREATE TABLE Kullanicilar (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Ad NVARCHAR(50) NOT NULL,
        Soyad NVARCHAR(50) NOT NULL,
        Email NVARCHAR(100) NOT NULL UNIQUE,
        Sifre NVARCHAR(100) NOT NULL,
        OlusturmaTarihi DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Gelirler tablosu
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Gelirler')
BEGIN
    CREATE TABLE Gelirler (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Tutar DECIMAL(18,2) NOT NULL,
        Aciklama NVARCHAR(500) NOT NULL,
        Tarih DATETIME2 NOT NULL,
        Kategori NVARCHAR(100) NULL,
        KullaniciId INT NOT NULL,
        OlusturmaTarihi DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Gelirler_Kullanicilar FOREIGN KEY (KullaniciId) 
            REFERENCES Kullanicilar(Id) ON DELETE CASCADE
    );
END
GO

-- Giderler tablosu
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Giderler')
BEGIN
    CREATE TABLE Giderler (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Tutar DECIMAL(18,2) NOT NULL,
        Aciklama NVARCHAR(500) NOT NULL,
        Tarih DATETIME2 NOT NULL,
        Kategori NVARCHAR(100) NULL,
        KullaniciId INT NOT NULL,
        OlusturmaTarihi DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Giderler_Kullanicilar FOREIGN KEY (KullaniciId) 
            REFERENCES Kullanicilar(Id) ON DELETE CASCADE
    );
END
GO

PRINT 'Veritabanı şeması başarıyla oluşturuldu!';
