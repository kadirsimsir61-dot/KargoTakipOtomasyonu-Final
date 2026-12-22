using System;
using System.Globalization;
using System.Windows.Forms;

namespace KargoTakip
{
    public partial class MainForm
    {
        private bool FormDogrula(bool guncelleme)
        {
            if (cmbSube.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir şube seçin.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSube.Focus(); return false;
            }
            if (cmbDurum.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir durum seçin.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDurum.Focus(); return false;
            }
            if (string.IsNullOrWhiteSpace(txtAlici.Text))
            {
                MessageBox.Show("Alıcı adı boş olamaz.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAlici.Focus(); return false;
            }

            decimal ucret;
            if (!decimal.TryParse(txtUcret.Text.Trim(), NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out ucret) &&
                !decimal.TryParse(txtUcret.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out ucret))
            {
                MessageBox.Show("Ücret geçerli bir sayı olmalıdır. Örn: 125,50", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUcret.Focus(); return false;
            }
            if (ucret <= 0)
            {
                MessageBox.Show("Ücret 0'dan büyük olmalıdır.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUcret.Focus(); return false;
            }

            decimal desi;
            if (!decimal.TryParse(txtDesi.Text.Trim(), NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out desi) &&
                !decimal.TryParse(txtDesi.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out desi))
            {
                MessageBox.Show("Desi geçerli bir sayı olmalıdır. Örn: 1,50", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDesi.Focus(); return false;
            }
            if (desi <= 0)
            {
                MessageBox.Show("Desi 0'dan büyük olmalıdır.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDesi.Focus(); return false;
            }

            if (cmbOncelik.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir öncelik seçin.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbOncelik.Focus(); return false;
            }

            if (guncelleme && !_seciliKargoId.HasValue)
            {
                MessageBox.Show("Güncelleme için listeden bir kayıt seçin.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private decimal UcretOku()
        {
            decimal ucret;
            if (decimal.TryParse(txtUcret.Text.Trim(), NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out ucret)) return ucret;
            return decimal.Parse(txtUcret.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        private decimal DesiOku()
        {
            decimal desi;
            if (decimal.TryParse(txtDesi.Text.Trim(), NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out desi)) return desi;
            return decimal.Parse(txtDesi.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        private void FormuTemizle()
        {
            _seciliKargoId = null;
            txtAlici.Clear();
            txtUcret.Clear();
            txtDesi.Text = "1,00";
            dtpTahminiTeslim.Value = DateTime.Today.AddDays(3);
            if (cmbOncelik.Items.Count > 0) cmbOncelik.SelectedIndex = 0;
            if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;
            if (cmbSube.Items.Count > 0) cmbSube.SelectedIndex = 0;
            gridKargolar.ClearSelection();
        }

        private bool SatirSec(int kargoId)
        {
            foreach (DataGridViewRow row in gridKargolar.Rows)
            {
                if (row.Cells["KargoId"].Value != null && Convert.ToInt32(row.Cells["KargoId"].Value) == kargoId)
                {
                    row.Selected = true;
                    gridKargolar.CurrentCell = row.Cells[GetFirstVisibleColumnIndex()];
                    if (row.Index >= 0) gridKargolar.FirstDisplayedScrollingRowIndex = row.Index;
                    return true;
                }
            }
            return false;
        }

        private int GetFirstVisibleColumnIndex()
        {
            foreach (DataGridViewColumn col in gridKargolar.Columns)
                if (col.Visible) return col.Index;
            return 0;
        }

        private string SeciliTakipNo()
        {
            if (gridKargolar.CurrentRow == null) return null;
            object val = gridKargolar.CurrentRow.Cells["TakipNo"].Value;
            return val == null ? null : val.ToString();
        }

        private string TakipNoUret()
        {
            return "KT-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        }

        private void DurumYaz(string mesaj, bool hata)
        {
            lblDurum.Text = mesaj;
            lblDurum.Tag = hata ? "Fore:Hata" : "Fore:Basarili";
            lblDurum.ForeColor = hata ? Tema.Hata : Tema.Basarili;

            string ozet = mesaj == null ? "-" : mesaj;
            if (ozet.Length > 48) ozet = ozet.Substring(0, 45) + "...";
            lblSonIslem.Text = "Son İşlem: " + ozet + " | " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        }

        private string HataMesaji(Exception ex)
        {
            if (ex == null) return "Bilinmeyen hata.";

            var sqlEx = ex as System.Data.SqlClient.SqlException;
            if (sqlEx != null)
            {
                foreach (System.Data.SqlClient.SqlError err in sqlEx.Errors)
                {
                    if (err.Number == 50001)
                        return "Ücret 0 veya negatif olamaz. İşlem geri alındı. (Trigger: trg_Kargolar_Kontrol)";
                    if (err.Number == 50002)
                        return "Desi 0 veya negatif olamaz. Lütfen geçerli bir desi girin. (Trigger: trg_Kargolar_Kontrol)";
                    if (err.Number == 2627 || err.Number == 2601)
                        return "Bu takip numarası zaten mevcut. Lütfen farklı bir kayıt deneyin. (UNIQUE ihlali)";
                    if (err.Number == 547)
                        return "İlişkili kayıt hatası: Seçilen şube/durum/geçersiz değer veya kısıt ihlali. (CHECK/FK)";
                    if (err.Number == 50010)
                        return "Güncellenecek kargo bulunamadı. Listeyi yenileyin.";
                    if (err.Number == 50011)
                        return "Silinecek kargo bulunamadı. Listeyi yenileyin.";
                }
                return "Veritabanı hatası: " + sqlEx.Message;
            }

            return ex.Message;
        }

        private void MenuAktifEt(Button aktif)
        {
            Tema.MenuButtonAyarla(btnMenuKargo, aktif == btnMenuKargo);
            Tema.MenuButtonAyarla(btnMenuGeciken, aktif == btnMenuGeciken);
            Tema.MenuButtonAyarla(btnMenuLog, aktif == btnMenuLog);
            Tema.MenuButtonAyarla(btnMenuRapor, aktif == btnMenuRapor);
            Tema.MenuButtonAyarla(btnMenuYenile, aktif == btnMenuYenile);
        }
    }
}
