using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraBars;
using DevExpress.Utils;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Ürün ve Stok Yönetimi Formu.
    /// Çerçeve, Cam ve Güneş Gözlüğü ürünlerinin polimorfik yönetimini sağlar.
    /// </summary>
    public class UrunStokForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private readonly UrunYonetimServisi _urunServis;

        private GridControl gcUrunler;
        private GridView gvUrunler;
        private PanelControl pnlUstPanel;
        private SimpleButton btnCerceveEkle, btnCamEkle, btnGunesEkle, btnSil, btnStokGuncelle, btnYenile, btnDisaAktar;

        public UrunStokForm(OptikDbContext db, UrunYonetimServisi urunServis)
        {
            _db = db;
            _urunServis = urunServis;
            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            this.Text = "Products and inventory | OPTIKA";
            this.Size = new Size(1200, 750);
            this.MinimumSize = new Size(1080, 640);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Üst Kontrol Paneli
            pnlUstPanel = new PanelControl { Dock = DockStyle.Top, Height = 70 };

            btnCerceveEkle = new SimpleButton
            {
                Text = "New frame",
                Location = new Point(10, 15),
                Size = new Size(110, 40),
                Appearance = { BackColor = Color.FromArgb(230, 245, 255), Font = new Font("Segoe UI", 9, FontStyle.Bold) }
            };
            btnCerceveEkle.Click += async (s, e) => await UrunEkleAsync("Cerceve");

            btnCamEkle = new SimpleButton
            {
                Text = "New lens",
                Location = new Point(125, 15),
                Size = new Size(110, 40),
                Appearance = { BackColor = Color.FromArgb(230, 245, 255), Font = new Font("Segoe UI", 9, FontStyle.Bold) }
            };
            btnCamEkle.Click += async (s, e) => await UrunEkleAsync("Cam");

            btnGunesEkle = new SimpleButton
            {
                Text = "New sunglasses",
                Location = new Point(240, 15),
                Size = new Size(125, 40),
                Appearance = { BackColor = Color.FromArgb(230, 245, 255), Font = new Font("Segoe UI", 9, FontStyle.Bold) }
            };
            btnGunesEkle.Click += async (s, e) => await UrunEkleAsync("Gunes");

            btnStokGuncelle = new SimpleButton { Text = "Adjust stock", Location = new Point(380, 15), Size = new Size(100, 40) };
            btnStokGuncelle.Click += async (s, e) => await StokGuncelleAsync();

            btnSil = new SimpleButton
            {
                Text = "Delete selected",
                Location = new Point(485, 15),
                Size = new Size(100, 40),
                Appearance = { ForeColor = Color.DarkRed }
            };
            btnSil.Click += async (s, e) => await UrunSilAsync();

            btnYenile = new SimpleButton { Text = "Refresh list", Location = new Point(590, 15), Size = new Size(100, 40) };
            btnYenile.Click += (s, e) => VerileriYukle();

            btnDisaAktar = new SimpleButton
            {
                Text = "Export Excel/PDF",
                Location = new Point(700, 15),
                Size = new Size(120, 40),
                Appearance = { BackColor = Color.LightGreen }
            };
            btnDisaAktar.Click += DisaAktar_Click;

            pnlUstPanel.Controls.AddRange(new Control[] { btnCerceveEkle, btnCamEkle, btnGunesEkle, btnStokGuncelle, btnSil, btnYenile, btnDisaAktar });

            // Grid Tasarımı
            gcUrunler = new GridControl { Dock = DockStyle.Fill };
            gvUrunler = new GridView(gcUrunler);
            gcUrunler.MainView = gvUrunler;

            gvUrunler.OptionsBehavior.Editable = false;
            gvUrunler.OptionsView.ShowAutoFilterRow = true;
            gvUrunler.OptionsView.ShowFooter = true;
            gvUrunler.OptionsSelection.EnableAppearanceFocusedCell = false;

            this.Controls.Add(gcUrunler);
            this.Controls.Add(pnlUstPanel);
            OptikTema.FrameWorkspace(this, "Products and inventory", "Catalogue, availability and product pricing");
        }

        private void VerileriYukle()
        {
            try
            {
                var urunler = _urunServis.TumUrunleriGetir();

                // Polimorfik verileri Grid'e yansıtmak için anonim tip projeksiyonu
                var gridVerisi = urunler.Select(u => new
                {
                    u.Id,
                    u.Barkod,
                    Kategori = OptikTema.DisplayCategory(u.KategoriAdi),
                    u.Marka,
                    Model = u.ModelAdi,
                    Stok = u.StokAdedi,
                    BirimFiyat = OptikTema.FormatMoney(u.BirimFiyat),
                    KdvDahilFiyat = OptikTema.FormatMoney(u.KdvDahilFiyatHesapla()),
                    TeknikDetaylar = OptikTema.ProductDetails(u),
                    Tarih = u.OlusturmaTarihi.ToShortDateString()
                }).ToList();

                gcUrunler.DataSource = gridVerisi;
                OptikTema.SetColumnCaptions(gvUrunler,
                    ("Barkod", "Barcode"), ("Kategori", "Category"), ("Marka", "Brand"),
                    ("Model", "Model"), ("Stok", "Stock units"), ("BirimFiyat", "Unit price"),
                    ("KdvDahilFiyat", "Price incl. tax"), ("TeknikDetaylar", "Product details"),
                    ("Tarih", "Added"));
                if (gvUrunler.Columns["Id"] != null) gvUrunler.Columns["Id"].Visible = false;
                gvUrunler.BestFitColumns();

                // Footer toplamları
                if (gvUrunler.Columns["Stok"] != null)
                {
                    gvUrunler.Columns["Stok"].Summary.Clear();
                    gvUrunler.Columns["Stok"].Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Stok", "Total: {0}");
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"The product list could not be loaded: {ex.Message}", "Load error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UrunEkleAsync(string tip)
        {
            try
            {
                // 2. Sınıf projesi için basit giriş diyalogları (XtraInputBox)
                string barkod = XtraInputBox.Show("Enter the product barcode:", "New product", "BRK-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper());
                if (string.IsNullOrEmpty(barkod)) return;

                string marka = XtraInputBox.Show("Enter the brand:", "New product", "Ray-Ban");
                string model = XtraInputBox.Show("Enter the model:", "New product", "Aviator");

                string fiyatStr = XtraInputBox.Show("Unit price (TRY):", "New product", "1500");
                if (fiyatStr == null) return;
                if (!decimal.TryParse(fiyatStr, out decimal fiyat) || fiyat < 0)
                    throw new GecersizVeriException("Enter a valid, nonnegative price.");

                string stokStr = XtraInputBox.Show("Opening stock quantity:", "New product", "10");
                if (stokStr == null) return;
                if (!int.TryParse(stokStr, out int stok) || stok < 0)
                    throw new GecersizVeriException("Enter a valid, nonnegative stock quantity.");

                OptikUrun yeniUrun = null;

                if (tip == "Cerceve")
                {
                    yeniUrun = new CerceveUrunu
                    {
                        Barkod = barkod, Marka = marka, ModelAdi = model, BirimFiyat = fiyat, StokAdedi = stok,
                        MalzemeTipi = "Asetat", YuzTipiUyumu = "Oval", EkartmanOlcusu = 54
                    };
                }
                else if (tip == "Cam")
                {
                    yeniUrun = new GozlukCamiUrunu
                    {
                        Barkod = barkod, Marka = marka, ModelAdi = model, BirimFiyat = fiyat, StokAdedi = stok,
                        CamIndeksi = 1.61, MaviIsikFiltreli = true, AntirefleKaplama = true
                    };
                }
                else if (tip == "Gunes")
                {
                    yeniUrun = new GunesGozluguUrunu
                    {
                        Barkod = barkod, Marka = marka, ModelAdi = model, BirimFiyat = fiyat, StokAdedi = stok,
                        PolarizeMi = true, UvKorumaSeviyesi = "UV400"
                    };
                }

                if (yeniUrun != null)
                {
                    _urunServis.UrunEkle(yeniUrun);
                    VerileriYukle();
                    string productType = tip switch { "Cerceve" => "Frame", "Cam" => "Lens", "Gunes" => "Sunglasses", _ => "Product" };
                    XtraMessageBox.Show($"{productType} added successfully.", "Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"The product could not be added: {ex.Message}", "Save error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            await Task.CompletedTask;
        }

        private async Task StokGuncelleAsync()
        {
            if (gvUrunler.GetFocusedRow() == null) return;

            try
            {
                int id = (int)gvUrunler.GetFocusedRowCellValue("Id");
                var urun = _db.Urunler.Find(id);

                if (urun != null)
                {
                    string yeniStokStr = XtraInputBox.Show($"New stock quantity for {urun.Marka} {urun.ModelAdi}:", "Adjust stock", urun.StokAdedi.ToString());
                    if (int.TryParse(yeniStokStr, out int yeniStok))
                    {
                        urun.StokAdedi = yeniStok;
                        _urunServis.UrunGuncelle(urun);
                        VerileriYukle();
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Stock could not be updated: {ex.Message}", "Update error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            await Task.CompletedTask;
        }

        private async Task UrunSilAsync()
        {
            if (gvUrunler.GetFocusedRow() == null) return;

            int id = (int)gvUrunler.GetFocusedRowCellValue("Id");
            string marka = gvUrunler.GetFocusedRowCellValue("Marka").ToString();
            string model = gvUrunler.GetFocusedRowCellValue("Model").ToString();

            var onay = XtraMessageBox.Show($"Delete {marka} {model} from inventory?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    _urunServis.UrunSil(id);
                    VerileriYukle();
                    XtraMessageBox.Show("Product removed from inventory.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"The product could not be deleted: {ex.Message}", "Delete error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            await Task.CompletedTask;
        }

        private void DisaAktar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel file|*.xlsx|PDF file|*.pdf", Title = "Export product list" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (sfd.FileName.EndsWith(".xlsx"))
                            gcUrunler.ExportToXlsx(sfd.FileName);
                        else if (sfd.FileName.EndsWith(".pdf"))
                            gcUrunler.ExportToPdf(sfd.FileName);

                        XtraMessageBox.Show("The report was exported successfully.", "Exported", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        XtraMessageBox.Show("The file could not be saved: " + ex.Message, "Export error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
