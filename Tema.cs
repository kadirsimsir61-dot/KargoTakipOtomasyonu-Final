using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace KargoTakip
{
    /* v3.0 Final: Kurumsal çift tema (Koyu / Açık) altyapısı.
       Tüm renkler çalışan paletten okunur; TemaUygula açık formu ve tüm alt kontrolleri anında yeniden boyar.
       Yuvarlatılmış kartlar, üst/alt vurgu şeritleri, rozet boyama ve akıcı hover. */
    internal static class Tema
    {
        public static bool Koyu = true;

        private static Color R(int r, int g, int b) { return Color.FromArgb(r, g, b); }
        private static Color H(string hex) { return ColorTranslator.FromHtml(hex); }

        // Koyu: derin antrasit/lacivert + turuncu / camgöbeği
        // Açık: buz beyazı + beyaz kartlar + koyu lacivert metin
        public static Color ArkaPlan        { get { return Koyu ? H("#0D1522") : H("#F3F6FA"); } }
        public static Color Panel           { get { return Koyu ? H("#141E30") : H("#FFFFFF"); } }
        public static Color Kart            { get { return Koyu ? H("#141E30") : H("#FFFFFF"); } }
        public static Color KartAlternatif  { get { return Koyu ? H("#182437") : H("#F7F9FC"); } }
        public static Color PanelAcik       { get { return Koyu ? H("#1D2B42") : H("#EAF0F8"); } }
        public static Color TopBar          { get { return Koyu ? H("#101A2A") : H("#FFFFFF"); } }
        public static Color Sidebar         { get { return Koyu ? H("#101A2A") : H("#F8FAFD"); } }
        public static Color Girdi           { get { return Koyu ? H("#0F1929") : H("#FFFFFF"); } }
        public static Color Kenarlik        { get { return Koyu ? H("#24324A") : H("#D5DFEC"); } }
        public static Color Vurgu           { get { return H("#F28C28"); } }
        public static Color VurguKoyu       { get { return H("#DC7A1B"); } }
        public static Color VurguYazi       { get { return H("#101824"); } }
        public static Color Camgobegi       { get { return H("#1EA7FD"); } }
        public static Color CamgobegiKoyu   { get { return H("#1286D4"); } }
        public static Color Basarili        { get { return H("#22C55E"); } }
        public static Color BasariliKoyu    { get { return H("#16A34A"); } }
        public static Color Hata            { get { return H("#EF4444"); } }
        public static Color HataKoyu        { get { return H("#DC2626"); } }
        public static Color Uyari           { get { return H("#F59E0B"); } }
        public static Color Mor             { get { return H("#A855F7"); } }
        public static Color Yazi            { get { return Koyu ? H("#EAF1FB") : H("#16233C"); } }
        public static Color YaziSoluk       { get { return Koyu ? H("#9AAEC8") : H("#5C708C"); } }
        public static Color GridBaslikArka  { get { return Koyu ? H("#1B2940") : H("#EDF2F9"); } }
        public static Color GridBaslikYazi  { get { return Koyu ? H("#C2D2E8") : H("#263A5C"); } }
        public static Color GeciktiArka     { get { return Koyu ? H("#2E1A22") : H("#FFF1F1"); } }
        public static Color HoverAcik       { get { return Koyu ? H("#253652") : H("#E6EEF8"); } }
        public static Color SilBtn          { get { return Koyu ? H("#8F252D") : H("#B4232B"); } }
        public static Color SilBtnUzeri     { get { return Koyu ? H("#B03039") : H("#981B22"); } }
        public static Color NoytrBtn        { get { return Koyu ? H("#22304A") : H("#E9EFF7"); } }
        public static Color NoytrBtnUzeri   { get { return Koyu ? H("#2D3F5E") : H("#DCE6F3"); } }

        /* Yüksek kontrastlı rozet paletleri (Durum, Öncelik, Gecikme Durumu, Log İşlem, Zaman Çizelgesi) */
        public static Color RozetArka(string tur)
        {
            bool k = Koyu;
            switch (tur)
            {
                case "Basarili": return k ? R(18, 60, 42)   : R(220, 252, 231);
                case "Hata":     return k ? R(88, 27, 33)   : R(254, 226, 226);
                case "Uyari":    return k ? R(80, 57, 14)   : R(254, 243, 199);
                case "Vurgu":    return k ? R(82, 46, 18)   : R(255, 237, 213);
                case "Cam":      return k ? R(16, 56, 88)   : R(224, 242, 255);
                case "Mor":      return k ? R(62, 31, 90)   : R(243, 232, 255);
                default:         return k ? R(38, 51, 72)   : R(235, 240, 247);
            }
        }
        public static Color RozetYazi(string tur)
        {
            bool k = Koyu;
            switch (tur)
            {
                case "Basarili": return k ? R(110, 231, 183) : R(21, 128, 61);
                case "Hata":     return k ? R(252, 165, 165) : R(185, 28, 28);
                case "Uyari":    return k ? R(252, 211, 77)  : R(146, 94, 4);
                case "Vurgu":    return k ? R(253, 186, 116) : R(154, 72, 10);
                case "Cam":      return k ? R(125, 211, 252) : R(12, 88, 145);
                case "Mor":      return k ? R(216, 180, 254) : R(126, 34, 206);
                default:         return k ? R(203, 213, 225) : R(71, 85, 105);
            }
        }

        /* Etiket metnine göre rozet tipi döndürür. */
        public static string RozetTipi(string metin)
        {
            if (metin == null) return "Soluk";
            string m = metin.Trim();
            if (m == "Teslim Edildi" || m == "Zamanında" || m == "Ekleme") return "Basarili";
            if (m == "Dağıtımda" || m == "Kırılabilir") return "Vurgu";
            if (m == "Yolda" || m == "Güncelleme") return "Cam";
            if (m == "Şubede" || m == "Bugün Son Gün") return "Uyari";
            if (m == "Gecikti" || m == "Silme") return "Hata";
            if (m == "Ekspres") return "Mor";
            return "Soluk";
        }

        public static readonly Font BaslikFont    = new Font("Segoe UI", 15F, FontStyle.Bold);
        public static readonly Font AltBaslikFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font NormalFont    = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font KucukFont     = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font EtiketFont    = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        public static readonly Font RozetFont     = new Font("Segoe UI", 8F, FontStyle.Bold);
        public static readonly Font KpiDegerFont  = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font KpiBaslikFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font ButonFont     = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font MenuFont      = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public static void TemaDegistir() { Koyu = !Koyu; }

        public static void FormAyarla(Form form)
        {
            form.BackColor = ArkaPlan;
            form.ForeColor = Yazi;
            form.Font = NormalFont;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimumSize = new Size(1280, 730);
        }

        public static void PanelAyarla(Panel panel, Color? renk = null)
        {
            panel.BackColor = renk ?? Panel;
            panel.ForeColor = Yazi;
        }

        public static void LabelAyarla(Label lbl, bool baslik = false, bool soluk = false)
        {
            lbl.ForeColor = soluk ? YaziSoluk : Yazi;
            lbl.Font = baslik ? AltBaslikFont : NormalFont;
            lbl.BackColor = Color.Transparent;
        }

        /* Modern buton: 'Birincil', 'Cam', 'Sil', 'Noytr', 'Csv', 'OzelArama', 'Normal' stilleri. */
        public static void ButtonAyarla(Button btn, string stil = "Normal")
        {
            btn.Tag = stil;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = ButonFont;
            btn.Cursor = Cursors.Hand;
            btn.Height = 34;
            Yuvarlat(btn, 8);
            UygulaButon(btn, stil);
        }

        public static void ButtonAyarla(Button btn, bool birincil)
        {
            ButtonAyarla(btn, birincil ? "Birincil" : "Normal");
        }

        public static void MenuButtonAyarla(Button btn, bool aktif = false)
        {
            btn.Tag = aktif ? "MenuAktif" : "MenuNormal";
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = aktif ? HoverAcik : Color.Transparent;
            btn.ForeColor = aktif ? Yazi : YaziSoluk;
            btn.Font = MenuFont;
            btn.Cursor = Cursors.Hand;
            btn.Height = 42;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 8, 0);
            btn.FlatAppearance.MouseOverBackColor = HoverAcik;

            object kayit;
            if (!MenuCizimliler.TryGetValue(btn, out kayit))
            {
                MenuCizimliler.Add(btn, new object());
                btn.Paint += MenuButton_Paint;
            }
            btn.Invalidate();
        }

        private static readonly ConditionalWeakTable<Button, object> MenuCizimliler =
            new ConditionalWeakTable<Button, object>();
        private static readonly ConditionalWeakTable<Button, Panel> MenuRozetPanel =
            new ConditionalWeakTable<Button, Panel>();

        /* Sol menüdeki kırmızı yuvarlak geciken kargo sayacını günceller.
           Rozet, butonun üstünde ayrı bir child Panel olarak çizilir; böylece WinForms butonunun
           kendi arka plan boyamasının altında kalmaz ve her temada net görünür. */
        public static void MenuBadgeAyarla(Button btn, int sayi)
        {
            if (btn == null) return;
            Panel rozet;
            if (MenuRozetPanel.TryGetValue(btn, out rozet))
            {
                rozet.Tag = "MenuRozet:" + sayi;
                rozet.Visible = sayi > 0;
                rozet.Invalidate();
                return;
            }
            if (sayi <= 0) return;

            rozet = new Panel
            {
                Width = 24,
                Height = 24,
                BackColor = Color.Transparent,
                Enabled = false,
                Tag = "MenuRozet:" + sayi
            };
            rozet.Paint += MenuRozet_Paint;
            MenuRozetPanel.Add(btn, rozet);
            btn.Controls.Add(rozet);

            EventHandler yerles = null;
            yerles = (s, e) =>
            {
                rozet.Left = Math.Max(4, btn.Width - rozet.Width - 10);
                rozet.Top = Math.Max(0, (btn.Height - rozet.Height) / 2);
            };
            btn.Resize += yerles;
            yerles(null, EventArgs.Empty);
        }

        private static void MenuRozet_Paint(object sender, PaintEventArgs e)
        {
            var pnl = sender as Panel;
            if (pnl == null || pnl.Tag == null) return;
            string tag = pnl.Tag.ToString();
            int sayi;
            if (!tag.StartsWith("MenuRozet:") ||
                !int.TryParse(tag.Substring(10), out sayi)) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(1, 1, pnl.Width - 2, pnl.Height - 2);
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(r);
                using (var b = new SolidBrush(Hata)) g.FillPath(b, path);
                using (var pen = new Pen(Color.FromArgb(120, 255, 255, 255), 1)) g.DrawPath(pen, path);
            }
            using (var brush = new SolidBrush(Color.White))
            using (var sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(sayi.ToString(), RozetFont, brush, r, sf);
            }
        }

        private static void MenuButton_Paint(object sender, PaintEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            string tag = btn.Tag == null ? "" : btn.Tag.ToString();

            // Aktif sekmenin sol kenarında dikey turuncu vurgu şeridi
            if (tag == "MenuAktif")
            {
                using (var b = new SolidBrush(Vurgu))
                    g.FillRectangle(b, 0, 4, 4, Math.Max(4, btn.Height - 8));
            }
        }

        public static void TextBoxAyarla(TextBox txt)
        {
            txt.BackColor = Girdi;
            txt.ForeColor = Yazi;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = NormalFont;
        }

        public static void ComboBoxAyarla(ComboBox cmb)
        {
            cmb.BackColor = Girdi;
            cmb.ForeColor = Yazi;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.Font = NormalFont;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public static void DateTimePickerAyarla(DateTimePicker dtp)
        {
            dtp.BackColor = Girdi;
            dtp.ForeColor = Yazi;
            dtp.Font = NormalFont;
            dtp.Format = DateTimePickerFormat.Short;
            dtp.CustomFormat = "dd.MM.yyyy";
            dtp.ShowCheckBox = false;
        }

        public static void GridAyarla(DataGridView grid)
        {
            grid.BackgroundColor = Kart;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Kenarlik;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoGenerateColumns = true;

            grid.ColumnHeadersDefaultCellStyle.BackColor = GridBaslikArka;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = GridBaslikYazi;
            grid.ColumnHeadersDefaultCellStyle.Font = EtiketFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridBaslikArka;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = GridBaslikYazi;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.ColumnHeadersHeight = 32;

            grid.DefaultCellStyle.BackColor = Kart;
            grid.DefaultCellStyle.ForeColor = Yazi;
            grid.DefaultCellStyle.SelectionBackColor = Koyu ? R(42, 61, 90) : R(255, 235, 209);
            grid.DefaultCellStyle.SelectionForeColor = Yazi;
            grid.DefaultCellStyle.Font = NormalFont;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = KartAlternatif;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Yazi;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = grid.DefaultCellStyle.SelectionBackColor;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Yazi;
            grid.RowTemplate.Height = 36;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        }

        /* Grid sütunlarını orantılı genişlik ve okunabilir hizalama ile ayarlar.
           Sayısal sütunlar sağa hizalı + 12px sağ padding alır. */
        public static void KolonAyarla(DataGridViewColumn col, string baslik, float fillWeight, int minWidth, bool sagHizali = false)
        {
            if (col == null) return;

            col.HeaderText = baslik;
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            col.FillWeight = fillWeight;
            col.MinimumWidth = minWidth;

            if (sagHizali)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Padding = new Padding(0, 0, 12, 0);
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.HeaderCell.Style.Padding = new Padding(0, 0, 12, 0);
            }
            else
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                col.DefaultCellStyle.Padding = new Padding(7, 0, 5, 0);
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                col.HeaderCell.Style.Padding = new Padding(7, 0, 5, 0);
            }
        }

        /* Yuvarlatılmış köşeli, ince çerçeveli modern kart boyaması.
           "Serit:<Renk>" üst şerit, "SeritAlt:<Renk>" alt şerit, "Cerceve:<Renk>" çerçeve rengini belirler. */
        public static void KartBoya(Panel panel, int radius = 12)
        {
            panel.Tag = "KartYuvarlak";
            panel.BackColor = Color.Transparent;
            panel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = panel.ClientRectangle;
                rect.Width -= 1;
                rect.Height -= 1;
                if (rect.Width < 6 || rect.Height < 6) return;

                string ptag = panel.Tag == null ? "" : panel.Tag.ToString();
                Color kenar = Kenarlik;
                if (ptag.StartsWith("Cerceve:"))
                    kenar = RenkAdi(ptag.Substring(8));

                using (var path = YuvarlakYol(rect, radius))
                {
                    using (var brush = new SolidBrush(Kart))
                        g.FillPath(brush, path);

                    foreach (Control c in panel.Controls)
                    {
                        string t = c.Tag == null ? "" : c.Tag.ToString();
                        if (t.StartsWith("Serit:") || t.StartsWith("SeritAlt:"))
                        {
                            bool alt = t.StartsWith("SeritAlt:");
                            Color seritRengi = RenkAdi(t.Substring(alt ? 9 : 6));
                            int kalinlik = Math.Max(3, Math.Min(5, c.Height));
                            var eskiClip = g.Clip;
                            g.SetClip(path, CombineMode.Intersect);
                            using (var b = new SolidBrush(seritRengi))
                            {
                                if (alt) g.FillRectangle(b, rect.X, rect.Bottom - kalinlik + 1, rect.Width, kalinlik);
                                else g.FillRectangle(b, rect.X, rect.Y, rect.Width, kalinlik);
                            }
                            g.Clip = eskiClip;
                        }
                    }

                    using (var pen = new Pen(kenar, 1))
                        g.DrawPath(pen, path);
                }
            };
        }

        /* İç alt kart (ör. Gönderi Özeti & Rota) için hafif farklı yüzey + yuvarlatılmış çerçeve. */
        public static void AltKartBoya(Panel panel, int radius = 8)
        {
            panel.Tag = "AltKartYuvarlak";
            panel.BackColor = Color.Transparent;
            panel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = panel.ClientRectangle;
                rect.Width -= 1;
                rect.Height -= 1;
                if (rect.Width < 6 || rect.Height < 6) return;
                using (var path = YuvarlakYol(rect, radius))
                {
                    using (var b = new SolidBrush(KartAlternatif)) g.FillPath(b, path);
                    using (var p = new Pen(Kenarlik, 1)) g.DrawPath(p, path);
                }
            };
        }

        /* KPI kartının vurgu şeridini, çerçevesini ve değer rengini günceller. */
        public static void KartVurgula(Panel kart, string accentAd, string degerForeAd, bool altSerit = false, bool cerceve = false)
        {
            if (kart == null) return;
            foreach (Control c in kart.Controls)
            {
                if (c is Panel && (c.Dock == DockStyle.Top || c.Dock == DockStyle.Bottom))
                    c.Tag = (altSerit ? "SeritAlt:" : "Serit:") + accentAd;
                else if (c is TableLayoutPanel)
                {
                    foreach (Control ic in c.Controls)
                        if (ic is Label && ic.Tag != null && ic.Tag.ToString() == "KpiDeger")
                            ic.Tag = "Fore:" + degerForeAd;
                }
            }
            if (cerceve) kart.Tag = "Cerceve:" + accentAd;
            else kart.Tag = "KartYuvarlak";
            TemaUygula(kart);
            kart.Invalidate();
        }

        /* DataGridView hücresine yuvarlatılmış rozet boyar (CellFormatting uyumluluğu). */
        public static void EtiketBoya(DataGridViewCellFormattingEventArgs e, string tur)
        {
            e.CellStyle.BackColor = RozetArka(tur);
            e.CellStyle.ForeColor = RozetYazi(tur);
            e.CellStyle.Font = RozetFont;
            e.CellStyle.SelectionBackColor = RozetArka(tur);
            e.CellStyle.SelectionForeColor = RozetYazi(tur);
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            e.CellStyle.Padding = new Padding(3, 0, 3, 0);
        }

        /* CellPainting ile yumuşak köşeli rozet çizer. */
        public static void RozetCiz(Graphics g, Rectangle hucre, string metin, string tur, int radius = 8)
        {
            if (string.IsNullOrEmpty(metin)) return;
            var r = new Rectangle(hucre.X + 4, hucre.Y + 6, Math.Max(8, hucre.Width - 8), Math.Max(8, hucre.Height - 12));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = YuvarlakYol(r, radius))
            {
                using (var b = new SolidBrush(RozetArka(tur))) g.FillPath(b, path);
                using (var p = new Pen(RozetYazi(tur), 1)) g.DrawPath(p, path);
            }
            using (var brush = new SolidBrush(RozetYazi(tur)))
            using (var sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(metin, RozetFont, brush, new RectangleF(r.X + 3, r.Y, r.Width - 6, r.Height), sf);
            }
        }

        /* Label / Panel rozetlerini (sağ menü sayacı, gönderi özeti.etiket) yuvarlar. */
        public static void RozetAyarla(Control c, string tur)
        {
            c.Tag = "Rozet:" + tur;
            c.BackColor = RozetArka(tur);
            c.ForeColor = RozetYazi(tur);
            Yuvarlat(c, Math.Min(c.Height / 2, 10));
            c.Invalidate();
        }

        /* Açık/koyu tema değiştiğinde tüm control ağacını anında yeniden boyar. */
        public static void TemaUygula(Control kok)
        {
            if (kok == null) return;
            Uygula(kok);
            foreach (Control alt in kok.Controls)
                TemaUygula(alt);

            var grid = kok as DataGridView;
            if (grid != null) grid.Refresh();

            var pnl = kok as Panel;
            if (pnl != null && pnl.Tag != null &&
                (pnl.Tag.ToString().StartsWith("KartYuvarlak") ||
                 pnl.Tag.ToString().StartsWith("AltKartYuvarlak") ||
                 pnl.Tag.ToString().StartsWith("TimelineIcerik")))
                pnl.Invalidate();

            var ctrl = kok as Control;
            if (ctrl != null && ctrl.Tag != null && ctrl.Tag.ToString().StartsWith("Rozet:"))
            {
                string tur = ctrl.Tag.ToString().Substring(6);
                ctrl.BackColor = RozetArka(tur);
                ctrl.ForeColor = RozetYazi(tur);
            }
        }

        private static void Uygula(Control c)
        {
            string tag = c.Tag == null ? "" : c.Tag.ToString();

            if (c is Form)
            {
                c.BackColor = ArkaPlan;
                c.ForeColor = Yazi;
                return;
            }

            if (c is Panel)
            {
                c.ForeColor = Yazi;
                if (tag == "Transparent" || tag.StartsWith("Serit:") || tag.StartsWith("SeritAlt:") ||
                    tag.StartsWith("MenuRozet:"))
                {
                    c.BackColor = Color.Transparent;
                    if (tag.StartsWith("MenuRozet:")) c.Invalidate();
                }
                else if (tag.StartsWith("Accent:"))
                    c.BackColor = RenkAdi(tag.Substring(7));
                else if (tag.StartsWith("Rozet:"))
                    c.BackColor = RozetArka(tag.Substring(6));
                else if (tag.StartsWith("KartYuvarlak") || tag.StartsWith("AltKartYuvarlak") ||
                         tag.StartsWith("TimelineIcerik") || tag.StartsWith("Cerceve:"))
                    c.BackColor = Color.Transparent;
                else if (tag == "TopBar") c.BackColor = TopBar;
                else if (tag == "Sidebar") c.BackColor = Sidebar;
                else if (tag == "Kart") c.BackColor = Kart;
                else if (tag == "Spacer") c.BackColor = ArkaPlan;
                else c.BackColor = Panel;
                return;
            }

            if (c is Label)
            {
                if (tag != "Transparent" && !tag.StartsWith("Rozet:") && c.BackColor != Color.Transparent)
                    c.BackColor = Color.Transparent;
                if (tag.StartsWith("Fore:")) c.ForeColor = RenkAdi(tag.Substring(5));
                else if (!tag.StartsWith("Rozet:")) c.ForeColor = Yazi;
                return;
            }

            if (c is Button)
            {
                var btn = (Button)c;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = tag == "MenuNormal" || tag == "MenuAktif" ? MenuFont : ButonFont;
                UygulaButon(btn, tag);
                if (tag == "MenuNormal" || tag == "MenuAktif") btn.Invalidate();
                return;
            }

            if (c is TextBox) { c.BackColor = Girdi; c.ForeColor = Yazi; return; }
            if (c is ComboBox) { c.BackColor = Girdi; c.ForeColor = Yazi; return; }
            if (c is DateTimePicker) { c.BackColor = Girdi; c.ForeColor = Yazi; return; }
            if (c is CheckBox) { c.BackColor = Color.Transparent; c.ForeColor = Yazi; return; }

            if (c is TabControl)
            {
                var tc = (TabControl)c;
                tc.BackColor = ArkaPlan;
                if (tc.DrawMode != TabDrawMode.OwnerDrawFixed)
                {
                    tc.DrawMode = TabDrawMode.OwnerDrawFixed;
                    tc.Padding = new Point(14, 7);
                    tc.DrawItem += TabControl_DrawItem;
                    tc.MouseMove += (s, e) => tc.Invalidate();
                }
                return;
            }

            if (c is TabPage) { c.BackColor = ArkaPlan; c.ForeColor = Yazi; return; }
            if (c is DataGridView) { GridAyarla((DataGridView)c); return; }

            c.ForeColor = Yazi;
        }

        private static void UygulaButon(Button btn, string stil)
        {
            btn.FlatAppearance.BorderSize = 0;
            switch (stil)
            {
                case "Birincil":
                    btn.BackColor = Vurgu;
                    btn.ForeColor = VurguYazi;
                    btn.FlatAppearance.MouseOverBackColor = VurguKoyu;
                    break;
                case "Cam":
                    btn.BackColor = Camgobegi;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = CamgobegiKoyu;
                    break;
                case "Sil":
                    btn.BackColor = SilBtn;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Hata;
                    btn.FlatAppearance.MouseOverBackColor = SilBtnUzeri;
                    break;
                case "Csv":
                    btn.BackColor = Koyu ? R(18, 56, 40) : R(232, 252, 240);
                    btn.ForeColor = Koyu ? R(110, 231, 183) : R(21, 128, 61);
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Basarili;
                    btn.FlatAppearance.MouseOverBackColor = Koyu ? R(24, 74, 52) : R(212, 245, 226);
                    break;
                case "OzelArama":
                    btn.BackColor = Koyu ? R(48, 34, 20) : R(255, 248, 238);
                    btn.ForeColor = Vurgu;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.FlatAppearance.BorderColor = Vurgu;
                    btn.FlatAppearance.MouseOverBackColor = Koyu ? R(68, 46, 24) : R(255, 235, 210);
                    break;
                case "Tema":
                    btn.BackColor = NoytrBtn;
                    btn.ForeColor = Yazi;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Kenarlik;
                    btn.FlatAppearance.MouseOverBackColor = NoytrBtnUzeri;
                    break;
                case "Noytr":
                    btn.BackColor = NoytrBtn;
                    btn.ForeColor = YaziSoluk;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Kenarlik;
                    btn.FlatAppearance.MouseOverBackColor = NoytrBtnUzeri;
                    break;
                case "MenuAktif":
                    btn.BackColor = HoverAcik;
                    btn.ForeColor = Yazi;
                    btn.FlatAppearance.MouseOverBackColor = HoverAcik;
                    break;
                case "MenuNormal":
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = YaziSoluk;
                    btn.FlatAppearance.MouseOverBackColor = HoverAcik;
                    break;
                default:
                    btn.BackColor = PanelAcik;
                    btn.ForeColor = Yazi;
                    btn.FlatAppearance.MouseOverBackColor = HoverAcik;
                    break;
            }
        }

        private static void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tc = sender as TabControl;
            if (tc == null || e.Index < 0 || e.Index >= tc.TabPages.Count) return;

            TabPage page = tc.TabPages[e.Index];
            bool secili = e.Index == tc.SelectedIndex;
            bool uzerinde = tc.RectangleToScreen(e.Bounds).Contains(Cursor.Position);
            Color arka = secili ? Vurgu : (uzerinde ? HoverAcik : PanelAcik);
            Color yaziRengi = secili ? VurguYazi : (uzerinde ? Yazi : YaziSoluk);

            var r = new Rectangle(e.Bounds.X, e.Bounds.Y + 2, e.Bounds.Width - 1, e.Bounds.Height - 2);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = YuvarlakYol(r, 8, true, false))
            {
                using (var brush = new SolidBrush(arka)) e.Graphics.FillPath(brush, path);
                using (var pen = new Pen(secili ? VurguKoyu : Kenarlik, 1)) e.Graphics.DrawPath(pen, path);
            }

            using (var brush = new SolidBrush(yaziRengi))
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                var metin = new Rectangle(r.X + 6, r.Y, r.Width - 12, r.Height);
                e.Graphics.DrawString(page.Text, MenuFont, brush, metin, format);
            }
        }

        private static GraphicsPath YuvarlakYol(Rectangle r, int radius, bool ustYuvarlak = true, bool altYuvarlak = true)
        {
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var path = new GraphicsPath();
            if (ustYuvarlak)
            {
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            }
            else path.AddLine(r.X, r.Y, r.Right, r.Y);

            if (altYuvarlak)
            {
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            }
            else path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);

            path.CloseFigure();
            return path;
        }

        private static readonly ConditionalWeakTable<Control, object> Yuvarlatilanlar =
            new ConditionalWeakTable<Control, object>();

        private static void BolgeAyarla(Control c, int radius)
        {
            var r = new Rectangle(0, 0, Math.Max(1, c.Width), Math.Max(1, c.Height));
            using (var path = YuvarlakYol(r, radius))
                c.Region = new Region(path);
        }

        private static void Yuvarlat(Control c, int radius)
        {
            BolgeAyarla(c, radius);
            object kayit;
            if (Yuvarlatilanlar.TryGetValue(c, out kayit)) return;
            Yuvarlatilanlar.Add(c, new object());
            c.Resize += (s, e) => BolgeAyarla((Control)s, radius);
        }

        private static Color RenkAdi(string ad)
        {
            switch (ad)
            {
                case "Vurgu": return Vurgu;
                case "VurguKoyu": return VurguKoyu;
                case "Hata": return Hata;
                case "Basarili": return Basarili;
                case "Uyari": return Uyari;
                case "Mor": return Mor;
                case "Camgobegi": return Camgobegi;
                case "Kenarlik": return Kenarlik;
                case "YaziSoluk": return YaziSoluk;
                case "Yazi": return Yazi;
                case "Girdi": return Girdi;
                default: return Panel;
            }
        }
    }
}
