using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace KargoTakip
{
    public partial class MainForm : Form
    {
        private int? _seciliKargoId = null;
        private bool _yukleniyor = false;
        private string _aktifFiltreSehir = null; // Grid filtresi (Tümü = null)
        private GelismisFiltre _gelismisFiltre = null;
        private GelismisAramaForm _aramaForm = null;
        private enum AktifTablo { Kargolar, Gecikenler, Loglar, SehirRaporu }
        private AktifTablo _aktifTablo = AktifTablo.Kargolar;

        public MainForm()
        {
            InitializeComponent();
            Tema.FormAyarla(this);
            UiOlustur();
            OlaylariBagla();
            Tema.TemaUygula(this);
            TemaToggleMetniGuncelle();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                TumVerileriYukle();
                DurumYaz("Hazır. Veriler yüklendi.", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Başlangıç hatası: " + HataMesaji(ex), true);
            }
        }

        private void OlaylariBagla()
        {
            btnMenuKargo.Click += (s, e) => { MenuAktifEt(btnMenuKargo); KargoEkraniniGoster(); };
            btnMenuGeciken.Click += (s, e) => { MenuAktifEt(btnMenuGeciken); GecikenKargolariGoster(); };
            btnMenuLog.Click += (s, e) => { MenuAktifEt(btnMenuLog); LogEkraniniGoster(); };
            btnMenuRapor.Click += (s, e) => { MenuAktifEt(btnMenuRapor); SehirRaporunuGoster(); };
            btnMenuYenile.Click += (s, e) =>
            {
                MenuAktifEt(btnMenuKargo);
                TumVerileriYukle();
                KargoEkraniniGoster();
                DurumYaz("Tüm veriler yenilendi.", false);
            };

            btnTemaToggle.Click += BtnTemaToggle_Click;
            btnOzelArama.Click += (s, e) => OzelAramaFormuAc(null, false);

            cmbSehir.SelectedIndexChanged += CmbSehir_SelectedIndexChanged;
            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnTemizle.Click += (s, e) => { FormuTemizle(); DurumYaz("Form temizlendi.", false); };
            gridKargolar.CellClick += GridKargolar_CellClick;
            gridKargolar.CellDoubleClick += GridKargolar_CellDoubleClick;
            gridKargolar.CellFormatting += GridKargolar_CellFormatting;
            gridKargolar.CellPainting += GridKargolar_CellPainting;

            btnAra.Click += (s, e) => KargolariYukle(_aktifFiltreSehir);
            txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) KargolariYukle(_aktifFiltreSehir); };
            cmbDurumFiltre.SelectedIndexChanged += (s, e) =>
            {
                if (!_yukleniyor) KargolariYukle(_aktifFiltreSehir);
            };
            cmbOncelikFiltre.SelectedIndexChanged += (s, e) =>
            {
                if (!_yukleniyor) KargolariYukle(_aktifFiltreSehir);
            };
            btnFiltreSifirla.Click += (s, e) => FiltreleriSifirla();
            btnCsv.Click += BtnCsv_Click;
        }

        private void BtnTemaToggle_Click(object sender, EventArgs e)
        {
            Tema.TemaDegistir();
            Tema.TemaUygula(this);
            TemaToggleMetniGuncelle();
            if (_aramaForm != null && !_aramaForm.IsDisposed)
                Tema.TemaUygula(_aramaForm);
            gridKargolar.Refresh();
            pnlTimelineIcerik.Refresh();
            DurumYaz(Tema.Koyu ? "Koyu tema uygulandı." : "Açık tema uygulandı.", false);
        }

        private void TemaToggleMetniGuncelle()
        {
            btnTemaToggle.Text = Tema.Koyu
                ? "☀️ Açık Temaya Geç"
                : "🌙 Koyu Temaya Geç";
            tipAna.SetToolTip(btnTemaToggle, Tema.Koyu
                ? "Şu an Koyu Tema — Açık temaya geçmek için tıklayın"
                : "Şu an Açık Tema — Koyu temaya geçmek için tıklayın");
        }

        private void OzelAramaFormuAc(string takipNo, bool zamanCizelgesi)
        {
            if (_aramaForm != null && !_aramaForm.IsDisposed)
            {
                if (!string.IsNullOrWhiteSpace(takipNo)) _aramaForm.TakipNoIleSorgula(takipNo);
                else if (zamanCizelgesi) _aramaForm.ZamanCizelgesineGec();
                _aramaForm.BringToFront();
                _aramaForm.Focus();
                return;
            }

            _aramaForm = new GelismisAramaForm(GelismisFiltreUygula, takipNo, zamanCizelgesi);
            _aramaForm.FormClosed += (s, e) => { _aramaForm = null; };
            _aramaForm.Show(this);
        }

        internal void GelismisFiltreUygula(GelismisFiltre f)
        {
            _gelismisFiltre = f;
            _yukleniyor = true;
            try
            {
                _aktifFiltreSehir = string.IsNullOrWhiteSpace(f.Sehir) ? null : f.Sehir;
                if (cmbSehir.Items.Count > 0)
                    cmbSehir.SelectedValue = _aktifFiltreSehir ?? "Tümü";
                if (cmbSehir.SelectedIndex < 0) cmbSehir.SelectedIndex = 0;
                SubeleriYukle(_aktifFiltreSehir);

                txtArama.Text = f.Arama ?? "";
                if (cmbDurumFiltre.Items.Count > 0)
                    cmbDurumFiltre.SelectedValue = f.DurumId.HasValue ? (object)f.DurumId.Value : 0;
                cmbOncelikFiltre.SelectedIndex = string.IsNullOrEmpty(f.Oncelik) ? 0 :
                    Math.Max(0, cmbOncelikFiltre.Items.IndexOf(f.Oncelik));
            }
            finally { _yukleniyor = false; }

            if (f.SadeceGecikenler)
            {
                MenuAktifEt(btnMenuGeciken);
                GecikenKargolariGoster();
            }
            else
            {
                MenuAktifEt(btnMenuKargo);
                KargoEkraniniGoster();
            }
            DurumYaz("Gelişmiş filtre ana ekrana uygulandı.", false);
        }

        private void TumVerileriYukle()
        {
            _yukleniyor = true;
            try
            {
                _aktifFiltreSehir = null;
                cmbOncelikFiltre.Items.Clear();
                cmbOncelikFiltre.Items.AddRange(new object[] { "Öncelik", "Standart", "Ekspres", "Kırılabilir" });
                cmbOncelikFiltre.SelectedIndex = 0;
                SehirleriYukle();
                DurumlariYukle();
                SubeleriYukle(null);
                KargolariYukle(null);
                DashboardYukle();
                LoglariYukle();
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void SehirleriYukle()
        {
            DataTable dt = Db.Query("sp_SehirListele");
            var secili = cmbSehir.SelectedValue == null ? null : cmbSehir.SelectedValue.ToString();

            DataTable kaynak = dt.Clone();
            DataRow tumu = kaynak.NewRow();
            tumu["Sehir"] = "Tümü";
            kaynak.Rows.Add(tumu);
            foreach (DataRow r in dt.Rows)
            {
                DataRow nr = kaynak.NewRow();
                nr["Sehir"] = r["Sehir"];
                kaynak.Rows.Add(nr);
            }

            cmbSehir.DisplayMember = "Sehir";
            cmbSehir.ValueMember = "Sehir";
            cmbSehir.DataSource = kaynak;

            if (!string.IsNullOrEmpty(secili))
            {
                cmbSehir.SelectedValue = secili;
                if (cmbSehir.SelectedIndex < 0) cmbSehir.SelectedIndex = 0;
            }
            else
            {
                cmbSehir.SelectedIndex = 0;
            }
        }

        private void DurumlariYukle()
        {
            DataTable dt = Db.Query("sp_DurumListele");
            cmbDurum.DisplayMember = "DurumAdi";
            cmbDurum.ValueMember = "DurumId";
            cmbDurum.DataSource = dt;
            if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;

            DataTable filtre = dt.Clone();
            DataRow tumu = filtre.NewRow();
            tumu["DurumId"] = 0;
            tumu["DurumAdi"] = "Durum Filtresi";
            filtre.Rows.Add(tumu);
            foreach (DataRow r in dt.Rows)
            {
                DataRow nr = filtre.NewRow();
                nr["DurumId"] = r["DurumId"];
                nr["DurumAdi"] = r["DurumAdi"];
                filtre.Rows.Add(nr);
            }
            cmbDurumFiltre.DisplayMember = "DurumAdi";
            cmbDurumFiltre.ValueMember = "DurumId";
            cmbDurumFiltre.DataSource = filtre;
            cmbDurumFiltre.SelectedIndex = 0;
        }

        private void SubeleriYukle(string sehir)
        {
            DataTable dt = Db.Query("sp_SubeListele",
                Db.P("@Sehir", string.IsNullOrWhiteSpace(sehir) || sehir == "Tümü" ? (object)DBNull.Value : sehir));

            cmbSube.DisplayMember = "SubeAdi";
            cmbSube.ValueMember = "SubeId";
            cmbSube.DataSource = dt;
            if (cmbSube.Items.Count > 0) cmbSube.SelectedIndex = 0;
        }

        private void KargolariYukle(string sehir, bool sadeceGecikenler = false)
        {
            int? seciliId = _seciliKargoId;
            int durumId = cmbDurumFiltre.SelectedValue == null ? 0 : Convert.ToInt32(cmbDurumFiltre.SelectedValue);
            string arama = txtArama.Text.Trim();
            var f = _gelismisFiltre;
            string oncelik = cmbOncelikFiltre.SelectedIndex > 0
                ? cmbOncelikFiltre.SelectedItem.ToString()
                : (f == null ? null : f.Oncelik);

            DataTable dt = Db.Query("sp_KargoListele",
                Db.P("@Sehir", string.IsNullOrWhiteSpace(sehir) || sehir == "Tümü" ? (object)DBNull.Value : sehir),
                Db.P("@DurumId", durumId == 0 ? (object)DBNull.Value : durumId),
                Db.P("@Arama", string.IsNullOrWhiteSpace(arama) ? (object)DBNull.Value : arama),
                Db.P("@Oncelik", string.IsNullOrWhiteSpace(oncelik) ? (object)DBNull.Value : oncelik),
                Db.P("@BaslangicTarihi", f == null ? (object)DBNull.Value : f.BaslangicTarihi),
                Db.P("@BitisTarihi", f == null ? (object)DBNull.Value : f.BitisTarihi),
                Db.P("@MinUcret", f == null ? (object)DBNull.Value : f.MinUcret),
                Db.P("@MaxUcret", f == null ? (object)DBNull.Value : f.MaxUcret),
                Db.P("@SadeceGecikenler", (sadeceGecikenler || (f != null && f.SadeceGecikenler)) ? 1 : 0));

            _aktifTablo = sadeceGecikenler ? AktifTablo.Gecikenler : AktifTablo.Kargolar;
            gridKargolar.DataSource = dt;
            GridKolonDuzenle();

            if (seciliId.HasValue && SatirSec(seciliId.Value))
            {
                CanliTakipYukle(seciliId.Value);
                return;
            }

            if (gridKargolar.Rows.Count > 0)
            {
                int ilkId = Convert.ToInt32(gridKargolar.Rows[0].Cells["KargoId"].Value);
                CanliTakipYukle(ilkId);
            }
            else CanliTakipTemizle();
        }

        private void GridKolonDuzenle()
        {
            foreach (string gizli in new[] { "KargoId", "SubeId", "DurumId", "OlusturmaTarihi", "TeslimTarihi", "GuncellemeTarihi" })
                if (gridKargolar.Columns.Contains(gizli)) gridKargolar.Columns[gizli].Visible = false;

            // Toplam MinimumWidth = 654px; 1280x760'de yatay kaydırma yok.
            Tema.KolonAyarla(Sutun("TakipNo"), "Takip No", 102, 102);
            Tema.KolonAyarla(Sutun("Sehir"), "Şehir", 46, 46);
            Tema.KolonAyarla(Sutun("SubeAdi"), "Şube", 60, 60);
            Tema.KolonAyarla(Sutun("DurumAdi"), "Durum", 68, 68);
            Tema.KolonAyarla(Sutun("AliciAd"), "Alıcı", 60, 60);

            var ucret = Sutun("Ucret");
            Tema.KolonAyarla(ucret, "Ücret (₺)", 56, 56, true);
            if (ucret != null) ucret.DefaultCellStyle.Format = "N2";

            var desi = Sutun("Desi");
            Tema.KolonAyarla(desi, "Desi", 40, 40, true);
            if (desi != null) desi.DefaultCellStyle.Format = "N2";

            Tema.KolonAyarla(Sutun("Oncelik"), "Öncelik", 66, 66);

            var tahmini = Sutun("TahminiTeslimTarihi");
            Tema.KolonAyarla(tahmini, "Tahmini Teslim", 74, 74);
            if (tahmini != null) tahmini.DefaultCellStyle.Format = "dd.MM.yyyy";

            Tema.KolonAyarla(Sutun("GecikmeDurumu"), "Gecikme Durumu", 82, 82);
        }

        private DataGridViewColumn Sutun(string ad)
        {
            return gridKargolar.Columns.Contains(ad) ? gridKargolar.Columns[ad] : null;
        }

        private void GridKargolar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string kolon = gridKargolar.Columns[e.ColumnIndex].Name;

            if (_aktifTablo == AktifTablo.Loglar)
            {
                if (kolon.Equals("Islem", StringComparison.OrdinalIgnoreCase) && e.Value != null && e.Value != DBNull.Value)
                {
                    string logIslem = e.Value.ToString();
                    if (logIslem == "Ekleme") Tema.EtiketBoya(e, "Basarili");
                    else if (logIslem == "Güncelleme") Tema.EtiketBoya(e, "Cam");
                    else if (logIslem == "Silme") Tema.EtiketBoya(e, "Hata");
                }
                return;
            }

            if (_aktifTablo != AktifTablo.Kargolar && _aktifTablo != AktifTablo.Gecikenler) return;

            if (_aktifTablo == AktifTablo.Gecikenler &&
                kolon != "GecikmeDurumu" && kolon != "DurumAdi" && kolon != "Oncelik")
            {
                e.CellStyle.BackColor = Tema.GeciktiArka;
                e.CellStyle.ForeColor = Tema.Yazi;
            }
        }

        /* Durum, Öncelik ve Gecikme Durumu hücrelerini yumuşak köşeli rozet olarak çizer. */
        private void GridKargolar_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string kolon = gridKargolar.Columns[e.ColumnIndex].Name;
            bool rozet = false;

            if (_aktifTablo == AktifTablo.Kargolar || _aktifTablo == AktifTablo.Gecikenler)
                rozet = kolon == "DurumAdi" || kolon == "Oncelik" || kolon == "GecikmeDurumu";
            else if (_aktifTablo == AktifTablo.Loglar)
                rozet = kolon == "Islem";

            if (!rozet) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background |
                                  DataGridViewPaintParts.SelectionBackground |
                                  DataGridViewPaintParts.Border);
            string metin = e.Value == null || e.Value == DBNull.Value ? "" : e.Value.ToString();
            Tema.RozetCiz(e.Graphics, e.CellBounds, metin, Tema.RozetTipi(metin));
            e.Handled = true;
        }

        private void DashboardYukle()
        {
            DataTable dt = Db.Query("sp_DashboardOzet");
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            lblKpiSubeDeger.Text = r["AktifSubeSayisi"] == DBNull.Value ? "0" : r["AktifSubeSayisi"].ToString();
            lblKpiDurumDeger.Text = r["DurumSayisi"] == DBNull.Value ? "0" : r["DurumSayisi"].ToString();
            lblKpiToplamDeger.Text = r["ToplamKargoSayisi"] == DBNull.Value ? "0" : r["ToplamKargoSayisi"].ToString();
            lblKpiCiroDeger.Text = r["ToplamCiro"] == DBNull.Value
                ? "0,00 ₺"
                : Convert.ToDecimal(r["ToplamCiro"]).ToString("N2") + " ₺";

            if (r["OrtalamaUcret"] != DBNull.Value)
                lblKpiUcretDeger.Text = Convert.ToDecimal(r["OrtalamaUcret"]).ToString("N2") + " ₺";
            else lblKpiUcretDeger.Text = "-";

            int geciken = r.Table.Columns.Contains("GecikenKargoSayisi") && r["GecikenKargoSayisi"] != DBNull.Value
                ? Convert.ToInt32(r["GecikenKargoSayisi"]) : 0;

            lblKpiGecikenDeger.Text = geciken.ToString();
            lblKpiGecikenBaslik.Tag = geciken > 0 ? "Fore:Hata" : "Fore:YaziSoluk";
            lblKpiGecikenDeger.Tag = geciken > 0 ? "Fore:Hata" : "Fore:Basarili";
            Tema.KartVurgula(pnlKpiGeciken, geciken > 0 ? "Hata" : "Basarili",
                             geciken > 0 ? "Hata" : "Basarili", true, geciken > 0);
            Tema.MenuBadgeAyarla(btnMenuGeciken, geciken);
            lblDbBadge.Text = "● MSSQL Bağlı | " + lblKpiToplamDeger.Text + " Aktif Gönderi";
            Tema.RozetAyarla(lblDbBadge, "Basarili");
        }

        private void LoglariYukle()
        {
            DataTable dt = Db.Query("sp_LogOzeti");
            if (_aktifTablo == AktifTablo.Loglar)
            {
                gridKargolar.DataSource = dt;
                LogGridKolonDuzenle();
            }
        }

        private void LogGridKolonDuzenle()
        {
            Tema.KolonAyarla(Sutun("LogId"), "Log ID", 70, 70, true);
            Tema.KolonAyarla(Sutun("KargoId"), "Kargo ID", 80, 80, true);

            var eskiUcret = Sutun("EskiUcret");
            Tema.KolonAyarla(eskiUcret, "Eski Ücret", 100, 100, true);
            if (eskiUcret != null) eskiUcret.DefaultCellStyle.Format = "N2";

            var yeniUcret = Sutun("YeniUcret");
            Tema.KolonAyarla(yeniUcret, "Yeni Ücret", 100, 100, true);
            if (yeniUcret != null) yeniUcret.DefaultCellStyle.Format = "N2";

            Tema.KolonAyarla(Sutun("EskiDurum"), "Eski Durum", 110, 100);
            Tema.KolonAyarla(Sutun("YeniDurum"), "Yeni Durum", 110, 100);
            Tema.KolonAyarla(Sutun("Islem"), "İşlem", 100, 90);

            var tarih = Sutun("LogTarihi");
            Tema.KolonAyarla(tarih, "Log Tarihi", 150, 140);
            if (tarih != null) tarih.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
        }

        private void KargoEkraniniGoster()
        {
            _aktifTablo = AktifTablo.Kargolar;
            lblGridBaslik.Text = "Kargo Listesi (Şube + Durum JOIN • Gecikme Durumu)";
            KargolariYukle(_aktifFiltreSehir);
        }

        private void GecikenKargolariGoster()
        {
            _aktifTablo = AktifTablo.Gecikenler;
            lblGridBaslik.Text = "Geciken Kargolar (sp_KargoListele • @SadeceGecikenler = 1)";
            KargolariYukle(_aktifFiltreSehir, true);
            DurumYaz("Geciken kargolar kırmızı vurguyla listeleniyor.", false);
        }

        private void LogEkraniniGoster()
        {
            _aktifTablo = AktifTablo.Loglar;
            lblGridBaslik.Text = "SP / Log Özeti (sp_LogOzeti - Son 10)";
            LoglariYukle();
            DurumYaz("SP / Log özeti görüntüleniyor.", false);
        }

        private void SehirRaporunuGoster()
        {
            try
            {
                _aktifTablo = AktifTablo.SehirRaporu;
                lblGridBaslik.Text = "Şehir Raporu (vw_SehirOzetRaporu / sp_SehirRaporu)";
                DataTable dt = Db.Query("sp_SehirRaporu");
                gridKargolar.DataSource = dt;
                SehirRaporuKolonDuzenle();
                DurumYaz("Şehir raporu yüklendi.", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Rapor hatası: " + HataMesaji(ex), true);
            }
        }

        private void SehirRaporuKolonDuzenle()
        {
            Tema.KolonAyarla(Sutun("Sehir"), "Şehir", 130, 120);

            var toplamKargo = Sutun("ToplamKargo");
            Tema.KolonAyarla(toplamKargo, "Toplam Kargo", 100, 100, true);
            if (toplamKargo != null) toplamKargo.DefaultCellStyle.Format = "N0";

            var teslimEdilen = Sutun("TeslimEdilen");
            Tema.KolonAyarla(teslimEdilen, "Teslim Edilen", 100, 100, true);
            if (teslimEdilen != null) teslimEdilen.DefaultCellStyle.Format = "N0";

            var toplamCiro = Sutun("ToplamCiro");
            Tema.KolonAyarla(toplamCiro, "Toplam Ciro (₺)", 130, 120, true);
            if (toplamCiro != null) toplamCiro.DefaultCellStyle.Format = "N2";

            var ortalamaUcret = Sutun("OrtalamaUcret");
            Tema.KolonAyarla(ortalamaUcret, "Ortalama Ücret (₺)", 140, 130, true);
            if (ortalamaUcret != null) ortalamaUcret.DefaultCellStyle.Format = "N2";
        }

        private void CmbSehir_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            string sehir = cmbSehir.SelectedValue == null ? null : cmbSehir.SelectedValue.ToString();
            try
            {
                _aktifFiltreSehir = (sehir == "Tümü") ? null : sehir;
                SubeleriYukle(_aktifFiltreSehir);
                if (_aktifTablo == AktifTablo.Kargolar || _aktifTablo == AktifTablo.Gecikenler)
                    KargolariYukle(_aktifFiltreSehir, _aktifTablo == AktifTablo.Gecikenler);
                DurumYaz(_aktifFiltreSehir == null ? "Tüm şehirler listeleniyor." : _aktifFiltreSehir + " şehri için filtre uygulandı.", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Filtre hatası: " + HataMesaji(ex), true);
            }
        }

        /* Seçili kargonun sp_KargoTakipDetay verisiyle sağ paneli ve dikey zaman çizelgesini doldurur. */
        private void CanliTakipYukle(int kargoId)
        {
            try
            {
                DataSet ds = Db.QueryDataSet("sp_KargoTakipDetay", Db.P("@KargoId", kargoId));
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    CanliTakipTemizle();
                    return;
                }

                DataRow r = ds.Tables[0].Rows[0];
                string takipNo = StrOzet(r, "TakipNo", "-");
                string alici = StrOzet(r, "AliciAd", "-");
                string sehir = StrOzet(r, "Sehir", "-");
                string sube = StrOzet(r, "SubeAdi", "-");
                string durum = StrOzet(r, "DurumAdi", "-");
                string oncelik = StrOzet(r, "Oncelik", "-");
                string gecikme = StrOzet(r, "GecikmeDurumu", "Zamanında");
                string ucret = r["Ucret"] == DBNull.Value ? "-" : Convert.ToDecimal(r["Ucret"]).ToString("N2") + " ₺";
                string desi = r["Desi"] == DBNull.Value ? "-" : Convert.ToDecimal(r["Desi"]).ToString("N2");
                string tahmini = r["TahminiTeslimTarihi"] == DBNull.Value
                    ? "-" : Convert.ToDateTime(r["TahminiTeslimTarihi"]).ToString("dd.MM.yyyy");

                lblTakipBaslik.Text = takipNo + " — " + alici;
                lblTakipSube.Text = sube + "  •  " + durum;

                lblOzetCikis.Text = "Çıkış / Şube: " + sehir + " (" + sube + ")";
                lblOzetAlici.Text = "Alıcı: " + alici;
                lblOzetUcretDesi.Text = "Ücret / Desi: " + ucret + " • " + desi + " Desi • " + oncelik;
                lblOzetTeslim.Text = "Tahmini Teslim & Durum: " + tahmini;
                Tema.RozetAyarla(lblOzetGecikme, Tema.RozetTipi(gecikme));
                lblOzetGecikme.Text = gecikme;

                ZamanCizelgesiDoldur(ds.Tables.Count > 1 ? ds.Tables[1] : null, r);
            }
            catch (Exception ex)
            {
                DurumYaz("Canlı takip hatası: " + HataMesaji(ex), true);
            }
        }

        private void ZamanCizelgesiDoldur(DataTable loglar, DataRow kargo)
        {
            pnlTimelineIcerik.Controls.Clear();
            pnlTimelineIcerik.SuspendLayout();

            int adimSayisi = 0;
            if (loglar != null && loglar.Rows.Count > 0)
            {
                // Dock.Top: son eklenen en üstte görünür => kronolojik sıra için sondan başa ekle.
                for (int i = loglar.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow r = loglar.Rows[i];
                    string islem = StrOzet(r, "Islem", "Hareket");
                    string tarih = r["LogTarihi"] == DBNull.Value
                        ? "-" : Convert.ToDateTime(r["LogTarihi"]).ToString("dd.MM.yyyy HH:mm");
                    string tur = Tema.RozetTipi(islem);
                    string detay = "";
                    string eskiDurum = StrOzet(r, "EskiDurum", "");
                    string yeniDurum = StrOzet(r, "YeniDurum", "");
                    if (!string.IsNullOrEmpty(eskiDurum) && !string.IsNullOrEmpty(yeniDurum) && eskiDurum != yeniDurum)
                        detay = eskiDurum + " → " + yeniDurum;
                    else if (!string.IsNullOrEmpty(yeniDurum))
                        detay = "Durum: " + yeniDurum;
                    if (r["YeniUcret"] != DBNull.Value)
                        detay += (detay.Length > 0 ? "  •  " : "") + Convert.ToDecimal(r["YeniUcret"]).ToString("N2") + " ₺";

                    pnlTimelineIcerik.Controls.Add(TimelineAdim(islem + "  •  " + tarih,
                        string.IsNullOrEmpty(detay) ? "Kargo hareketi kaydedildi." : detay, tur));
                    adimSayisi++;
                }
            }
            else
            {
                string tarih = kargo["OlusturmaTarihi"] == DBNull.Value
                    ? "-" : Convert.ToDateTime(kargo["OlusturmaTarihi"]).ToString("dd.MM.yyyy HH:mm");
                pnlTimelineIcerik.Controls.Add(TimelineAdim("Kargo Oluşturuldu  •  " + tarih,
                    "Hareket logu bulunamadı.", "Basarili"));
                adimSayisi = 1;
            }

            pnlTimelineIcerik.Height = Math.Max(adimSayisi * 60 + 8, 60);
            pnlTimelineIcerik.ResumeLayout(true);
            pnlTimelineIcerik.Invalidate();
        }

        private Panel TimelineAdim(string baslik, string detay, string tur)
        {
            var adim = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.Transparent,
                Tag = "TimelineAdim:" + tur,
                Padding = new Padding(34, 4, 8, 2)
            };
            var lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Tag = "Fore:" + tur,
                Dock = DockStyle.Top,
                Height = 18,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            var lblDetay = new Label
            {
                Text = detay,
                Font = Tema.KucukFont,
                Tag = "Fore:YaziSoluk",
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.TopLeft,
                BackColor = Color.Transparent
            };
            adim.Controls.Add(lblDetay);
            adim.Controls.Add(lblBaslik);
            Tema.TemaUygula(adim);
            return adim;
        }

        private void CanliTakipTemizle()
        {
            lblTakipBaslik.Text = "Seçili Kargo Canlı Takip";
            lblTakipSube.Text = "Canlı takip önizlemesi";
            lblOzetCikis.Text = "Çıkış / Şube: -";
            lblOzetAlici.Text = "Alıcı: -";
            lblOzetUcretDesi.Text = "Ücret / Desi: -";
            lblOzetTeslim.Text = "Tahmini Teslim & Durum: -";
            Tema.RozetAyarla(lblOzetGecikme, "Soluk");
            lblOzetGecikme.Text = "-";
            pnlTimelineIcerik.Controls.Clear();
            pnlTimelineIcerik.Height = 60;
            pnlTimelineIcerik.Invalidate();
        }

        private static string StrOzet(DataRow r, string kolon, string varsayilan)
        {
            return r.Table.Columns.Contains(kolon) && r[kolon] != null && r[kolon] != DBNull.Value
                ? r[kolon].ToString() : varsayilan;
        }

        private void GridKargolar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_aktifTablo != AktifTablo.Kargolar && _aktifTablo != AktifTablo.Gecikenler) return;
            DataGridViewRow row = gridKargolar.Rows[e.RowIndex];
            if (row.Cells["KargoId"].Value == null) return;

            try
            {
                _yukleniyor = true;
                _seciliKargoId = Convert.ToInt32(row.Cells["KargoId"].Value);

                string sehir = row.Cells["Sehir"].Value == null ? "" : row.Cells["Sehir"].Value.ToString();
                int subeId = Convert.ToInt32(row.Cells["SubeId"].Value);
                int durumId = Convert.ToInt32(row.Cells["DurumId"].Value);

                if (_aktifFiltreSehir == null)
                {
                    if (cmbSehir.Items.Count > 0) cmbSehir.SelectedIndex = 0;
                    SubeleriYukle(sehir);
                }
                else
                {
                    cmbSehir.SelectedValue = sehir;
                    SubeleriYukle(_aktifFiltreSehir);
                }

                cmbSube.SelectedValue = subeId;
                if (cmbSube.SelectedIndex < 0 && cmbSube.Items.Count > 0) cmbSube.SelectedIndex = 0;

                cmbDurum.SelectedValue = durumId;
                txtAlici.Text = row.Cells["AliciAd"].Value == null ? "" : row.Cells["AliciAd"].Value.ToString();

                txtUcret.Text = row.Cells["Ucret"].Value == null || row.Cells["Ucret"].Value == DBNull.Value
                    ? ""
                    : Convert.ToDecimal(row.Cells["Ucret"].Value).ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));

                txtDesi.Text = row.Cells["Desi"].Value == null || row.Cells["Desi"].Value == DBNull.Value
                    ? "1,00"
                    : Convert.ToDecimal(row.Cells["Desi"].Value).ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));

                string oncelik = row.Cells["Oncelik"].Value == null || row.Cells["Oncelik"].Value == DBNull.Value
                    ? "Standart"
                    : row.Cells["Oncelik"].Value.ToString();
                cmbOncelik.SelectedItem = oncelik;

                if (row.Cells["TahminiTeslimTarihi"].Value != null && row.Cells["TahminiTeslimTarihi"].Value != DBNull.Value)
                {
                    DateTime tahmini = Convert.ToDateTime(row.Cells["TahminiTeslimTarihi"].Value);
                    if (tahmini >= dtpTahminiTeslim.MinDate && tahmini <= dtpTahminiTeslim.MaxDate)
                        dtpTahminiTeslim.Value = tahmini;
                }
                else dtpTahminiTeslim.Value = DateTime.Today.AddDays(3);

                CanliTakipYukle(_seciliKargoId.Value);
                DurumYaz("Kayıt seçildi. Güncelleme veya silme yapabilirsiniz.", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Seçim hatası: " + HataMesaji(ex), true);
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void GridKargolar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_aktifTablo != AktifTablo.Kargolar && _aktifTablo != AktifTablo.Gecikenler) return;
            if (!gridKargolar.Columns.Contains("TakipNo")) return;
            object val = gridKargolar.Rows[e.RowIndex].Cells["TakipNo"].Value;
            if (val == null || val == DBNull.Value) return;

            OzelAramaFormuAc(val.ToString(), true);
            DurumYaz("Takip Detay / Zaman Çizelgesi açıldı: " + val, false);
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!FormDogrula(false)) return;
            try
            {
                string takipNo = TakipNoUret();
                decimal ucret = UcretOku();
                decimal desi = DesiOku();
                string oncelik = cmbOncelik.SelectedItem == null ? "Standart" : cmbOncelik.SelectedItem.ToString();

                Db.Execute("sp_KargoEkle",
                    Db.P("@TakipNo", takipNo),
                    Db.P("@SubeId", Convert.ToInt32(cmbSube.SelectedValue)),
                    Db.P("@DurumId", Convert.ToInt32(cmbDurum.SelectedValue)),
                    Db.P("@AliciAd", txtAlici.Text.Trim()),
                    Db.P("@Ucret", ucret),
                    Db.P("@Desi", desi),
                    Db.P("@Oncelik", oncelik),
                    Db.P("@TahminiTeslimTarihi", dtpTahminiTeslim.Value.Date));

                KargolariYukle(_aktifFiltreSehir, _aktifTablo == AktifTablo.Gecikenler);
                DashboardYukle();
                LoglariYukle();
                FormuTemizle();
                DurumYaz("Kargo eklendi. Takip No: " + takipNo, false);
            }
            catch (Exception ex)
            {
                DurumYaz("Ekleme hatası: " + HataMesaji(ex), true);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliKargoId.HasValue)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir kargo seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!FormDogrula(true)) return;

            try
            {
                string takipNo = SeciliTakipNo();
                if (string.IsNullOrWhiteSpace(takipNo)) takipNo = TakipNoUret();

                decimal ucret = UcretOku();
                decimal desi = DesiOku();
                string oncelik = cmbOncelik.SelectedItem == null ? "Standart" : cmbOncelik.SelectedItem.ToString();

                Db.Execute("sp_KargoGuncelle",
                    Db.P("@KargoId", _seciliKargoId.Value),
                    Db.P("@TakipNo", takipNo),
                    Db.P("@SubeId", Convert.ToInt32(cmbSube.SelectedValue)),
                    Db.P("@DurumId", Convert.ToInt32(cmbDurum.SelectedValue)),
                    Db.P("@AliciAd", txtAlici.Text.Trim()),
                    Db.P("@Ucret", ucret),
                    Db.P("@Desi", desi),
                    Db.P("@Oncelik", oncelik),
                    Db.P("@TahminiTeslimTarihi", dtpTahminiTeslim.Value.Date));

                KargolariYukle(_aktifFiltreSehir, _aktifTablo == AktifTablo.Gecikenler);
                DashboardYukle();
                LoglariYukle();
                DurumYaz("Kargo güncellendi: " + takipNo, false);
            }
            catch (Exception ex)
            {
                DurumYaz("Güncelleme hatası: " + HataMesaji(ex), true);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!_seciliKargoId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden bir kargo seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show(
                "Seçili kargo silinsin mi?\n\nKargo ID: " + _seciliKargoId.Value +
                "\nBu işlem geri alınamaz. (Log kaydı korunur.)",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (onay != DialogResult.Yes) return;

            try
            {
                int silinenId = _seciliKargoId.Value;
                string takipNo = SeciliTakipNo() ?? ("ID:" + silinenId);
                Db.Execute("sp_KargoSil", Db.P("@KargoId", silinenId));
                FormuTemizle();
                KargolariYukle(_aktifFiltreSehir, _aktifTablo == AktifTablo.Gecikenler);
                DashboardYukle();
                LoglariYukle();
                DurumYaz("Kargo silindi: " + takipNo, false);
            }
            catch (Exception ex)
            {
                DurumYaz("Silme hatası: " + HataMesaji(ex), true);
            }
        }

        private void FiltreleriSifirla()
        {
            _gelismisFiltre = null;
            _yukleniyor = true;
            try
            {
                txtArama.Clear();
                if (cmbDurumFiltre.Items.Count > 0) cmbDurumFiltre.SelectedIndex = 0;
                if (cmbOncelikFiltre.Items.Count > 0) cmbOncelikFiltre.SelectedIndex = 0;
                if (cmbSehir.Items.Count > 0) cmbSehir.SelectedIndex = 0;
                _aktifFiltreSehir = null;
                SubeleriYukle(null);
            }
            finally { _yukleniyor = false; }

            if (_aktifTablo == AktifTablo.Kargolar || _aktifTablo == AktifTablo.Gecikenler)
                KargolariYukle(null, _aktifTablo == AktifTablo.Gecikenler);
            DurumYaz("Tüm arama ve filtreler sıfırlandı.", false);
        }

        private void BtnCsv_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = gridKargolar.DataSource as DataTable;
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV dosyası (*.csv)|*.csv";
                    sfd.FileName = (_aktifTablo == AktifTablo.Kargolar ? "Kargolar" :
                                    _aktifTablo == AktifTablo.Gecikenler ? "GecikenKargolar" :
                                    _aktifTablo == AktifTablo.Loglar ? "Loglar" : "SehirRaporu") +
                                   "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    var sb = new StringBuilder();
                    foreach (DataColumn col in dt.Columns)
                        sb.Append(CsvCell(col.ColumnName)).Append(',');
                    sb.Length--;
                    sb.AppendLine();

                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (DataColumn col in dt.Columns)
                            sb.Append(CsvCell(row[col] == DBNull.Value ? "" : row[col].ToString())).Append(',');
                        sb.Length--;
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    DurumYaz("CSV dışa aktarıldı: " + Path.GetFileName(sfd.FileName), false);
                }
            }
            catch (Exception ex)
            {
                DurumYaz("CSV hatası: " + HataMesaji(ex), true);
            }
        }

        private string CsvCell(string value)
        {
            string v = value == null ? "" : value.Replace("\r", " ").Replace("\n", " ");
            if (v.Contains(",") || v.Contains("\"") || v.Contains(";"))
                v = "\"" + v.Replace("\"", "\"\"") + "\"";
            return v;
        }
    }
}
