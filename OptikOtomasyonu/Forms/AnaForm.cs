using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Services;

namespace OptikOtomasyonu.Forms
{
    public class AnaForm : RibbonForm
    {
        private const int KritikStokEsigi = 5;

        private readonly OptikDbContext _db;
        private readonly UrunYonetimServisi _urunServis;
        private readonly SatisServisi _satisServis;
        private readonly GeminiOptikAsistanServisi _aiServis;
        private readonly CultureInfo _kultur = CultureInfo.GetCultureInfo("tr-TR");

        private LabelControl _musteriDegeri;
        private LabelControl _receteDegeri;
        private LabelControl _urunDegeri;
        private LabelControl _kritikStokDegeri;
        private LabelControl _ciroDegeri;
        private LabelControl _durumEtiketi;
        private bool _veritabaniKapatildi;

        public AnaForm()
        {
            _db = new OptikDbContext();

            try
            {
                VeritabaniBaslatici.BaslatVeOrnekVeriEkle(_db);

                _urunServis = new UrunYonetimServisi(_db);
                _satisServis = new SatisServisi(_db);
                _aiServis = new GeminiOptikAsistanServisi();

                InitializeUi();
                KpiYenile();
            }
            catch
            {
                // Kuruluş tamamlanamazsa oluşturulmuş kontrolleri ve bağlantıyı bırak.
                Dispose();
                throw;
            }
        }

        private void InitializeUi()
        {
            Text = "Optik Mağazası Otomasyonu";
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;
            MinimumSize = new Size(1080, 540);
            WindowState = FormWindowState.Maximized;

            var ribbon = new RibbonControl
            {
                Dock = DockStyle.Top,
                ShowApplicationButton = DefaultBoolean.False
            };

            var sayfa = new RibbonPage("Mağaza Yönetimi");
            var kayitGrubu = new RibbonPageGroup("Kayıt ve İşlemler")
            {
                ShowCaptionButton = false
            };
            var analizGrubu = new RibbonPageGroup("Analiz ve Destek")
            {
                ShowCaptionButton = false
            };

            ribbon.Pages.Add(sayfa);
            sayfa.Groups.Add(kayitGrubu);
            sayfa.Groups.Add(analizGrubu);

            RibbonButonuEkle(ribbon, kayitGrubu, "Müşteriler",
                () => FormAc(() => new MusteriForm(_db)));
            RibbonButonuEkle(ribbon, kayitGrubu, "Reçeteler",
                () => FormAc(() => new ReceteForm(_db, _aiServis)));
            RibbonButonuEkle(ribbon, kayitGrubu, "Ürün ve Stok",
                () => FormAc(() => new UrunStokForm(_db, _urunServis)));
            RibbonButonuEkle(ribbon, kayitGrubu, "Satış İşlemleri",
                () => FormAc(() => new SatisForm(_db, _satisServis)));
            RibbonButonuEkle(ribbon, analizGrubu, "Rapor ve Grafikler",
                () => FormAc(() => new RaporGrafikForm(_db, _urunServis, _satisServis)));
            RibbonButonuEkle(ribbon, analizGrubu, "Optik AI Asistanı",
                () => FormAc(() => new AiAsistanForm(_db, _aiServis, _satisServis)));
            RibbonButonuEkle(ribbon, analizGrubu, "Özeti Yenile", KpiYenile);

            var alan = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(20)
            };

            alan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            alan.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            alan.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
            alan.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            alan.Controls.Add(new LabelControl
            {
                Text = "Mağaza Genel Özeti",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            }, 0, 0);

            var kartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Margin = Padding.Empty
            };

            for (int i = 0; i < 5; i++)
                kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _musteriDegeri = KpiKartiEkle(kartlar, "Toplam Müşteri", 0);
            _receteDegeri = KpiKartiEkle(kartlar, "Toplam Reçete", 1);
            _urunDegeri = KpiKartiEkle(kartlar, "Ürün Çeşidi", 2);
            _kritikStokDegeri = KpiKartiEkle(
                kartlar, $"Kritik Stok (≤ {KritikStokEsigi})", 3);
            _ciroDegeri = KpiKartiEkle(kartlar, "Toplam Ciro", 4);

            alan.Controls.Add(kartlar, 0, 1);

            _durumEtiketi = new LabelControl
            {
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None,
                Padding = new Padding(8, 20, 8, 0)
            };
            _durumEtiketi.Appearance.TextOptions.VAlignment = VertAlignment.Top;
            _durumEtiketi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

            alan.Controls.Add(_durumEtiketi, 0, 2);

            Controls.Add(alan);
            Controls.Add(ribbon);
            Ribbon = ribbon;
        }

        private static void RibbonButonuEkle(
            RibbonControl ribbon, RibbonPageGroup grup, string baslik, Action islem)
        {
            var buton = new BarButtonItem(ribbon.Manager, baslik)
            {
                RibbonStyle = RibbonItemStyles.Large
            };

            buton.ItemClick += (_, _) => islem();
            grup.ItemLinks.Add(buton);
        }

        private static LabelControl KpiKartiEkle(
            TableLayoutPanel tablo, string baslik, int sutun)
        {
            var kart = new PanelControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Padding = new Padding(6)
            };

            var deger = new LabelControl
            {
                Text = "—",
                AccessibleName = baslik,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None,
                Font = new Font("Segoe UI", 17, FontStyle.Bold)
            };
            deger.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            deger.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            var etiket = new LabelControl
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 36,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            etiket.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            etiket.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            kart.Controls.Add(deger);
            kart.Controls.Add(etiket);
            tablo.Controls.Add(kart, sutun, 0);

            return deger;
        }

        private void KpiYenile()
        {
            if (_veritabaniKapatildi || IsDisposed || Disposing)
                return;

            try
            {
                // Önce bütün sorguları tamamla; bir sorgu hata verirse kısmi özet gösterme.
                int musteriSayisi = _db.Musteriler.AsNoTracking().Count();
                int receteSayisi = _db.Receteler.AsNoTracking().Count();
                int urunSayisi = _db.Urunler.AsNoTracking().Count();
                int kritikStokSayisi = _db.Urunler.AsNoTracking()
                    .Count(u => u.StokAdedi <= KritikStokEsigi);

                // SQLite decimal SUM işlemini desteklemediğinden toplamı C# ile hesapla.
                // AsEnumerable, tüm satış varlıklarını veya bir ara listeyi yüklemez.
                decimal toplamCiro = _db.Satislar.AsNoTracking()
                    .Select(s => s.ToplamTutar)
                    .AsEnumerable()
                    .Sum();

                _musteriDegeri.Text = musteriSayisi.ToString("N0", _kultur);
                _receteDegeri.Text = receteSayisi.ToString("N0", _kultur);
                _urunDegeri.Text = urunSayisi.ToString("N0", _kultur);
                _kritikStokDegeri.Text = kritikStokSayisi.ToString("N0", _kultur);
                _ciroDegeri.Text = toplamCiro.ToString("C2", _kultur);
                _ciroDegeri.ToolTip = _ciroDegeri.Text;

                _durumEtiketi.Text = "Son güncelleme: "
                    + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss", _kultur)
                    + Environment.NewLine
                    + "İşlem pencereleri kapatıldığında özet otomatik olarak yenilenir.";
            }
            catch (Exception ex)
            {
                _musteriDegeri.Text = "—";
                _receteDegeri.Text = "—";
                _urunDegeri.Text = "—";
                _kritikStokDegeri.Text = "—";
                _ciroDegeri.Text = "—";
                _ciroDegeri.ToolTip = string.Empty;
                _durumEtiketi.Text =
                    "Güncel özet alınamadı. Lütfen «Özeti Yenile» düğmesiyle tekrar deneyin.";

                XtraMessageBox.Show(
                    this,
                    "Mağaza özeti veritabanından okunamadı."
                    + Environment.NewLine + ex.Message,
                    "Özet Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FormAc(Func<XtraForm> formOlustur)
        {
            if (_veritabaniKapatildi || IsDisposed || Disposing)
                return;

            try
            {
                ArgumentNullException.ThrowIfNull(formOlustur);

                // Alt formlar aynı bağlamı ödünç alır; bağlamın sahibi AnaForm'dur.
                using var form = formOlustur()
                    ?? throw new InvalidOperationException("İşlem penceresi oluşturulamadı.");

                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    this,
                    "İşlem penceresi açılırken veya çalıştırılırken bir hata oluştu."
                    + Environment.NewLine + ex.Message,
                    "İşlem Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                KpiYenile();
            }
        }

        private void VeritabaniniKapat()
        {
            if (_veritabaniKapatildi || _db == null)
                return;

            _veritabaniKapatildi = true;
            _aiServis?.Dispose();
            _db.Dispose();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try
            {
                base.OnFormClosed(e);
            }
            finally
            {
                VeritabaniniKapat();
            }
        }

        protected override void Dispose(bool disposing)
        {
            try
            {
                base.Dispose(disposing);
            }
            finally
            {
                // Form gösterilmeden Dispose edilirse de bağlantı açık kalmasın.
                if (disposing)
                    VeritabaniniKapat();
            }
        }
    }
}
