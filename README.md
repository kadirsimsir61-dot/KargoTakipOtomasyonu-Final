# Kargo ve Teslimat Takip Otomasyonu

MSSQL + C# WinForms (.NET Framework 4.8) ile geliştirilmiş, tek ekranlı ve sunuma hazır bir kargo/teslimat takip uygulaması.

## Özellikler
- **Tek ekran**: Top Bar, sol menü, 8 modern KPI kartı, işlem formu, arama/filtre çubuğu, JOIN'li kargo listesi ve altta SP/Log durum şeridi.
- **Tema**: Tek tıkla geçiş yapılabilen **Koyu** (antrasit/lacivert + elektrik turuncu/camgöbeği) ve **Açık** (beyaz/açık gri + lacivert/turuncu) çift tema.
- **Veritabanı**: `KargoTakipDB` (3NF, PK/FK, UNIQUE, CHECK, index).
- **Güvenlik/Mimari**: C# tarafında inline SQL yok; tüm işlemler `Stored Procedure` üzerinden (`CommandType.StoredProcedure`). Bağlantı dizesi sadece `App.config` içindeki `KargoDB` alanında.
- **İş kuralları**: `trg_Kargolar_Kontrol` trigger'ı ücret `<= 0` olduğunda `THROW 50001` ile işlemi geri alır; ücret/durum güncellemelerinde `KargoLog` tablosuna kayıt yazar.
- **Kullanıcı deneyimi**: Şehir filtresi şubeleri ve listeyi günceller, grid satır seçimi formu doldurur, seçimsiz güncelleme/silme uyarısı, silme onayı ve `try/catch` ile kullanıcı dostu hata mesajları.

## v2.0 Güncellemeleri

- **Veritabanı**
  - `Kargolar` tablosuna `Desi` (`DECIMAL(6,2)`, varsayılan `1.00`, `CHECK Desi > 0`) ve `Oncelik` (`NVARCHAR(20)`, varsayılan `N'Standart'`, izinli değerler: `Standart`, `Ekspres`, `Kırılabilir`) alanları eklendi.
  - Yeni view: `dbo.vw_SehirOzetRaporu` — şehir bazında `ToplamKargo`, `TeslimEdilen`, `ToplamCiro`, `OrtalamaUcret` hesaplar.
  - Trigger `trg_Kargolar_Kontrol` artık `AFTER INSERT, UPDATE, DELETE`: `Ucret <= 0` için `THROW 50001`, `Desi <= 0` için `THROW 50002`; `DELETE` işleminde silinen kargonun son durum/ücreti `Islem = N'Silme'` olarak loglanır.
  - `sp_KargoListele` artık `@Sehir`, `@DurumId`, `@Arama` parametrelerini destekler ve `Desi`, `Oncelik` sütunlarını döndürür.
  - `sp_KargoEkle` / `sp_KargoGuncelle` `@Desi`, `@Oncelik` parametrelerini alır.
  - Yeni SP: `sp_SehirRaporu` (view üzerinden şehir özeti).
  - `sp_DashboardOzet` artık `ToplamKargoSayisi` ve `ToplamCiro` döndürür.
  - Seed verileri Desi/Öncelik alanlarıyla güncellendi; `IX_Kargolar_Oncelik` indexi eklendi.
  - **Mimari korundu:** C# tarafında inline SQL yok, tüm çağrılar `CommandType.StoredProcedure`, bağlantı dizesi yalnızca `App.config` > `KargoDB`.

- **Arayüz (tek ekran, koyu lacivert/turuncu tema korundu)**
  - Sol menüye **Şehir Raporu** sekmesi eklendi (`sp_SehirRaporu` sonucunu grid'de gösterir).
  - Üst form alanına **Desi** ve **Öncelik** girdileri eklendi; grid satır seçiminde bu alanlar da doldurulur.
  - Grid üstüne canlı arama/filtre çubuğu eklendi: Takip No / Alıcı Adı arama, Durum filtresi (Tümü + durumlar), Ara, Filtreleri Sıfırla.
  - **CSV Dışa Aktar** eklendi: açık tablo (Kargolar / Loglar / Şehir Raporu) `SaveFileDialog` ile UTF-8 CSV olarak kaydedilir.
  - Durum hücresi koşullu renklendirildi: Teslim Edildi = yeşil, Dağıtımda = turuncu, Yolda = açık mavi, Şubede = sarı, Hazırlanıyor = gri.
  - KPI kartları 6'ya çıkarıldı: Aktif Şube Sayısı, Durum Sayısı, **Toplam Kargo Sayısı**, **Toplam Ciro (₺)**, Ortalama Ücret, Son Güncelleme.
  - `HataMesaji` metodu 50002 (Desi) trigger hatası için kullanıcı dostu Türkçe mesajla güncellendi.
  - UI yerleşim/taşma (clipping/overflow) hataları giderildi: başlık, KPI, işlem ve filtre panelleri ile grid sütun hizalaması düzenlendi.

## v3.0 Final Güncellemeleri

- **Veritabanı — Tarih & Gecikme Yönetimi**
  - `Kargolar` tablosuna 3 yeni alan eklendi:
    - `OlusturmaTarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()`
    - `TahminiTeslimTarihi DATE NOT NULL DEFAULT DATEADD(DAY, 3, CAST(SYSDATETIME() AS DATE))`
    - `TeslimTarihi DATETIME2(0) NULL`
  - Yeni indexler: `IX_Kargolar_OlusturmaTarihi`, `IX_Kargolar_TahminiTeslimTarihi`.
  - `trg_Kargolar_Kontrol` genişletildi: durum **`Teslim Edildi`** olduğunda ve `TeslimTarihi` boşsa `SYSDATETIME()` ile otomatik doldurur; başka bir duruma geçildiğinde `TeslimTarihi = NULL` yapar. `Ucret <= 0` → `THROW 50001`, `Desi <= 0` → `THROW 50002` ve `INSERT/UPDATE/DELETE` loglama korundu.
  - `sp_KargoListele` yeni parametreler aldı: `@Oncelik`, `@BaslangicTarihi DATE`, `@BitisTarihi DATE`, `@MinUcret`, `@MaxUcret`, `@SadeceGecikenler BIT = 0`; `OlusturmaTarihi`, `TahminiTeslimTarihi`, `TeslimTarihi` ve hesaplanan `GecikmeDurumu` (`'Gecikti'`, `'Bugün Son Gün'`, `'Zamanında'`) sütunlarını döndürür. Geciken kayıtlar önce sıralanır.
  - `sp_KargoEkle` / `sp_KargoGuncelle` `@TahminiTeslimTarihi DATE = NULL` parametresini destekler.
  - Yeni SP: `sp_KargoTakipDetay (@TakipNo, @KargoId)` — 2 sonuç seti döndürür: (1) kargo detayı + `GecikmeDurumu`, (2) kronolojik `KargoLog` hareket geçmişi.
  - `sp_DashboardOzet` artık `GecikenKargoSayisi` ve `BugunTeslimEdilenSayisi` döndürür.
  - `03_SeedData.sql` gerçekçi gecikmiş / bugün son gün / teslim edilmiş tarihlerle güncellendi (14 kargo, 8 şube).
  - **Mimari korundu:** C# tarafında inline SQL yok, tüm çağrılar `CommandType.StoredProcedure`, bağlantı dizesi yalnızca `App.config` > `KargoDB`.

- **Arayüz — Çift Tema, Gecikme Takibi ve Gelişmiş Arama**
  - Top Bar: **Kargo ve Teslimat Takip v3.0 — Final** başlığı, `🌙 Koyu Tema / ☀️ Açık Tema` tek tık tema değiştirme düğmesi ve `🔍 Özel Arama & Kargo Sorgula` düğmesi.
  - `Tema.cs` anında Koyu/Açık tema geçişi sağlar: form, paneller, butonlar, KPI kartları, TextBox/ComboBox/DateTimePicker, sekmeler ve DataGridView yeniden boyanır.
  - Sol menüye **Geciken Kargolar** sekmesi eklendi (`@SadeceGecikenler = 1`, kırmızı arka plan vurgusu). Mevcut **Kargo Ekranı**, **Şehir Raporu**, **SP / Log Özeti** ve **Yenile** korundu.
  - KPI kartları 8'e çıkarıldı ve ince renkli üst şerit eklendi: **Geciken Kargo** kartı gecikme varsa kırmızıya döner; **Bugün Teslim Edilen** eklendi.
  - Kargo işlem formuna **Tahmini Teslim Tarihi** `DateTimePicker` eklendi; satır seçiminde doldurulur ve `sp_KargoEkle`/`sp_KargoGuncelle` ile kaydedilir.
  - Grid'e `Oluşturma`, `Tahmini Teslim`, `Teslim Tarihi` ve `Gecikme Durumu` sütunları eklendi: `Gecikti` = kırmızı, `Bugün Son Gün` = sarı, `Zamanında` = yeşil. Taşma/ clipping önlemek için sütun genişlikleri orantılı ayarlandı.
  - Yeni `GelismisAramaForm.cs` (2 sekmeli):
    - **Gelişmiş Filtreleme**: Takip No/Alıcı, Şehir, Durum, Öncelik, Başlangıç/Bitiş `DateTimePicker` + aktif `CheckBox`, Min/Max Ücret, Sadece Gecikenler; "Önizle" ve **"Filtreyi Uygula"** ana grid'i `sp_KargoListele` üzerinden günceller.
    - **Hızlı Takip No Sorgula (Zaman Çizelgesi)**: `sp_KargoTakipDetay` ile detay kartı + kronolojik `KargoLog` tablosu.
  - Ana grid'de bir satıra **çift tıklamak** ilgili kargonun Takip Detay / Zaman Çizelgesi sekmesini doğrudan açar.
  - Sürüm bilgisi `3.0.0.0` olarak güncellendi (`AssemblyInfo.cs`, `KargoTakip.csproj`).

## Ekran Görüntüleri
<img width="1919" height="1050" alt="image" src="https://github.com/user-attachments/assets/4a807a56-7e89-4b2c-8671-e730d1d50948" />
<img width="1917" height="1052" alt="image" src="https://github.com/user-attachments/assets/7bb2eb47-b4d3-4369-8a8c-8a11178755ff" />
<img width="1916" height="1051" alt="image" src="https://github.com/user-attachments/assets/7efaddc8-d022-49c5-9ce0-02a25674ad12" />
<img width="1919" height="1054" alt="image" src="https://github.com/user-attachments/assets/3de9bdc8-8b23-4407-baba-bdf733d78614" />
## Proje Yapısı
```
KargoTakip/
├─ App.config
├─ Program.cs
├─ Db.cs
├─ Tema.cs
├─ MainForm.cs
├─ MainForm.Ui.cs
├─ MainForm.Ozet.cs
├─ GelismisAramaForm.cs
├─ KargoTakip.csproj
├─ Kurulum.cmd
├─ README.md
├─ docs/
│  ├─ gorsel-1.png
│  ├─ gorsel-2.png
│  └─ gorsel-3.png
├─ Properties/
│  └─ AssemblyInfo.cs
└─ Database/
   ├─ 00_RunAll.sql
   ├─ 01_CreateDatabase.sql
   ├─ 02_Tables.sql
   ├─ 03_SeedData.sql
   ├─ 04_StoredProcedures.sql
   ├─ 05_Trigger.sql
   └─ 06_DemoLog.sql
```

## Kurulum (Veritabanı)

### Seçenek A — Tek tık (önerilen)
1. SQL Server yüklü ve varsayılan `localhost` örneği erişilebilir olsun.
2. Proje kökünde `Kurulum.cmd` dosyasını çift tıklayın.
3. Script sırasıyla `01..06` dosyalarını `sqlcmd` ile çalıştırır.

> Farklı bir sunucu kullanıyorsanız `Kurulum.cmd` içindeki `SERVER` değişkenini düzenleyin.

### Seçenek B — SSMS ile
1. SSMS'te `Database/00_RunAll.sql` dosyasını açın.
2. **Query -> SQLCMD Mode**'u açın.
3. Çalıştırın (00 script'i 01-06 dosyalarını sırayla dahil eder).

### Seçenek C — Manuel
`Database/` altındaki scriptleri sırayla çalıştırın:
`01_CreateDatabase.sql` → `02_Tables.sql` → `03_SeedData.sql` → `04_StoredProcedures.sql` → `05_Trigger.sql` → `06_DemoLog.sql`

## Çalıştırma (Uygulama)
1. `KargoTakip.csproj` dosyasını Visual Studio ile açın.
2. Gerekirse `App.config` içindeki bağlantı dizesini kendi SQL Server örneğinize göre düzenleyin:
   ```xml
   <connectionStrings>
     <add name="KargoDB"
          connectionString="Server=localhost;Database=KargoTakipDB;Trusted_Connection=True;TrustServerCertificate=True;"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
3. Derleyip çalıştırın (`F5`).

## Veritabanı Tasarımı (Özet)
- **Subeler**: `SubeId (PK)`, `SubeAdi`, `Sehir`, `AktifMi`, `UNIQUE(SubeAdi, Sehir)`, `IX_Subeler_Sehir`
- **KargoDurumlari**: `DurumId (PK)`, `DurumAdi (UNIQUE)` (Hazırlanıyor, Şubede, Yolda, Dağıtımda, Teslim Edildi)
- **Kargolar**: `KargoId (PK)`, `TakipNo (UNIQUE)`, `SubeId (FK)`, `DurumId (FK)`, `AliciAd`, `Ucret (CHECK > 0)`, `Desi (CHECK > 0)`, `Oncelik`, `OlusturmaTarihi`, `TahminiTeslimTarihi`, `TeslimTarihi`, `GuncellemeTarihi`; indexler: `IX_Kargolar_SubeId`, `IX_Kargolar_DurumId`, `IX_Kargolar_GuncellemeTarihi`, `IX_Kargolar_Oncelik`, `IX_Kargolar_OlusturmaTarihi`, `IX_Kargolar_TahminiTeslimTarihi`
- **KargoLog**: `LogId (PK)`, `KargoId`, `EskiUcret`, `YeniUcret`, `EskiDurum`, `YeniDurum`, `Islem`, `LogTarihi` (**FK yok** — kargo silinse bile log kalır)

## Stored Procedure'ler
- `sp_SehirListele` — Aktif şehirleri listeler
- `sp_SubeListele (@Sehir)` — Şehre göre şubeleri listeler (opsiyonel filtre)
- `sp_DurumListele` — Durumları listeler
- `sp_KargoListele (@Sehir, @DurumId, @Arama, @Oncelik, @BaslangicTarihi, @BitisTarihi, @MinUcret, @MaxUcret, @SadeceGecikenler)` — Şube + Durum JOIN'li kargo listesi ve `GecikmeDurumu`
- `sp_KargoEkle (@TahminiTeslimTarihi)` — Yeni kargo ekler
- `sp_KargoGuncelle (@TahminiTeslimTarihi)` — Kargo günceller
- `sp_KargoSil` — Kargo siler
- `sp_KargoTakipDetay (@TakipNo, @KargoId)` — Kargo detayı + kronolojik `KargoLog` (2 sonuç seti)
- `sp_DashboardOzet` — KPI özet (şube/durum/kargo sayısı, ciro, ortalama ücret, geciken sayısı, bugün teslim edilen sayısı, son güncelleme)
- `sp_SehirRaporu` — `vw_SehirOzetRaporu` üzerinden şehir özeti
- `sp_LogOzeti` — Son 10 log kaydı

## Trigger
- `trg_Kargolar_Kontrol` (`AFTER INSERT, UPDATE, DELETE` on `Kargolar`)
  - `Ucret <= 0` ise: `THROW 50001, 'Ücret 0 veya negatif olamaz. İşlem geri alındı.', 1`
  - `Desi <= 0` ise: `THROW 50002, 'Desi 0 veya negatif olamaz. İşlem geri alındı.', 1`
  - Durum `Teslim Edildi` olduğunda `TeslimTarihi` NULL ise `SYSDATETIME()` atar; başka duruma geçince `TeslimTarihi`'ni temizler.
  - `INSERT`, `UPDATE` ve `DELETE` işlemlerinde `KargoLog`'a kayıt yazar (silinen kargonun logu korunur).

## Ekran Kullanımı
- **Top Bar**: `🌙 Koyu Tema / ☀️ Açık Tema` ile tek tıkta tema değiştirin; `🔍 Özel Arama & Kargo Sorgula` ile gelişmiş arama penceresini açın.
- **Geciken Kargolar**: Sol menüden gecikmiş kargoların kırmızı vurgulu listesini görüntüleyin.
- **Şehir filtresi**: Şehir seçildiğinde şube listesi ve kargo grid'i filtrelenir.
- **Ekle**: Alıcı/ücret/desi/öncelik ve **Tahmini Teslim Tarihi** girip şube+durum seçerek yeni kargo oluşturur (takip no otomatik üretilir).
- **Güncelle/Sil**: Grid'den satır seçin; seçim yoksa uyarı verilir. Silme öncesi onay istenir. Durumu `Teslim Edildi` yapınca `TeslimTarihi` tetikleyici ile otomatik dolar.
- **Zaman Çizelgesi**: Grid'de bir satıra çift tıklayın veya Özel Arama penceresinde Takip No girip **Sorgula**'ya basın; detay kartı ve kronolojik `KargoLog` tablosu açılır.
- **Gelişmiş Filtreleme**: Kriterleri seçip **Filtreyi Uygula** ile ana grid'i güncelleyin (önizleme ayrıca aynı SP sonucunu gösterir).
- **SP / Log Özeti** ve **Yenile**: Alt şeritte son log görünür; menüden tüm veriler ve KPI kartları tazelenir.

## Notlar
- Uygulama `.NET Framework 4.8` WinForms içindir; Visual Studio 2019+ veya uygun Build Tools ile derlenir.
- Varsayılan SQL Server örneği: `localhost` (`App.config` > `KargoDB`).
