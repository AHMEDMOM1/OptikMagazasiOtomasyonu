using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// AyarlarForm Designer - Google Stitch Luxury-Clinical Design System entegrasyonu.
    /// </summary>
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
        private LabelControl lblSistemBilgi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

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
            this.lblSistemBilgi = new LabelControl();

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

            // Header Panel
            this.pnlHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.btnDbYenile);
            this.pnlHeader.Location = new Point(24, 20);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1032, 80);
            this.pnlHeader.TabIndex = 0;
            StitchTemaYonetici.KartPanelStille(this.pnlHeader);

            this.lblBaslik.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBaslik.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
            this.lblBaslik.Location = new Point(20, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Sistem Ayarları";

            this.lblAltBaslik.Appearance.Font = new Font("Segoe UI", 9.5F);
            this.lblAltBaslik.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
            this.lblAltBaslik.Location = new Point(22, 48);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Text = "Mağaza yapılandırması, veritabanı yönetimi ve AI servis durumu.";

            this.btnDbYenile.Location = new Point(830, 20);
            this.btnDbYenile.Name = "btnDbYenile";
            this.btnDbYenile.Size = new Size(180, 40);
            this.btnDbYenile.Text = "Veritabanını Sıfırla";
            StitchTemaYonetici.IkincilButonStille(this.btnDbYenile);
            this.btnDbYenile.Click += (s, e) => { /* Form kodunda implemente edilecek */ };

            // Mağaza Grubu
            this.grpMagaza.Location = new Point(24, 120);
            this.grpMagaza.Name = "grpMagaza";
            this.grpMagaza.Size = new Size(330, 180);
            this.grpMagaza.Text = "MAĞAZA KİMLİĞİ";
            this.lblMagazaAd.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblMagazaAd.Appearance.ForeColor = StitchTemaYonetici.OptikTurkuaz;
            this.lblMagazaAd.Location = new Point(20, 50);
            this.lblMagazaAd.Text = "OPTIKA • Premium Şube";
            this.lblMagazaDetay.Appearance.Font = new Font("Segoe UI", 9.5F);
            this.lblMagazaDetay.Location = new Point(20, 85);
            this.lblMagazaDetay.Size = new Size(280, 40);
            this.lblMagazaDetay.AutoSizeMode = LabelAutoSizeMode.None;
            this.lblMagazaDetay.Text = "Fırat Üniversitesi Teknoloji Fakültesi\nYazılım Mühendisliği Uygulaması";
            this.grpMagaza.Controls.AddRange(new Control[] { this.lblMagazaAd, this.lblMagazaDetay });

            // Optisyen Grubu
            this.grpOptisyen.Location = new Point(375, 120);
            this.grpOptisyen.Name = "grpOptisyen";
            this.grpOptisyen.Size = new Size(330, 180);
            this.grpOptisyen.Text = "YÖNETİCİ PROFİLİ";
            this.lblOptisyenAd.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblOptisyenAd.Location = new Point(20, 50);
            this.lblOptisyenAd.Text = "Ahmed AL HAMED";
            this.lblOptisyenDetay.Appearance.Font = new Font("Segoe UI", 9.5F);
            this.lblOptisyenDetay.Location = new Point(20, 85);
            this.lblOptisyenDetay.Text = "Öğrenci No: 225541606\nSistem Baş Yöneticisi";
            this.grpOptisyen.Controls.AddRange(new Control[] { this.lblOptisyenAd, this.lblOptisyenDetay });

            // AI Motor Grubu
            this.grpAiMotor.Location = new Point(726, 120);
            this.grpAiMotor.Name = "grpAiMotor";
            this.grpAiMotor.Size = new Size(330, 180);
            this.grpAiMotor.Text = "YAPAY ZEKA MOTORU";
            this.lblAiDurum.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAiDurum.Appearance.ForeColor = StitchTemaYonetici.YesilTamamYazi;
            this.lblAiDurum.Location = new Point(20, 50);
            this.lblAiDurum.Text = "● NVIDIA Nemotron 3 Ultra (Aktif)";
            this.lblAiModel.Appearance.Font = new Font("Segoe UI", 9.5F);
            this.lblAiModel.Location = new Point(20, 85);
            this.lblAiModel.Size = new Size(280, 40);
            this.lblAiModel.AutoSizeMode = LabelAutoSizeMode.None;
            this.lblAiModel.Text = "Google Gemini 3 Flash yedekleme\nmodu hazır durumda.";
            this.grpAiMotor.Controls.AddRange(new Control[] { this.lblAiDurum, this.lblAiModel });

            // Veritabanı Grubu
            this.grpVeritabani.Location = new Point(24, 320);
            this.grpVeritabani.Name = "grpVeritabani";
            this.grpVeritabani.Size = new Size(1032, 360);
            this.grpVeritabani.Text = "VERİTABANI VE SİSTEM GÜVENLİĞİ";
            this.lblDbOzet.Appearance.Font = new Font("Consolas", 10F);
            this.lblDbOzet.Location = new Point(25, 60);
            this.lblDbOzet.Text = "Veritabanı: SQLite (optik_magaza.db)\nSağlayıcı: Microsoft.EntityFrameworkCore.Sqlite 8.0.11\nDurum: Bağlantı Başarılı";
            this.lblSistemBilgi.Appearance.Font = new Font("Segoe UI", 9.5F);
            this.lblSistemBilgi.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
            this.lblSistemBilgi.Location = new Point(25, 130);
            this.lblSistemBilgi.Size = new Size(980, 100);
            this.lblSistemBilgi.AutoSizeMode = LabelAutoSizeMode.None;
            this.lblSistemBilgi.Text = "Bu yazılım YMH219 Nesne Tabanlı Programlama dersi final projesi kapsamında geliştirilmiştir.\n" +
                                     "Tüm hakları saklıdır © 2026-2027. \n\n" +
                                     "Kritik Uyarı: Veritabanı sıfırlama işlemi tüm satış ve müşteri kayıtlarını kalıcı olarak siler.";
            this.grpVeritabani.Controls.AddRange(new Control[] { this.lblDbOzet, this.lblSistemBilgi });

            // Form Genel Ayarları
            this.Appearance.BackColor = StitchTemaYonetici.TuvalArkaPlan;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1080, 720);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpMagaza);
            this.Controls.Add(this.grpOptisyen);
            this.Controls.Add(this.grpAiMotor);
            this.Controls.Add(this.grpVeritabani);
            this.FormBorderStyle = FormBorderStyle.None;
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
