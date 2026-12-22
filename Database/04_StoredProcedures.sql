USE KargoTakipDB;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SehirListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT Sehir
    FROM dbo.Subeler
    WHERE AktifMi = 1
    ORDER BY Sehir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SubeListele
    @Sehir NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SubeId, SubeAdi, Sehir
    FROM dbo.Subeler
    WHERE AktifMi = 1
      AND (@Sehir IS NULL OR @Sehir = N'' OR Sehir = @Sehir)
    ORDER BY Sehir, SubeAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DurumListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DurumId, DurumAdi
    FROM dbo.KargoDurumlari
    ORDER BY DurumId;
END
GO

/* v3.0: Gelişmiş filtreler + GecikmeDurumu hesabı */
CREATE OR ALTER PROCEDURE dbo.sp_KargoListele
    @Sehir            NVARCHAR(50)  = NULL,
    @DurumId          INT           = NULL,
    @Arama            NVARCHAR(100) = NULL,
    @Oncelik          NVARCHAR(20)  = NULL,
    @BaslangicTarihi  DATE          = NULL,
    @BitisTarihi      DATE          = NULL,
    @MinUcret         DECIMAL(10,2) = NULL,
    @MaxUcret         DECIMAL(10,2) = NULL,
    @SadeceGecikenler BIT           = 0
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Bugun DATE = CAST(SYSDATETIME() AS DATE);
    DECLARE @Like NVARCHAR(105) = NULL;
    IF @Arama IS NOT NULL AND LTRIM(RTRIM(@Arama)) <> N''
        SET @Like = N'%' + LTRIM(RTRIM(@Arama)) + N'%';

    ;WITH Liste AS
    (
        SELECT
            k.KargoId,
            k.TakipNo,
            s.Sehir,
            s.SubeId,
            s.SubeAdi,
            d.DurumId,
            d.DurumAdi,
            k.AliciAd,
            k.Ucret,
            k.Desi,
            k.Oncelik,
            k.OlusturmaTarihi,
            k.TahminiTeslimTarihi,
            k.TeslimTarihi,
            k.GuncellemeTarihi,
            CASE
                WHEN d.DurumAdi <> N'Teslim Edildi' AND k.TahminiTeslimTarihi < @Bugun THEN N'Gecikti'
                WHEN d.DurumAdi <> N'Teslim Edildi' AND k.TahminiTeslimTarihi = @Bugun THEN N'Bugün Son Gün'
                ELSE N'Zamanında'
            END AS GecikmeDurumu
        FROM dbo.Kargolar k
        INNER JOIN dbo.Subeler s ON s.SubeId = k.SubeId
        INNER JOIN dbo.KargoDurumlari d ON d.DurumId = k.DurumId
    )
    SELECT *
    FROM Liste
    WHERE (@Sehir IS NULL OR @Sehir = N'' OR @Sehir = N'Tümü' OR Sehir = @Sehir)
      AND (@DurumId IS NULL OR @DurumId = 0 OR DurumId = @DurumId)
      AND (@Like IS NULL OR TakipNo LIKE @Like OR AliciAd LIKE @Like)
      AND (@Oncelik IS NULL OR @Oncelik = N'' OR @Oncelik = N'Tümü' OR Oncelik = @Oncelik)
      AND (@BaslangicTarihi IS NULL OR CAST(OlusturmaTarihi AS DATE) >= @BaslangicTarihi)
      AND (@BitisTarihi IS NULL OR CAST(OlusturmaTarihi AS DATE) <= @BitisTarihi)
      AND (@MinUcret IS NULL OR Ucret >= @MinUcret)
      AND (@MaxUcret IS NULL OR Ucret <= @MaxUcret)
      AND (@SadeceGecikenler = 0 OR GecikmeDurumu = N'Gecikti')
    ORDER BY
        CASE GecikmeDurumu WHEN N'Gecikti' THEN 0 WHEN N'Bugün Son Gün' THEN 1 ELSE 2 END,
        TahminiTeslimTarihi ASC,
        GuncellemeTarihi DESC,
        KargoId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KargoEkle
    @TakipNo            NVARCHAR(30),
    @SubeId             INT,
    @DurumId            INT,
    @AliciAd            NVARCHAR(100),
    @Ucret              DECIMAL(10,2),
    @Desi               DECIMAL(6,2),
    @Oncelik            NVARCHAR(20),
    @TahminiTeslimTarihi DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        INSERT INTO dbo.Kargolar
            (TakipNo, SubeId, DurumId, AliciAd, Ucret, Desi, Oncelik, OlusturmaTarihi, TahminiTeslimTarihi, GuncellemeTarihi)
        VALUES
            (@TakipNo, @SubeId, @DurumId, @AliciAd, @Ucret, @Desi, @Oncelik,
             SYSDATETIME(),
             ISNULL(@TahminiTeslimTarihi, DATEADD(DAY, 3, CAST(SYSDATETIME() AS DATE))),
             SYSDATETIME());

        COMMIT TRAN;
        SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniKargoId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KargoGuncelle
    @KargoId            INT,
    @TakipNo            NVARCHAR(30),
    @SubeId             INT,
    @DurumId            INT,
    @AliciAd            NVARCHAR(100),
    @Ucret              DECIMAL(10,2),
    @Desi               DECIMAL(6,2),
    @Oncelik            NVARCHAR(20),
    @TahminiTeslimTarihi DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        UPDATE dbo.Kargolar
        SET TakipNo             = @TakipNo,
            SubeId              = @SubeId,
            DurumId             = @DurumId,
            AliciAd             = @AliciAd,
            Ucret               = @Ucret,
            Desi                = @Desi,
            Oncelik             = @Oncelik,
            TahminiTeslimTarihi = ISNULL(@TahminiTeslimTarihi, TahminiTeslimTarihi),
            GuncellemeTarihi    = SYSDATETIME()
        WHERE KargoId = @KargoId;

        IF @@ROWCOUNT = 0
        BEGIN
            ;THROW 50010, N'Güncellenecek kargo bulunamadı.', 1;
        END

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KargoSil
    @KargoId INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        DELETE FROM dbo.Kargolar WHERE KargoId = @KargoId;

        IF @@ROWCOUNT = 0
        BEGIN
            ;THROW 50011, N'Silinecek kargo bulunamadı.', 1;
        END

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

/* v3.0: Takip detayı + kronolojik log geçmişi (2 sonuç seti) */
CREATE OR ALTER PROCEDURE dbo.sp_KargoTakipDetay
    @TakipNo NVARCHAR(30) = NULL,
    @KargoId INT          = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @BulunanKargoId INT = @KargoId;
    IF @BulunanKargoId IS NULL AND @TakipNo IS NOT NULL AND LTRIM(RTRIM(@TakipNo)) <> N''
        SELECT TOP 1 @BulunanKargoId = KargoId
        FROM dbo.Kargolar
        WHERE TakipNo = LTRIM(RTRIM(@TakipNo));

    DECLARE @Bugun DATE = CAST(SYSDATETIME() AS DATE);

    /* 1. Sonuç seti: kargonun tüm detayları */
    SELECT
        k.KargoId,
        k.TakipNo,
        s.Sehir,
        s.SubeAdi,
        d.DurumAdi,
        k.AliciAd,
        k.Ucret,
        k.Desi,
        k.Oncelik,
        k.OlusturmaTarihi,
        k.TahminiTeslimTarihi,
        k.TeslimTarihi,
        k.GuncellemeTarihi,
        CASE
            WHEN d.DurumAdi <> N'Teslim Edildi' AND k.TahminiTeslimTarihi < @Bugun THEN N'Gecikti'
            WHEN d.DurumAdi <> N'Teslim Edildi' AND k.TahminiTeslimTarihi = @Bugun THEN N'Bugün Son Gün'
            ELSE N'Zamanında'
        END AS GecikmeDurumu
    FROM dbo.Kargolar k
    INNER JOIN dbo.Subeler s ON s.SubeId = k.SubeId
    INNER JOIN dbo.KargoDurumlari d ON d.DurumId = k.DurumId
    WHERE k.KargoId = @BulunanKargoId;

    /* 2. Sonuç seti: kronolojik hareket geçmişi */
    SELECT
        LogId,
        KargoId,
        EskiUcret,
        YeniUcret,
        EskiDurum,
        YeniDurum,
        Islem,
        LogTarihi
    FROM dbo.KargoLog
    WHERE KargoId = @BulunanKargoId
    ORDER BY LogTarihi ASC, LogId ASC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DashboardOzet
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Bugun DATE = CAST(SYSDATETIME() AS DATE);

    SELECT
        (SELECT COUNT(*) FROM dbo.Subeler WHERE AktifMi = 1) AS AktifSubeSayisi,
        (SELECT COUNT(*) FROM dbo.KargoDurumlari) AS DurumSayisi,
        (SELECT COUNT(*) FROM dbo.Kargolar) AS ToplamKargoSayisi,
        (SELECT CAST(ISNULL(SUM(Ucret), 0) AS DECIMAL(18,2)) FROM dbo.Kargolar) AS ToplamCiro,
        (SELECT CAST(AVG(Ucret) AS DECIMAL(10,2)) FROM dbo.Kargolar) AS OrtalamaUcret,
        (SELECT MAX(GuncellemeTarihi) FROM dbo.Kargolar) AS SonGuncelleme,
        (SELECT COUNT(*)
         FROM dbo.Kargolar k
         INNER JOIN dbo.KargoDurumlari d ON d.DurumId = k.DurumId
         WHERE d.DurumAdi <> N'Teslim Edildi'
           AND k.TahminiTeslimTarihi < @Bugun) AS GecikenKargoSayisi,
        (SELECT COUNT(*)
         FROM dbo.Kargolar k
         INNER JOIN dbo.KargoDurumlari d ON d.DurumId = k.DurumId
         WHERE d.DurumAdi = N'Teslim Edildi'
           AND CAST(k.TeslimTarihi AS DATE) = @Bugun) AS BugunTeslimEdilenSayisi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_LogOzeti
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (10)
        LogId,
        KargoId,
        EskiUcret,
        YeniUcret,
        EskiDurum,
        YeniDurum,
        Islem,
        LogTarihi
    FROM dbo.KargoLog
    ORDER BY LogTarihi DESC, LogId DESC;
END
GO

/* v2.0: Şehir özeti SP'si (view üzerinden, v3.0'da korundu) */
CREATE OR ALTER PROCEDURE dbo.sp_SehirRaporu
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Sehir,
        ToplamKargo,
        TeslimEdilen,
        ToplamCiro,
        OrtalamaUcret
    FROM dbo.vw_SehirOzetRaporu
    ORDER BY ToplamCiro DESC, Sehir;
END
GO
