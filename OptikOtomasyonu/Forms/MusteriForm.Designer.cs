using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace OptikOtomasyonu.Forms
{
    public partial class MusteriForm
    {
        private IContainer components = null;

        private PanelControl pnlHeader;
        private LabelControl lblBaslik;
        private LabelControl lblAltBaslik;
        private SimpleButton btnYeniMusteri;
        private SimpleButton btnKaydet;
        private SimpleButton btnSil;

        private GroupControl grpMusteriBilgi;
        private LabelControl lblTc;
        private TextEdit txtTcKimlik;
        private LabelControl lblAdSoyad;
        private TextEdit txtAdSoyad;
        private LabelControl lblTelefon;
        private TextEdit txtTelefon;
        private LabelControl lblEposta;
        private TextEdit txtEposta;
        private LabelControl lblYuzSekli;
        private ComboBoxEdit cmbYuzSekli;

        private GroupControl grpMusteriListe;
        private TextEdit txtMusteriAra;
        private GridControl gcMusteriler;
        private GridView gvMusteriler;
        private GridColumn colTc;
        private GridColumn colAdSoyad;
        private GridColumn colTelefon;
        private GridColumn colYuzSekli;

        private void InitializeComponent()
        {
            this.components = new Container();
            this.pnlHeader = new PanelControl();
            this.lblBaslik = new LabelControl();
            this.lblAltBaslik = new LabelControl();
            this.btnYeniMusteri = new SimpleButton();
            this.btnKaydet = new SimpleButton();
            this.btnSil = new SimpleButton();
            this.grpMusteriBilgi = new GroupControl();
            this.lblTc = new LabelControl();
            this.txtTcKimlik = new TextEdit();
            this.lblAdSoyad = new LabelControl();
            this.txtAdSoyad = new TextEdit();
            this.lblTelefon = new LabelControl();
            this.txtTelefon = new TextEdit();
            this.lblEposta = new LabelControl();
            this.txtEposta = new TextEdit();
            this.lblYuzSekli = new LabelControl();
            this.cmbYuzSekli = new ComboBoxEdit();
            this.grpMusteriListe = new GroupControl();
            this.txtMusteriAra = new TextEdit();
            this.gcMusteriler = new GridControl();
            this.gvMusteriler = new GridView();
            this.colTc = new GridColumn();
            this.colAdSoyad = new GridColumn();
            this.colTelefon = new GridColumn();
            this.colYuzSekli = new GridColumn();

            ((ISupportInitialize)(this.pnlHeader)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((ISupportInitialize)(this.grpMusteriBilgi)).BeginInit();
            this.grpMusteriBilgi.SuspendLayout();
            ((ISupportInitialize)(this.txtTcKimlik.Properties)).BeginInit();
            ((ISupportInitialize)(this.txtAdSoyad.Properties)).BeginInit();
            ((ISupportInitialize)(this.txtTelefon.Properties)).BeginInit();
            ((ISupportInitialize)(this.txtEposta.Properties)).BeginInit();
            ((ISupportInitialize)(this.cmbYuzSekli.Properties)).BeginInit();
            ((ISupportInitialize)(this.grpMusteriListe)).BeginInit();
            this.grpMusteriListe.SuspendLayout();
            ((ISupportInitialize)(this.txtMusteriAra.Properties)).BeginInit();
            ((ISupportInitialize)(this.gcMusteriler)).BeginInit();
            ((ISupportInitialize)(this.gvMusteriler)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.Appearance.BackColor = Color.White;
            this.pnlHeader.Appearance.Options.UseBackColor = true;
            this.pnlHeader.Location = new Point(20, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1220, 78);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.btnYeniMusteri);
            this.pnlHeader.Controls.Add(this.btnKaydet);
            this.pnlHeader.Controls.Add(this.btnSil);

            this.lblBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBaslik.Location = new Point(20, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Müşteri Yönetimi";

            this.lblAltBaslik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblAltBaslik.Location = new Point(22, 46);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Text = "Müşteri profilleri, yüz şekli analizi ve iletişim kayıtları";

            this.btnYeniMusteri.Location = new Point(820, 20);
            this.btnYeniMusteri.Name = "btnYeniMusteri";
            this.btnYeniMusteri.Size = new Size(120, 38);
            this.btnYeniMusteri.Text = "Yeni Kayıt";

            this.btnKaydet.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnKaydet.Appearance.ForeColor = Color.White;
            this.btnKaydet.Appearance.Options.UseBackColor = true;
            this.btnKaydet.Appearance.Options.UseForeColor = true;
            this.btnKaydet.Location = new Point(950, 20);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new Size(120, 38);
            this.btnKaydet.Text = "Kaydet";

            this.btnSil.Appearance.BackColor = Color.FromArgb(254, 226, 226);
            this.btnSil.Appearance.ForeColor = Color.FromArgb(185, 28, 28);
            this.btnSil.Appearance.Options.UseBackColor = true;
            this.btnSil.Appearance.Options.UseForeColor = true;
            this.btnSil.Location = new Point(1080, 20);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new Size(120, 38);
            this.btnSil.Text = "Sil";

            // grpMusteriBilgi
            this.grpMusteriBilgi.Location = new Point(20, 110);
            this.grpMusteriBilgi.Name = "grpMusteriBilgi";
            this.grpMusteriBilgi.Size = new Size(390, 650);
            this.grpMusteriBilgi.Text = "Müşteri Bilgileri";
            this.grpMusteriBilgi.Controls.Add(this.lblTc);
            this.grpMusteriBilgi.Controls.Add(this.txtTcKimlik);
            this.grpMusteriBilgi.Controls.Add(this.lblAdSoyad);
            this.grpMusteriBilgi.Controls.Add(this.txtAdSoyad);
            this.grpMusteriBilgi.Controls.Add(this.lblTelefon);
            this.grpMusteriBilgi.Controls.Add(this.txtTelefon);
            this.grpMusteriBilgi.Controls.Add(this.lblEposta);
            this.grpMusteriBilgi.Controls.Add(this.txtEposta);
            this.grpMusteriBilgi.Controls.Add(this.lblYuzSekli);
            this.grpMusteriBilgi.Controls.Add(this.cmbYuzSekli);

            this.lblTc.Location = new Point(18, 42); this.lblTc.Name = "lblTc"; this.lblTc.Text = "T.C. Kimlik No";
            this.txtTcKimlik.Location = new Point(18, 62); this.txtTcKimlik.Name = "txtTcKimlik"; this.txtTcKimlik.Size = new Size(350, 26);

            this.lblAdSoyad.Location = new Point(18, 106); this.lblAdSoyad.Name = "lblAdSoyad"; this.lblAdSoyad.Text = "Ad Soyad";
            this.txtAdSoyad.Location = new Point(18, 126); this.txtAdSoyad.Name = "txtAdSoyad"; this.txtAdSoyad.Size = new Size(350, 26);

            this.lblTelefon.Location = new Point(18, 170); this.lblTelefon.Name = "lblTelefon"; this.lblTelefon.Text = "Telefon";
            this.txtTelefon.Location = new Point(18, 190); this.txtTelefon.Name = "txtTelefon"; this.txtTelefon.Size = new Size(350, 26);

            this.lblEposta.Location = new Point(18, 234); this.lblEposta.Name = "lblEposta"; this.lblEposta.Text = "E-Posta";
            this.txtEposta.Location = new Point(18, 254); this.txtEposta.Name = "txtEposta"; this.txtEposta.Size = new Size(350, 26);

            this.lblYuzSekli.Location = new Point(18, 298); this.lblYuzSekli.Name = "lblYuzSekli"; this.lblYuzSekli.Text = "Yüz Şekli";
            this.cmbYuzSekli.Location = new Point(18, 318); this.cmbYuzSekli.Name = "cmbYuzSekli"; this.cmbYuzSekli.Size = new Size(350, 26);
            this.cmbYuzSekli.Properties.Items.AddRange(new object[] { "Oval", "Yuvarlak", "Kare", "Kalp", "Uzun" });

            // grpMusteriListe
            this.grpMusteriListe.Location = new Point(426, 110);
            this.grpMusteriListe.Name = "grpMusteriListe";
            this.grpMusteriListe.Size = new Size(814, 650);
            this.grpMusteriListe.Text = "Kayıtlı Müşteriler";
            this.grpMusteriListe.Controls.Add(this.txtMusteriAra);
            this.grpMusteriListe.Controls.Add(this.gcMusteriler);

            this.txtMusteriAra.Location = new Point(16, 36);
            this.txtMusteriAra.Name = "txtMusteriAra";
            this.txtMusteriAra.Properties.NullValuePrompt = "Ad, TC veya telefon ile ara...";
            this.txtMusteriAra.Size = new Size(782, 26);

            this.gcMusteriler.Location = new Point(16, 74);
            this.gcMusteriler.MainView = this.gvMusteriler;
            this.gcMusteriler.Name = "gcMusteriler";
            this.gcMusteriler.Size = new Size(782, 560);
            this.gcMusteriler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvMusteriler });

            this.gvMusteriler.Columns.AddRange(new GridColumn[] { this.colTc, this.colAdSoyad, this.colTelefon, this.colYuzSekli });
            this.gvMusteriler.GridControl = this.gcMusteriler;
            this.gvMusteriler.Name = "gvMusteriler";
            this.gvMusteriler.OptionsView.ShowGroupPanel = false;

            this.colTc.Caption = "TC Kimlik No"; this.colTc.FieldName = "TcKimlikNo"; this.colTc.Name = "colTc"; this.colTc.Visible = true; this.colTc.VisibleIndex = 0;
            this.colAdSoyad.Caption = "Ad Soyad"; this.colAdSoyad.FieldName = "AdSoyad"; this.colAdSoyad.Name = "colAdSoyad"; this.colAdSoyad.Visible = true; this.colAdSoyad.VisibleIndex = 1;
            this.colTelefon.Caption = "Telefon"; this.colTelefon.FieldName = "Telefon"; this.colTelefon.Name = "colTelefon"; this.colTelefon.Visible = true; this.colTelefon.VisibleIndex = 2;
            this.colYuzSekli.Caption = "Yüz Şekli"; this.colYuzSekli.FieldName = "YuzSekli"; this.colYuzSekli.Name = "colYuzSekli"; this.colYuzSekli.Visible = true; this.colYuzSekli.VisibleIndex = 3;

            this.BackColor = Color.FromArgb(247, 249, 251);
            this.ClientSize = new Size(1260, 780);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpMusteriBilgi);
            this.Controls.Add(this.grpMusteriListe);
            this.Name = "MusteriForm";
            this.Text = "Müşteriler | OPTIKA";

            ((ISupportInitialize)(this.pnlHeader)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((ISupportInitialize)(this.grpMusteriBilgi)).EndInit();
            this.grpMusteriBilgi.ResumeLayout(false);
            this.grpMusteriBilgi.PerformLayout();
            ((ISupportInitialize)(this.txtTcKimlik.Properties)).EndInit();
            ((ISupportInitialize)(this.txtAdSoyad.Properties)).EndInit();
            ((ISupportInitialize)(this.txtTelefon.Properties)).EndInit();
            ((ISupportInitialize)(this.txtEposta.Properties)).EndInit();
            ((ISupportInitialize)(this.cmbYuzSekli.Properties)).EndInit();
            ((ISupportInitialize)(this.grpMusteriListe)).EndInit();
            this.grpMusteriListe.ResumeLayout(false);
            ((ISupportInitialize)(this.txtMusteriAra.Properties)).EndInit();
            ((ISupportInitialize)(this.gcMusteriler)).EndInit();
            ((ISupportInitialize)(this.gvMusteriler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
