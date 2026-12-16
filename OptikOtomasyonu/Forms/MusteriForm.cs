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
using OptikOtomasyonu.Ui;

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
            this.Text = "Customers | OPTIKA";
            this.Size = new System.Drawing.Size(1240, 760);
            this.MinimumSize = new System.Drawing.Size(1120, 720);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Sol Panel: Veri Giriş Alanı
            var pnlGiris = new GroupControl
            {
                Text = "Customer details",
                Dock = DockStyle.Left,
                Width = 354,
                Padding = new Padding(10)
            };

            int y = 48;
            int labelX = 18;
            int controlX = 122;
            int spacing = 48;

            // Form Kontrolleri
            txtTcKimlikNo = CreateLabeledTextEdit("Identity no.", pnlGiris, ref y, labelX, controlX, spacing);
            txtTcKimlikNo.Properties.MaxLength = 11;

            txtAdSoyad = CreateLabeledTextEdit("Full name", pnlGiris, ref y, labelX, controlX, spacing);
            txtTelefon = CreateLabeledTextEdit("Phone", pnlGiris, ref y, labelX, controlX, spacing);
            txtEposta = CreateLabeledTextEdit("Email", pnlGiris, ref y, labelX, controlX, spacing);

            new LabelControl { Text = "Face shape", Location = new System.Drawing.Point(labelX, y), Parent = pnlGiris };
            cmbYuzSekli = new ComboBoxEdit { Location = new System.Drawing.Point(controlX, y), Width = 208, Parent = pnlGiris };
            cmbYuzSekli.Properties.Items.AddRange(new[] { "Oval", "Round", "Square", "Heart", "Long" });
            cmbYuzSekli.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            // Butonlar
            y += 50;
            btnEkle = new SimpleButton { Text = "Add customer", Location = new System.Drawing.Point(labelX, y), Width = 312, Height = 38, Parent = pnlGiris };
            btnEkle.Appearance.BackColor = System.Drawing.Color.LightGreen;

            y += 50;
            btnGuncelle = new SimpleButton { Text = "Update selected", Location = new System.Drawing.Point(labelX, y), Width = 152, Height = 36, Parent = pnlGiris };
            btnSil = new SimpleButton { Text = "Delete selected", Location = new System.Drawing.Point(labelX + 160, y), Width = 152, Height = 36, Parent = pnlGiris };

            y += 48;
            btnTemizle = new SimpleButton { Text = "Clear form", Location = new System.Drawing.Point(labelX, y), Width = 152, Height = 36, Parent = pnlGiris };
            btnYenile = new SimpleButton { Text = "Refresh list", Location = new System.Drawing.Point(labelX + 160, y), Width = 152, Height = 36, Parent = pnlGiris };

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
            gvMusteriler.CustomColumnDisplayText += (_, e) =>
            {
                if (e.Column.FieldName == "YuzSekli")
                    e.DisplayText = OptikTema.DisplayFaceShape(e.Value as string);
            };
            OptikTema.FrameWorkspace(this, "Customer management", "Customer profiles, contact details and preferences");
        }

        private TextEdit CreateLabeledTextEdit(string label, Control parent, ref int y, int lx, int cx, int step)
        {
            new LabelControl { Text = label, Location = new System.Drawing.Point(lx, y), Parent = parent };
            var txt = new TextEdit { Location = new System.Drawing.Point(cx, y), Width = 208, Parent = parent };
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
                OptikTema.SetColumnCaptions(gvMusteriler,
                    ("AdSoyad", "Customer name"), ("TcKimlikNo", "Identity number"),
                    ("Telefon", "Phone"), ("Eposta", "Email"), ("YuzSekli", "Face shape"),
                    ("OlusturmaTarihi", "Added"));
                foreach (string field in new[] { "Id", "Receteler", "Satislar", "SonRecete", "ToplamHarcama" })
                    if (gvMusteriler.Columns[field] != null) gvMusteriler.Columns[field].Visible = false;
                gvMusteriler.BestFitColumns();
                gvMusteriler.OptionsDetail.EnableMasterViewMode = false;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"The customer list could not be loaded: {ex.Message}", "Load error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                cmbYuzSekli.Text = OptikTema.DisplayFaceShape(m.YuzSekli);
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
                    YuzSekli = OptikTema.StoredFaceShape(cmbYuzSekli.Text),
                    OlusturmaTarihi = DateTime.Now
                };

                _db.Musteriler.Add(yeniMusteri);
                await _db.SaveChangesAsync();

                XtraMessageBox.Show("Customer saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriYukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"The customer could not be added: {ex.Message}", "Save error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!(gvMusteriler.GetFocusedRow() is Musteri secili))
            {
                XtraMessageBox.Show("Select a customer to update.", "Selection required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    m.YuzSekli = OptikTema.StoredFaceShape(cmbYuzSekli.Text);

                    await _db.SaveChangesAsync();
                    XtraMessageBox.Show("Customer details updated.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    VerileriYukle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"The customer could not be updated: {ex.Message}", "Update error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSil_Click(object sender, EventArgs e)
        {
            if (!(gvMusteriler.GetFocusedRow() is Musteri secili)) return;

            var onay = XtraMessageBox.Show($"Delete {secili.AdSoyad} from the customer list?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
                XtraMessageBox.Show($"The customer could not be deleted: {ex.Message}", "Delete error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidasyonKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtTcKimlikNo.Text) || txtTcKimlikNo.Text.Length != 11)
            {
                XtraMessageBox.Show("Enter an 11-digit identity number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                XtraMessageBox.Show("Full name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
