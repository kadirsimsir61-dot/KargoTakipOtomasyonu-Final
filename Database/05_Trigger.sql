USE KargoTakipDB;
GO

/* v3.0: AFTER INSERT, UPDATE, DELETE + TeslimTarihi otomasyonu + Ücret/Desi kontrolü + log */
CREATE OR ALTER TRIGGER dbo.trg_Kargolar_Kontrol
ON dbo.Kargolar
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE Ucret <= 0)
    BEGIN
        ;THROW 50001, N'Ücret 0 veya negatif olamaz. İşlem geri alındı.', 1;
    END

    IF EXISTS (SELECT 1 FROM inserted WHERE Desi <= 0)
    BEGIN
        ;THROW 50002, N'Desi 0 veya negatif olamaz. İşlem geri alındı.', 1;
    END

    /* Teslim Edildi -> TeslimTarihi doldur; başka duruma geçince temizle (INSERT ve UPDATE) */
    IF EXISTS (SELECT 1 FROM inserted)
    BEGIN
        UPDATE k
        SET TeslimTarihi = CASE
                WHEN d.DurumAdi = N'Teslim Edildi' THEN
                    CASE WHEN k.TeslimTarihi IS NULL THEN SYSDATETIME() ELSE k.TeslimTarihi END
                ELSE NULL
            END
        FROM dbo.Kargolar k
        INNER JOIN inserted i ON i.KargoId = k.KargoId
        INNER JOIN dbo.KargoDurumlari d ON d.DurumId = i.DurumId
        WHERE (d.DurumAdi = N'Teslim Edildi' AND k.TeslimTarihi IS NULL)
           OR (d.DurumAdi <> N'Teslim Edildi' AND k.TeslimTarihi IS NOT NULL);
    END

    /* INSERT: ekleme logu */
    IF EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO dbo.KargoLog (KargoId, EskiUcret, YeniUcret, EskiDurum, YeniDurum, Islem, LogTarihi)
        SELECT
            i.KargoId,
            NULL,
            i.Ucret,
            NULL,
            d.DurumAdi,
            N'Ekleme',
            SYSDATETIME()
        FROM inserted i
        LEFT JOIN dbo.KargoDurumlari d ON d.DurumId = i.DurumId;
    END

    /* UPDATE: Ucret, Durum, Oncelik veya TahminiTeslimTarihi değiştiyse logla */
    IF EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO dbo.KargoLog (KargoId, EskiUcret, YeniUcret, EskiDurum, YeniDurum, Islem, LogTarihi)
        SELECT
            i.KargoId,
            del.Ucret,
            i.Ucret,
            dd.DurumAdi,
            dn.DurumAdi,
            N'Güncelleme',
            SYSDATETIME()
        FROM inserted i
        INNER JOIN deleted del ON del.KargoId = i.KargoId
        LEFT JOIN dbo.KargoDurumlari dd ON dd.DurumId = del.DurumId
        LEFT JOIN dbo.KargoDurumlari dn ON dn.DurumId = i.DurumId
        WHERE del.Ucret <> i.Ucret
           OR del.DurumId <> i.DurumId
           OR del.Oncelik <> i.Oncelik
           OR del.TahminiTeslimTarihi <> i.TahminiTeslimTarihi;
    END

    /* DELETE: silinen kargonun son durum ve ücretini logla (FK yok, log kalır) */
    IF EXISTS (SELECT 1 FROM deleted) AND NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        INSERT INTO dbo.KargoLog (KargoId, EskiUcret, YeniUcret, EskiDurum, YeniDurum, Islem, LogTarihi)
        SELECT
            del.KargoId,
            del.Ucret,
            NULL,
            dd.DurumAdi,
            NULL,
            N'Silme',
            SYSDATETIME()
        FROM deleted del
        LEFT JOIN dbo.KargoDurumlari dd ON dd.DurumId = del.DurumId;
    END
END
GO
