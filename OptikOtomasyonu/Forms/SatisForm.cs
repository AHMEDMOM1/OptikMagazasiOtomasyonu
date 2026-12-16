using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Satış işlemlerinin gerçekleştirildiği form.
    /// Müşteri seçimi, reçete eşleştirme ve sepet yönetimini sağlar.
    /// </summary>
    public class SatisForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private readonly SatisServisi _satisServis;
        private readonly List<SepetKalemiViewModel> _sepet = new();

        private LookUpEdit lueMusteri, lueRecete, lueUrun;
        private SpinEdit seAdet, seIndirim;
        private ComboBoxEdit cbOdemeTipi;
        private GridControl gcSepet;
        private GridView gvSepet;
        private LabelControl lblToplamTutar;

        public SatisForm(OptikDbContext db, SatisServisi satisServis)
        {
            _db = db;
            _satisServis = satisServis;
            this.Text = "New sale | OPTIKA";
            this.Size = new System.Drawing.Size(1120, 760);
            this.MinimumSize = new System.Drawing.Size(1020, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            var mainPanel = new PanelControl { Dock = DockStyle.Fill };

            // Üst Panel: Seçimler
            var topPanel = new GroupControl
            {
                Text = "Customer and product selection",
                Dock = DockStyle.Top,
                Height = 160
            };

            // Müşteri Seçimi
            new LabelControl { Text = "Customer", Location = new System.Drawing.Point(15, 35), Parent = topPanel };
            lueMusteri = new LookUpEdit { Location = new System.Drawing.Point(100, 32), Width = 250, Parent = topPanel };
            lueMusteri.Properties.DisplayMember = "AdSoyad";
            lueMusteri.Properties.ValueMember = "Id";
            lueMusteri.Properties.NullText = "Select a customer…";
            lueMusteri.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Customer name"));
            lueMusteri.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TcKimlikNo", "Identity number"));
            lueMusteri.EditValueChanged += (s, e) => ReceteleriFiltrele();

            // Reçete Seçimi (Opsiyonel)
            new LabelControl { Text = "Prescription", Location = new System.Drawing.Point(15, 65), Parent = topPanel };
            lueRecete = new LookUpEdit { Location = new System.Drawing.Point(100, 62), Width = 250, Parent = topPanel };
            lueRecete.Properties.DisplayMember = "ReceteNo";
            lueRecete.Properties.ValueMember = "Id";
            lueRecete.Properties.NullText = "No prescription";
            lueRecete.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ReceteNo", "Prescription no."));

            // Ürün Seçimi
            new LabelControl { Text = "Product", Location = new System.Drawing.Point(400, 35), Parent = topPanel };
            lueUrun = new LookUpEdit { Location = new System.Drawing.Point(480, 32), Width = 350, Parent = topPanel };
            lueUrun.Properties.DisplayMember = "OzetBilgi";
            lueUrun.Properties.ValueMember = "Id";
            lueUrun.Properties.NullText = "Select a product…";
            lueUrun.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("OzetBilgi", "Product and availability"));
            lueUrun.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BirimFiyat", "Unit price"));

            new LabelControl { Text = "Quantity", Location = new System.Drawing.Point(400, 65), Parent = topPanel };
            seAdet = new SpinEdit { Location = new System.Drawing.Point(480, 62), Width = 70, Parent = topPanel };
            seAdet.Properties.MinValue = 1;
            seAdet.Properties.MaxValue = 1000;
            seAdet.Value = 1;

            new LabelControl { Text = "Discount %", Location = new System.Drawing.Point(570, 65), Parent = topPanel };
            seIndirim = new SpinEdit { Location = new System.Drawing.Point(640, 62), Width = 70, Parent = topPanel };
            seIndirim.Properties.MinValue = 0;
            seIndirim.Properties.MaxValue = 100;
            seIndirim.Value = 0;

            var btnEkle = new SimpleButton
            {
                Text = "Add to cart",
                Location = new System.Drawing.Point(480, 100),
                Width = 120,
                Height = 36,
                Parent = topPanel,
                ImageOptions = { ImageUri = { Uri = "Add;Size16x16" } }
            };
            btnEkle.Click += SepeteEkle_Click;

            // Sepet Izgarası
            gcSepet = new GridControl { Dock = DockStyle.Fill, Parent = mainPanel };
            gvSepet = new GridView(gcSepet);
            gcSepet.MainView = gvSepet;
            gvSepet.OptionsView.ShowGroupPanel = false;
            gvSepet.OptionsBehavior.Editable = false;

            // Alt Panel (Ödeme ve Onay)
            var bottomPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 70, Parent = mainPanel };

            new LabelControl { Text = "Payment", Location = new System.Drawing.Point(15, 25), Parent = bottomPanel };
            cbOdemeTipi = new ComboBoxEdit { Location = new System.Drawing.Point(100, 22), Width = 150, Parent = bottomPanel };
            cbOdemeTipi.Properties.Items.AddRange(new[] { "Cash", "Credit card", "Bank transfer", "Electronic transfer" });
            cbOdemeTipi.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cbOdemeTipi.SelectedIndex = 0;

            lblToplamTutar = new LabelControl
            {
                Text = "Total: " + OptikTema.FormatMoney(0),
                Appearance = { Font = new System.Drawing.Font("Segoe UI Semibold", 18, System.Drawing.FontStyle.Bold), ForeColor = OptikTema.Primary },
                Location = new System.Drawing.Point(300, 20),
                AutoSizeMode = LabelAutoSizeMode.Default,
                Parent = bottomPanel
            };

            var btnSatisTamamla = new SimpleButton
            {
                Text = "Complete sale",
                Location = new System.Drawing.Point(750, 15),
                Size = new System.Drawing.Size(160, 40),
                Parent = bottomPanel,
                Appearance = { Font = new System.Drawing.Font("Tahoma", 10, System.Drawing.FontStyle.Bold) }
            };
            btnSatisTamamla.Click += SatisiTamamla_Click;
            bottomPanel.Resize += (_, _) => btnSatisTamamla.Left = bottomPanel.ClientSize.Width - btnSatisTamamla.Width - 18;

            this.Controls.Add(mainPanel);
            this.Controls.Add(topPanel);
            OptikTema.FrameWorkspace(this, "New sale", "Select a customer, build a cart and complete payment");
        }

        private void VerileriYukle()
        {
            try
            {
                lueMusteri.Properties.DataSource = _db.Musteriler.AsNoTracking().ToList();
                lueUrun.Properties.DataSource = _db.Urunler.AsNoTracking()
                    .Select(u => new
                    {
                        u.Id,
                        OzetBilgi = u.Marka + " " + u.ModelAdi + " (" + OptikTema.DisplayCategory(u.KategoriAdi) + ", " + u.StokAdedi + " in stock)",
                        u.BirimFiyat
                    }).ToList();

                gcSepet.DataSource = _sepet;
                OptikTema.SetColumnCaptions(gvSepet,
                    ("UrunAdi", "Product"), ("Adet", "Quantity"),
                    ("BirimFiyat", "Unit price"), ("IndirimYuzdesi", "Discount %"),
                    ("SatirToplami", "Line total"));
                if (gvSepet.Columns["UrunId"] != null) gvSepet.Columns["UrunId"].Visible = false;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("The sale data could not be loaded: " + ex.Message, "Load error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReceteleriFiltrele()
        {
            if (lueMusteri.EditValue is int musteriId)
            {
                lueRecete.Properties.DataSource = _db.Receteler
                    .Where(r => r.MusteriId == musteriId)
                    .AsNoTracking()
                    .ToList();
                lueRecete.EditValue = null;
            }
            else
            {
                lueRecete.Properties.DataSource = null;
                lueRecete.EditValue = null;
            }
        }

        private void SepeteEkle_Click(object sender, EventArgs e)
        {
            if (lueUrun.EditValue is int urunId)
            {
                var urun = _db.Urunler.Find(urunId);
                if (urun == null) return;

                var mevcutSepetAdedi = _sepet.Where(x => x.UrunId == urunId).Sum(x => x.Adet);
                int talepEdilenAdet = (int)seAdet.Value;

                if (urun.StokAdedi < (mevcutSepetAdedi + talepEdilenAdet))
                {
                    XtraMessageBox.Show($"Not enough stock. Available: {urun.StokAdedi}; already in cart: {mevcutSepetAdedi}.", "Stock warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var kalem = new SepetKalemiViewModel
                {
                    UrunId = urun.Id,
                    UrunAdi = urun.Marka + " " + urun.ModelAdi,
                    Adet = talepEdilenAdet,
                    BirimFiyat = urun.IndirimliFiyatHesapla(seIndirim.Value),
                    IndirimYuzdesi = seIndirim.Value
                };

                _sepet.Add(kalem);
                gvSepet.RefreshData();
                ToplamTutarGuncelle();
            }
            else
            {
                XtraMessageBox.Show("Select a product before adding it to the cart.", "Selection required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ToplamTutarGuncelle()
        {
            decimal toplam = _sepet.Sum(x => x.SatirToplami);
            lblToplamTutar.Text = "Total: " + OptikTema.FormatMoney(toplam);
        }

        private void SatisiTamamla_Click(object sender, EventArgs e)
        {
            if (lueMusteri.EditValue == null)
            {
                XtraMessageBox.Show("Select a customer before completing the sale.", "Selection required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_sepet.Any())
            {
                XtraMessageBox.Show("The cart is empty. Add a product before completing the sale.", "Cart is empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int musteriId = (int)lueMusteri.EditValue;
                int? receteId = (int?)lueRecete.EditValue;
                string odemeTipi = cbOdemeTipi.SelectedIndex switch
                {
                    0 => "Nakit",
                    1 => "Kredi Kartı",
                    2 => "Havale",
                    3 => "EFT",
                    _ => cbOdemeTipi.Text
                };

                var sepetListesi = _sepet.Select(s => (s.UrunId, s.Adet, s.IndirimYuzdesi)).ToList();

                // Servis katmanı üzerinden satışı gerçekleştir (Senkron çağrı, UI bloklaması için try-catch içinde)
                _satisServis.SatisOlustur(musteriId, receteId, odemeTipi, sepetListesi);

                XtraMessageBox.Show("Sale completed successfully.", "Sale completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (YetersizStokException ex)
            {
                XtraMessageBox.Show(ex.Message, "Stock error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (GecersizVeriException ex)
            {
                XtraMessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("The sale could not be completed: " + ex.Message, "Sale error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// GridControl'de gösterilecek geçici sepet modeli.
        /// </summary>
        private class SepetKalemiViewModel
        {
            public int UrunId { get; set; }
            public string UrunAdi { get; set; }
            public int Adet { get; set; }
            public decimal BirimFiyat { get; set; }
            public decimal IndirimYuzdesi { get; set; }
            public decimal SatirToplami => BirimFiyat * Adet;
        }
    }
}
