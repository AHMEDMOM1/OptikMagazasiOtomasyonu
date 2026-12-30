using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using OptikOtomasyonu.UI;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// AnaForm Designer - Google Stitch Luxury-Clinical Design System entegrasyonu ile modernize edilmiştir.
    /// </summary>
    public partial class AnaForm
    {
        private IContainer components = null;

        // Sidebar Bileşenleri
        private Panel pnlSidebar;
        private LabelControl lblLogoBaslik;
        private LabelControl lblLogoAlt;
        private SimpleButton btnNavPanel;
        private SimpleButton btnNavMusteri;
        private SimpleButton btnNavRecete;
        private SimpleButton btnNavUrunStok;
        private SimpleButton btnNavSatis;
        private SimpleButton btnNavRapor;
        private SimpleButton btnNavAi;
        private SimpleButton btnNavAyarlar;

        // Ana İçerik Alanı
        private Panel pnlMainArea;
        private PanelControl pnlHeader;
        private LabelControl lblSayfaBaslik;
        private LabelControl lblSayfaAlt;
        private SimpleButton btnHizliSatis;
        private SimpleButton btnYenile;

        // KPI Kartları
        private PanelControl pnlKpiCiro;
        private LabelControl lblKpiCiroBaslik;
        private LabelControl lblKpiCiroDeger;
        private PanelControl pnlKpiSiparis;
        private LabelControl lblKpiSiparisBaslik;
        private LabelControl lblKpiSiparisDeger;
        private PanelControl pnlKpiMusteri;
        private LabelControl lblKpiMusteriBaslik;
        private LabelControl lblKpiMusteriDeger;
        private PanelControl pnlKpiStok;
        private LabelControl lblKpiStokBaslik;
        private LabelControl lblKpiStokDeger;

        // Dashboard Listeleri
        private GroupControl grpSiparisler;
        private TextEdit txtDashboardArama;
        private GridControl gcDashboardSiparisler;
        private GridView gvDashboardSiparisler;
        private GridColumn colDashNo;
        private GridColumn colDashMusteri;
        private GridColumn colDashUrun;
        private GridColumn colDashTutar;
        private GridColumn colDashDurum;

        private GroupControl grpKritikStok;
        private LabelControl lblKritikOzet;

        private void InitializeComponent()
        {
            this.components = new Container();
            this.pnlSidebar = new Panel();
            this.lblLogoBaslik = new LabelControl();
            this.lblLogoAlt = new LabelControl();
            this.btnNavPanel = new SimpleButton();
            this.btnNavMusteri = new SimpleButton();
            this.btnNavRecete = new SimpleButton();
            this.btnNavUrunStok = new SimpleButton();
            this.btnNavSatis = new SimpleButton();
            this.btnNavRapor = new SimpleButton();
            this.btnNavAi = new SimpleButton();
            this.btnNavAyarlar = new SimpleButton();
            this.pnlMainArea = new Panel();
            
            // UI Başlatma
            this.pnlSidebar.SuspendLayout();
            this.pnlMainArea.SuspendLayout();
            this.SuspendLayout();

            // pnlSidebar - Deep Midnight Navy #0F172A
            this.pnlSidebar.BackColor = StitchTemaYonetici.LacivertMenu;
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Location = new Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new Size(240, 780);

            this.lblLogoBaslik.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblLogoBaslik.Appearance.ForeColor = Color.White;
            this.lblLogoBaslik.Location = new Point(24, 24);
            this.lblLogoBaslik.Text = "OPTIKA";

            this.lblLogoAlt.Appearance.Font = new Font("Segoe UI", 8.5F);
            this.lblLogoAlt.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
            this.lblLogoAlt.Location = new Point(25, 58);
            this.lblLogoAlt.Text = "PRO DESKTOP UI";

            // Navigasyon Butonları - Stitch Stil Uygulaması
            int startY = 110;
            int spacing = 46;

            this.btnNavPanel = CreateNavButton("Yönetim Paneli", startY, true);
            this.btnNavMusteri = CreateNavButton("Müşteriler", startY + spacing, false);
            this.btnNavRecete = CreateNavButton("Reçeteler", startY + (spacing * 2), false);
            this.btnNavUrunStok = CreateNavButton("Ürün ve Stok", startY + (spacing * 3), false);
            this.btnNavSatis = CreateNavButton("Satış ve Kasa", startY + (spacing * 4), false);
            this.btnNavRapor = CreateNavButton("Raporlar", startY + (spacing * 5), false);
            this.btnNavAi = CreateNavButton("AI Optik Asistanı", startY + (spacing * 6), false);
            this.btnNavAyarlar = CreateNavButton("Ayarlar", startY + (spacing * 7), false);

            this.pnlSidebar.Controls.AddRange(new Control[] { 
                lblLogoBaslik, lblLogoAlt, btnNavPanel, btnNavMusteri, btnNavRecete, 
                btnNavUrunStok, btnNavSatis, btnNavRapor, btnNavAi, btnNavAyarlar 
            });

            // pnlMainArea - Airy Off-White #F7F9FB
            this.pnlMainArea.BackColor = StitchTemaYonetici.TuvalArkaPlan;
            this.pnlMainArea.Dock = DockStyle.Fill;
            this.pnlMainArea.Location = new Point(240, 0);
            this.pnlMainArea.Padding = new Padding(24);

            // Header ve KPI Kartları (StitchTemaYonetici metodları ile oluşturulur)
            this.pnlHeader = StitchTemaYonetici.UstBaslikOlustur("Yönetim Paneli", "Mağaza ciro özeti, aktif reçete siparişleri ve klinik stok durumu");
            this.pnlHeader.Location = new Point(24, 24);
            this.pnlHeader.Size = new Size(1040, 80);

            this.btnHizliSatis = new SimpleButton();
            StitchTemaYonetici.BirincilButonStille(this.btnHizliSatis);
            this.btnHizliSatis.Text = "+ Hızlı Satış";
            this.btnHizliSatis.Location = new Point(780, 20);
            this.btnHizliSatis.Size = new Size(130, 40);

            this.btnYenile = new SimpleButton();
            StitchTemaYonetici.IkincilButonStille(this.btnYenile);
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Location = new Point(920, 20);
            this.btnYenile.Size = new Size(100, 40);
            this.pnlHeader.Controls.AddRange(new Control[] { btnHizliSatis, btnYenile });

            // KPI Kartları
            this.pnlKpiCiro = StitchTemaYonetici.KpiKartiOlustur("Toplam Ciro", "₺0,00", "GÜNLÜK", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out lblKpiCiroDeger);
            this.pnlKpiCiro.Location = new Point(24, 120);
            this.pnlKpiCiro.Size = new Size(245, 110);

            this.pnlKpiSiparis = StitchTemaYonetici.KpiKartiOlustur("Aktif Satışlar", "0", "CANLI", StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi, out lblKpiSiparisDeger);
            this.pnlKpiSiparis.Location = new Point(289, 120);
            this.pnlKpiSiparis.Size = new Size(245, 110);

            this.pnlKpiMusteri = StitchTemaYonetici.KpiKartiOlustur("Kayıtlı Müşteri", "0", "TOPLAM", Color.FromArgb(224, 242, 254), Color.FromArgb(7, 89, 133), out lblKpiMusteriDeger);
            this.pnlKpiMusteri.Location = new Point(554, 120);
            this.pnlKpiMusteri.Size = new Size(245, 110);

            this.pnlKpiStok = StitchTemaYonetici.KpiKartiOlustur("Kritik Stok", "0", "ACİL", StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, out lblKpiStokDeger);
            this.pnlKpiStok.Location = new Point(819, 120);
            this.pnlKpiStok.Size = new Size(245, 110);

            // Dashboard Grid
            this.grpSiparisler = new GroupControl();
            this.grpSiparisler.Text = "Son Satışlar ve Klinik Sipariş Akışı";
            this.grpSiparisler.Location = new Point(24, 250);
            this.grpSiparisler.Size = new Size(710, 500);
            this.grpSiparisler.AppearanceCaption.Font = new Font("Segoe UI", 11pt, FontStyle.Bold);

            this.gcDashboardSiparisler = new GridControl();
            this.gvDashboardSiparisler = new GridView();
            this.gcDashboardSiparisler.MainView = this.gvDashboardSiparisler;
            this.gcDashboardSiparisler.Dock = DockStyle.Fill;
            StitchTemaYonetici.GridStille(this.gvDashboardSiparisler);

            this.colDashNo = new GridColumn { Caption = "Sipariş No", FieldName = "Id", Visible = true, VisibleIndex = 0 };
            this.colDashMusteri = new GridColumn { Caption = "Müşteri", FieldName = "Musteri.AdSoyad", Visible = true, VisibleIndex = 1 };
            this.colDashUrun = new GridColumn { Caption = "Tarih", FieldName = "OlusturmaTarihi", Visible = true, VisibleIndex = 2 };
            this.colDashTutar = new GridColumn { Caption = "Tutar", FieldName = "ToplamTutar", Visible = true, VisibleIndex = 3 };
            this.colDashTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colDashTutar.DisplayFormat.FormatString = "c2";
            
            this.gvDashboardSiparisler.Columns.AddRange(new GridColumn[] { colDashNo, colDashMusteri, colDashUrun, colDashTutar });
            this.grpSiparisler.Controls.Add(this.gcDashboardSiparisler);

            // Kritik Stok Paneli
            this.grpKritikStok = new GroupControl();
            this.grpKritikStok.Text = "Kritik Stok Uyarıları";
            this.grpKritikStok.Location = new Point(750, 250);
            this.grpKritikStok.Size = new Size(314, 500);
            this.grpKritikStok.AppearanceCaption.Font = new Font("Segoe UI", 11pt, FontStyle.Bold);

            this.lblKritikOzet = new LabelControl();
            this.lblKritikOzet.Text = "Stok seviyesi 5 adetin altına düşen ürünler burada listelenir.";
            this.lblKritikOzet.AutoSizeMode = LabelAutoSizeMode.Vertical;
            this.lblKritikOzet.Dock = DockStyle.Top;
            this.lblKritikOzet.Padding = new Padding(10);
            this.grpKritikStok.Controls.Add(this.lblKritikOzet);

            this.pnlMainArea.Controls.AddRange(new Control[] { 
                pnlHeader, pnlKpiCiro, pnlKpiSiparis, pnlKpiMusteri, pnlKpiStok, grpSiparisler, grpKritikStok 
            });

            // AnaForm Ayarları
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1320, 780);
            this.Controls.Add(this.pnlMainArea);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "OPTIKA — Optik Mağazası Otomasyonu [YMH219]";

            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlMainArea.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private SimpleButton CreateNavButton(string text, int y, bool isActive)
        {
            var btn = new SimpleButton();
            btn.Text = text;
            btn.Location = new Point(0, y);
            btn.Size = new Size(240, 42);
            btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            btn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Appearance.Font = new Font("Segoe UI", 10pt, isActive ? FontStyle.Bold : FontStyle.Regular);
            
            if (isActive)
            {
                btn.Appearance.BackColor = Color.Transparent;
                btn.Appearance.ForeColor = Color.White;
                // Sol aktif çubuğu simülasyonu
                var pnlActive = new Panel { BackColor = StitchTemaYonetici.OptikTurkuaz, Dock = DockStyle.Left, Width = 4 };
                btn.Controls.Add(pnlActive);
            }
            else
            {
                btn.Appearance.BackColor = Color.Transparent;
                btn.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
            }
            
            return btn;
        }
    }
}
