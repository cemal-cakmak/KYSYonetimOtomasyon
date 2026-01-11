-- Migration: AddDokumanAdiAndKYSTemsilcisiToOkulAntet
-- Tarih: 2025-11-12

USE KYSOtomasyonDb;
GO

-- Kolonları ekle
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OkulAntetler]') AND name = 'DokumanAdi')
BEGIN
    ALTER TABLE OkulAntetler ADD DokumanAdi nvarchar(200) NULL;
    PRINT 'DokumanAdi kolonu eklendi.';
END
ELSE
BEGIN
    PRINT 'DokumanAdi kolonu zaten mevcut.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OkulAntetler]') AND name = 'KYSTemsilcisi')
BEGIN
    ALTER TABLE OkulAntetler ADD KYSTemsilcisi nvarchar(200) NULL;
    PRINT 'KYSTemsilcisi kolonu eklendi.';
END
ELSE
BEGIN
    PRINT 'KYSTemsilcisi kolonu zaten mevcut.';
END
GO

-- Migration history'ye kayıt ekle (eğer yoksa)
IF NOT EXISTS (SELECT * FROM __EFMigrationsHistory WHERE MigrationId = '20251112153333_AddDokumanAdiAndKYSTemsilcisiToOkulAntet')
BEGIN
    INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES ('20251112153333_AddDokumanAdiAndKYSTemsilcisiToOkulAntet', '8.0.21');
    PRINT 'Migration history kaydı eklendi.';
END
ELSE
BEGIN
    PRINT 'Migration history kaydı zaten mevcut.';
END
GO

PRINT 'Migration başarıyla uygulandı!';
GO

