using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace OptikOtomasyonu.Forms
{
    public partial class AyarlarForm
    {
        private IContainer components = null;

        private PanelControl pnlHeader;
        private LabelControl lblBaslik;
        private LabelControl lblAltBaslik;
        private SimpleButton btnDbYenile;

        private GroupControl grpMagaza;
        private LabelControl lblMagazaAd;
        private LabelControl lblMagazaDetay;

        private GroupControl grpOptisyen;
        private LabelControl lblOptisyenAd;
        private LabelControl lblOptisyenDetay;

        private GroupControl grpAiMotor;
        private LabelControl lblAiDurum;
        private LabelControl lblAiModel;

        private GroupControl grpVeritabani;
        private LabelControl lblDbOzet;

        private void InitializeComponent()
        {
            this.components = new Container();
            this.pnlHeader = new PanelControl();
            this.lblBaslik = new LabelControl();
            this.lblAltBaslik = new LabelControl();
            this.btnDbYenile = new SimpleButton();
            this.grpMagaza = new GroupControl();
            this.lblMagazaAd = new LabelControl();
            this.lblMagazaDetay = new LabelControl();
            this.grpOptisyen = new GroupControl();
            this.lblOptisyenAd = new LabelControl();
            this.lblOptisyenDetay = new LabelControl();
            this.grpAiMotor = new GroupControl();
            this.lblAiDurum = new LabelControl();
            this.lblAiModel = new LabelControl();
            this.grpVeritabani = new GroupControl();
            this.lblDbOzet = new LabelControl();

            ((ISupportInitialize)(this.pnlHeader)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((ISupportInitialize)(this.grpMagaza)).BeginInit();
            this.grpMagaza.SuspendLayout();
            ((ISupportInitialize)(this.grpOptisyen)).BeginInit();
            this.grpOptisyen.SuspendLayout();
            ((ISupportInitialize)(this.grpAiMotor)).BeginInit();
            this.grpAiMotor.SuspendLayout();
            ((ISupportInitialize)(this.grpVeritabani)).BeginInit();
            this.grpVeritabani.SuspendLayout();
            this.SuspendLayout();

            this.pnlHeader.Appearance.BackColor = Color.White;
            this.pnlHeader.Appearance.Options.UseBackColor = true;
            this.pnlHeader.Location = new Point(20, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1040, 78);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.btnDbYenile);

            this.lblBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBaslik.Location = new Point(20, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Ayarlar";

            this.lblAltBaslik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblAltBaslik.Location = new Point(22, 46);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Text = "Mağaza, yönetici, veritabanı ve yapay zekâ yapılandırması";

            this.btnDbYenile.Location = new Point(844, 20);
            this.btnDbYenile.Name = "btnDbYenile";
            this.btnDbYenile.Size = new Size(176, 38);
            this.btnDbYenile.Text = "Veritabanını Yenile";

            this.grpMagaza.Location = new Point(20, 114);
            this.grpMagaza.Name = "grpMagaza";
            this.grpMagaza.Size = new Size(336, 190);
            this.grpMagaza.Text = "Mağaza Bilgileri";
            this.lblMagazaAd.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblMagazaAd.Location = new Point(18, 52); this.lblMagazaAd.Name = "lblMagazaAd"; this.lblMagazaAd.Text = "OPTIKA • Yerel Mağaza";
            this.lblMagazaDetay.Location = new Point(18, 86); this.lblMagazaDetay.Name = "lblMagazaDetay"; this.lblMagazaDetay.Text = "Premium optik danışmanlığı ve klinik ölçüm";
            this.grpMagaza.Controls.Add(this.lblMagazaAd);
            this.grpMagaza.Controls.Add(this.lblMagazaDetay);

            this.grpOptisyen.Location = new Point(372, 114);
            this.grpOptisyen.Name = "grpOptisyen";
            this.grpOptisyen.Size = new Size(336, 190);
            this.grpOptisyen.Text = "Optisyen Profili";
            this.lblOptisyenAd.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblOptisyenAd.Location = new Point(18, 52); this.lblOptisyenAd.Name = "lblOptisyenAd"; this.lblOptisyenAd.Text = "Ahmed AL HAMED • Yönetici";
            this.lblOptisyenDetay.Location = new Point(18, 86); this.lblOptisyenDetay.Name = "lblOptisyenDetay"; this.lblOptisyenDetay.Text = "Uzmanlık: Reçeteli gözlük ve kontakt lens";
            this.grpOptisyen.Controls.Add(this.lblOptisyenAd);
            this.grpOptisyen.Controls.Add(this.lblOptisyenDetay);

            this.grpAiMotor.Location = new Point(724, 114);
            this.grpAiMotor.Name = "grpAiMotor";
            this.grpAiMotor.Size = new Size(336, 190);
            this.grpAiMotor.Text = "Yapay Zekâ Motoru";
            this.lblAiDurum.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAiDurum.Appearance.ForeColor = Color.FromArgb(4, 120, 87);
            this.lblAiDurum.Location = new Point(18, 52); this.lblAiDurum.Name = "lblAiDurum"; this.lblAiDurum.Text = "● Aktif / Çevrimdışı Yedek Hazır";
            this.lblAiModel.Location = new Point(18, 86); this.lblAiModel.Name = "lblAiModel"; this.lblAiModel.Text = "Optik reçete ve çerçeve danışmanlık servisi";
            this.grpAiMotor.Controls.Add(this.lblAiDurum);
            this.grpAiMotor.Controls.Add(this.lblAiModel);

            this.grpVeritabani.Location = new Point(20, 322);
            this.grpVeritabani.Name = "grpVeritabani";
            this.grpVeritabani.Size = new Size(1040, 376);
            this.grpVeritabani.Text = "Veritabanı Durumu (SQLite)";
            this.lblDbOzet.Appearance.Font = new Font("Segoe UI", 10.5F);
            this.lblDbOzet.Location = new Point(20, 56);
            this.lblDbOzet.Name = "lblDbOzet";
            this.lblDbOzet.Text = "Müşteriler  •  Reçeteler  •  Ürünler  •  Satışlar  •  Satış Kalemleri";
            this.grpVeritabani.Controls.Add(this.lblDbOzet);

            this.BackColor = Color.FromArgb(247, 249, 251);
            this.ClientSize = new Size(1080, 720);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpMagaza);
            this.Controls.Add(this.grpOptisyen);
            this.Controls.Add(this.grpAiMotor);
            this.Controls.Add(this.grpVeritabani);
            this.Name = "AyarlarForm";
            this.Text = "Ayarlar | OPTIKA";

            ((ISupportInitialize)(this.pnlHeader)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((ISupportInitialize)(this.grpMagaza)).EndInit();
            this.grpMagaza.ResumeLayout(false);
            this.grpMagaza.PerformLayout();
            ((ISupportInitialize)(this.grpOptisyen)).EndInit();
            this.grpOptisyen.ResumeLayout(false);
            this.grpOptisyen.PerformLayout();
            ((ISupportInitialize)(this.grpAiMotor)).EndInit();
            this.grpAiMotor.ResumeLayout(false);
            this.grpAiMotor.PerformLayout();
            ((ISupportInitialize)(this.grpVeritabani)).EndInit();
            this.grpVeritabani.ResumeLayout(false);
            this.grpVeritabani.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
