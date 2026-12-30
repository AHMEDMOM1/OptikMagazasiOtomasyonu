using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace OptikOtomasyonu.Forms
{
    public partial class AiAsistanForm
    {
        private IContainer components = null;

        private PanelControl pnlHeader;
        private LabelControl lblBaslik;
        private LabelControl lblAltBaslik;

        private GroupControl grpGiris;
        private LabelControl lblReceteSec;
        private LookUpEdit lueReceteTasarim;
        private SimpleButton btnOneriTasarim;
        private LabelControl lblSoruEtiket;
        private MemoEdit meSoruTasarim;
        private SimpleButton btnSoruTasarim;

        private GroupControl grpYanit;
        private MemoEdit meCevapTasarim;

        private void InitializeComponent()
        {
            this.components = new Container();
            this.pnlHeader = new PanelControl();
            this.lblBaslik = new LabelControl();
            this.lblAltBaslik = new LabelControl();
            this.grpGiris = new GroupControl();
            this.lblReceteSec = new LabelControl();
            this.lueReceteTasarim = new LookUpEdit();
            this.btnOneriTasarim = new SimpleButton();
            this.lblSoruEtiket = new LabelControl();
            this.meSoruTasarim = new MemoEdit();
            this.btnSoruTasarim = new SimpleButton();
            this.grpYanit = new GroupControl();
            this.meCevapTasarim = new MemoEdit();

            ((ISupportInitialize)(this.pnlHeader)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((ISupportInitialize)(this.grpGiris)).BeginInit();
            this.grpGiris.SuspendLayout();
            ((ISupportInitialize)(this.lueReceteTasarim.Properties)).BeginInit();
            ((ISupportInitialize)(this.meSoruTasarim.Properties)).BeginInit();
            ((ISupportInitialize)(this.grpYanit)).BeginInit();
            this.grpYanit.SuspendLayout();
            ((ISupportInitialize)(this.meCevapTasarim.Properties)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.Appearance.BackColor = Color.White;
            this.pnlHeader.Appearance.Options.UseBackColor = true;
            this.pnlHeader.Location = new Point(20, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1140, 78);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);

            this.lblBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBaslik.Location = new Point(20, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Yapay Zekâ Optik Asistanı";

            this.lblAltBaslik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblAltBaslik.Location = new Point(22, 46);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Text = "Reçeteye göre cam indeksi, çerçeve stili önerileri ve mağaza veri analizi";

            this.grpGiris.Location = new Point(20, 110);
            this.grpGiris.Name = "grpGiris";
            this.grpGiris.Size = new Size(460, 680);
            this.grpGiris.Text = "Reçete Analizi & Asistana Sor";
            this.grpGiris.Controls.Add(this.lblReceteSec);
            this.grpGiris.Controls.Add(this.lueReceteTasarim);
            this.grpGiris.Controls.Add(this.btnOneriTasarim);
            this.grpGiris.Controls.Add(this.lblSoruEtiket);
            this.grpGiris.Controls.Add(this.meSoruTasarim);
            this.grpGiris.Controls.Add(this.btnSoruTasarim);

            this.lblReceteSec.Location = new Point(18, 42); this.lblReceteSec.Name = "lblReceteSec"; this.lblReceteSec.Text = "Kayıtlı Reçete Seçin";
            this.lueReceteTasarim.Location = new Point(18, 64); this.lueReceteTasarim.Name = "lueReceteTasarim"; this.lueReceteTasarim.Size = new Size(424, 26);

            this.btnOneriTasarim.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnOneriTasarim.Appearance.ForeColor = Color.White;
            this.btnOneriTasarim.Appearance.Options.UseBackColor = true;
            this.btnOneriTasarim.Appearance.Options.UseForeColor = true;
            this.btnOneriTasarim.Location = new Point(18, 104);
            this.btnOneriTasarim.Name = "btnOneriTasarim";
            this.btnOneriTasarim.Size = new Size(424, 40);
            this.btnOneriTasarim.Text = "Çerçeve ve Cam Önerisi Al";

            this.lblSoruEtiket.Location = new Point(18, 174); this.lblSoruEtiket.Name = "lblSoruEtiket"; this.lblSoruEtiket.Text = "Mağaza ve Optik Danışma Sorusu";
            this.meSoruTasarim.Location = new Point(18, 196); this.meSoruTasarim.Name = "meSoruTasarim"; this.meSoruTasarim.Size = new Size(424, 406);

            this.btnSoruTasarim.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnSoruTasarim.Appearance.ForeColor = Color.White;
            this.btnSoruTasarim.Appearance.Options.UseBackColor = true;
            this.btnSoruTasarim.Appearance.Options.UseForeColor = true;
            this.btnSoruTasarim.Location = new Point(18, 616);
            this.btnSoruTasarim.Name = "btnSoruTasarim";
            this.btnSoruTasarim.Size = new Size(424, 42);
            this.btnSoruTasarim.Text = "Asistana Gönder";

            this.grpYanit.Location = new Point(498, 110);
            this.grpYanit.Name = "grpYanit";
            this.grpYanit.Size = new Size(662, 680);
            this.grpYanit.Text = "Yapay Zekâ Klinik Danışman Yanıtı";
            this.meCevapTasarim.Dock = DockStyle.Fill;
            this.meCevapTasarim.Name = "meCevapTasarim";
            this.grpYanit.Controls.Add(this.meCevapTasarim);

            this.BackColor = Color.FromArgb(247, 249, 251);
            this.ClientSize = new Size(1180, 820);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpGiris);
            this.Controls.Add(this.grpYanit);
            this.Name = "AiAsistanForm";
            this.Text = "Yapay Zekâ Optik Asistanı | OPTIKA";

            ((ISupportInitialize)(this.pnlHeader)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((ISupportInitialize)(this.grpGiris)).EndInit();
            this.grpGiris.ResumeLayout(false);
            this.grpGiris.PerformLayout();
            ((ISupportInitialize)(this.lueReceteTasarim.Properties)).EndInit();
            ((ISupportInitialize)(this.meSoruTasarim.Properties)).EndInit();
            ((ISupportInitialize)(this.grpYanit)).EndInit();
            this.grpYanit.ResumeLayout(false);
            ((ISupportInitialize)(this.meCevapTasarim.Properties)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
