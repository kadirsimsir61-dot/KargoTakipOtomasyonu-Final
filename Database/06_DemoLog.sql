USE KargoTakipDB;
GO

/* Demo: v2.0 trigger log üretimi için örnek güncelleme (Desi/Öncelik de güncellenir) */
DECLARE @HedefKargoId INT = (SELECT TOP 1 KargoId FROM dbo.Kargolar ORDER BY KargoId);

IF @HedefKargoId IS NOT NULL
BEGIN
    DECLARE @DurumYolda INT = (SELECT TOP 1 DurumId FROM dbo.KargoDurumlari WHERE DurumAdi = N'Yolda');

    UPDATE dbo.Kargolar
    SET DurumId = @DurumYolda,
        Ucret = Ucret + 10,
        Desi = Desi + 0.25,
        Oncelik = N'Ekspres',
        GuncellemeTarihi = SYSDATETIME()
    WHERE KargoId = @HedefKargoId;
END
GO

-- Geçersiz ücret denemesi (THROW 50001) ve geçersiz desi denemesi (THROW 50002) demo için yorumludur:
-- UPDATE dbo.Kargolar SET Ucret = -5 WHERE KargoId = 1;
-- UPDATE dbo.Kargolar SET Desi = 0 WHERE KargoId = 1;
-- GO
