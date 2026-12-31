using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// AI Optik Asistanı Formu - Google Stitch Luxury-Clinical Tasarım Sistemi Uygulaması
    /// </summary>
    public partial class AiAsistanForm
    {
        private IContainer components = null;

        private PanelControl pnlHeader;
        private GroupControl grpGiris;
        private LabelControl lblReceteSec;
        private LookUpEdit lueReceteTasarim;
        private SimpleButton btnOneriTasarim;
        private LabelControl lblSoruEtiket;
        private MemoEdit meSoruTasarim;
        private SimpleButton btnSoruTasarim;

        private GroupControl grpYanit;
        private MemoEdit meCevapTasarim;

        /// <summary>
        /// UI Bileşenlerini temizle
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Tasarımcı desteği için gerekli metod - Stitch UI standartlarına göre optimize edildi.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new Container();
            
            // Başlık Paneli (Stitch Header)
            this.pnlHeader = StitchTemaYonetici.UstBaslikOlustur(
                "Yapay Zekâ Optik Asistanı", 
                "Reçeteye göre cam indeksi, çerçeve stili önerileri ve mağaza veri analizi"
            );

            this.grpGiris = new GroupControl();
            this.lblReceteSec = new LabelControl();
            this.lueReceteTasarim = new LookUpEdit();
            this.btnOneriTasarim = new SimpleButton();
            this.lblSoruEtiket = new LabelControl();
            this.meSoruTasarim = new MemoEdit();
            this.btnSoruTasarim = new SimpleButton();
            this.grpYanit = new GroupControl();
            this.meCevapTasarim = new MemoEdit();

            ((ISupportInitialize)(this.grpGiris)).BeginInit();
            this.grpGiris.SuspendLayout();
            ((ISupportInitialize)(this.lueReceteTasarim.Properties)).BeginInit();
            ((ISupportInitialize)(this.meSoruTasarim.Properties)).BeginInit();
            ((ISupportInitialize)(this.grpYanit)).BeginInit();
            this.grpYanit.SuspendLayout();
            ((ISupportInitialize)(this.meCevapTasarim.Properties)).BeginInit();
            this.SuspendLayout();

            // Giriş Grubu (Sol Panel)
            this.grpGiris.AppearanceCaption.Font = new Font("Segoe UI", 11pt, FontStyle.Bold);
            this.grpGiris.AppearanceCaption.ForeColor = StitchTemaYonetici.MetinKoyu;
            this.grpGiris.Location = new Point(20, 110);
            this.grpGiris.Name = "grpGiris";
            this.grpGiris.Size = new Size(460, 680);
            this.grpGiris.Text = "Reçete Analizi & Asistana Sor";
            this.grpGiris.Controls.AddRange(new Control[] { 
                this.lblReceteSec, this.lueReceteTasarim, this.btnOneriTasarim, 
                this.lblSoruEtiket, this.meSoruTasarim, this.btnSoruTasarim 
            });

            this.lblReceteSec.Appearance.Font = new Font("Segoe UI", 9.5pt, FontStyle.SemiBold);
            this.lblReceteSec.Location = new Point(18, 45);
            this.lblReceteSec.Text = "Kayıtlı Reçete Seçin";

            this.lueReceteTasarim.Location = new Point(18, 70);
            this.lueReceteTasarim.Size = new Size(424, 28);
            this.lueReceteTasarim.Properties.Appearance.Font = new Font("Segoe UI", 9.5pt);
            this.lueReceteTasarim.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            this.lueReceteTasarim.Properties.NullText = "Analiz edilecek reçeteyi seçiniz...";

            this.btnOneriTasarim.Location = new Point(18, 110);
            this.btnOneriTasarim.Size = new Size(424, 45);
            this.btnOneriTasarim.Text = "Klinik Öneri Oluştur (AI)";
            StitchTemaYonetici.BirincilButonStille(this.btnOneriTasarim);

            this.lblSoruEtiket.Appearance.Font = new Font("Segoe UI", 9.5pt, FontStyle.SemiBold);
            this.lblSoruEtiket.Location = new Point(18, 185);
            this.lblSoruEtiket.Text = "Serbest Metin / Mağaza Sorusu";

            this.meSoruTasarim.Location = new Point(18, 210);
            this.meSoruTasarim.Size = new Size(424, 380);
            this.meSoruTasarim.Properties.Appearance.Font = new Font("Segoe UI", 9.5pt);
            this.meSoruTasarim.Properties.NullValuePrompt = "Örn: En çok satılan çerçeve markamız hangisi? veya Bu reçete için hangi cam kaplaması uygundur?";

            this.btnSoruTasarim.Location = new Point(18, 610);
            this.btnSoruTasarim.Size = new Size(424, 45);
            this.btnSoruTasarim.Text = "Asistana Gönder";
            StitchTemaYonetici.IkincilButonStille(this.btnSoruTasarim);

            // Yanıt Grubu (Sağ Panel)
            this.grpYanit.AppearanceCaption.Font = new Font("Segoe UI", 11pt, FontStyle.Bold);
            this.grpYanit.AppearanceCaption.ForeColor = StitchTemaYonetici.MetinKoyu;
            this.grpYanit.Location = new Point(498, 110);
            this.grpYanit.Name = "grpYanit";
            this.grpYanit.Size = new Size(662, 680);
            this.grpYanit.Text = "Yapay Zekâ Klinik Danışman Yanıtı";
            
            this.meCevapTasarim.Dock = DockStyle.Fill;
            this.meCevapTasarim.Properties.ReadOnly = true;
            this.meCevapTasarim.Properties.Appearance.Font = new Font("Segoe UI", 10.5pt);
            this.meCevapTasarim.Properties.Appearance.BackColor = Color.White;
            this.meCevapTasarim.Properties.BorderStyle = BorderStyles.NoBorder;
            this.grpYanit.Controls.Add(this.meCevapTasarim);

            // Form Genel Ayarları
            this.Appearance.BackColor = StitchTemaYonetici.TuvalArkaPlan;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1180, 820);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpGiris);
            this.Controls.Add(this.grpYanit);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "AiAsistanForm";
            this.Text = "Yapay Zekâ Optik Asistanı | OPTIKA";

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
