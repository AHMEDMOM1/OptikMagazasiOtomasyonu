using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace OptikOtomasyonu.Forms
{
    public partial class RaporGrafikForm
    {
        private IContainer components = null;

        private PanelControl pnlHeader;
        private LabelControl lblBaslik;
        private LabelControl lblAltBaslik;
        private SimpleButton btnPdfRapor;
        private SimpleButton btnRaporYenile;

        private GroupControl grpCiroGrafik;
        private ChartControl chartCiroTasarim;
        private GroupControl grpStokGrafik;
        private ChartControl chartStokTasarim;

        private GroupControl grpKritikListe;
        private GridControl gcKritikTasarim;
        private GridView gvKritikTasarim;
        private GroupControl grpSonSatisListe;
        private GridControl gcSonSatisTasarim;
        private GridView gvSonSatisTasarim;

        private void InitializeComponent()
        {
            this.components = new Container();
            this.pnlHeader = new PanelControl();
            this.lblBaslik = new LabelControl();
            this.lblAltBaslik = new LabelControl();
            this.btnPdfRapor = new SimpleButton();
            this.btnRaporYenile = new SimpleButton();
            this.grpCiroGrafik = new GroupControl();
            this.chartCiroTasarim = new ChartControl();
            this.grpStokGrafik = new GroupControl();
            this.chartStokTasarim = new ChartControl();
            this.grpKritikListe = new GroupControl();
            this.gcKritikTasarim = new GridControl();
            this.gvKritikTasarim = new GridView();
            this.grpSonSatisListe = new GroupControl();
            this.gcSonSatisTasarim = new GridControl();
            this.gvSonSatisTasarim = new GridView();

            ((ISupportInitialize)(this.pnlHeader)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((ISupportInitialize)(this.grpCiroGrafik)).BeginInit();
            this.grpCiroGrafik.SuspendLayout();
            ((ISupportInitialize)(this.chartCiroTasarim)).BeginInit();
            ((ISupportInitialize)(this.grpStokGrafik)).BeginInit();
            this.grpStokGrafik.SuspendLayout();
            ((ISupportInitialize)(this.chartStokTasarim)).BeginInit();
            ((ISupportInitialize)(this.grpKritikListe)).BeginInit();
            this.grpKritikListe.SuspendLayout();
            ((ISupportInitialize)(this.gcKritikTasarim)).BeginInit();
            ((ISupportInitialize)(this.gvKritikTasarim)).BeginInit();
            ((ISupportInitialize)(this.grpSonSatisListe)).BeginInit();
            this.grpSonSatisListe.SuspendLayout();
            ((ISupportInitialize)(this.gcSonSatisTasarim)).BeginInit();
            ((ISupportInitialize)(this.gvSonSatisTasarim)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.Appearance.BackColor = Color.White;
            this.pnlHeader.Appearance.Options.UseBackColor = true;
            this.pnlHeader.Location = new Point(20, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1200, 78);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.btnPdfRapor);
            this.pnlHeader.Controls.Add(this.btnRaporYenile);

            this.lblBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBaslik.Location = new Point(20, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Raporlar ve Analitik";

            this.lblAltBaslik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblAltBaslik.Location = new Point(22, 46);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Text = "Kategori bazlı ciro, stok dağılım grafikleri ve kurumsal PDF çıktıları";

            this.btnPdfRapor.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnPdfRapor.Appearance.ForeColor = Color.White;
            this.btnPdfRapor.Appearance.Options.UseBackColor = true;
            this.btnPdfRapor.Appearance.Options.UseForeColor = true;
            this.btnPdfRapor.Location = new Point(920, 20);
            this.btnPdfRapor.Name = "btnPdfRapor";
            this.btnPdfRapor.Size = new Size(160, 38);
            this.btnPdfRapor.Text = "PDF Rapor İndir";

            this.btnRaporYenile.Location = new Point(1090, 20);
            this.btnRaporYenile.Name = "btnRaporYenile";
            this.btnRaporYenile.Size = new Size(90, 38);
            this.btnRaporYenile.Text = "Yenile";

            this.grpCiroGrafik.Location = new Point(20, 110);
            this.grpCiroGrafik.Name = "grpCiroGrafik";
            this.grpCiroGrafik.Size = new Size(590, 340);
            this.grpCiroGrafik.Text = "Kategori Bazlı Ciro Dağılımı";
            this.chartCiroTasarim.Dock = DockStyle.Fill;
            this.chartCiroTasarim.Name = "chartCiroTasarim";
            this.grpCiroGrafik.Controls.Add(this.chartCiroTasarim);

            this.grpStokGrafik.Location = new Point(630, 110);
            this.grpStokGrafik.Name = "grpStokGrafik";
            this.grpStokGrafik.Size = new Size(590, 340);
            this.grpStokGrafik.Text = "Kategori Bazlı Stok Adetleri";
            this.chartStokTasarim.Dock = DockStyle.Fill;
            this.chartStokTasarim.Name = "chartStokTasarim";
            this.grpStokGrafik.Controls.Add(this.chartStokTasarim);

            this.grpKritikListe.Location = new Point(20, 466);
            this.grpKritikListe.Name = "grpKritikListe";
            this.grpKritikListe.Size = new Size(590, 330);
            this.grpKritikListe.Text = "Kritik Stok Uyarıları";
            this.gcKritikTasarim.Dock = DockStyle.Fill;
            this.gcKritikTasarim.MainView = this.gvKritikTasarim;
            this.gcKritikTasarim.Name = "gcKritikTasarim";
            this.gcKritikTasarim.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvKritikTasarim });
            this.gvKritikTasarim.GridControl = this.gcKritikTasarim;
            this.gvKritikTasarim.Name = "gvKritikTasarim";
            this.gvKritikTasarim.OptionsView.ShowGroupPanel = false;
            this.grpKritikListe.Controls.Add(this.gcKritikTasarim);

            this.grpSonSatisListe.Location = new Point(630, 466);
            this.grpSonSatisListe.Name = "grpSonSatisListe";
            this.grpSonSatisListe.Size = new Size(590, 330);
            this.grpSonSatisListe.Text = "Son Tamamlanan Satışlar";
            this.gcSonSatisTasarim.Dock = DockStyle.Fill;
            this.gcSonSatisTasarim.MainView = this.gvSonSatisTasarim;
            this.gcSonSatisTasarim.Name = "gcSonSatisTasarim";
            this.gcSonSatisTasarim.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvSonSatisTasarim });
            this.gvSonSatisTasarim.GridControl = this.gcSonSatisTasarim;
            this.gvSonSatisTasarim.Name = "gvSonSatisTasarim";
            this.gvSonSatisTasarim.OptionsView.ShowGroupPanel = false;
            this.grpSonSatisListe.Controls.Add(this.gcSonSatisTasarim);

            this.BackColor = Color.FromArgb(247, 249, 251);
            this.ClientSize = new Size(1240, 820);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpCiroGrafik);
            this.Controls.Add(this.grpStokGrafik);
            this.Controls.Add(this.grpKritikListe);
            this.Controls.Add(this.grpSonSatisListe);
            this.Name = "RaporGrafikForm";
            this.Text = "Raporlar | OPTIKA";

            ((ISupportInitialize)(this.pnlHeader)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((ISupportInitialize)(this.grpCiroGrafik)).EndInit();
            this.grpCiroGrafik.ResumeLayout(false);
            ((ISupportInitialize)(this.chartCiroTasarim)).EndInit();
            ((ISupportInitialize)(this.grpStokGrafik)).EndInit();
            this.grpStokGrafik.ResumeLayout(false);
            ((ISupportInitialize)(this.chartStokTasarim)).EndInit();
            ((ISupportInitialize)(this.grpKritikListe)).EndInit();
            this.grpKritikListe.ResumeLayout(false);
            ((ISupportInitialize)(this.gcKritikTasarim)).EndInit();
            ((ISupportInitialize)(this.gvKritikTasarim)).EndInit();
            ((ISupportInitialize)(this.grpSonSatisListe)).EndInit();
            this.grpSonSatisListe.ResumeLayout(false);
            ((ISupportInitialize)(this.gcSonSatisTasarim)).EndInit();
            ((ISupportInitialize)(this.gvSonSatisTasarim)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
