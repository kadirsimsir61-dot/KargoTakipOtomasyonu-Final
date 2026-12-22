using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KargoTakip
{
    public partial class MainForm
    {
        // Root
        private Panel pnlRoot;
        private Panel pnlTopBar;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlFooter;

        // Top Bar
        private Label lblTopBaslik;
        private Label lblTopAlt;
        private Label lblDbBadge;
        private Label lblSaat;
        private Button btnTemaToggle;
        private Button btnOzelArama;
        private Timer tmrSaat;

        // Sidebar
        private Button btnMenuKargo;
        private Button btnMenuGeciken;
        private Button btnMenuLog;
        private Button btnMenuRapor;
        private Button btnMenuYenile;
        private Label lblSidebarAlt;

        // Header
        private Panel pnlHeader;
        private Label lblAltBaslik;
        private Label lblDurum;
        private ToolTip tipAna;

        // KPI (eşit 6 sütun, tek satır)
        private Panel pnlKpiBar;
        private Panel pnlKpiSube, pnlKpiDurum, pnlKpiToplam, pnlKpiGeciken, pnlKpiCiro, pnlKpiUcret;
        private Label lblKpiSubeBaslik, lblKpiSubeDeger;
        private Label lblKpiDurumBaslik, lblKpiDurumDeger;
        private Label lblKpiToplamBaslik, lblKpiToplamDeger;
        private Label lblKpiGecikenBaslik, lblKpiGecikenDeger;
        private Label lblKpiCiroBaslik, lblKpiCiroDeger;
        private Label lblKpiUcretBaslik, lblKpiUcretDeger;

        // Form
        private Panel pnlForm;
        private Label lblFormBaslik;
        private Label lblSehir;
        private ComboBox cmbSehir;
        private Label lblSube;
        private ComboBox cmbSube;
        private Label lblDurumSec;
        private ComboBox cmbDurum;
        private Label lblAlici;
        private TextBox txtAlici;
        private Label lblUcret;
        private TextBox txtUcret;
        private Label lblDesi;
        private TextBox txtDesi;
        private Label lblOncelik;
        private ComboBox cmbOncelik;
        private Label lblTahminiTeslim;
        private DateTimePicker dtpTahminiTeslim;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;

        // Filtre
        private Panel pnlFiltre;
        private TextBox txtArama;
        private Button btnAra;
        private ComboBox cmbDurumFiltre;
        private ComboBox cmbOncelikFiltre;
        private Button btnFiltreSifirla;
        private Button btnCsv;

        // Gövde: sol liste + sağ canlı takip
        private TableLayoutPanel tblBody;
        private Panel pnlGrid;
        private Label lblGridBaslik;
        private DataGridView gridKargolar;

        private Panel pnlTakip;
        private Label lblTakipBaslik;
        private Label lblTakipSube;
        private Panel pnlTimeline;
        private Panel pnlTimelineIcerik;
        private Panel pnlOzet;
        private Label lblOzetCikis;
        private Label lblOzetAlici;
        private Label lblOzetUcretDesi;
        private Label lblOzetTeslim;
        private Label lblOzetGecikme;

        // Footer
        private Label lblSpDurum;
        private Label lblSonIslem;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1360, 860);
            this.Name = "MainForm";
            this.Text = "Kargo ve Teslimat Takip Otomasyonu v3.0 — Final Sürüm [Yönetici Paneli]";
            this.Load += new EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
        }

        private void UiOlustur()
        {
            pnlRoot = new Panel { Dock = DockStyle.Fill, BackColor = Tema.ArkaPlan, Tag = "Kok" };
            this.Controls.Add(pnlRoot);
            tipAna = new ToolTip();

            /* ---------------- 1) ÜST ARAÇ ÇUBUĞU (~64px) ---------------- */
            pnlTopBar = new Panel { Dock = DockStyle.Top, Height = 64, Tag = "TopBar" };
            var topTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent,
                Tag = "Transparent"
            };
            topTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            topTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            topTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 500F));
            topTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var pnlMarka = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Tag = "Transparent", Margin = Padding.Empty };
            lblTopAlt = new Label
            {
                Text = "Kurumsal Dağıtım Otomasyonu",
                Font = Tema.KucukFont,
                Tag = "Fore:YaziSoluk",
                AutoSize = false,
                Height = 20,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(17, 0, 0, 0),
                BackColor = Color.Transparent
            };
            lblTopBaslik = new Label
            {
                Text = "KARGO TAKİP v3.0",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Tag = "Fore:Vurgu",
                AutoSize = false,
                Height = 30,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(16, 8, 0, 0),
                BackColor = Color.Transparent
            };
            pnlMarka.Controls.Add(lblTopAlt);
            pnlMarka.Controls.Add(lblTopBaslik);

            var flpDurum = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Tag = "Transparent",
                Margin = Padding.Empty,
                Padding = new Padding(6, 18, 0, 0)
            };
            lblDbBadge = new Label
            {
                Text = "● MSSQL Bağlı | 0 Aktif Gönderi",
                Font = Tema.RozetFont,
                Tag = "Rozet:Basarili",
                AutoSize = true,
                MinimumSize = new Size(10, 26),
                Padding = new Padding(5, 0, 5, 0),
                Margin = new Padding(0, 0, 14, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            Tema.RozetAyarla(lblDbBadge, "Basarili");
            lblSaat = new Label
            {
                Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                Tag = "Fore:YaziSoluk",
                AutoSize = false,
                Width = 120,
                MinimumSize = new Size(10, 26),
                Padding = new Padding(3, 0, 3, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            flpDurum.Controls.Add(lblDbBadge);
            flpDurum.Controls.Add(lblSaat);
            tmrSaat = new Timer { Interval = 1000 };
            tmrSaat.Tick += (s, e) => lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            tmrSaat.Start();

            btnOzelArama = new Button
            {
                Text = "🔍 Özel Arama & Kargo Sorgula (Gelişmiş)",
                Width = 310,
                Height = 36,
                Margin = new Padding(0, 13, 12, 0)
            };
            Tema.ButtonAyarla(btnOzelArama, "OzelArama");
            btnTemaToggle = new Button
            {
                Text = "☀️ Açık Temaya Geç",
                Width = 160,
                Height = 36,
                Margin = new Padding(0, 13, 8, 0)
            };
            Tema.ButtonAyarla(btnTemaToggle, "Tema");

            var flpTopSag = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Tag = "Transparent",
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            flpTopSag.Controls.Add(btnTemaToggle);
            flpTopSag.Controls.Add(btnOzelArama);

            topTable.Controls.Add(pnlMarka, 0, 0);
            topTable.Controls.Add(flpDurum, 1, 0);
            topTable.Controls.Add(flpTopSag, 2, 0);
            pnlTopBar.Controls.Add(topTable);
            pnlTopBar.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, Tag = "Accent:Vurgu" });

            /* ---------------- 2) SOL MENÜ (~215px) ---------------- */
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 215, Tag = "Sidebar", BackColor = Tema.Sidebar };

            var lblMenuBaslik = new Label
            {
                Text = "YÖNETİM MENÜSÜ",
                Font = Tema.KpiBaslikFont,
                Tag = "Fore:YaziSoluk",
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(18, 0, 0, 8),
                BackColor = Color.Transparent
            };
            var pnlMenu = new Panel
            {
                Dock = DockStyle.Top,
                Height = 276,
                BackColor = Color.Transparent,
                Tag = "Transparent",
                Padding = new Padding(0, 6, 0, 0)
            };
            btnMenuKargo = new Button { Text = "Kargo Ekranı", Dock = DockStyle.Top };
            btnMenuGeciken = new Button { Text = "Gecikenler", Dock = DockStyle.Top };
            btnMenuRapor = new Button { Text = "Şehir Özet Raporu (View)", Dock = DockStyle.Top };
            btnMenuLog = new Button { Text = "SP / Log İşlemleri", Dock = DockStyle.Top };
            btnMenuYenile = new Button { Text = "Verileri Yenile", Dock = DockStyle.Top };

            foreach (var b in new[] { btnMenuKargo, btnMenuGeciken, btnMenuRapor, btnMenuLog, btnMenuYenile })
            {
                Tema.MenuButtonAyarla(b, false);
                b.Margin = new Padding(10, 3, 10, 3);
            }
            Tema.MenuButtonAyarla(btnMenuKargo, true);

            pnlMenu.Controls.Add(btnMenuYenile);
            pnlMenu.Controls.Add(MenuSpacer(4));
            pnlMenu.Controls.Add(btnMenuLog);
            pnlMenu.Controls.Add(MenuSpacer(4));
            pnlMenu.Controls.Add(btnMenuRapor);
            pnlMenu.Controls.Add(MenuSpacer(4));
            pnlMenu.Controls.Add(btnMenuGeciken);
            pnlMenu.Controls.Add(MenuSpacer(4));
            pnlMenu.Controls.Add(btnMenuKargo);

            lblSidebarAlt = new Label
            {
                Text = "C# WinForms .NET 4.8 | SQL Server\nKargoTakipDB v3.0 Final",
                Font = Tema.KucukFont,
                Tag = "Fore:YaziSoluk",
                Dock = DockStyle.Bottom,
                Height = 54,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(16, 0, 8, 12),
                BackColor = Color.Transparent
            };

            pnlSidebar.Controls.Add(lblSidebarAlt);
            pnlSidebar.Controls.Add(pnlMenu);
            pnlSidebar.Controls.Add(lblMenuBaslik);
            pnlSidebar.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 1, Tag = "Accent:Kenarlik" });

            /* ---------------- 3) ALT DURUM ÇUBUĞU (~34px) ---------------- */
            pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 34, Tag = "TopBar" };
            var footerTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent,
                Tag = "Transparent"
            };
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
            footerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblSonIslem = new Label
            {
                Text = "Son İşlem: Hazır",
                Font = Tema.KucukFont,
                Tag = "Fore:Yazi",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true,
                Margin = Padding.Empty,
                Padding = new Padding(0, 0, 14, 0),
                BackColor = Color.Transparent
            };
            lblSpDurum = new Label
            {
                Text = "Veritabanı: KargoTakipDB | SP: sp_KargoListele, sp_KargoTakipDetay, sp_SehirRaporu, sp_DashboardOzet | Trigger: trg_Kargolar_Kontrol | View: vw_SehirOzetRaporu",
                Font = new Font("Segoe UI", 6F, FontStyle.Regular),
                Tag = "Fore:YaziSoluk",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Margin = Padding.Empty,
                Padding = new Padding(14, 0, 6, 0),
                BackColor = Color.Transparent
            };
            footerTable.Controls.Add(lblSpDurum, 0, 0);
            footerTable.Controls.Add(lblSonIslem, 1, 0);
            pnlFooter.Controls.Add(footerTable);
            pnlFooter.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, Tag = "Accent:Kenarlik" });

            /* ---------------- 4) İÇERİK ---------------- */
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 8, 12, 8),
                BackColor = Tema.ArkaPlan,
                Tag = "Kok"
            };

            // 4.1 Başlık / durum satırı
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = Color.Transparent, Tag = "Transparent" };
            var headerTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent,
                Tag = "Transparent"
            };
            headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 370F));
            headerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblAltBaslik = new Label
            {
                Text = "Şehir raporu, gecikme takibi, canlı filtre, CSV dışa aktarma ve zaman çizelgesi ile tek ekran operasyon",
                Font = Tema.KucukFont,
                Tag = "Fore:YaziSoluk",
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };
            lblDurum = new Label
            {
                Text = "Hazır.",
                Font = Tema.RozetFont,
                Tag = "Fore:Basarili",
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true,
                Padding = new Padding(0, 0, 4, 0),
                BackColor = Color.Transparent
            };
            headerTable.Controls.Add(lblAltBaslik, 0, 0);
            headerTable.Controls.Add(lblDurum, 1, 0);
            pnlHeader.Controls.Add(headerTable);

            // 4.2 Üst 6 KPI kartı (eşit 6 sütun)
            pnlKpiBar = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.Transparent, Tag = "Transparent" };
            var kpiTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent,
                Tag = "Transparent"
            };
            for (int i = 0; i < 6; i++)
                kpiTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 6F));
            kpiTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlKpiSube    = KpiKartOlustur("Aktif Şubeler",   "Şube",         "Camgobegi", 15F, out lblKpiSubeBaslik,    out lblKpiSubeDeger);
            pnlKpiDurum   = KpiKartOlustur("Durum Sayısı",    "Farklı Durum", "Mor",       15F, out lblKpiDurumBaslik,   out lblKpiDurumDeger);
            pnlKpiToplam  = KpiKartOlustur("Toplam Kargo",    "Kargo",        "Camgobegi", 15F, out lblKpiToplamBaslik,  out lblKpiToplamDeger);
            pnlKpiGeciken = KpiKartOlustur("Geciken Kargolar","Kargo",        "Hata",      15F, out lblKpiGecikenBaslik, out lblKpiGecikenDeger);
            pnlKpiCiro    = KpiKartOlustur("Toplam Ciro",     "",             "Basarili",  14F, out lblKpiCiroBaslik,    out lblKpiCiroDeger);
            pnlKpiUcret   = KpiKartOlustur("Ortalama Ücret",  "",             "Vurgu",     14F, out lblKpiUcretBaslik,   out lblKpiUcretDeger);

            var kartlar = new[] { pnlKpiSube, pnlKpiDurum, pnlKpiToplam, pnlKpiGeciken, pnlKpiCiro, pnlKpiUcret };
            for (int i = 0; i < kartlar.Length; i++)
            {
                kartlar[i].Dock = DockStyle.Fill;
                kartlar[i].Margin = new Padding(i == 0 ? 0 : 5, 0, i == 5 ? 0 : 5, 0);
                kpiTable.Controls.Add(kartlar[i], i, 0);
            }
            pnlKpiBar.Controls.Add(kpiTable);

            // 4.3 Kargo Giriş & Düzenleme Formu (2 satır)
            pnlForm = new Panel { Dock = DockStyle.Top, Height = 138, Tag = "Kart", Padding = Padding.Empty };
            Tema.KartBoya(pnlForm, 10);
            lblFormBaslik = new Label
            {
                Text = "Kargo Giriş & Düzenleme Formu",
                Font = Tema.AltBaslikFont,
                Tag = "Fore:Vurgu",
                AutoSize = true,
                Location = new Point(12, 0),
                BackColor = Color.Transparent
            };

            // 1. Satır: Şehir, Şube, Durum, Alıcı, Ücret (₺)
            lblSehir = MakeLabel("Şehir", 12, 21);
            cmbSehir = MakeCombo(12, 37, 104);
            lblSube = MakeLabel("Şube", 126, 21);
            cmbSube = MakeCombo(126, 37, 140);
            lblDurumSec = MakeLabel("Durum", 276, 21);
            cmbDurum = MakeCombo(276, 37, 108);
            lblAlici = MakeLabel("Alıcı", 394, 21);
            txtAlici = MakeTextBox(394, 37, 150);
            lblUcret = MakeLabel("Ücret (₺)", 554, 21);
            txtUcret = MakeTextBox(554, 37, 90);

            // 2. Satır: Desi, Öncelik, Tahmini Teslim + 4 buton
            lblDesi = MakeLabel("Desi", 12, 74);
            txtDesi = MakeTextBox(12, 90, 64);
            txtDesi.Text = "1,00";
            lblOncelik = MakeLabel("Öncelik", 86, 74);
            cmbOncelik = MakeCombo(86, 90, 100);
            cmbOncelik.Items.AddRange(new object[] { "Standart", "Ekspres", "Kırılabilir" });
            cmbOncelik.SelectedIndex = 0;
            lblTahminiTeslim = MakeLabel("Tahmini Teslim", 196, 74);
            dtpTahminiTeslim = new DateTimePicker { Location = new Point(196, 90), Width = 132, Height = 27 };
            Tema.DateTimePickerAyarla(dtpTahminiTeslim);
            dtpTahminiTeslim.Value = DateTime.Today.AddDays(3);

            btnEkle = MakeButton("+ Yeni Ekle", 346, 87, 96, "Birincil");
            btnGuncelle = MakeButton("Güncelle", 446, 87, 82, "Cam");
            btnSil = MakeButton("Sil", 532, 87, 58, "Sil");
            btnTemizle = MakeButton("Temizle", 594, 87, 72, "Noytr");

            foreach (var c in new Control[]
            {
                lblSehir, cmbSehir, lblSube, cmbSube, lblDurumSec, cmbDurum,
                lblAlici, txtAlici, lblUcret, txtUcret, lblDesi, txtDesi,
                lblOncelik, cmbOncelik, lblTahminiTeslim, dtpTahminiTeslim,
                btnEkle, btnGuncelle, btnSil, btnTemizle
            })
                pnlForm.Controls.Add(c);
            pnlForm.Controls.Add(lblFormBaslik);
            pnlForm.Controls.Add(Serit("Vurgu"));

            // 4.4 Arama & Filtre Çubuğu (tek satır)
            pnlFiltre = new Panel { Dock = DockStyle.Top, Height = 56, Tag = "Kart", Padding = Padding.Empty };
            Tema.KartBoya(pnlFiltre, 10);
            pnlFiltre.Controls.Add(MakeLabel("Takip No / Alıcı Ara", 12, 4));
            txtArama = MakeTextBox(12, 20, 150);
            pnlFiltre.Controls.Add(MakeLabel("Durum Filtresi", 170, 4));
            cmbDurumFiltre = MakeCombo(170, 20, 110);
            pnlFiltre.Controls.Add(MakeLabel("Öncelik", 288, 4));
            cmbOncelikFiltre = MakeCombo(288, 20, 90);
            btnAra = MakeButton("Filtrele", 386, 19, 70, "Birincil");
            btnFiltreSifirla = MakeButton("Sıfırla", 464, 19, 62, "Noytr");
            btnCsv = MakeButton("CSV Dışa Aktar", 534, 19, 120, "Csv");
            foreach (var c in new Control[] { txtArama, cmbDurumFiltre, cmbOncelikFiltre, btnAra, btnFiltreSifirla, btnCsv })
                pnlFiltre.Controls.Add(c);
            pnlFiltre.Controls.Add(Serit("Basarili"));

            // 4.5 İki sütunlu ana gövde
            tblBody = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent,
                Tag = "Transparent"
            };
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Sol: Kargo listesi
            var pnlSol = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Tag = "Transparent", Margin = Padding.Empty };
            pnlGrid = new Panel { Dock = DockStyle.Fill, Tag = "Kart", Padding = new Padding(10, 8, 10, 8) };
            Tema.KartBoya(pnlGrid, 10);
            lblGridBaslik = new Label
            {
                Text = "Kargo Listesi (Şube + Durum JOIN • Gecikme Durumu)",
                Font = Tema.AltBaslikFont,
                Tag = "Fore:Vurgu",
                Dock = DockStyle.Top,
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };
            gridKargolar = new DataGridView { Dock = DockStyle.Fill };
            Tema.GridAyarla(gridKargolar);
            pnlGrid.Controls.Add(gridKargolar);
            pnlGrid.Controls.Add(lblGridBaslik);
            pnlGrid.Controls.Add(Serit("Camgobegi"));
            pnlSol.Controls.Add(pnlGrid);

            // Sağ: Seçili Kargo Canlı Takip & Zaman Çizelgesi
            pnlTakip = new Panel { Dock = DockStyle.Fill, Tag = "Kart", Margin = new Padding(0, 0, 0, 0) };
            Tema.KartBoya(pnlTakip, 10);

            pnlTimelineIcerik = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.Transparent,
                Tag = "TimelineIcerik",
                Padding = Padding.Empty
            };
            pnlTimelineIcerik.Paint += TimelineIcerik_Paint;

            pnlTimeline = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Tag = "Transparent",
                Padding = new Padding(4, 6, 4, 6)
            };
            pnlTimeline.Controls.Add(pnlTimelineIcerik);

            pnlOzet = new Panel { Dock = DockStyle.Bottom, Height = 116, Padding = new Padding(10, 8, 10, 6) };
            Tema.AltKartBoya(pnlOzet, 8);
            var lblOzetBaslik = new Label
            {
                Text = "Gönderi Özeti & Rota",
                Font = Tema.RozetFont,
                Tag = "Fore:Vurgu",
                Dock = DockStyle.Top,
                Height = 18,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            lblOzetCikis = MakeOzetSatir();
            lblOzetAlici = MakeOzetSatir();
            lblOzetUcretDesi = MakeOzetSatir();
            var pnlOzetTeslim = new Panel { Dock = DockStyle.Top, Height = 22, BackColor = Color.Transparent, Tag = "Transparent" };
            lblOzetGecikme = new Label
            {
                Text = "-",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                AutoSize = false,
                Width = 84,
                Height = 18,
                Dock = DockStyle.Right,
                Margin = new Padding(4, 2, 0, 2),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            Tema.RozetAyarla(lblOzetGecikme, "Soluk");
            lblOzetTeslim = new Label
            {
                Text = "Tahmini Teslim & Durum: -",
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                Tag = "Fore:YaziSoluk",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };
            pnlOzetTeslim.Controls.Add(lblOzetGecikme);
            pnlOzetTeslim.Controls.Add(lblOzetTeslim);
            pnlOzet.Controls.Add(lblOzetTeslim);
            pnlOzet.Controls.Add(lblOzetUcretDesi);
            pnlOzet.Controls.Add(lblOzetAlici);
            pnlOzet.Controls.Add(lblOzetCikis);
            pnlOzet.Controls.Add(lblOzetBaslik);

            var pnlTakipBaslik = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.Transparent, Tag = "Transparent" };
            lblTakipSube = new Label
            {
                Text = "Canlı takip önizlemesi",
                Font = Tema.KucukFont,
                Tag = "Fore:YaziSoluk",
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Padding = new Padding(12, 0, 10, 0),
                BackColor = Color.Transparent
            };
            lblTakipBaslik = new Label
            {
                Text = "Seçili Kargo Canlı Takip",
                Font = Tema.AltBaslikFont,
                Tag = "Fore:Yazi",
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Padding = new Padding(12, 6, 10, 0),
                BackColor = Color.Transparent
            };
            pnlTakipBaslik.Controls.Add(lblTakipSube);
            pnlTakipBaslik.Controls.Add(lblTakipBaslik);
            pnlTakipBaslik.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, Tag = "Accent:Kenarlik" });

            pnlTakip.Controls.Add(pnlTimeline);
            pnlTakip.Controls.Add(pnlOzet);
            pnlTakip.Controls.Add(pnlTakipBaslik);
            pnlTakip.Controls.Add(Serit("Camgobegi"));

            tblBody.Controls.Add(pnlSol, 0, 0);
            tblBody.Controls.Add(pnlTakip, 1, 0);

            // Dock sırası: Fill önce, üstten aşağı doğru
            pnlContent.Controls.Add(tblBody);
            pnlContent.Controls.Add(Spacer(5));
            pnlContent.Controls.Add(pnlFiltre);
            pnlContent.Controls.Add(Spacer(5));
            pnlContent.Controls.Add(pnlForm);
            pnlContent.Controls.Add(Spacer(5));
            pnlContent.Controls.Add(pnlKpiBar);
            pnlContent.Controls.Add(Spacer(5));
            pnlContent.Controls.Add(pnlHeader);

            pnlRoot.Controls.Add(pnlFooter);
            pnlRoot.Controls.Add(pnlTopBar);
            pnlRoot.Controls.Add(pnlSidebar);
            pnlRoot.Controls.Add(pnlContent);
            pnlContent.BringToFront();
        }

        private Label MakeOzetSatir()
        {
            return new Label
            {
                Text = "-",
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                Tag = "Fore:Yazi",
                Dock = DockStyle.Top,
                Height = 20,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };
        }

        /* Zaman çizelgesinin dikey çizgisi ve nokta ikonları. */
        private void TimelineIcerik_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int adimSayisi = pnlTimelineIcerik.Controls.Count;
            if (adimSayisi == 0) return;

            int x = 16, adimYuksekligi = 60;
            int ilkV = 22, sonV = ilkV + (adimSayisi - 1) * adimYuksekligi;
            using (var pen = new Pen(Tema.Kenarlik, 2))
                g.DrawLine(pen, x, 4, x, Math.Max(ilkV, sonV));

            for (int i = 0; i < adimSayisi; i++)
            {
                var adim = pnlTimelineIcerik.Controls[adimSayisi - 1 - i] as Panel;
                string tur = adim != null && adim.Tag != null && adim.Tag.ToString().StartsWith("TimelineAdim:")
                    ? adim.Tag.ToString().Substring(13) : "Soluk";
                bool sonAdim = (i == adimSayisi - 1);
                int cy = ilkV + i * adimYuksekligi;
                Color renk = sonAdim ? Tema.Vurgu : Tema.RozetYazi(tur);

                if (sonAdim)
                {
                    using (var outer = new SolidBrush(Tema.Kart))
                    {
                        g.FillEllipse(outer, x - 8, cy - 8, 16, 16);
                    }
                    using (var pen = new Pen(Tema.Vurgu, 2))
                        g.DrawEllipse(pen, x - 8, cy - 8, 16, 16);
                    using (var b = new SolidBrush(Tema.Vurgu))
                        g.FillEllipse(b, x - 4, cy - 4, 8, 8);
                }
                else
                {
                    using (var b = new SolidBrush(renk))
                        g.FillEllipse(b, x - 5, cy - 5, 10, 10);
                    using (var pen = new Pen(Tema.Kart, 1))
                        g.DrawEllipse(pen, x - 5, cy - 5, 10, 10);
                }
            }
        }

        private Panel Serit(string renkAdi)
        {
            return new Panel { Dock = DockStyle.Top, Height = 3, Tag = "Serit:" + renkAdi, BackColor = Color.Transparent };
        }

        private Panel Spacer(int height)
        {
            return new Panel { Dock = DockStyle.Top, Height = height, BackColor = Tema.ArkaPlan, Tag = "Spacer" };
        }

        private Panel MenuSpacer(int height)
        {
            return new Panel { Dock = DockStyle.Top, Height = height, BackColor = Color.Transparent, Tag = "Transparent" };
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Tag = "Fore:YaziSoluk",
                Font = Tema.KucukFont,
                AutoSize = true,
                Padding = new Padding(0, 0, 3, 0),
                Location = new Point(x, y),
                BackColor = Color.Transparent
            };
        }

        private ComboBox MakeCombo(int x, int y, int width)
        {
            var c = new ComboBox { Location = new Point(x, y), Width = width, Height = 27, DropDownStyle = ComboBoxStyle.DropDownList };
            Tema.ComboBoxAyarla(c);
            return c;
        }

        private TextBox MakeTextBox(int x, int y, int width)
        {
            var t = new TextBox { Location = new Point(x, y), Width = width, Height = 27 };
            Tema.TextBoxAyarla(t);
            return t;
        }

        private Button MakeButton(string text, int x, int y, int width, string stil)
        {
            var b = new Button { Text = text, Location = new Point(x, y), Width = width, Height = 34 };
            Tema.ButtonAyarla(b, stil);
            return b;
        }

        private Panel KpiKartOlustur(string baslik, string birim, string accentAd, float degerFontBoyutu,
                                     out Label lblBaslik, out Label lblDeger)
        {
            var panel = new Panel { BackColor = Tema.Kart, Tag = "Kart", Padding = new Padding(10, 8, 8, 6) };
            Tema.KartBoya(panel, 10);

            var accent = new Panel { Dock = DockStyle.Top, Height = 4, Tag = "Serit:" + accentAd };

            var icerik = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent,
                Tag = "Transparent"
            };
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            icerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
            icerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblBaslik = new Label
            {
                Text = baslik,
                Font = Tema.KpiBaslikFont,
                Tag = "Fore:YaziSoluk",
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };

            var degerSatir = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent,
                Tag = "Transparent"
            };
            lblDeger = new Label
            {
                Text = "-",
                Font = new Font("Segoe UI", degerFontBoyutu, FontStyle.Bold),
                Tag = "Fore:" + accentAd,
                AutoSize = true,
                Margin = new Padding(0, 1, 3, 0),
                BackColor = Color.Transparent
            };
            var lblBirim = new Label
            {
                Text = birim,
                Font = Tema.KucukFont,
                Tag = "Fore:YaziSoluk",
                AutoSize = true,
                Margin = new Padding(0, 6, 0, 0),
                BackColor = Color.Transparent
            };
            degerSatir.Controls.Add(lblDeger);
            degerSatir.Controls.Add(lblBirim);

            icerik.Controls.Add(lblBaslik, 0, 0);
            icerik.Controls.Add(degerSatir, 0, 1);
            panel.Controls.Add(icerik);
            panel.Controls.Add(accent);
            return panel;
        }
    }
}
