-- Kullanıcı Profil Alanları Migration SQL Script
-- Bu script'i SQL Server Management Studio'da veya veritabanı bağlantınızda çalıştırın

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[Kullanicilar]') AND name = 'AvatarYolu')
BEGIN
    ALTER TABLE [Kullanicilar] ADD [AvatarYolu] nvarchar(500) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[Kullanicilar]') AND name = 'Telefon')
BEGIN
    ALTER TABLE [Kullanicilar] ADD [Telefon] nvarchar(20) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[Kullanicilar]') AND name = 'Adres')
BEGIN
    ALTER TABLE [Kullanicilar] ADD [Adres] nvarchar(500) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[Kullanicilar]') AND name = 'Unvan')
BEGIN
    ALTER TABLE [Kullanicilar] ADD [Unvan] nvarchar(100) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[Kullanicilar]') AND name = 'Hakkinda')
BEGIN
    ALTER TABLE [Kullanicilar] ADD [Hakkinda] nvarchar(500) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[Kullanicilar]') AND name = 'GuncellemeTarihi')
BEGIN
    ALTER TABLE [Kullanicilar] ADD [GuncellemeTarihi] datetime2 NULL;
END

-- Migration history'ye ekle (eğer yoksa)
IF NOT EXISTS (SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = '20251116175226_KullaniciProfilAlaniEklendi')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES ('20251116175226_KullaniciProfilAlaniEklendi', '8.0.21');
END

