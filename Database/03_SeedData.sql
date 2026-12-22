USE KargoTakipDB;
GO

INSERT INTO dbo.Subeler (SubeAdi, Sehir, AktifMi) VALUES
(N'Merkez Şube',      N'İstanbul', 1),
(N'Kadıköy Şube',     N'İstanbul', 1),
(N'Çankaya Şube',     N'Ankara',   1),
(N'Keçiören Şube',    N'Ankara',   1),
(N'Konak Şube',       N'İzmir',    1),
(N'Bornova Şube',     N'İzmir',    1),
(N'Nilüfer Şube',     N'Bursa',    1),
(N'Muratpaşa Şube',   N'Antalya',  1);
GO

INSERT INTO dbo.KargoDurumlari (DurumAdi) VALUES
(N'Hazırlanıyor'),
(N'Şubede'),
(N'Yolda'),
(N'Dağıtımda'),
(N'Teslim Edildi');
GO

DECLARE @Bugun       DATE = CAST(SYSDATETIME() AS DATE);
DECLARE @Hazirlaniyor INT = (SELECT DurumId FROM dbo.KargoDurumlari WHERE DurumAdi = N'Hazırlanıyor');
DECLARE @Subede       INT = (SELECT DurumId FROM dbo.KargoDurumlari WHERE DurumAdi = N'Şubede');
DECLARE @Yolda        INT = (SELECT DurumId FROM dbo.KargoDurumlari WHERE DurumAdi = N'Yolda');
DECLARE @Dagitimda    INT = (SELECT DurumId FROM dbo.KargoDurumlari WHERE DurumAdi = N'Dağıtımda');
DECLARE @Teslim       INT = (SELECT DurumId FROM dbo.KargoDurumlari WHERE DurumAdi = N'Teslim Edildi');

DECLARE @IstMerkez INT = (SELECT SubeId FROM dbo.Subeler WHERE SubeAdi = N'Merkez Şube' AND Sehir = N'İstanbul');
DECLARE @IstKadikoy INT = (SELECT SubeId FROM dbo.Subeler WHERE SubeAdi = N'Kadıköy Şube' AND Sehir = N'İstanbul');
DECLARE @AnkCankaya INT = (SELECT SubeId FROM dbo.Subeler WHERE SubeAdi = N'Çankaya Şube' AND Sehir = N'Ankara');
DECLARE @AnkKecioren INT = (SELECT SubeId FROM dbo.Subeler WHERE SubeAdi = N'Keçiören Şube' AND Sehir = N'Ankara');
DECLARE @IzmKonak INT = (SELECT SubeId FROM dbo.Subeler WHERE SubeAdi = N'Konak Şube' AND Sehir = N'İzmir');
DECLARE @IzmBornova INT = (SELECT SubeId FROM dbo.Subeler WHERE SubeAdi = N'Bornova Şube' AND Sehir = N'İzmir');
DECLARE @BurNilufer INT = (SELECT SubeId FROM dbo.Subeler WHERE SubeAdi = N'Nilüfer Şube' AND Sehir = N'Bursa');
DECLARE @AntMuratpasa INT = (SELECT SubeId FROM dbo.Subeler WHERE SubeAdi = N'Muratpaşa Şube' AND Sehir = N'Antalya');

/* v3.0: Gerçekçi tarihli seed verileri
   - 3 gecikmiş (teslim edilmemiş, TahminiTeslimTarihi < bugün)
   - 3 bugün son gün (teslim edilmemiş, TahminiTeslimTarihi = bugün)
   - 2 bugün teslim edilmiş, 2 geçmişte teslim edilmiş
   - kalanlar zamanında */
INSERT INTO dbo.Kargolar
    (TakipNo, SubeId, DurumId, AliciAd, Ucret, Desi, Oncelik, OlusturmaTarihi, TahminiTeslimTarihi, TeslimTarihi, GuncellemeTarihi)
VALUES
(N'KT-2026-0001', @IstMerkez,   @Teslim,      N'Ayşe Yılmaz',     145.00, 2.50, N'Standart',    DATEADD(DAY, -6, SYSDATETIME()), DATEADD(DAY, -3, @Bugun), DATEADD(HOUR, -48, SYSDATETIME()), DATEADD(HOUR, -48, SYSDATETIME())),
(N'KT-2026-0002', @IstMerkez,   @Yolda,       N'Mehmet Demir',     89.50, 1.20, N'Ekspres',     DATEADD(DAY, -5, SYSDATETIME()), DATEADD(DAY, -2, @Bugun), NULL,                        DATEADD(HOUR, -12, SYSDATETIME())),
(N'KT-2026-0003', @IstKadikoy,  @Dagitimda,   N'Elif Kaya',       120.00, 3.00, N'Kırılabilir', DATEADD(DAY, -4, SYSDATETIME()), @Bugun,                 NULL,                        DATEADD(HOUR, -3,  SYSDATETIME())),
(N'KT-2026-0004', @IstKadikoy,  @Hazirlaniyor,N'Can Arslan',       65.00, 0.80, N'Standart',    DATEADD(DAY, -1, SYSDATETIME()), DATEADD(DAY,  2, @Bugun), NULL,                        DATEADD(HOUR, -1,  SYSDATETIME())),
(N'KT-2026-0005', @AnkCankaya,  @Subede,      N'Zeynep Çelik',    210.75, 4.25, N'Ekspres',     DATEADD(DAY, -4, SYSDATETIME()), DATEADD(DAY, -1, @Bugun), NULL,                        DATEADD(HOUR, -6,  SYSDATETIME())),
(N'KT-2026-0006', @AnkCankaya,  @Teslim,      N'Burak Şahin',      55.00, 1.00, N'Standart',    DATEADD(DAY, -3, SYSDATETIME()), @Bugun,                 DATEADD(HOUR, -2, SYSDATETIME()), DATEADD(HOUR, -2, SYSDATETIME())),
(N'KT-2026-0007', @AnkKecioren, @Yolda,       N'Deniz Aydın',     175.25, 2.75, N'Kırılabilir', DATEADD(DAY, -3, SYSDATETIME()), @Bugun,                 NULL,                        DATEADD(HOUR, -20, SYSDATETIME())),
(N'KT-2026-0008', @IzmKonak,    @Dagitimda,   N'Selin Koç',        98.00, 1.50, N'Standart',    DATEADD(DAY, -2, SYSDATETIME()), DATEADD(DAY,  1, @Bugun), NULL,                        DATEADD(HOUR, -5,  SYSDATETIME())),
(N'KT-2026-0009', @IzmKonak,    @Hazirlaniyor,N'Emre Yıldız',     132.50, 2.00, N'Ekspres',     DATEADD(DAY, -1, SYSDATETIME()), DATEADD(DAY,  3, @Bugun), NULL,                        DATEADD(HOUR, -2,  SYSDATETIME())),
(N'KT-2026-0010', @IzmBornova,  @Teslim,      N'Gizem Öztürk',     77.90, 0.60, N'Standart',    DATEADD(DAY, -5, SYSDATETIME()), DATEADD(DAY, -2, @Bugun), DATEADD(HOUR, -5, SYSDATETIME()), DATEADD(HOUR, -5, SYSDATETIME())),
(N'KT-2026-0011', @BurNilufer,  @Subede,      N'Ahmet Kara',      160.00, 3.40, N'Ekspres',     DATEADD(DAY, -4, SYSDATETIME()), DATEADD(DAY, -1, @Bugun), NULL,                        DATEADD(HOUR, -8,  SYSDATETIME())),
(N'KT-2026-0012', @AntMuratpasa,@Yolda,       N'Merve Aslan',     245.00, 5.00, N'Kırılabilir', DATEADD(DAY, -2, SYSDATETIME()), DATEADD(DAY,  2, @Bugun), NULL,                        DATEADD(HOUR, -15, SYSDATETIME())),
(N'KT-2026-0013', @IstMerkez,   @Dagitimda,   N'Burcu Şimşek',    112.00, 1.80, N'Standart',    DATEADD(DAY, -3, SYSDATETIME()), @Bugun,                 NULL,                        DATEADD(HOUR, -4,  SYSDATETIME())),
(N'KT-2026-0014', @BurNilufer,  @Teslim,      N'Serdar Koç',      189.00, 2.90, N'Ekspres',     DATEADD(DAY, -4, SYSDATETIME()), DATEADD(DAY, -1, @Bugun), DATEADD(DAY, -1, SYSDATETIME()), DATEADD(DAY, -1, SYSDATETIME()));
GO
