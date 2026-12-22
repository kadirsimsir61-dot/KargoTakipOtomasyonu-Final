using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KargoTakip
{
    internal class GelismisFiltre
    {
        public string Arama;
        public string Sehir;
        public int? DurumId;
        public string Oncelik;
        public DateTime? BaslangicTarihi;
        public DateTime? BitisTarihi;
        public decimal? MinUcret;
        public decimal? MaxUcret;
        public bool SadeceGecikenler;
    }

    /* v3.0: Gelişmiş filtreleme + Takip No zaman çizelgesi (2 sekmeli pencere) */
    internal class GelismisAramaForm : Form
    {
        private readonly Action<GelismisFiltre> _filtreUygula;

        private TabControl tabAna;
        private TabPage tabFiltre;
        private TabPage tabZaman;

        // Filtre sekmesi
        private Panel pnlFiltreAlan;
        private TextBox txtArama;
        private ComboBox cmbSehir;
        private ComboBox cmbDurum;
        private ComboBox cmbOncelik;
        private CheckBox chkBaslangic;
        private DateTimePicker dtpBaslangic;
        private CheckBox chkBitis;
        private DateTimePicker dtpBitis;
        private TextBox txtMinUcret;
        private TextBox txtMaxUcret;
        private CheckBox chkSadeceGecikenler;
        private Button btnUygula;
        private Button btnFiltreTemizle;
        private Button btnOnizle;
        private Button btnKapat;
        private Panel pnlOnizle;
        private Label lblOnizleBaslik;
        private DataGridView gridOnizle;

        // Zaman çizelgesi sekmesi
        private Panel pnlSorgu;
        private TextBox txtTakipNo;
        private Button btnSorgula;
        private Button btnSorguTemizle;
        private Label lblSorguDurum;
        private Panel pnlDetay;
        private Label[] lblDetayDeger = new Label[12];
        private Panel pnlZaman;
        private Label lblZamanBaslik;
        private DataGridView gridLog;
        private Label lblDurumMesaj;

        public GelismisAramaForm(Action<GelismisFiltre> filtreUygula, string baslangicTakipNo = null, bool zamanCizelgesi = false)
        {
            _filtreUygula = filtreUygula;
            this.Text = "Özel Arama & Kargo Sorgula — v3.0 Final";
            this.ClientSize = new Size(1000, 680);
            this.MinimumSize = new Size(940, 620);
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Tema.ArkaPlan;
            this.ForeColor = Tema.Yazi;
            this.Font = Tema.NormalFont;
            this.KeyPreview = true;

            UiOlustur();
            VerileriYukle();
            OlaylariBagla();
            Tema.TemaUygula(this);

            if (!string.IsNullOrWhiteSpace(baslangicTakipNo))
            {
                txtTakipNo.Text = baslangicTakipNo.Trim();
                tabAna.SelectedTab = tabZaman;
                TakipSorgula();
            }
            else if (zamanCizelgesi)
            {
                tabAna.SelectedTab = tabZaman;
            }
        }

        public void TakipNoIleSorgula(string takipNo)
        {
            tabAna.SelectedTab = tabZaman;
            txtTakipNo.Text = takipNo ?? "";
            if (!string.IsNullOrWhiteSpace(txtTakipNo.Text)) TakipSorgula();
        }

        public void ZamanCizelgesineGec()
        {
            tabAna.SelectedTab = tabZaman;
        }

        private void UiOlustur()
        {
            lblDurumMesaj = new Label
            {
                Text = "Hazır.",
                Dock = DockStyle.Bottom,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Tag = "Fore:Basarili",
                BackColor = Color.Transparent,
                Font = Tema.KucukFont
            };
            this.Controls.Add(lblDurumMesaj);

            tabAna = new TabControl { Dock = DockStyle.Fill, Margin = Padding.Empty };
            tabFiltre = new TabPage { Text = "Gelişmiş Filtreleme", Padding = new Padding(10) };
            tabZaman = new TabPage { Text = "Hızlı Takip No Sorgula (Zaman Çizelgesi)", Padding = new Padding(10) };
            tabAna.TabPages.Add(tabFiltre);
            tabAna.TabPages.Add(tabZaman);
            this.Controls.Add(tabAna);

            /* ---------------- 1. Sekme: Gelişmiş Filtreleme ---------------- */
            pnlFiltreAlan = new Panel { Dock = DockStyle.Top, Height = 242, BackColor = Tema.Kart, Tag = "Kart", Padding = new Padding(10) };
            Tema.KartBoya(pnlFiltreAlan);
            pnlFiltreAlan.Controls.Add(Baslik("Filtre Kriterleri (sp_KargoListele)", 14, 8));

            pnlFiltreAlan.Controls.Add(Lbl("Takip No / Alıcı Adı", 16, 34));
            txtArama = Txt(16, 56, 230);

            pnlFiltreAlan.Controls.Add(Lbl("Şehir", 260, 34));
            cmbSehir = Cmb(260, 56, 160);

            pnlFiltreAlan.Controls.Add(Lbl("Durum", 434, 34));
            cmbDurum = Cmb(434, 56, 160);

            pnlFiltreAlan.Controls.Add(Lbl("Öncelik", 608, 34));
            cmbOncelik = Cmb(608, 56, 160);

            pnlFiltreAlan.Controls.Add(Lbl("Başlangıç Tarihi (Oluşturma)", 16, 96));
            chkBaslangic = new CheckBox { Text = "Aktif", Location = new Point(16, 118), Width = 60, Height = 27, BackColor = Color.Transparent };
            dtpBaslangic = Dtp(80, 118, 150);
            dtpBaslangic.Enabled = false;

            pnlFiltreAlan.Controls.Add(Lbl("Bitiş Tarihi (Oluşturma)", 250, 96));
            chkBitis = new CheckBox { Text = "Aktif", Location = new Point(250, 118), Width = 60, Height = 27, BackColor = Color.Transparent };
            dtpBitis = Dtp(314, 118, 150);
            dtpBitis.Enabled = false;

            pnlFiltreAlan.Controls.Add(Lbl("Min Ücret (₺)", 490, 96));
            txtMinUcret = Txt(490, 118, 110);

            pnlFiltreAlan.Controls.Add(Lbl("Max Ücret (₺)", 616, 96));
            txtMaxUcret = Txt(616, 118, 110);

            chkSadeceGecikenler = new CheckBox { Text = "Sadece Gecikenler", Location = new Point(752, 118), Width = 160, Height = 27, BackColor = Color.Transparent };

            btnUygula = Btn("Filtreyi Uygula", 16, 172, 150, true);
            btnOnizle = Btn("Önizle", 176, 172, 100, false, "Cam");
            btnFiltreTemizle = Btn("Filtreyi Temizle", 286, 172, 135, false, "Noytr");
            btnKapat = Btn("Kapat", 431, 172, 95, false, "Noytr");

            foreach (var c in new Control[]
            {
                txtArama, cmbSehir, cmbDurum, cmbOncelik,
                chkBaslangic, dtpBaslangic, chkBitis, dtpBitis,
                txtMinUcret, txtMaxUcret, chkSadeceGecikenler,
                btnUygula, btnOnizle, btnFiltreTemizle, btnKapat
            })
                pnlFiltreAlan.Controls.Add(c);
            pnlFiltreAlan.Controls.Add(Serit("Vurgu"));

            pnlOnizle = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kart, Tag = "Kart", Padding = new Padding(10) };
            Tema.KartBoya(pnlOnizle);
            lblOnizleBaslik = Baslik("Filtre Önizlemesi — sp_KargoListele", 14, 8);
            gridOnizle = new DataGridView { Dock = DockStyle.Fill };
            Tema.GridAyarla(gridOnizle);
            gridOnizle.CellFormatting += GridOnizle_CellFormatting;
            gridOnizle.CellPainting += GridOnizle_CellPainting;
            pnlOnizle.Controls.Add(gridOnizle);
            pnlOnizle.Controls.Add(lblOnizleBaslik);
            pnlOnizle.Controls.Add(Serit("Camgobegi"));

            tabFiltre.Controls.Add(pnlOnizle);
            tabFiltre.Controls.Add(pnlFiltreAlan);

            /* ---------------- 2. Sekme: Hızlı Takip No Sorgula ---------------- */
            pnlSorgu = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Tema.Kart, Tag = "Kart", Padding = new Padding(10) };
            Tema.KartBoya(pnlSorgu);
            pnlSorgu.Controls.Add(Lbl("Takip No", 16, 10));
            txtTakipNo = Txt(16, 32, 280);
            btnSorgula = Btn("Sorgula", 306, 28, 110, true);
            btnSorguTemizle = Btn("Temizle", 424, 28, 100, false, "Noytr");
            lblSorguDurum = new Label
            {
                Text = "Takip no girip Sorgula'ya basın veya ana ekrandan bir satıra çift tıklayın.",
                Font = Tema.KucukFont,
                Tag = "Fore:YaziSoluk",
                Location = new Point(540, 30),
                Size = new Size(365, 34),
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };
            foreach (var c in new Control[] { txtTakipNo, btnSorgula, btnSorguTemizle, lblSorguDurum })
                pnlSorgu.Controls.Add(c);
            pnlSorgu.Controls.Add(Serit("Vurgu"));

            pnlDetay = new Panel { Dock = DockStyle.Top, Height = 212, BackColor = Tema.Kart, Tag = "Kart", Padding = new Padding(10) };
            Tema.KartBoya(pnlDetay);
            pnlDetay.Controls.Add(Baslik("Kargo Detay Kartı", 14, 8));

            var detayTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 6,
                Margin = new Padding(6, 32, 6, 6),
                Padding = Padding.Empty,
                BackColor = Color.Transparent,
                Tag = "Transparent"
            };
            detayTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142F));
            detayTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            detayTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            detayTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int r = 0; r < 6; r++) detayTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 6));

            string[] etiketler =
            {
                "Takip No", "Alıcı",
                "Şehir", "Şube",
                "Durum", "Gecikme Durumu",
                "Öncelik", "Ücret",
                "Desi", "Oluşturma Tarihi",
                "Tahmini Teslim Tarihi", "Teslim Tarihi"
            };
            for (int i = 0; i < 12; i++)
            {
                int row = i / 2;
                int kolon = (i % 2) * 2;
                var lbl = new Label
                {
                    Text = etiketler[i] + ":",
                    Font = Tema.KucukFont,
                    Tag = "Fore:YaziSoluk",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.Transparent
                };
                var val = new Label
                {
                    Text = "-",
                    Font = Tema.NormalFont,
                    Tag = "Fore:Yazi",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.Transparent
                };
                lblDetayDeger[i] = val;
                detayTable.Controls.Add(lbl, kolon, row);
                detayTable.Controls.Add(val, kolon + 1, row);
            }
            pnlDetay.Controls.Add(detayTable);
            pnlDetay.Controls.Add(Serit("Camgobegi"));

            pnlZaman = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kart, Tag = "Kart", Padding = new Padding(10) };
            Tema.KartBoya(pnlZaman);
            lblZamanBaslik = Baslik("Hareket Zaman Çizelgesi — sp_KargoTakipDetay / KargoLog (kronolojik)", 14, 8);
            gridLog = new DataGridView { Dock = DockStyle.Fill };
            Tema.GridAyarla(gridLog);
            gridLog.CellFormatting += GridLog_CellFormatting;
            gridLog.CellPainting += GridLog_CellPainting;
            pnlZaman.Controls.Add(gridLog);
            pnlZaman.Controls.Add(lblZamanBaslik);
            pnlZaman.Controls.Add(Serit("Basarili"));

            tabZaman.Controls.Add(pnlZaman);
            tabZaman.Controls.Add(pnlDetay);
            tabZaman.Controls.Add(pnlSorgu);
        }

        private void VerileriYukle()
        {
            try
            {
                DataTable sehirler = Db.Query("sp_SehirListele");
                var kaynak = sehirler.Clone();
                var tumu = kaynak.NewRow();
                tumu["Sehir"] = "Tümü";
                kaynak.Rows.Add(tumu);
                foreach (DataRow r in sehirler.Rows)
                {
                    var nr = kaynak.NewRow();
                    nr["Sehir"] = r["Sehir"];
                    kaynak.Rows.Add(nr);
                }
                cmbSehir.DisplayMember = "Sehir";
                cmbSehir.ValueMember = "Sehir";
                cmbSehir.DataSource = kaynak;
                cmbSehir.SelectedIndex = 0;

                DataTable durumlar = Db.Query("sp_DurumListele");
                var dKaynak = durumlar.Clone();
                var dTumu = dKaynak.NewRow();
                dTumu["DurumId"] = 0;
                dTumu["DurumAdi"] = "Tümü";
                dKaynak.Rows.Add(dTumu);
                foreach (DataRow r in durumlar.Rows)
                {
                    var nr = dKaynak.NewRow();
                    nr["DurumId"] = r["DurumId"];
                    nr["DurumAdi"] = r["DurumAdi"];
                    dKaynak.Rows.Add(nr);
                }
                cmbDurum.DisplayMember = "DurumAdi";
                cmbDurum.ValueMember = "DurumId";
                cmbDurum.DataSource = dKaynak;
                cmbDurum.SelectedIndex = 0;

                cmbOncelik.Items.AddRange(new object[] { "Tümü", "Standart", "Ekspres", "Kırılabilir" });
                cmbOncelik.SelectedIndex = 0;

                dtpBaslangic.Value = DateTime.Today.AddDays(-30);
                dtpBitis.Value = DateTime.Today;
                MesajYaz("Filtre seçenekleri yüklendi.", false);
            }
            catch (Exception ex)
            {
                MesajYaz("Yükleme hatası: " + ex.Message, true);
            }
        }

        private void OlaylariBagla()
        {
            chkBaslangic.CheckedChanged += (s, e) => dtpBaslangic.Enabled = chkBaslangic.Checked;
            chkBitis.CheckedChanged += (s, e) => dtpBitis.Enabled = chkBitis.Checked;

            btnUygula.Click += (s, e) =>
            {
                var f = FiltreOku();
                if (f == null) return;
                OnizleYukle(f);
                if (_filtreUygula != null) _filtreUygula(f);
                MesajYaz("Filtre ana ekrana uygulandı.", false);
            };
            btnOnizle.Click += (s, e) =>
            {
                var f = FiltreOku();
                if (f != null) OnizleYukle(f);
            };
            btnFiltreTemizle.Click += (s, e) => FiltreTemizle();
            btnKapat.Click += (s, e) => this.Close();

            btnSorgula.Click += (s, e) => TakipSorgula();
            btnSorguTemizle.Click += (s, e) => SorguTemizle();
            txtTakipNo.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) TakipSorgula(); };
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };
        }

        private GelismisFiltre FiltreOku()
        {
            var f = new GelismisFiltre();
            f.Arama = txtArama.Text.Trim();
            f.Sehir = cmbSehir.SelectedValue == null ? null : cmbSehir.SelectedValue.ToString();
            if (f.Sehir == "Tümü") f.Sehir = null;

            int durumId = cmbDurum.SelectedValue == null ? 0 : Convert.ToInt32(cmbDurum.SelectedValue);
            f.DurumId = durumId == 0 ? (int?)null : durumId;
            f.Oncelik = cmbOncelik.SelectedItem == null || cmbOncelik.SelectedItem.ToString() == "Tümü"
                ? null : cmbOncelik.SelectedItem.ToString();

            if (chkBaslangic.Checked) f.BaslangicTarihi = dtpBaslangic.Value.Date;
            if (chkBitis.Checked) f.BitisTarihi = dtpBitis.Value.Date;

            decimal deger;
            if (!string.IsNullOrWhiteSpace(txtMinUcret.Text))
            {
                if (!decimal.TryParse(txtMinUcret.Text.Trim(), NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out deger) &&
                    !decimal.TryParse(txtMinUcret.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out deger))
                {
                    MessageBox.Show("Min Ücret geçerli bir sayı olmalıdır.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMinUcret.Focus(); return null;
                }
                f.MinUcret = deger;
            }
            if (!string.IsNullOrWhiteSpace(txtMaxUcret.Text))
            {
                if (!decimal.TryParse(txtMaxUcret.Text.Trim(), NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out deger) &&
                    !decimal.TryParse(txtMaxUcret.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out deger))
                {
                    MessageBox.Show("Max Ücret geçerli bir sayı olmalıdır.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaxUcret.Focus(); return null;
                }
                f.MaxUcret = deger;
            }
            if (f.MinUcret.HasValue && f.MaxUcret.HasValue && f.MinUcret.Value > f.MaxUcret.Value)
            {
                MessageBox.Show("Min Ücret, Max Ücretten büyük olamaz.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            f.SadeceGecikenler = chkSadeceGecikenler.Checked;
            return f;
        }

        private static SqlParameter P(string ad, object deger)
        {
            return Db.P(ad, deger);
        }

        private void OnizleYukle(GelismisFiltre f)
        {
            try
            {
                DataTable dt = Db.Query("sp_KargoListele",
                    P("@Sehir", f.Sehir),
                    P("@DurumId", f.DurumId),
                    P("@Arama", string.IsNullOrWhiteSpace(f.Arama) ? null : f.Arama),
                    P("@Oncelik", f.Oncelik),
                    P("@BaslangicTarihi", f.BaslangicTarihi),
                    P("@BitisTarihi", f.BitisTarihi),
                    P("@MinUcret", f.MinUcret),
                    P("@MaxUcret", f.MaxUcret),
                    P("@SadeceGecikenler", f.SadeceGecikenler ? 1 : 0));

                gridOnizle.DataSource = dt;
                OnizleKolonDuzenle();
                lblOnizleBaslik.Text = "Filtre Önizlemesi — sp_KargoListele (" + dt.Rows.Count + " kayıt)";
                MesajYaz(dt.Rows.Count + " kargo filtreye uyuyor.", false);
            }
            catch (Exception ex)
            {
                MesajYaz("Önizleme hatası: " + ex.Message, true);
            }
        }

        private void OnizleKolonDuzenle()
        {
            HideCol(gridOnizle, "KargoId");
            HideCol(gridOnizle, "SubeId");
            HideCol(gridOnizle, "DurumId");

            Tema.KolonAyarla(Col(gridOnizle, "TakipNo"), "Takip No", 115, 105);
            Tema.KolonAyarla(Col(gridOnizle, "Sehir"), "Şehir", 70, 65);
            Tema.KolonAyarla(Col(gridOnizle, "SubeAdi"), "Şube", 100, 90);
            Tema.KolonAyarla(Col(gridOnizle, "DurumAdi"), "Durum", 90, 85);
            Tema.KolonAyarla(Col(gridOnizle, "AliciAd"), "Alıcı", 110, 100);
            var ucret = Col(gridOnizle, "Ucret");
            Tema.KolonAyarla(ucret, "Ücret (₺)", 75, 72, true);
            if (ucret != null) ucret.DefaultCellStyle.Format = "N2";
            Tema.KolonAyarla(Col(gridOnizle, "Oncelik"), "Öncelik", 80, 75);
            var tahmini = Col(gridOnizle, "TahminiTeslimTarihi");
            Tema.KolonAyarla(tahmini, "Tahmini Teslim", 105, 100);
            if (tahmini != null) tahmini.DefaultCellStyle.Format = "dd.MM.yyyy";
            Tema.KolonAyarla(Col(gridOnizle, "GecikmeDurumu"), "Gecikme Durumu", 110, 105);
        }

        private void FiltreTemizle()
        {
            txtArama.Clear();
            if (cmbSehir.Items.Count > 0) cmbSehir.SelectedIndex = 0;
            if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;
            if (cmbOncelik.Items.Count > 0) cmbOncelik.SelectedIndex = 0;
            chkBaslangic.Checked = false;
            chkBitis.Checked = false;
            txtMinUcret.Clear();
            txtMaxUcret.Clear();
            chkSadeceGecikenler.Checked = false;
            gridOnizle.DataSource = null;
            lblOnizleBaslik.Text = "Filtre Önizlemesi — sp_KargoListele";
            MesajYaz("Filtre kriterleri temizlendi.", false);
        }

        private void TakipSorgula()
        {
            string takipNo = txtTakipNo.Text.Trim();
            if (string.IsNullOrWhiteSpace(takipNo))
            {
                MessageBox.Show("Lütfen bir takip numarası girin.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTakipNo.Focus(); return;
            }

            try
            {
                DataSet ds = Db.QueryDataSet("sp_KargoTakipDetay", P("@TakipNo", takipNo));
                if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("'" + takipNo + "' ile eşleşen kargo bulunamadı.", "Sorgu Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SorguTemizle();
                    MesajYaz("Kargo bulunamadı: " + takipNo, true);
                    return;
                }

                DataRow r = ds.Tables[0].Rows[0];
                lblDetayDeger[0].Text = Str(r, "TakipNo");
                lblDetayDeger[1].Text = Str(r, "AliciAd");
                lblDetayDeger[2].Text = Str(r, "Sehir");
                lblDetayDeger[3].Text = Str(r, "SubeAdi");
                lblDetayDeger[4].Text = Str(r, "DurumAdi");
                lblDetayDeger[5].Text = Str(r, "GecikmeDurumu");
                lblDetayDeger[6].Text = Str(r, "Oncelik");
                lblDetayDeger[7].Text = r["Ucret"] == DBNull.Value ? "-" : Convert.ToDecimal(r["Ucret"]).ToString("N2") + " ₺";
                lblDetayDeger[8].Text = r["Desi"] == DBNull.Value ? "-" : Convert.ToDecimal(r["Desi"]).ToString("N2");
                lblDetayDeger[9].Text = Tarih(r, "OlusturmaTarihi", true);
                lblDetayDeger[10].Text = Tarih(r, "TahminiTeslimTarihi", false);
                lblDetayDeger[11].Text = Tarih(r, "TeslimTarihi", true);

                string gecikme = lblDetayDeger[5].Text;
                if (gecikme == "Gecikti") lblDetayDeger[5].Tag = "Fore:Hata";
                else if (gecikme == "Bugün Son Gün") lblDetayDeger[5].Tag = "Fore:Uyari";
                else lblDetayDeger[5].Tag = "Fore:Basarili";
                Tema.TemaUygula(pnlDetay);

                gridLog.DataSource = ds.Tables[1];
                LogKolonDuzenle();
                lblZamanBaslik.Text = "Hareket Zaman Çizelgesi — " + takipNo + " (" + ds.Tables[1].Rows.Count + " hareket)";
                lblSorguDurum.Text = "Sorgulandı: " + takipNo;
                MesajYaz("Takip detayı ve " + ds.Tables[1].Rows.Count + " log kaydı yüklendi.", false);
            }
            catch (Exception ex)
            {
                MesajYaz("Sorgu hatası: " + ex.Message, true);
                MessageBox.Show("Sorgu sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SorguTemizle()
        {
            txtTakipNo.Clear();
            for (int i = 0; i < lblDetayDeger.Length; i++)
            {
                lblDetayDeger[i].Text = "-";
                lblDetayDeger[i].Tag = "Fore:Yazi";
            }
            Tema.TemaUygula(pnlDetay);
            gridLog.DataSource = null;
            lblZamanBaslik.Text = "Hareket Zaman Çizelgesi — sp_KargoTakipDetay / KargoLog (kronolojik)";
            lblSorguDurum.Text = "Takip no girip Sorgula'ya basın veya ana ekrandan bir satıra çift tıklayın.";
            MesajYaz("Sorgu temizlendi.", false);
        }

        private void LogKolonDuzenle()
        {
            Tema.KolonAyarla(Col(gridLog, "LogId"), "Log ID", 65, 60, true);
            var tarih = Col(gridLog, "LogTarihi");
            Tema.KolonAyarla(tarih, "Log Tarihi", 145, 135);
            if (tarih != null) tarih.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
            Tema.KolonAyarla(Col(gridLog, "Islem"), "İşlem", 90, 85);
            Tema.KolonAyarla(Col(gridLog, "EskiDurum"), "Eski Durum", 110, 100);
            Tema.KolonAyarla(Col(gridLog, "YeniDurum"), "Yeni Durum", 110, 100);
            var eski = Col(gridLog, "EskiUcret");
            Tema.KolonAyarla(eski, "Eski Ücret (₺)", 100, 95, true);
            if (eski != null) eski.DefaultCellStyle.Format = "N2";
            var yeni = Col(gridLog, "YeniUcret");
            Tema.KolonAyarla(yeni, "Yeni Ücret (₺)", 100, 95, true);
            if (yeni != null) yeni.DefaultCellStyle.Format = "N2";
            Tema.KolonAyarla(Col(gridLog, "KargoId"), "Kargo ID", 75, 70, true);
        }

        private void GridOnizle_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string kolon = gridOnizle.Columns[e.ColumnIndex].Name;
            if (e.Value == null || e.Value == DBNull.Value) return;

            if (kolon.Equals("GecikmeDurumu", StringComparison.OrdinalIgnoreCase))
            {
                string gecikme = e.Value.ToString();
                if (gecikme == "Gecikti") Tema.EtiketBoya(e, "Hata");
                else if (gecikme == "Bugün Son Gün") Tema.EtiketBoya(e, "Uyari");
                else Tema.EtiketBoya(e, "Basarili");
                return;
            }
            if (!kolon.Equals("DurumAdi", StringComparison.OrdinalIgnoreCase)) return;
            string durum = e.Value.ToString();
            if (durum == "Teslim Edildi") Tema.EtiketBoya(e, "Basarili");
            else if (durum == "Dağıtımda") Tema.EtiketBoya(e, "Vurgu");
            else if (durum == "Yolda") Tema.EtiketBoya(e, "Cam");
            else if (durum == "Şubede") Tema.EtiketBoya(e, "Uyari");
            else if (durum == "Hazırlanıyor") Tema.EtiketBoya(e, "Soluk");
        }

        private void GridLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string kolon = gridLog.Columns[e.ColumnIndex].Name;
            if (kolon != "Islem" || e.Value == null || e.Value == DBNull.Value) return;
            string islem = e.Value.ToString();
            if (islem == "Ekleme") Tema.EtiketBoya(e, "Basarili");
            else if (islem == "Güncelleme") Tema.EtiketBoya(e, "Cam");
            else if (islem == "Silme") Tema.EtiketBoya(e, "Hata");
        }

        private void GridOnizle_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string kolon = gridOnizle.Columns[e.ColumnIndex].Name;
            if (kolon != "DurumAdi" && kolon != "Oncelik" && kolon != "GecikmeDurumu") return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background |
                                  DataGridViewPaintParts.SelectionBackground |
                                  DataGridViewPaintParts.Border);
            string metin = e.Value == null || e.Value == DBNull.Value ? "" : e.Value.ToString();
            Tema.RozetCiz(e.Graphics, e.CellBounds, metin, Tema.RozetTipi(metin));
            e.Handled = true;
        }

        private void GridLog_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (gridLog.Columns[e.ColumnIndex].Name != "Islem") return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background |
                                  DataGridViewPaintParts.SelectionBackground |
                                  DataGridViewPaintParts.Border);
            string metin = e.Value == null || e.Value == DBNull.Value ? "" : e.Value.ToString();
            Tema.RozetCiz(e.Graphics, e.CellBounds, metin, Tema.RozetTipi(metin));
            e.Handled = true;
        }

        private static Panel Serit(string renkAdi)
        {
            return new Panel { Dock = DockStyle.Top, Height = 3, Tag = "Serit:" + renkAdi, BackColor = Color.Transparent };
        }

        private void MesajYaz(string mesaj, bool hata)
        {
            lblDurumMesaj.Text = mesaj;
            lblDurumMesaj.Tag = hata ? "Fore:Hata" : "Fore:Basarili";
            lblDurumMesaj.ForeColor = hata ? Tema.Hata : Tema.Basarili;
        }

        private static string Str(DataRow r, string kolon)
        {
            return r[kolon] == DBNull.Value || r[kolon] == null ? "-" : r[kolon].ToString();
        }

        private static string Tarih(DataRow r, string kolon, bool saatli)
        {
            if (r[kolon] == DBNull.Value || r[kolon] == null) return "-";
            return saatli
                ? Convert.ToDateTime(r[kolon]).ToString("dd.MM.yyyy HH:mm")
                : Convert.ToDateTime(r[kolon]).ToString("dd.MM.yyyy");
        }

        private static DataGridViewColumn Col(DataGridView grid, string ad)
        {
            return grid.Columns.Contains(ad) ? grid.Columns[ad] : null;
        }

        private static void HideCol(DataGridView grid, string ad)
        {
            if (grid.Columns.Contains(ad)) grid.Columns[ad].Visible = false;
        }

        private Label Baslik(string metin, int x, int y)
        {
            return new Label
            {
                Text = metin,
                Font = Tema.AltBaslikFont,
                Tag = "Fore:Vurgu",
                AutoSize = true,
                Location = new Point(x, y),
                BackColor = Color.Transparent
            };
        }

        private Label Lbl(string metin, int x, int y)
        {
            return new Label
            {
                Text = metin,
                Font = Tema.KucukFont,
                Tag = "Fore:YaziSoluk",
                AutoSize = true,
                Padding = new Padding(0, 0, 3, 0),
                Location = new Point(x, y),
                BackColor = Color.Transparent
            };
        }

        private TextBox Txt(int x, int y, int w)
        {
            var t = new TextBox { Location = new Point(x, y), Width = w, Height = 27 };
            Tema.TextBoxAyarla(t);
            return t;
        }

        private ComboBox Cmb(int x, int y, int w)
        {
            var c = new ComboBox { Location = new Point(x, y), Width = w, Height = 27, DropDownStyle = ComboBoxStyle.DropDownList };
            Tema.ComboBoxAyarla(c);
            return c;
        }

        private DateTimePicker Dtp(int x, int y, int w)
        {
            var d = new DateTimePicker { Location = new Point(x, y), Width = w, Height = 27 };
            Tema.DateTimePickerAyarla(d);
            return d;
        }

        private Button Btn(string metin, int x, int y, int w, bool birincil, string stil = null)
        {
            var b = new Button { Text = metin, Location = new Point(x, y), Width = w, Height = 36 };
            Tema.ButtonAyarla(b, stil ?? (birincil ? "Birincil" : "Normal"));
            return b;
        }
    }
}
