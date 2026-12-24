using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.Ui;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Ürün ve Stok Yönetimi Formu (Google Stitch Luxury-Clinical Tasarımı).
    /// Çerçeve, Cam ve Güneş Gözlüğü ürünlerinin polimorfik CRUD ve PDF/Excel dışa aktarımını yönetir.
    /// </summary>
    public class UrunStokForm : XtraForm
    {
        private const int KritikStokEsigi = 5;

        private readonly OptikDbContext _db;
        private readonly UrunYonetimServisi _urunServis;

        private GridControl gcUrunler;
        private GridView gvUrunler;
        private TextEdit _aramaKutusu;
        private LabelControl _kpiCesit;
        private LabelControl _kpiToplamStok;
        private LabelControl _kpiKritik;
        private LabelControl _kpiDeger;
        private List<OptikUrun> _tumUrunler = new();
        private string _aktifKategori = "Tumu";
        private readonly Dictionary<string, SimpleButton> _kategoriButonlari = new();

        public UrunStokForm(OptikDbContext db, UrunYonetimServisi urunServis)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _urunServis = urunServis ?? throw new ArgumentNullException(nameof(urunServis));
            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Ürün ve Stok");
            Size = new Size(1240, 780);
            MinimumSize = new Size(1040, 640);
            StartPosition = FormStartPosition.CenterScreen;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22, 18, 22, 20),
                ColumnCount = 1,
                RowCount = 4,
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 148));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // 1. Başlık ve Dışa Aktarma
            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Ürün ve Stok Yönetimi",
                "Çerçeve, numaralı cam ve güneş gözlüğü envanteri ile kritik stok takibi");
            header.Dock = DockStyle.Fill;

            var ustButonlar = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            var btnPdf = new StitchButon { Text = "PDF / Excel Dışa Aktar", Width = 182, Height = 38, KoseYaricapi = 10, Margin = new Padding(0, 0, 8, 0) };
            StitchTemaYonetici.BirincilButonStille(btnPdf);
            btnPdf.Click += DisaAktar_Click;

            var btnYenile = new StitchButon { Text = "↻ Yenile", Width = 98, Height = 38, KoseYaricapi = 10, Margin = Padding.Empty };
            StitchTemaYonetici.IkincilButonStille(btnYenile);
            btnYenile.Click += (_, _) => VerileriYukle();

            ustButonlar.Controls.AddRange(new Control[] { btnPdf, btnYenile });
            header.Controls.Add(ustButonlar);
            header.Resize += (_, _) => ustButonlar.Location = new Point(Math.Max(300, header.ClientSize.Width - ustButonlar.Width - 20), 26);
            root.Controls.Add(header, 0, 0);

            // 2. KPI Kartları
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 12, 0, 12),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            for (int i = 0; i < 4; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            KpiEkle(kpiGrid, 0, "Ürün Çeşidi", "0", "KATALOG", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _kpiCesit);
            KpiEkle(kpiGrid, 1, "Toplam Stok", "0", "ADET", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out _kpiToplamStok);
            KpiEkle(kpiGrid, 2, "Kritik Stok", "0", $"EŞİK ≤ {KritikStokEsigi}", StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, out _kpiKritik);
            KpiEkle(kpiGrid, 3, "Envanter Değeri", "₺0,00", "KDV HARİÇ", StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi, out _kpiDeger);
            root.Controls.Add(kpiGrid, 0, 1);

            // 3. İşlem Çubuğu
            var aracCubugu = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 10, 12, 10),
                Margin = new Padding(0, 0, 0, 10)
            };
            StitchTemaYonetici.KartPanelStille(aracCubugu);

            var solEylemler = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz
            };

            var btnCerceve = new StitchButon { Text = "+ Çerçeve", Width = 108, Height = 34, KoseYaricapi = 9, Margin = new Padding(0, 0, 8, 0) };
            var btnCam = new StitchButon { Text = "+ Cam", Width = 92, Height = 34, KoseYaricapi = 9, Margin = new Padding(0, 0, 8, 0) };
            var btnGunes = new StitchButon { Text = "+ Güneş Gözlüğü", Width = 142, Height = 34, KoseYaricapi = 9, Margin = new Padding(0, 0, 12, 0) };
            var btnStok = new StitchButon { Text = "Stok Güncelle", Width = 122, Height = 34, KoseYaricapi = 9, Margin = new Padding(0, 0, 8, 0) };
            var btnSil = new StitchButon { Text = "Seçileni Sil", Width = 106, Height = 34, KoseYaricapi = 9, Margin = Padding.Empty };

            StitchTemaYonetici.BirincilButonStille(btnCerceve);
            StitchTemaYonetici.BirincilButonStille(btnCam);
            StitchTemaYonetici.BirincilButonStille(btnGunes);
            StitchTemaYonetici.IkincilButonStille(btnStok);
            StitchTemaYonetici.TehlikeButonStille(btnSil);

            btnCerceve.Click += async (_, _) => await UrunEkleAsync("Cerceve");
            btnCam.Click += async (_, _) => await UrunEkleAsync("Cam");
            btnGunes.Click += async (_, _) => await UrunEkleAsync("Gunes");
            btnStok.Click += async (_, _) => await StokGuncelleAsync();
            btnSil.Click += async (_, _) => await UrunSilAsync();

            solEylemler.Controls.AddRange(new Control[] { btnCerceve, btnCam, btnGunes, btnStok, btnSil });
            aracCubugu.Controls.Add(solEylemler);
            root.Controls.Add(aracCubugu, 0, 2);

            // 4. Tablo Kartı (Türkçe arama + kategori filtreleri + kritik stok satır vurgusu)
            var tabloKart = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 14, 16, 14)
            };
            StitchTemaYonetici.KartPanelStille(tabloKart);

            var filtreBar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 0, 0, 8)
            };
            filtreBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            filtreBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            filtreBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _aramaKutusu = new TextEdit { Dock = DockStyle.Fill };
            _aramaKutusu.Properties.NullValuePrompt = "Barkod, marka, model veya teknik detay ile ara…";
            _aramaKutusu.Properties.NullValuePromptShowForEmptyValue = true;
            _aramaKutusu.Properties.BorderStyle = BorderStyles.Simple;
            _aramaKutusu.Properties.Appearance.BorderColor = StitchTemaYonetici.KenarlikGri;
            _aramaKutusu.EditValueChanged += (_, _) => TabloyuFiltrele();

            var katPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(10, 0, 0, 0)
            };
            KategoriFiltreEkle(katPanel, "Tumu", "Tümü");
            KategoriFiltreEkle(katPanel, "Cerceve", "Çerçeve");
            KategoriFiltreEkle(katPanel, "Gozluk Cami", "Cam");
            KategoriFiltreEkle(katPanel, "Gunes Gozlugu", "Güneş Gözlüğü");

            filtreBar.Controls.Add(_aramaKutusu, 0, 0);
            filtreBar.Controls.Add(katPanel, 1, 0);

            gcUrunler = new GridControl { Dock = DockStyle.Fill };
            gvUrunler = new GridView(gcUrunler);
            gcUrunler.MainView = gvUrunler;
            StitchTemaYonetici.GridStille(gvUrunler);
            StitchTemaYonetici.YuvarlakBolgeBagla(gcUrunler, 10);
            gvUrunler.OptionsView.ShowFooter = true;

            // Kritik stok (<= 5) satırlarını yumuşak kırmızı (#FEE2E2) ile vurgula
            gvUrunler.RowStyle += (_, e) =>
            {
                if (e.RowHandle < 0) return;
                var val = gvUrunler.GetRowCellValue(e.RowHandle, "Stok");
                if (val != null && int.TryParse(val.ToString(), out int stok) && stok <= KritikStokEsigi)
                {
                    e.Appearance.BackColor = StitchTemaYonetici.KirmiziKritikBg;
                    e.Appearance.ForeColor = StitchTemaYonetici.KirmiziKritikYazi;
                    e.HighPriority = true;
                }
            };

            tabloKart.Controls.Add(gcUrunler);
            tabloKart.Controls.Add(filtreBar);
            root.Controls.Add(tabloKart, 0, 3);

            Controls.Add(root);
            KategoriButonlariniGuncelle();
        }

        private void KategoriFiltreEkle(FlowLayoutPanel panel, string anahtar, string etiket)
        {
            var btn = new StitchButon
            {
                Text = etiket,
                Height = 30,
                TamYuvarlak = true,
                YatayBosluk = 10,
                Width = etiket.Length > 10 ? 124 : 84,
                Margin = new Padding(6, 0, 0, 0)
            };
            btn.Click += (_, _) =>
            {
                _aktifKategori = anahtar;
                KategoriButonlariniGuncelle();
                TabloyuFiltrele();
            };
            panel.Controls.Add(btn);
            _kategoriButonlari[anahtar] = btn;
        }

        private void KategoriButonlariniGuncelle()
        {
            foreach (var kvp in _kategoriButonlari)
            {
                if (kvp.Key == _aktifKategori)
                    StitchTemaYonetici.BirincilButonStille(kvp.Value);
                else
                    StitchTemaYonetici.IkincilButonStille(kvp.Value);
            }
        }

        private static void KpiEkle(
            TableLayoutPanel panel,
            int col,
            string baslik,
            string deger,
            string rozet,
            Color rozetBg,
            Color rozetYazi,
            out LabelControl degerLabel)
        {
            var kart = StitchTemaYonetici.KpiKartiOlustur(baslik, deger, rozet, rozetBg, rozetYazi, out degerLabel);
            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(col == 0 ? 0 : 7, 0, col == 3 ? 0 : 7, 0);
            panel.Controls.Add(kart, col, 0);
        }

        private void VerileriYukle()
        {
            try
            {
                _tumUrunler = _urunServis.TumUrunleriGetir() ?? new List<OptikUrun>();

                _kpiCesit.Text = _tumUrunler.Count.ToString();
                _kpiToplamStok.Text = _tumUrunler.Sum(u => u.StokAdedi).ToString();
                _kpiKritik.Text = _tumUrunler.Count(u => u.StokAdedi <= KritikStokEsigi).ToString();
                _kpiDeger.Text = OptikTema.FormatMoney(_tumUrunler.Sum(u => u.BirimFiyat * u.StokAdedi));

                TabloyuFiltrele();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Ürün listesi yüklenemedi: {ex.Message}", "Yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TabloyuFiltrele()
        {
            string arama = _aramaKutusu.Text?.Trim() ?? string.Empty;
            var gridVerisi = _tumUrunler
                .Where(u => _aktifKategori == "Tumu" || string.Equals(u.KategoriAdi, _aktifKategori, StringComparison.OrdinalIgnoreCase))
                .Where(u => string.IsNullOrEmpty(arama) ||
                            u.Barkod.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            u.Marka.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            u.ModelAdi.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            OptikTema.ProductDetails(u).Contains(arama, StringComparison.CurrentCultureIgnoreCase))
                .Select(u => new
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
                    Tarih = u.OlusturmaTarihi.ToString("dd.MM.yyyy")
                }).ToList();

            gcUrunler.DataSource = gridVerisi;
            OptikTema.SetColumnCaptions(gvUrunler,
                ("Barkod", "Barkod"),
                ("Kategori", "Kategori"),
                ("Marka", "Marka"),
                ("Model", "Model"),
                ("Stok", "Stok Adedi"),
                ("BirimFiyat", "Birim Fiyat"),
                ("KdvDahilFiyat", "KDV Dahil Fiyat"),
                ("TeknikDetaylar", "Teknik Detaylar"),
                ("Tarih", "Eklenme Tarihi"));
            if (gvUrunler.Columns["Id"] != null) gvUrunler.Columns["Id"].Visible = false;
            gvUrunler.BestFitColumns();

            if (gvUrunler.Columns["Stok"] != null)
            {
                gvUrunler.Columns["Stok"].Summary.Clear();
                gvUrunler.Columns["Stok"].Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Stok", "Toplam: {0}");
            }
        }

        private async Task UrunEkleAsync(string tip)
        {
            try
            {
                string barkod = XtraInputBox.Show("Ürün barkodunu girin:", "Yeni ürün", "BRK-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper());
                if (string.IsNullOrWhiteSpace(barkod)) return;

                string marka = XtraInputBox.Show("Markayı girin:", "Yeni ürün", "Ray-Ban");
                if (string.IsNullOrWhiteSpace(marka)) return;

                string model = XtraInputBox.Show("Modeli girin:", "Yeni ürün", "Aviator");
                if (string.IsNullOrWhiteSpace(model)) return;

                string fiyatStr = XtraInputBox.Show("Birim fiyat (₺):", "Yeni ürün", "1500");
                if (fiyatStr == null) return;
                if (!decimal.TryParse(fiyatStr, out decimal fiyat) || fiyat < 0)
                    throw new GecersizVeriException("Sıfır veya daha yüksek geçerli bir fiyat girin.");

                string stokStr = XtraInputBox.Show("Başlangıç stok adedi:", "Yeni ürün", "10");
                if (stokStr == null) return;
                if (!int.TryParse(stokStr, out int stok) || stok < 0)
                    throw new GecersizVeriException("Sıfır veya daha yüksek geçerli bir stok adedi girin.");

                OptikUrun yeniUrun = tip switch
                {
                    "Cerceve" => new CerceveUrunu
                    {
                        Barkod = barkod.Trim(), Marka = marka.Trim(), ModelAdi = model.Trim(), BirimFiyat = fiyat, StokAdedi = stok,
                        MalzemeTipi = "Asetat", YuzTipiUyumu = "Oval", EkartmanOlcusu = 54
                    },
                    "Cam" => new GozlukCamiUrunu
                    {
                        Barkod = barkod.Trim(), Marka = marka.Trim(), ModelAdi = model.Trim(), BirimFiyat = fiyat, StokAdedi = stok,
                        CamIndeksi = 1.61, MaviIsikFiltreli = true, AntirefleKaplama = true
                    },
                    "Gunes" => new GunesGozluguUrunu
                    {
                        Barkod = barkod.Trim(), Marka = marka.Trim(), ModelAdi = model.Trim(), BirimFiyat = fiyat, StokAdedi = stok,
                        PolarizeMi = true, UvKorumaSeviyesi = "UV400"
                    },
                    _ => null
                };

                if (yeniUrun != null)
                {
                    _urunServis.UrunEkle(yeniUrun);
                    VerileriYukle();
                    string productType = tip switch { "Cerceve" => "Çerçeve", "Cam" => "Cam", "Gunes" => "Güneş gözlüğü", _ => "Ürün" };
                    XtraMessageBox.Show($"{productType} başarıyla eklendi.", "Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Ürün eklenemedi: {ex.Message}", "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string yeniStokStr = XtraInputBox.Show($"{urun.Marka} {urun.ModelAdi} için yeni stok adedi:", "Stok güncelle", urun.StokAdedi.ToString());
                    if (yeniStokStr == null) return;
                    if (!int.TryParse(yeniStokStr, out int yeniStok) || yeniStok < 0)
                        throw new GecersizVeriException("Sıfır veya daha yüksek bir stok adedi girin.");

                    urun.StokAdedi = yeniStok;
                    _urunServis.UrunGuncelle(urun);
                    VerileriYukle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Stok güncellenemedi: {ex.Message}", "Güncelleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            await Task.CompletedTask;
        }

        private async Task UrunSilAsync()
        {
            if (gvUrunler.GetFocusedRow() == null) return;

            int id = (int)gvUrunler.GetFocusedRowCellValue("Id");
            string marka = gvUrunler.GetFocusedRowCellValue("Marka")?.ToString() ?? string.Empty;
            string model = gvUrunler.GetFocusedRowCellValue("Model")?.ToString() ?? string.Empty;

            var onay = XtraMessageBox.Show($"{marka} {model} stoktan silinsin mi?", "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    _urunServis.UrunSil(id);
                    VerileriYukle();
                    XtraMessageBox.Show("Ürün stoktan silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"Ürün silinemedi: {ex.Message}", "Silme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            await Task.CompletedTask;
        }

        private void DisaAktar_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "PDF dosyası|*.pdf|Excel dosyası|*.xlsx",
                Title = "Ürün ve stok raporunu dışa aktar",
                FileName = $"OPTIKA_Stok_Raporu_{DateTime.Now:yyyyMMdd}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                if (sfd.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    gcUrunler.ExportToXlsx(sfd.FileName);
                else
                    gcUrunler.ExportToPdf(sfd.FileName);

                XtraMessageBox.Show("Ürün raporu başarıyla dışa aktarıldı.", "Dışa aktarıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Dışa aktarma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
