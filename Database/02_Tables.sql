USE KargoTakipDB;
GO

/* v3.0: View bağımlılığını kaldır, mevcut yapıyı sıfırdan oluştur */
IF OBJECT_ID(N'dbo.vw_SehirOzetRaporu', N'V') IS NOT NULL DROP VIEW dbo.vw_SehirOzetRaporu;
IF OBJECT_ID(N'dbo.KargoLog', N'U') IS NOT NULL DROP TABLE dbo.KargoLog;
IF OBJECT_ID(N'dbo.Kargolar', N'U') IS NOT NULL DROP TABLE dbo.Kargolar;
IF OBJECT_ID(N'dbo.KargoDurumlari', N'U') IS NOT NULL DROP TABLE dbo.KargoDurumlari;
IF OBJECT_ID(N'dbo.Subeler', N'U') IS NOT NULL DROP TABLE dbo.Subeler;
GO

CREATE TABLE dbo.Subeler
(
    SubeId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Subeler PRIMARY KEY,
    SubeAdi  NVARCHAR(100)     NOT NULL,
    Sehir    NVARCHAR(50)      NOT NULL,
    AktifMi  BIT               NOT NULL CONSTRAINT DF_Subeler_AktifMi DEFAULT (1),
    CONSTRAINT UQ_Subeler_SubeAdi_Sehir UNIQUE (SubeAdi, Sehir)
);
GO

CREATE TABLE dbo.KargoDurumlari
(
    DurumId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KargoDurumlari PRIMARY KEY,
    DurumAdi NVARCHAR(50)      NOT NULL CONSTRAINT UQ_KargoDurumlari_DurumAdi UNIQUE
);
GO

CREATE TABLE dbo.Kargolar
(
    KargoId             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kargolar PRIMARY KEY,
    TakipNo             NVARCHAR(30)      NOT NULL CONSTRAINT UQ_Kargolar_TakipNo UNIQUE,
    SubeId              INT               NOT NULL,
    DurumId             INT               NOT NULL,
    AliciAd             NVARCHAR(100)     NOT NULL,
    Ucret               DECIMAL(10,2)     NOT NULL,
    Desi                DECIMAL(6,2)      NOT NULL CONSTRAINT DF_Kargolar_Desi DEFAULT (1.00),
    Oncelik             NVARCHAR(20)      NOT NULL CONSTRAINT DF_Kargolar_Oncelik DEFAULT (N'Standart'),
    OlusturmaTarihi     DATETIME2(0)      NOT NULL CONSTRAINT DF_Kargolar_OlusturmaTarihi DEFAULT (SYSDATETIME()),
    TahminiTeslimTarihi DATE              NOT NULL CONSTRAINT DF_Kargolar_TahminiTeslimTarihi DEFAULT (DATEADD(DAY, 3, CAST(SYSDATETIME() AS DATE))),
    TeslimTarihi        DATETIME2(0)      NULL,
    GuncellemeTarihi    DATETIME2(0)      NOT NULL CONSTRAINT DF_Kargolar_GuncellemeTarihi DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Kargolar_Subeler FOREIGN KEY (SubeId) REFERENCES dbo.Subeler(SubeId),
    CONSTRAINT FK_Kargolar_Durumlar FOREIGN KEY (DurumId) REFERENCES dbo.KargoDurumlari(DurumId),
    CONSTRAINT CK_Kargolar_Ucret CHECK (Ucret > 0),
    CONSTRAINT CK_Kargolar_Desi CHECK (Desi > 0),
    CONSTRAINT CK_Kargolar_Oncelik CHECK (Oncelik IN (N'Standart', N'Ekspres', N'Kırılabilir'))
);
GO

CREATE TABLE dbo.KargoLog
(
    LogId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KargoLog PRIMARY KEY,
    KargoId    INT               NOT NULL,
    EskiUcret  DECIMAL(10,2)     NULL,
    YeniUcret  DECIMAL(10,2)     NULL,
    EskiDurum  NVARCHAR(50)      NULL,
    YeniDurum  NVARCHAR(50)      NULL,
    Islem      NVARCHAR(30)      NOT NULL,
    LogTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_KargoLog_LogTarihi DEFAULT (SYSDATETIME())
);
GO

CREATE INDEX IX_Kargolar_SubeId ON dbo.Kargolar(SubeId);
CREATE INDEX IX_Kargolar_DurumId ON dbo.Kargolar(DurumId);
CREATE INDEX IX_Kargolar_GuncellemeTarihi ON dbo.Kargolar(GuncellemeTarihi DESC);
CREATE INDEX IX_Kargolar_Oncelik ON dbo.Kargolar(Oncelik);
CREATE INDEX IX_Kargolar_TahminiTeslimTarihi ON dbo.Kargolar(TahminiTeslimTarihi);
CREATE INDEX IX_Kargolar_OlusturmaTarihi ON dbo.Kargolar(OlusturmaTarihi DESC);
CREATE INDEX IX_Subeler_Sehir ON dbo.Subeler(Sehir);
CREATE INDEX IX_KargoLog_KargoId_LogTarihi ON dbo.KargoLog(KargoId, LogTarihi DESC);
GO

/* v2.0: Şehir bazlı özet raporu view'ı (v3.0'da korundu) */
CREATE VIEW dbo.vw_SehirOzetRaporu
AS
SELECT
    s.Sehir,
    COUNT(k.KargoId) AS ToplamKargo,
    SUM(CASE WHEN d.DurumAdi = N'Teslim Edildi' THEN 1 ELSE 0 END) AS TeslimEdilen,
    ISNULL(SUM(k.Ucret), 0) AS ToplamCiro,
    ISNULL(AVG(k.Ucret), 0) AS OrtalamaUcret
FROM dbo.Subeler s
LEFT JOIN dbo.Kargolar k ON k.SubeId = s.SubeId
LEFT JOIN dbo.KargoDurumlari d ON d.DurumId = k.DurumId
GROUP BY s.Sehir;
GO
