using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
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
    /// </summary>
    public class UrunStokForm : XtraForm
    {
        private const int KritikStokEsigi = 5;

        private readonly OptikDbContext _db;
        private readonly UrunYonetimServisi _urunServis;

        private GridControl gcUrunler;
        private GridView gvUrunler;
        private StitchAramaKutusu _aramaKutusu;
        private LabelControl _kpiCesit;
        private LabelControl _kpiToplamStok;
        private LabelControl _kpiKritik;
        private LabelControl _kpiDeger;
        private Label _altOzetEtiketi;
        private YuvarlakKartPanel _mukerrerBanner;
        private Label _mukerrerMetni;
        private List<OptikUrun> _tumUrunler = new();
        private List<OptikUrun> _filtrelenmisUrunler = new();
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
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 138));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // 1. Çakışmasız yuvarlak başlık + PDF/Excel + Yenile butonları
            var btnPdf = new StitchButon { Text = "PDF / Excel Dışa Aktar", Width = 186, Height = 38, KoseYaricapi = 10, Margin = new Padding(0, 0, 8, 0) };
            StitchTemaYonetici.BirincilButonStille(btnPdf);
            btnPdf.Click += DisaAktar_Click;

            var btnYenile = new StitchButon { Text = string.Empty, VektorIkon = StitchIkonTuru.Yenile, Width = 38, Height = 38, KoseYaricapi = 10, Margin = Padding.Empty };
            btnYenile.ToolTip = "Stok listesini yenile";
            StitchTemaYonetici.IkincilButonStille(btnYenile);
            btnYenile.Click += (_, _) => VerileriYukle();

            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Ürün ve Stok Yönetimi",
                "Çerçeve, numaralı cam ve güneş gözlüğü envanteri ile kritik stok takibi",
                btnPdf, btnYenile);
            header.Dock = DockStyle.Fill;
            root.Controls.Add(header, 0, 0);

            // 2. KPI Kartları
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 14, 0, 14),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            for (int i = 0; i < 4; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            KpiEkle(kpiGrid, 0, "Ürün Çeşidi", "0", "KATALOG", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk,
                StitchIkonTuru.Gozluk, Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _kpiCesit);
            KpiEkle(kpiGrid, 1, "Toplam Stok", "0", "ADET", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi,
                StitchIkonTuru.Gozluk, Color.FromArgb(204, 251, 241), StitchTemaYonetici.OptikTurkuaz, out _kpiToplamStok);
            KpiEkle(kpiGrid, 2, "Kritik Stok", "0", $"EŞİK ≤ {KritikStokEsigi}", StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi,
                StitchIkonTuru.Uyari, StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, out _kpiKritik);
            KpiEkle(kpiGrid, 3, "Envanter Değeri", "₺0,00", "KDV HARİÇ", StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi,
                StitchIkonTuru.Kasa, StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi, out _kpiDeger);
            root.Controls.Add(kpiGrid, 0, 1);

            // 3. Yuvarlak İşlem Çubuğu
            var aracCubugu = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 10, 14, 10),
                Margin = new Padding(0, 0, 0, 12)
            };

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
            var btnGunes = new StitchButon { Text = "+ Güneş Gözlüğü", Width = 144, Height = 34, KoseYaricapi = 9, Margin = new Padding(0, 0, 14, 0) };
            var btnStok = new StitchButon { Text = "Stok Güncelle", Width = 122, Height = 34, KoseYaricapi = 9, Margin = new Padding(0, 0, 8, 0) };
            var btnSil = new StitchButon { Text = "Seçileni Sil", Width = 108, Height = 34, KoseYaricapi = 9, Margin = Padding.Empty };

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

            // 4. Yuvarlak Tablo Kartı (Klasik gri alt çubuk yerine modern özet satırı)
            var tabloKart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 14)
            };

            var filtreBar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 0, 0, 10)
            };
            filtreBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            filtreBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            filtreBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _aramaKutusu = new StitchAramaKutusu
            {
                Dock = DockStyle.Fill,
                KoseYaricapi = 11,
                PlaceholderText = "Barkod, marka, model veya teknik detay ile ara..."
            };
            _aramaKutusu.AramaDegisti += (_, _) => TabloyuFiltrele();

            var katPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(12, 4, 2, 0),
                Margin = Padding.Empty
            };
            KategoriFiltreEkle(katPanel, "Tumu", "Tümü", 74);
            KategoriFiltreEkle(katPanel, "Cerceve", "Çerçeve", 88);
            KategoriFiltreEkle(katPanel, "Gozluk Cami", "Cam", 70);
            KategoriFiltreEkle(katPanel, "Gunes Gozlugu", "Güneş Gözlüğü", 126);

            filtreBar.Controls.Add(_aramaKutusu, 0, 0);
            filtreBar.Controls.Add(katPanel, 1, 0);

            gcUrunler = new GridControl();
            gvUrunler = new GridView(gcUrunler);
            gcUrunler.MainView = gvUrunler;
            StitchTemaYonetici.GridStille(gvUrunler);
            gvUrunler.OptionsView.ShowFooter = false;

            gvUrunler.RowStyle += (_, e) =>
            {
                if (e.RowHandle < 0) return;
                var val = gvUrunler.GetRowCellValue(e.RowHandle, "Stok");
                if (val == null || !int.TryParse(val.ToString(), out int stok)) return;

                if (stok <= 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
                    e.Appearance.ForeColor = Color.FromArgb(153, 27, 27);
                    e.HighPriority = true;
                }
                else if (stok <= KritikStokEsigi)
                {
                    e.Appearance.BackColor = Color.FromArgb(254, 243, 199);
                    e.Appearance.ForeColor = Color.FromArgb(146, 64, 14);
                    e.HighPriority = true;
                }
            };

            gvUrunler.RowCellStyle += (_, e) =>
            {
                if (e.RowHandle < 0 || e.Column.FieldName != "Durum") return;
                var durum = e.CellValue?.ToString();
                if (durum == "Tükendi")
                {
                    e.Appearance.ForeColor = Color.FromArgb(153, 27, 27);
                    e.Appearance.Font = new Font("Segoe UI", 9.0F, FontStyle.Bold);
                }
                else if (durum == "Kritik")
                {
                    e.Appearance.ForeColor = Color.FromArgb(146, 64, 14);
                    e.Appearance.Font = new Font("Segoe UI", 9.0F, FontStyle.Bold);
                }
                else if (durum == "Stokta")
                {
                    e.Appearance.ForeColor = Color.FromArgb(4, 120, 87);
                    e.Appearance.Font = new Font("Segoe UI", 9.0F, FontStyle.Bold);
                }
            };

            _mukerrerBanner = new YuvarlakKartPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                Visible = false,
                KoseYaricapi = 10,
                YuzeyRengi = Color.FromArgb(254, 243, 199),
                KenarlikRengi = Color.FromArgb(252, 211, 77),
                GolgeGoster = false,
                Padding = new Padding(14, 0, 14, 0),
                Margin = new Padding(0, 0, 0, 10)
            };
            _mukerrerMetni = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(146, 64, 14),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };
            _mukerrerBanner.Controls.Add(_mukerrerMetni);
            var mukerrerBosluk = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = StitchTemaYonetici.KartBeyaz, Visible = false };
            _mukerrerBanner.VisibleChanged += (_, _) => mukerrerBosluk.Visible = _mukerrerBanner.Visible;

            var altOzet = new Panel { Dock = DockStyle.Bottom, Height = 30, BackColor = StitchTemaYonetici.KartBeyaz, Padding = new Padding(4, 6, 4, 0) };
            _altOzetEtiketi = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Toplam 0 ürün listeleniyor",
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinSoluk,
                TextAlign = ContentAlignment.MiddleRight,
                UseMnemonic = false
            };
            altOzet.Controls.Add(_altOzetEtiketi);

            var tabloCerceve = StitchTemaYonetici.YuvarlakTabloKapsayiciOlustur(gcUrunler, 11);
            tabloKart.Controls.Add(tabloCerceve);
            tabloKart.Controls.Add(altOzet);
            tabloKart.Controls.Add(mukerrerBosluk);
            tabloKart.Controls.Add(_mukerrerBanner);
            tabloKart.Controls.Add(filtreBar);
            root.Controls.Add(tabloKart, 0, 3);

            Controls.Add(root);
            KategoriButonlariniGuncelle();
        }

        private void KategoriFiltreEkle(FlowLayoutPanel panel, string anahtar, string etiket, int genislik)
        {
            var btn = new StitchButon
            {
                Text = etiket,
                Height = 30,
                TamYuvarlak = true,
                YatayBosluk = 10,
                Width = genislik,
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
            TableLayoutPanel panel, int col, string baslik, string deger, string rozet,
            Color rozetBg, Color rozetYazi, StitchIkonTuru ikon, Color ikonBg, Color ikonFg, out LabelControl degerLabel)
        {
            var kart = StitchTemaYonetici.KpiKartiOlustur(baslik, deger, rozet, rozetBg, rozetYazi, out degerLabel, ikon, ikonBg, ikonFg);
            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(col == 0 ? 0 : 7, 0, col == 3 ? 0 : 7, 0);
            panel.Controls.Add(kart, col, 0);
        }

        private void VerileriYukle()
        {
            try
            {
                _tumUrunler = _urunServis.TumUrunleriGetir() ?? new List<OptikUrun>();

                int tukenen = _tumUrunler.Count(u => u.StokAdedi <= 0);
                int kritik = _tumUrunler.Count(u => u.StokAdedi <= KritikStokEsigi);
                _kpiCesit.Text = _tumUrunler.Count.ToString();
                _kpiToplamStok.Text = _tumUrunler.Sum(u => u.StokAdedi).ToString();
                _kpiKritik.Text = tukenen > 0 ? $"{kritik} ({tukenen} tükendi)" : kritik.ToString();
                _kpiDeger.Text = OptikTema.FormatMoney(_tumUrunler.Sum(u => u.BirimFiyat * u.StokAdedi));

                var mukerrerler = _urunServis.MukerrerGruplariGetir();
                if (mukerrerler.Count > 0)
                {
                    string ozet = string.Join(", ", mukerrerler.Select(g => $"{g[0].Marka} {g[0].ModelAdi} ({g.Count} kayıt)"));
                    _mukerrerMetni.Text = $"⚠  Mükerrer ürün tespit edildi: {ozet}. Stokları tek kayıtta tutmak için mevcut üründe \"Stok Güncelle\" kullanın.";
                    _mukerrerBanner.Visible = true;
                }
                else
                {
                    _mukerrerBanner.Visible = false;
                }

                TabloyuFiltrele();
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show($"Ürün listesi yüklenemedi: {ex.Message}", "Yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TabloyuFiltrele()
        {
            string arama = _aramaKutusu.Text?.Trim() ?? string.Empty;
            var filtrelenmis = _tumUrunler
                .Where(u => _aktifKategori == "Tumu" || string.Equals(u.KategoriAdi, _aktifKategori, StringComparison.OrdinalIgnoreCase))
                .Where(u => string.IsNullOrEmpty(arama) ||
                            u.Barkod.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            u.Marka.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            u.ModelAdi.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            OptikTema.ProductDetails(u).Contains(arama, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
            _filtrelenmisUrunler = filtrelenmis;

            var gridVerisi = filtrelenmis.Select(u => new
            {
                u.Id,
                u.Barkod,
                Kategori = OptikTema.DisplayCategory(u.KategoriAdi),
                u.Marka,
                Model = u.ModelAdi,
                Stok = u.StokAdedi,
                Durum = u.StokAdedi <= 0 ? "Tükendi" : (u.StokAdedi <= KritikStokEsigi ? "Kritik" : "Stokta"),
                BirimFiyat = OptikTema.FormatMoney(u.BirimFiyat),
                KdvDahilFiyat = OptikTema.FormatMoney(u.KdvDahilFiyatHesapla()),
                TeknikDetaylar = OptikTema.ProductDetails(u),
                Tarih = u.OlusturmaTarihi.ToString("dd.MM.yyyy")
            }).ToList();

            gcUrunler.DataSource = gridVerisi;
            gcUrunler.ForceInitialize();
            OptikTema.SetColumnCaptions(gvUrunler,
                ("Barkod", "Barkod"),
                ("Kategori", "Kategori"),
                ("Marka", "Marka"),
                ("Model", "Model"),
                ("Stok", "Stok"),
                ("Durum", "Durum"),
                ("BirimFiyat", "Birim Fiyat"),
                ("KdvDahilFiyat", "KDV Dahil"),
                ("TeknikDetaylar", "Teknik Detaylar"),
                ("Tarih", "Eklenme"));
            if (gvUrunler.Columns["Id"] != null) gvUrunler.Columns["Id"].Visible = false;
            var genislikler = new (string Alan, int Genislik, bool Saga)[]
            {
                ("Barkod", 96, false),
                ("Kategori", 116, false),
                ("Marka", 74, false),
                ("Model", 110, false),
                ("Stok", 64, true),
                ("Durum", 72, false),
                ("BirimFiyat", 96, true),
                ("KdvDahilFiyat", 94, true),
                ("TeknikDetaylar", 282, false),
                ("Tarih", 86, false)
            };
            foreach (var (alan, genislik, saga) in genislikler)
            {
                if (gvUrunler.Columns[alan] is { } col)
                {
                    col.Width = genislik;
                    col.MinWidth = alan switch
                    {
                        "Barkod" => 90,
                        "Stok" => 58,
                        "BirimFiyat" => 88,
                        _ => Math.Min(56, genislik)
                    };
                    if (saga)
                    {
                        col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
                        col.AppearanceHeader.Options.UseTextOptions = true;
                        col.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
                        col.AppearanceCell.Options.UseTextOptions = true;
                    }
                }
            }
            int gosterilenTukendi = filtrelenmis.Count(u => u.StokAdedi <= 0);
            int gosterilenKritik = filtrelenmis.Count(u => u.StokAdedi > 0 && u.StokAdedi <= KritikStokEsigi);
            _altOzetEtiketi.Text = $"Gösterilen: {filtrelenmis.Count} ürün çeşidi  •  Toplam stok: {filtrelenmis.Sum(u => u.StokAdedi)} adet  •  Tükenen: {gosterilenTukendi}  •  Kritik: {gosterilenKritik}";
        }

        private async Task UrunEkleAsync(string tip)
        {
            try
            {
                using var dlg = new StitchUrunDialog(tip);
                if (dlg.ShowDialog(this) != DialogResult.OK || dlg.OlusturulanUrun == null)
                    return;

                _urunServis.UrunEkle(dlg.OlusturulanUrun);
                VerileriYukle();
                string productType = tip switch { "Cerceve" => "Çerçeve", "Cam" => "Cam", "Gunes" => "Güneş gözlüğü", _ => "Ürün" };
                StitchMesajKutusu.Show(this, $"{productType} başarıyla eklendi.", "Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show(this, $"Ürün eklenemedi: {ex.Message}", "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    using var dlg = new StitchStokGuncelleDialog($"{urun.Marka} {urun.ModelAdi}", urun.StokAdedi);
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    urun.StokAdedi = dlg.YeniStok;
                    _urunServis.UrunGuncelle(urun);
                    VerileriYukle();
                }
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show(this, $"Stok güncellenemedi: {ex.Message}", "Güncelleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            await Task.CompletedTask;
        }

        private async Task UrunSilAsync()
        {
            if (gvUrunler.GetFocusedRow() == null) return;
            int id = (int)gvUrunler.GetFocusedRowCellValue("Id");
            string marka = gvUrunler.GetFocusedRowCellValue("Marka")?.ToString() ?? string.Empty;
            string model = gvUrunler.GetFocusedRowCellValue("Model")?.ToString() ?? string.Empty;
            if (StitchMesajKutusu.Show($"{marka} {model} stoktan silinsin mi?", "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _urunServis.UrunSil(id);
                    VerileriYukle();
                    StitchMesajKutusu.Show("Ürün stoktan silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    StitchMesajKutusu.Show($"Ürün silinemedi: {ex.Message}", "Silme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                {
                    gcUrunler.ExportToXlsx(sfd.FileName);
                }
                else
                {
                    string kat = _aktifKategori == "Tumu" ? "Tüm kategoriler" : OptikTema.DisplayCategory(_aktifKategori);
                    string arama = _aramaKutusu.Text?.Trim();
                    string filtre = string.IsNullOrEmpty(arama) ? kat : $"{kat} • Arama: \"{arama}\"";
                    StitchPdfRaporUretici.StokRaporuKaydet(sfd.FileName, _filtrelenmisUrunler, KritikStokEsigi, filtre);
                }
                StitchMesajKutusu.Show(this, $"Ürün raporu başarıyla dışa aktarıldı:\n{sfd.FileName}", "Dışa aktarıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show(this, "Dosya kaydedilemedi: " + ex.Message, "Dışa aktarma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
