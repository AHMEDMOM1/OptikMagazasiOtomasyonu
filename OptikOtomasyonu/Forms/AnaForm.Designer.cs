using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace OptikOtomasyonu.Forms
{
    public partial class AnaForm
    {
        private IContainer components = null;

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

        private Panel pnlMainArea;
        private PanelControl pnlHeader;
        private LabelControl lblSayfaBaslik;
        private LabelControl lblSayfaAlt;
        private SimpleButton btnHizliSatis;
        private SimpleButton btnYenile;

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
            this.pnlHeader = new PanelControl();
            this.lblSayfaBaslik = new LabelControl();
            this.lblSayfaAlt = new LabelControl();
            this.btnHizliSatis = new SimpleButton();
            this.btnYenile = new SimpleButton();
            this.pnlKpiCiro = new PanelControl();
            this.lblKpiCiroBaslik = new LabelControl();
            this.lblKpiCiroDeger = new LabelControl();
            this.pnlKpiSiparis = new PanelControl();
            this.lblKpiSiparisBaslik = new LabelControl();
            this.lblKpiSiparisDeger = new LabelControl();
            this.pnlKpiMusteri = new PanelControl();
            this.lblKpiMusteriBaslik = new LabelControl();
            this.lblKpiMusteriDeger = new LabelControl();
            this.pnlKpiStok = new PanelControl();
            this.lblKpiStokBaslik = new LabelControl();
            this.lblKpiStokDeger = new LabelControl();
            this.grpSiparisler = new GroupControl();
            this.txtDashboardArama = new TextEdit();
            this.gcDashboardSiparisler = new GridControl();
            this.gvDashboardSiparisler = new GridView();
            this.colDashNo = new GridColumn();
            this.colDashMusteri = new GridColumn();
            this.colDashUrun = new GridColumn();
            this.colDashTutar = new GridColumn();
            this.colDashDurum = new GridColumn();
            this.grpKritikStok = new GroupControl();
            this.lblKritikOzet = new LabelControl();

            this.pnlSidebar.SuspendLayout();
            this.pnlMainArea.SuspendLayout();
            ((ISupportInitialize)(this.pnlHeader)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((ISupportInitialize)(this.pnlKpiCiro)).BeginInit();
            this.pnlKpiCiro.SuspendLayout();
            ((ISupportInitialize)(this.pnlKpiSiparis)).BeginInit();
            this.pnlKpiSiparis.SuspendLayout();
            ((ISupportInitialize)(this.pnlKpiMusteri)).BeginInit();
            this.pnlKpiMusteri.SuspendLayout();
            ((ISupportInitialize)(this.pnlKpiStok)).BeginInit();
            this.pnlKpiStok.SuspendLayout();
            ((ISupportInitialize)(this.grpSiparisler)).BeginInit();
            this.grpSiparisler.SuspendLayout();
            ((ISupportInitialize)(this.txtDashboardArama.Properties)).BeginInit();
            ((ISupportInitialize)(this.gcDashboardSiparisler)).BeginInit();
            ((ISupportInitialize)(this.gvDashboardSiparisler)).BeginInit();
            ((ISupportInitialize)(this.grpKritikStok)).BeginInit();
            this.grpKritikStok.SuspendLayout();
            this.SuspendLayout();

            // pnlSidebar
            this.pnlSidebar.BackColor = Color.FromArgb(28, 35, 41);
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Location = new Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new Size(236, 780);
            this.pnlSidebar.Controls.Add(this.lblLogoBaslik);
            this.pnlSidebar.Controls.Add(this.lblLogoAlt);
            this.pnlSidebar.Controls.Add(this.btnNavPanel);
            this.pnlSidebar.Controls.Add(this.btnNavMusteri);
            this.pnlSidebar.Controls.Add(this.btnNavRecete);
            this.pnlSidebar.Controls.Add(this.btnNavUrunStok);
            this.pnlSidebar.Controls.Add(this.btnNavSatis);
            this.pnlSidebar.Controls.Add(this.btnNavRapor);
            this.pnlSidebar.Controls.Add(this.btnNavAi);
            this.pnlSidebar.Controls.Add(this.btnNavAyarlar);

            this.lblLogoBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblLogoBaslik.Appearance.ForeColor = Color.White;
            this.lblLogoBaslik.Location = new Point(24, 24);
            this.lblLogoBaslik.Name = "lblLogoBaslik";
            this.lblLogoBaslik.Text = "OPTIKA";

            this.lblLogoAlt.Appearance.Font = new Font("Segoe UI", 8.5F);
            this.lblLogoAlt.Appearance.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblLogoAlt.Location = new Point(25, 54);
            this.lblLogoAlt.Name = "lblLogoAlt";
            this.lblLogoAlt.Text = "Optik Mağaza Otomasyonu";

            // Sidebar Nav Buttons
            this.btnNavPanel.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnNavPanel.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnNavPanel.Appearance.ForeColor = Color.White;
            this.btnNavPanel.Appearance.Options.UseBackColor = true;
            this.btnNavPanel.Appearance.Options.UseFont = true;
            this.btnNavPanel.Appearance.Options.UseForeColor = true;
            this.btnNavPanel.Location = new Point(16, 100);
            this.btnNavPanel.Name = "btnNavPanel";
            this.btnNavPanel.Size = new Size(204, 40);
            this.btnNavPanel.Text = "Yönetim Paneli";

            this.btnNavMusteri.Appearance.BackColor = Color.FromArgb(43, 53, 62);
            this.btnNavMusteri.Appearance.ForeColor = Color.White;
            this.btnNavMusteri.Appearance.Options.UseBackColor = true;
            this.btnNavMusteri.Appearance.Options.UseForeColor = true;
            this.btnNavMusteri.Location = new Point(16, 148);
            this.btnNavMusteri.Name = "btnNavMusteri";
            this.btnNavMusteri.Size = new Size(204, 38);
            this.btnNavMusteri.Text = "Müşteriler";

            this.btnNavRecete.Appearance.BackColor = Color.FromArgb(43, 53, 62);
            this.btnNavRecete.Appearance.ForeColor = Color.White;
            this.btnNavRecete.Appearance.Options.UseBackColor = true;
            this.btnNavRecete.Appearance.Options.UseForeColor = true;
            this.btnNavRecete.Location = new Point(16, 194);
            this.btnNavRecete.Name = "btnNavRecete";
            this.btnNavRecete.Size = new Size(204, 38);
            this.btnNavRecete.Text = "Reçeteler";

            this.btnNavUrunStok.Appearance.BackColor = Color.FromArgb(43, 53, 62);
            this.btnNavUrunStok.Appearance.ForeColor = Color.White;
            this.btnNavUrunStok.Appearance.Options.UseBackColor = true;
            this.btnNavUrunStok.Appearance.Options.UseForeColor = true;
            this.btnNavUrunStok.Location = new Point(16, 240);
            this.btnNavUrunStok.Name = "btnNavUrunStok";
            this.btnNavUrunStok.Size = new Size(204, 38);
            this.btnNavUrunStok.Text = "Ürün ve Stok";

            this.btnNavSatis.Appearance.BackColor = Color.FromArgb(43, 53, 62);
            this.btnNavSatis.Appearance.ForeColor = Color.White;
            this.btnNavSatis.Appearance.Options.UseBackColor = true;
            this.btnNavSatis.Appearance.Options.UseForeColor = true;
            this.btnNavSatis.Location = new Point(16, 286);
            this.btnNavSatis.Name = "btnNavSatis";
            this.btnNavSatis.Size = new Size(204, 38);
            this.btnNavSatis.Text = "Satış ve Kasa";

            this.btnNavRapor.Appearance.BackColor = Color.FromArgb(43, 53, 62);
            this.btnNavRapor.Appearance.ForeColor = Color.White;
            this.btnNavRapor.Appearance.Options.UseBackColor = true;
            this.btnNavRapor.Appearance.Options.UseForeColor = true;
            this.btnNavRapor.Location = new Point(16, 332);
            this.btnNavRapor.Name = "btnNavRapor";
            this.btnNavRapor.Size = new Size(204, 38);
            this.btnNavRapor.Text = "Raporlar";

            this.btnNavAi.Appearance.BackColor = Color.FromArgb(43, 53, 62);
            this.btnNavAi.Appearance.ForeColor = Color.White;
            this.btnNavAi.Appearance.Options.UseBackColor = true;
            this.btnNavAi.Appearance.Options.UseForeColor = true;
            this.btnNavAi.Location = new Point(16, 378);
            this.btnNavAi.Name = "btnNavAi";
            this.btnNavAi.Size = new Size(204, 38);
            this.btnNavAi.Text = "Yapay Zekâ Asistanı";

            this.btnNavAyarlar.Appearance.BackColor = Color.FromArgb(43, 53, 62);
            this.btnNavAyarlar.Appearance.ForeColor = Color.White;
            this.btnNavAyarlar.Appearance.Options.UseBackColor = true;
            this.btnNavAyarlar.Appearance.Options.UseForeColor = true;
            this.btnNavAyarlar.Location = new Point(16, 424);
            this.btnNavAyarlar.Name = "btnNavAyarlar";
            this.btnNavAyarlar.Size = new Size(204, 38);
            this.btnNavAyarlar.Text = "Ayarlar";

            // pnlMainArea
            this.pnlMainArea.BackColor = Color.FromArgb(247, 249, 251);
            this.pnlMainArea.Dock = DockStyle.Fill;
            this.pnlMainArea.Location = new Point(236, 0);
            this.pnlMainArea.Name = "pnlMainArea";
            this.pnlMainArea.Size = new Size(1084, 780);
            this.pnlMainArea.Controls.Add(this.pnlHeader);
            this.pnlMainArea.Controls.Add(this.pnlKpiCiro);
            this.pnlMainArea.Controls.Add(this.pnlKpiSiparis);
            this.pnlMainArea.Controls.Add(this.pnlKpiMusteri);
            this.pnlMainArea.Controls.Add(this.pnlKpiStok);
            this.pnlMainArea.Controls.Add(this.grpSiparisler);
            this.pnlMainArea.Controls.Add(this.grpKritikStok);

            // pnlHeader
            this.pnlHeader.Appearance.BackColor = Color.White;
            this.pnlHeader.Appearance.Options.UseBackColor = true;
            this.pnlHeader.Location = new Point(20, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1044, 78);
            this.pnlHeader.Controls.Add(this.lblSayfaBaslik);
            this.pnlHeader.Controls.Add(this.lblSayfaAlt);
            this.pnlHeader.Controls.Add(this.btnHizliSatis);
            this.pnlHeader.Controls.Add(this.btnYenile);

            this.lblSayfaBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblSayfaBaslik.Location = new Point(20, 14);
            this.lblSayfaBaslik.Name = "lblSayfaBaslik";
            this.lblSayfaBaslik.Text = "Yönetim Paneli";

            this.lblSayfaAlt.Appearance.Font = new Font("Segoe UI", 9F);
            this.lblSayfaAlt.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSayfaAlt.Location = new Point(22, 46);
            this.lblSayfaAlt.Name = "lblSayfaAlt";
            this.lblSayfaAlt.Text = "Mağaza ciro özeti, aktif reçete siparişleri ve kritik stok durumu";

            this.btnHizliSatis.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnHizliSatis.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnHizliSatis.Appearance.ForeColor = Color.White;
            this.btnHizliSatis.Appearance.Options.UseBackColor = true;
            this.btnHizliSatis.Appearance.Options.UseFont = true;
            this.btnHizliSatis.Appearance.Options.UseForeColor = true;
            this.btnHizliSatis.Location = new Point(790, 20);
            this.btnHizliSatis.Name = "btnHizliSatis";
            this.btnHizliSatis.Size = new Size(140, 38);
            this.btnHizliSatis.Text = "+ Hızlı Satış";

            this.btnYenile.Location = new Point(940, 20);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new Size(88, 38);
            this.btnYenile.Text = "Yenile";

            // 4 KPI Cards
            this.pnlKpiCiro.Appearance.BackColor = Color.White;
            this.pnlKpiCiro.Appearance.Options.UseBackColor = true;
            this.pnlKpiCiro.Location = new Point(20, 110);
            this.pnlKpiCiro.Name = "pnlKpiCiro";
            this.pnlKpiCiro.Size = new Size(248, 102);
            this.lblKpiCiroBaslik.Location = new Point(16, 16);
            this.lblKpiCiroBaslik.Name = "lblKpiCiroBaslik";
            this.lblKpiCiroBaslik.Text = "Toplam Ciro";
            this.lblKpiCiroDeger.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblKpiCiroDeger.Location = new Point(16, 46);
            this.lblKpiCiroDeger.Name = "lblKpiCiroDeger";
            this.lblKpiCiroDeger.Text = "₺8.040,00";
            this.pnlKpiCiro.Controls.Add(this.lblKpiCiroBaslik);
            this.pnlKpiCiro.Controls.Add(this.lblKpiCiroDeger);

            this.pnlKpiSiparis.Appearance.BackColor = Color.White;
            this.pnlKpiSiparis.Appearance.Options.UseBackColor = true;
            this.pnlKpiSiparis.Location = new Point(285, 110);
            this.pnlKpiSiparis.Name = "pnlKpiSiparis";
            this.pnlKpiSiparis.Size = new Size(248, 102);
            this.lblKpiSiparisBaslik.Location = new Point(16, 16);
            this.lblKpiSiparisBaslik.Name = "lblKpiSiparisBaslik";
            this.lblKpiSiparisBaslik.Text = "Aktif Satışlar";
            this.lblKpiSiparisDeger.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblKpiSiparisDeger.Location = new Point(16, 46);
            this.lblKpiSiparisDeger.Name = "lblKpiSiparisDeger";
            this.lblKpiSiparisDeger.Text = "2";
            this.pnlKpiSiparis.Controls.Add(this.lblKpiSiparisBaslik);
            this.pnlKpiSiparis.Controls.Add(this.lblKpiSiparisDeger);

            this.pnlKpiMusteri.Appearance.BackColor = Color.White;
            this.pnlKpiMusteri.Appearance.Options.UseBackColor = true;
            this.pnlKpiMusteri.Location = new Point(550, 110);
            this.pnlKpiMusteri.Name = "pnlKpiMusteri";
            this.pnlKpiMusteri.Size = new Size(248, 102);
            this.lblKpiMusteriBaslik.Location = new Point(16, 16);
            this.lblKpiMusteriBaslik.Name = "lblKpiMusteriBaslik";
            this.lblKpiMusteriBaslik.Text = "Kayıtlı Müşteri";
            this.lblKpiMusteriDeger.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblKpiMusteriDeger.Location = new Point(16, 46);
            this.lblKpiMusteriDeger.Name = "lblKpiMusteriDeger";
            this.lblKpiMusteriDeger.Text = "2";
            this.pnlKpiMusteri.Controls.Add(this.lblKpiMusteriBaslik);
            this.pnlKpiMusteri.Controls.Add(this.lblKpiMusteriDeger);

            this.pnlKpiStok.Appearance.BackColor = Color.White;
            this.pnlKpiStok.Appearance.Options.UseBackColor = true;
            this.pnlKpiStok.Location = new Point(815, 110);
            this.pnlKpiStok.Name = "pnlKpiStok";
            this.pnlKpiStok.Size = new Size(249, 102);
            this.lblKpiStokBaslik.Location = new Point(16, 16);
            this.lblKpiStokBaslik.Name = "lblKpiStokBaslik";
            this.lblKpiStokBaslik.Text = "Kritik Stok";
            this.lblKpiStokDeger.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblKpiStokDeger.Appearance.ForeColor = Color.FromArgb(185, 28, 28);
            this.lblKpiStokDeger.Location = new Point(16, 46);
            this.lblKpiStokDeger.Name = "lblKpiStokDeger";
            this.lblKpiStokDeger.Text = "1";
            this.pnlKpiStok.Controls.Add(this.lblKpiStokBaslik);
            this.pnlKpiStok.Controls.Add(this.lblKpiStokDeger);

            // grpSiparisler
            this.grpSiparisler.Location = new Point(20, 228);
            this.grpSiparisler.Name = "grpSiparisler";
            this.grpSiparisler.Size = new Size(710, 532);
            this.grpSiparisler.Text = "Son Satışlar ve Klinik Sipariş Akışı";
            this.grpSiparisler.Controls.Add(this.txtDashboardArama);
            this.grpSiparisler.Controls.Add(this.gcDashboardSiparisler);

            this.txtDashboardArama.Location = new Point(14, 34);
            this.txtDashboardArama.Name = "txtDashboardArama";
            this.txtDashboardArama.Properties.NullValuePrompt = "Müşteri, reçete no veya ürün ara...";
            this.txtDashboardArama.Size = new Size(682, 26);

            this.gcDashboardSiparisler.Location = new Point(14, 70);
            this.gcDashboardSiparisler.MainView = this.gvDashboardSiparisler;
            this.gcDashboardSiparisler.Name = "gcDashboardSiparisler";
            this.gcDashboardSiparisler.Size = new Size(682, 446);
            this.gcDashboardSiparisler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvDashboardSiparisler });

            this.gvDashboardSiparisler.Columns.AddRange(new GridColumn[] { this.colDashNo, this.colDashMusteri, this.colDashUrun, this.colDashTutar, this.colDashDurum });
            this.gvDashboardSiparisler.GridControl = this.gcDashboardSiparisler;
            this.gvDashboardSiparisler.Name = "gvDashboardSiparisler";
            this.gvDashboardSiparisler.OptionsView.ShowGroupPanel = false;

            this.colDashNo.Caption = "Sipariş No"; this.colDashNo.FieldName = "SiparisNo"; this.colDashNo.Name = "colDashNo"; this.colDashNo.Visible = true; this.colDashNo.VisibleIndex = 0;
            this.colDashMusteri.Caption = "Müşteri"; this.colDashMusteri.FieldName = "Musteri"; this.colDashMusteri.Name = "colDashMusteri"; this.colDashMusteri.Visible = true; this.colDashMusteri.VisibleIndex = 1;
            this.colDashUrun.Caption = "Ürün / Reçete"; this.colDashUrun.FieldName = "Urun"; this.colDashUrun.Name = "colDashUrun"; this.colDashUrun.Visible = true; this.colDashUrun.VisibleIndex = 2;
            this.colDashTutar.Caption = "Tutar"; this.colDashTutar.FieldName = "Tutar"; this.colDashTutar.Name = "colDashTutar"; this.colDashTutar.Visible = true; this.colDashTutar.VisibleIndex = 3;
            this.colDashDurum.Caption = "Durum"; this.colDashDurum.FieldName = "Durum"; this.colDashDurum.Name = "colDashDurum"; this.colDashDurum.Visible = true; this.colDashDurum.VisibleIndex = 4;

            // grpKritikStok
            this.grpKritikStok.Location = new Point(746, 228);
            this.grpKritikStok.Name = "grpKritikStok";
            this.grpKritikStok.Size = new Size(318, 532);
            this.grpKritikStok.Text = "Reçete Önizleme & Kritik Stok";
            this.lblKritikOzet.Location = new Point(16, 40);
            this.lblKritikOzet.Name = "lblKritikOzet";
            this.lblKritikOzet.Text = "OD / OS reçete değerleri ve stok eşiği ≤ 5";
            this.grpKritikStok.Controls.Add(this.lblKritikOzet);

            // AnaForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1320, 780);
            this.Controls.Add(this.pnlMainArea);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "AnaForm";
            this.Text = "OPTIKA — Optik Mağazası Otomasyonu";

            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlMainArea.ResumeLayout(false);
            ((ISupportInitialize)(this.pnlHeader)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((ISupportInitialize)(this.pnlKpiCiro)).EndInit();
            this.pnlKpiCiro.ResumeLayout(false);
            this.pnlKpiCiro.PerformLayout();
            ((ISupportInitialize)(this.pnlKpiSiparis)).EndInit();
            this.pnlKpiSiparis.ResumeLayout(false);
            this.pnlKpiSiparis.PerformLayout();
            ((ISupportInitialize)(this.pnlKpiMusteri)).EndInit();
            this.pnlKpiMusteri.ResumeLayout(false);
            this.pnlKpiMusteri.PerformLayout();
            ((ISupportInitialize)(this.pnlKpiStok)).EndInit();
            this.pnlKpiStok.ResumeLayout(false);
            this.pnlKpiStok.PerformLayout();
            ((ISupportInitialize)(this.grpSiparisler)).EndInit();
            this.grpSiparisler.ResumeLayout(false);
            ((ISupportInitialize)(this.txtDashboardArama.Properties)).EndInit();
            ((ISupportInitialize)(this.gcDashboardSiparisler)).EndInit();
            ((ISupportInitialize)(this.gvDashboardSiparisler)).EndInit();
            ((ISupportInitialize)(this.grpKritikStok)).EndInit();
            this.grpKritikStok.ResumeLayout(false);
            this.grpKritikStok.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
