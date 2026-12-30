using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace OptikOtomasyonu.Forms
{
    public partial class UrunStokForm
    {
        private IContainer components = null;

        private PanelControl pnlHeader;
        private LabelControl lblBaslik;
        private LabelControl lblAltBaslik;
        private SimpleButton btnPdfAktar;
        private SimpleButton btnStokYenile;

        private PanelControl pnlAracCubugu;
        private SimpleButton btnEkleCerceve;
        private SimpleButton btnEkleCam;
        private SimpleButton btnEkleGunes;
        private SimpleButton btnStokGuncelle;
        private SimpleButton btnUrunSil;

        private GroupControl grpEnvanter;
        private TextEdit txtUrunAra;
        private GridControl gcEnvanter;
        private GridView gvEnvanter;
        private GridColumn colBarkod;
        private GridColumn colKategori;
        private GridColumn colMarka;
        private GridColumn colModel;
        private GridColumn colStok;
        private GridColumn colDurum;
        private GridColumn colBirimFiyat;
        private GridColumn colKdvDahil;

        private void InitializeComponent()
        {
            this.components = new Container();
            this.pnlHeader = new PanelControl();
            this.lblBaslik = new LabelControl();
            this.lblAltBaslik = new LabelControl();
            this.btnPdfAktar = new SimpleButton();
            this.btnStokYenile = new SimpleButton();
            this.pnlAracCubugu = new PanelControl();
            this.btnEkleCerceve = new SimpleButton();
            this.btnEkleCam = new SimpleButton();
            this.btnEkleGunes = new SimpleButton();
            this.btnStokGuncelle = new SimpleButton();
            this.btnUrunSil = new SimpleButton();
            this.grpEnvanter = new GroupControl();
            this.txtUrunAra = new TextEdit();
            this.gcEnvanter = new GridControl();
            this.gvEnvanter = new GridView();
            this.colBarkod = new GridColumn();
            this.colKategori = new GridColumn();
            this.colMarka = new GridColumn();
            this.colModel = new GridColumn();
            this.colStok = new GridColumn();
            this.colDurum = new GridColumn();
            this.colBirimFiyat = new GridColumn();
            this.colKdvDahil = new GridColumn();

            ((ISupportInitialize)(this.pnlHeader)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((ISupportInitialize)(this.pnlAracCubugu)).BeginInit();
            this.pnlAracCubugu.SuspendLayout();
            ((ISupportInitialize)(this.grpEnvanter)).BeginInit();
            this.grpEnvanter.SuspendLayout();
            ((ISupportInitialize)(this.txtUrunAra.Properties)).BeginInit();
            ((ISupportInitialize)(this.gcEnvanter)).BeginInit();
            ((ISupportInitialize)(this.gvEnvanter)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.Appearance.BackColor = Color.White;
            this.pnlHeader.Appearance.Options.UseBackColor = true;
            this.pnlHeader.Location = new Point(20, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1200, 78);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.btnPdfAktar);
            this.pnlHeader.Controls.Add(this.btnStokYenile);

            this.lblBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBaslik.Location = new Point(20, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Ürün ve Stok Yönetimi";

            this.lblAltBaslik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblAltBaslik.Location = new Point(22, 46);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Text = "Çerçeve, cam ve güneş gözlüğü envanteri ile kritik stok takibi";

            this.btnPdfAktar.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnPdfAktar.Appearance.ForeColor = Color.White;
            this.btnPdfAktar.Appearance.Options.UseBackColor = true;
            this.btnPdfAktar.Appearance.Options.UseForeColor = true;
            this.btnPdfAktar.Location = new Point(890, 20);
            this.btnPdfAktar.Name = "btnPdfAktar";
            this.btnPdfAktar.Size = new Size(190, 38);
            this.btnPdfAktar.Text = "PDF / Excel Dışa Aktar";

            this.btnStokYenile.Location = new Point(1090, 20);
            this.btnStokYenile.Name = "btnStokYenile";
            this.btnStokYenile.Size = new Size(90, 38);
            this.btnStokYenile.Text = "Yenile";

            this.pnlAracCubugu.Appearance.BackColor = Color.White;
            this.pnlAracCubugu.Appearance.Options.UseBackColor = true;
            this.pnlAracCubugu.Location = new Point(20, 110);
            this.pnlAracCubugu.Name = "pnlAracCubugu";
            this.pnlAracCubugu.Size = new Size(1200, 58);
            this.pnlAracCubugu.Controls.Add(this.btnEkleCerceve);
            this.pnlAracCubugu.Controls.Add(this.btnEkleCam);
            this.pnlAracCubugu.Controls.Add(this.btnEkleGunes);
            this.pnlAracCubugu.Controls.Add(this.btnStokGuncelle);
            this.pnlAracCubugu.Controls.Add(this.btnUrunSil);

            this.btnEkleCerceve.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnEkleCerceve.Appearance.ForeColor = Color.White;
            this.btnEkleCerceve.Appearance.Options.UseBackColor = true;
            this.btnEkleCerceve.Appearance.Options.UseForeColor = true;
            this.btnEkleCerceve.Location = new Point(16, 12);
            this.btnEkleCerceve.Name = "btnEkleCerceve";
            this.btnEkleCerceve.Size = new Size(116, 34);
            this.btnEkleCerceve.Text = "+ Çerçeve";

            this.btnEkleCam.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnEkleCam.Appearance.ForeColor = Color.White;
            this.btnEkleCam.Appearance.Options.UseBackColor = true;
            this.btnEkleCam.Appearance.Options.UseForeColor = true;
            this.btnEkleCam.Location = new Point(142, 12);
            this.btnEkleCam.Name = "btnEkleCam";
            this.btnEkleCam.Size = new Size(100, 34);
            this.btnEkleCam.Text = "+ Cam";

            this.btnEkleGunes.Appearance.BackColor = Color.FromArgb(13, 148, 136);
            this.btnEkleGunes.Appearance.ForeColor = Color.White;
            this.btnEkleGunes.Appearance.Options.UseBackColor = true;
            this.btnEkleGunes.Appearance.Options.UseForeColor = true;
            this.btnEkleGunes.Location = new Point(252, 12);
            this.btnEkleGunes.Name = "btnEkleGunes";
            this.btnEkleGunes.Size = new Size(150, 34);
            this.btnEkleGunes.Text = "+ Güneş Gözlüğü";

            this.btnStokGuncelle.Location = new Point(416, 12);
            this.btnStokGuncelle.Name = "btnStokGuncelle";
            this.btnStokGuncelle.Size = new Size(126, 34);
            this.btnStokGuncelle.Text = "Stok Güncelle";

            this.btnUrunSil.Appearance.BackColor = Color.FromArgb(254, 226, 226);
            this.btnUrunSil.Appearance.ForeColor = Color.FromArgb(185, 28, 28);
            this.btnUrunSil.Appearance.Options.UseBackColor = true;
            this.btnUrunSil.Appearance.Options.UseForeColor = true;
            this.btnUrunSil.Location = new Point(552, 12);
            this.btnUrunSil.Name = "btnUrunSil";
            this.btnUrunSil.Size = new Size(116, 34);
            this.btnUrunSil.Text = "Seçileni Sil";

            this.grpEnvanter.Location = new Point(20, 184);
            this.grpEnvanter.Name = "grpEnvanter";
            this.grpEnvanter.Size = new Size(1200, 576);
            this.grpEnvanter.Text = "Stok Envanteri";
            this.grpEnvanter.Controls.Add(this.txtUrunAra);
            this.grpEnvanter.Controls.Add(this.gcEnvanter);

            this.txtUrunAra.Location = new Point(16, 36);
            this.txtUrunAra.Name = "txtUrunAra";
            this.txtUrunAra.Properties.NullValuePrompt = "Barkod, marka, model veya teknik detay ile ara...";
            this.txtUrunAra.Size = new Size(1168, 26);

            this.gcEnvanter.Location = new Point(16, 74);
            this.gcEnvanter.MainView = this.gvEnvanter;
            this.gcEnvanter.Name = "gcEnvanter";
            this.gcEnvanter.Size = new Size(1168, 486);
            this.gcEnvanter.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvEnvanter });

            this.gvEnvanter.Columns.AddRange(new GridColumn[] { this.colBarkod, this.colKategori, this.colMarka, this.colModel, this.colStok, this.colDurum, this.colBirimFiyat, this.colKdvDahil });
            this.gvEnvanter.GridControl = this.gcEnvanter;
            this.gvEnvanter.Name = "gvEnvanter";
            this.gvEnvanter.OptionsView.ShowGroupPanel = false;

            this.colBarkod.Caption = "Barkod"; this.colBarkod.FieldName = "Barkod"; this.colBarkod.Name = "colBarkod"; this.colBarkod.Visible = true; this.colBarkod.VisibleIndex = 0;
            this.colKategori.Caption = "Kategori"; this.colKategori.FieldName = "Kategori"; this.colKategori.Name = "colKategori"; this.colKategori.Visible = true; this.colKategori.VisibleIndex = 1;
            this.colMarka.Caption = "Marka"; this.colMarka.FieldName = "Marka"; this.colMarka.Name = "colMarka"; this.colMarka.Visible = true; this.colMarka.VisibleIndex = 2;
            this.colModel.Caption = "Model"; this.colModel.FieldName = "Model"; this.colModel.Name = "colModel"; this.colModel.Visible = true; this.colModel.VisibleIndex = 3;
            this.colStok.Caption = "Stok"; this.colStok.FieldName = "Stok"; this.colStok.Name = "colStok"; this.colStok.Visible = true; this.colStok.VisibleIndex = 4;
            this.colDurum.Caption = "Durum"; this.colDurum.FieldName = "Durum"; this.colDurum.Name = "colDurum"; this.colDurum.Visible = true; this.colDurum.VisibleIndex = 5;
            this.colBirimFiyat.Caption = "Birim Fiyat"; this.colBirimFiyat.FieldName = "BirimFiyat"; this.colBirimFiyat.Name = "colBirimFiyat"; this.colBirimFiyat.Visible = true; this.colBirimFiyat.VisibleIndex = 6;
            this.colKdvDahil.Caption = "KDV Dahil"; this.colKdvDahil.FieldName = "KdvDahilFiyat"; this.colKdvDahil.Name = "colKdvDahil"; this.colKdvDahil.Visible = true; this.colKdvDahil.VisibleIndex = 7;

            this.BackColor = Color.FromArgb(247, 249, 251);
            this.ClientSize = new Size(1240, 780);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlAracCubugu);
            this.Controls.Add(this.grpEnvanter);
            this.Name = "UrunStokForm";
            this.Text = "Ürün ve Stok | OPTIKA";

            ((ISupportInitialize)(this.pnlHeader)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((ISupportInitialize)(this.pnlAracCubugu)).EndInit();
            this.pnlAracCubugu.ResumeLayout(false);
            ((ISupportInitialize)(this.grpEnvanter)).EndInit();
            this.grpEnvanter.ResumeLayout(false);
            ((ISupportInitialize)(this.txtUrunAra.Properties)).EndInit();
            ((ISupportInitialize)(this.gcEnvanter)).EndInit();
            ((ISupportInitialize)(this.gvEnvanter)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
