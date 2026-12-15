using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors.Controls;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Müşteri bilgilerinin yönetildiği, CRUD (Ekle, Sil, Güncelle, Listele) işlemlerini gerçekleştiren form.
    /// </summary>
    public class MusteriForm : XtraForm
    {
        private readonly OptikDbContext _db;
        
        // UI Bileşenleri
        private GridControl gcMusteriler;
        private GridView gvMusteriler;
        private TextEdit txtTcKimlikNo;
        private TextEdit txtAdSoyad;
        private TextEdit txtTelefon;
        private TextEdit txtEposta;
        private ComboBoxEdit cmbYuzSekli;
        private SimpleButton btnEkle;
        private SimpleButton btnGuncelle;
        private SimpleButton btnSil;
        private SimpleButton btnTemizle;
        private SimpleButton btnYenile;

        public MusteriForm(OptikDbContext db)
        {
            _db = db;
            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            this.Text = "Müşteri Kayıt Yönetimi";
            this.Size = new System.Drawing.Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Sol Panel: Veri Giriş Alanı
            var pnlGiris = new GroupControl
            {
                Text = "Müşteri Detay Bilgileri",
                Dock = DockStyle.Left,
                Width = 320,
                Padding = new Padding(10)
            };

            int y = 40;
            int labelX = 15;
            int controlX = 110;
            int spacing = 35;

            // Form Kontrolleri
            txtTcKimlikNo = CreateLabeledTextEdit("TC Kimlik:", pnlGiris, ref y, labelX, controlX, spacing);
            txtTcKimlikNo.Properties.MaxLength = 11;

            txtAdSoyad = CreateLabeledTextEdit("Ad Soyad:", pnlGiris, ref y, labelX, controlX, spacing);
            txtTelefon = CreateLabeledTextEdit("Telefon:", pnlGiris, ref y, labelX, controlX, spacing);
            txtEposta = CreateLabeledTextEdit("E-Posta:", pnlGiris, ref y, labelX, controlX, spacing);

            new LabelControl { Text = "Yüz Şekli:", Location = new System.Drawing.Point(labelX, y), Parent = pnlGiris };
            cmbYuzSekli = new ComboBoxEdit { Location = new System.Drawing.Point(controlX, y), Width = 180, Parent = pnlGiris };
            cmbYuzSekli.Properties.Items.AddRange(new[] { "Oval", "Yuvarlak", "Kare", "Kalp", "Uzun" });
            cmbYuzSekli.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            // Butonlar
            y += 50;
            btnEkle = new SimpleButton { Text = "Yeni Müşteri Ekle", Location = new System.Drawing.Point(labelX, y), Width = 275, Parent = pnlGiris };
            btnEkle.Appearance.BackColor = System.Drawing.Color.LightGreen;

            y += 40;
            btnGuncelle = new SimpleButton { Text = "Seçiliyi Güncelle", Location = new System.Drawing.Point(labelX, y), Width = 135, Parent = pnlGiris };
            btnSil = new SimpleButton { Text = "Seçiliyi Sil", Location = new System.Drawing.Point(labelX + 140, y), Width = 135, Parent = pnlGiris };

            y += 40;
            btnTemizle = new SimpleButton { Text = "Formu Temizle", Location = new System.Drawing.Point(labelX, y), Width = 135, Parent = pnlGiris };
            btnYenile = new SimpleButton { Text = "Listeyi Yenile", Location = new System.Drawing.Point(labelX + 140, y), Width = 135, Parent = pnlGiris };

            // Sağ Panel: Grid Liste
            gcMusteriler = new GridControl { Dock = DockStyle.Fill };
            gvMusteriler = new GridView(gcMusteriler);
            gcMusteriler.MainView = gvMusteriler;
            gvMusteriler.OptionsBehavior.Editable = false;
            gvMusteriler.OptionsView.ShowAutoFilterRow = true; // Arama satırı

            this.Controls.Add(gcMusteriler);
            this.Controls.Add(pnlGiris);

            // Event Tanımlamaları
            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnTemizle.Click += (s, e) => FormuTemizle();
            btnYenile.Click += (s, e) => VerileriYukle();
            gvMusteriler.FocusedRowChanged += GvMusteriler_FocusedRowChanged;
        }

        private TextEdit CreateLabeledTextEdit(string label, Control parent, ref int y, int lx, int cx, int step)
        {
            new LabelControl { Text = label, Location = new System.Drawing.Point(lx, y), Parent = parent };
            var txt = new TextEdit { Location = new System.Drawing.Point(cx, y), Width = 180, Parent = parent };
            y += step;
            return txt;
        }

        private void VerileriYukle()
        {
            try
            {
                // Veritabanından güncel listeyi çek
                var liste = _db.Musteriler.AsNoTracking().ToList();
                gcMusteriler.DataSource = liste;
                gvMusteriler.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Veriler yüklenirken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GvMusteriler_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (gvMusteriler.GetFocusedRow() is Musteri m)
            {
                txtTcKimlikNo.Text = m.TcKimlikNo;
                txtAdSoyad.Text = m.AdSoyad;
                txtTelefon.Text = m.Telefon;
                txtEposta.Text = m.Eposta;
                cmbYuzSekli.Text = m.YuzSekli;
            }
        }

        private async void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!ValidasyonKontrol()) return;

            try
            {
                var yeniMusteri = new Musteri
                {
                    TcKimlikNo = txtTcKimlikNo.Text.Trim(),
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim(),
                    Eposta = txtEposta.Text.Trim(),
                    YuzSekli = cmbYuzSekli.Text,
                    OlusturmaTarihi = DateTime.Now
                };

                _db.Musteriler.Add(yeniMusteri);
                await _db.SaveChangesAsync();

                XtraMessageBox.Show("Müşteri başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriYukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Ekleme işlemi sırasında hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!(gvMusteriler.GetFocusedRow() is Musteri secili))
            {
                XtraMessageBox.Show("Lütfen güncellenecek bir müşteri seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidasyonKontrol()) return;

            try
            {
                var m = await _db.Musteriler.FindAsync(secili.Id);
                if (m != null)
                {
                    m.TcKimlikNo = txtTcKimlikNo.Text.Trim();
                    m.AdSoyad = txtAdSoyad.Text.Trim();
                    m.Telefon = txtTelefon.Text.Trim();
                    m.Eposta = txtEposta.Text.Trim();
                    m.YuzSekli = cmbYuzSekli.Text;

                    await _db.SaveChangesAsync();
                    XtraMessageBox.Show("Müşteri bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    VerileriYukle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Güncelleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSil_Click(object sender, EventArgs e)
        {
            if (!(gvMusteriler.GetFocusedRow() is Musteri secili)) return;

            var onay = XtraMessageBox.Show($"{secili.AdSoyad} isimli müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                var m = await _db.Musteriler.FindAsync(secili.Id);
                if (m != null)
                {
                    if (await _db.Satislar.AnyAsync(s => s.MusteriId == m.Id))
                    {
                        XtraMessageBox.Show("A customer with sales history cannot be deleted.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _db.Musteriler.Remove(m);
                    await _db.SaveChangesAsync();
                    VerileriYukle();
                    FormuTemizle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Silme işlemi başarısız: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidasyonKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtTcKimlikNo.Text) || txtTcKimlikNo.Text.Length != 11)
            {
                XtraMessageBox.Show("Geçerli bir 11 haneli TC Kimlik No giriniz.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                XtraMessageBox.Show("Ad Soyad alanı boş bırakılamaz.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!txtTcKimlikNo.Text.All(char.IsDigit) || string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                XtraMessageBox.Show("The identity number must contain only digits and a phone number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void FormuTemizle()
        {
            txtTcKimlikNo.Text = "";
            txtAdSoyad.Text = "";
            txtTelefon.Text = "";
            txtEposta.Text = "";
            cmbYuzSekli.SelectedIndex = -1;
            txtTcKimlikNo.Focus();
        }
    }
}
