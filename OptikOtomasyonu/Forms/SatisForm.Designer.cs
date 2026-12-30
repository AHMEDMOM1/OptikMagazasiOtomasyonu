using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace OptikOtomasyonu.Forms;

public partial class SatisForm
{
    private IContainer components = null;

    private PanelControl pnlHeader;
    private LabelControl lblBaslik;
    private LabelControl lblAltBaslik;

    private GroupControl grpSatisSecim;
    private LabelControl lblMusteri;
    private LookUpEdit lueSatisMusteri;
    private LabelControl lblRecete;
    private LookUpEdit lueSatisRecete;
    private LabelControl lblUrun;
    private LookUpEdit lueSatisUrun;
    private LabelControl lblAdet;
    private SpinEdit spnAdet;
    private LabelControl lblIndirim;
    private SpinEdit spnIndirim;
    private SimpleButton btnSepeteEkle;

    private GroupControl grpSepet;
    private GridControl gcSepet;
    private GridView gvSepet;
    private GridColumn colUrun;
    private GridColumn colAdet;
    private GridColumn colBirim;
    private GridColumn colIndirim;
    private GridColumn colToplam;

    private GroupControl grpKasa;
    private LabelControl lblOdemeYontemi;
    private ComboBoxEdit cmbOdemeYontemi;
    private LabelControl lblAraToplamEtiket;
    private LabelControl lblAraToplamDeger;
    private LabelControl lblGenelToplamEtiket;
    private LabelControl lblGenelToplamDeger;
    private SimpleButton btnSatisiTamamla;

    private void InitializeComponent()
    {
        this.components = new Container();
        this.pnlHeader = new PanelControl();
        this.lblBaslik = new LabelControl();
        this.lblAltBaslik = new LabelControl();
        this.grpSatisSecim = new GroupControl();
        this.lblMusteri = new LabelControl();
        this.lueSatisMusteri = new LookUpEdit();
        this.lblRecete = new LabelControl();
        this.lueSatisRecete = new LookUpEdit();
        this.lblUrun = new LabelControl();
        this.lueSatisUrun = new LookUpEdit();
        this.lblAdet = new LabelControl();
        this.spnAdet = new SpinEdit();
        this.lblIndirim = new LabelControl();
        this.spnIndirim = new SpinEdit();
        this.btnSepeteEkle = new SimpleButton();
        this.grpSepet = new GroupControl();
        this.gcSepet = new GridControl();
        this.gvSepet = new GridView();
        this.colUrun = new GridColumn();
        this.colAdet = new GridColumn();
        this.colBirim = new GridColumn();
        this.colIndirim = new GridColumn();
        this.colToplam = new GridColumn();
        this.grpKasa = new GroupControl();
        this.lblOdemeYontemi = new LabelControl();
        this.cmbOdemeYontemi = new ComboBoxEdit();
        this.lblAraToplamEtiket = new LabelControl();
        this.lblAraToplamDeger = new LabelControl();
        this.lblGenelToplamEtiket = new LabelControl();
        this.lblGenelToplamDeger = new LabelControl();
        this.btnSatisiTamamla = new SimpleButton();

        ((ISupportInitialize)(this.pnlHeader)).BeginInit();
        this.pnlHeader.SuspendLayout();
        ((ISupportInitialize)(this.grpSatisSecim)).BeginInit();
        this.grpSatisSecim.SuspendLayout();
        ((ISupportInitialize)(this.lueSatisMusteri.Properties)).BeginInit();
        ((ISupportInitialize)(this.lueSatisRecete.Properties)).BeginInit();
        ((ISupportInitialize)(this.lueSatisUrun.Properties)).BeginInit();
        ((ISupportInitialize)(this.spnAdet.Properties)).BeginInit();
        ((ISupportInitialize)(this.spnIndirim.Properties)).BeginInit();
        ((ISupportInitialize)(this.grpSepet)).BeginInit();
        this.grpSepet.SuspendLayout();
        ((ISupportInitialize)(this.gcSepet)).BeginInit();
        ((ISupportInitialize)(this.gvSepet)).BeginInit();
        ((ISupportInitialize)(this.grpKasa)).BeginInit();
        this.grpKasa.SuspendLayout();
        ((ISupportInitialize)(this.cmbOdemeYontemi.Properties)).BeginInit();
        this.SuspendLayout();

        this.pnlHeader.Appearance.BackColor = Color.White;
        this.pnlHeader.Appearance.Options.UseBackColor = true;
        this.pnlHeader.Location = new Point(20, 16);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new Size(1240, 78);
        this.pnlHeader.Controls.Add(this.lblBaslik);
        this.pnlHeader.Controls.Add(this.lblAltBaslik);

        this.lblBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        this.lblBaslik.Location = new Point(20, 14);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Text = "Satış ve Kasa (POS)";

        this.lblAltBaslik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
        this.lblAltBaslik.Location = new Point(22, 46);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Text = "Müşteri, reçete, sepet yönetimi, KDV/indirim hesaplama ve ödeme tahsilatı";

        this.grpSatisSecim.Location = new Point(20, 110);
        this.grpSatisSecim.Name = "grpSatisSecim";
        this.grpSatisSecim.Size = new Size(820, 180);
        this.grpSatisSecim.Text = "Müşteri ve Ürün Seçimi";
        this.grpSatisSecim.Controls.Add(this.lblMusteri);
        this.grpSatisSecim.Controls.Add(this.lueSatisMusteri);
        this.grpSatisSecim.Controls.Add(this.lblRecete);
        this.grpSatisSecim.Controls.Add(this.lueSatisRecete);
        this.grpSatisSecim.Controls.Add(this.lblUrun);
        this.grpSatisSecim.Controls.Add(this.lueSatisUrun);
        this.grpSatisSecim.Controls.Add(this.lblAdet);
        this.grpSatisSecim.Controls.Add(this.spnAdet);
        this.grpSatisSecim.Controls.Add(this.lblIndirim);
        this.grpSatisSecim.Controls.Add(this.spnIndirim);
        this.grpSatisSecim.Controls.Add(this.btnSepeteEkle);

        this.lblMusteri.Location = new Point(16, 36); this.lblMusteri.Name = "lblMusteri"; this.lblMusteri.Text = "Müşteri";
        this.lueSatisMusteri.Location = new Point(16, 56); this.lueSatisMusteri.Name = "lueSatisMusteri"; this.lueSatisMusteri.Size = new Size(380, 26);

        this.lblRecete.Location = new Point(416, 36); this.lblRecete.Name = "lblRecete"; this.lblRecete.Text = "Bağlı Reçete (Opsiyonel)";
        this.lueSatisRecete.Location = new Point(416, 56); this.lueSatisRecete.Name = "lueSatisRecete"; this.lueSatisRecete.Size = new Size(384, 26);

        this.lblUrun.Location = new Point(16, 102); this.lblUrun.Name = "lblUrun"; this.lblUrun.Text = "Optik Ürün";
        this.lueSatisUrun.Location = new Point(16, 122); this.lueSatisUrun.Name = "lueSatisUrun"; this.lueSatisUrun.Size = new Size(380, 26);

        this.lblAdet.Location = new Point(416, 102); this.lblAdet.Name = "lblAdet"; this.lblAdet.Text = "Adet";
        this.spnAdet.Location = new Point(416, 122); this.spnAdet.Name = "spnAdet"; this.spnAdet.Size = new Size(100, 26);

        this.lblIndirim.Location = new Point(530, 102); this.lblIndirim.Name = "lblIndirim"; this.lblIndirim.Text = "İndirim (%)";
        this.spnIndirim.Location = new Point(530, 122); this.spnIndirim.Name = "spnIndirim"; this.spnIndirim.Size = new Size(110, 26);

        this.btnSepeteEkle.Appearance.BackColor = Color.FromArgb(13, 148, 136);
        this.btnSepeteEkle.Appearance.ForeColor = Color.White;
        this.btnSepeteEkle.Appearance.Options.UseBackColor = true;
        this.btnSepeteEkle.Appearance.Options.UseForeColor = true;
        this.btnSepeteEkle.Location = new Point(656, 118);
        this.btnSepeteEkle.Name = "btnSepeteEkle";
        this.btnSepeteEkle.Size = new Size(144, 34);
        this.btnSepeteEkle.Text = "+ Sepete Ekle";

        this.grpSepet.Location = new Point(20, 306);
        this.grpSepet.Name = "grpSepet";
        this.grpSepet.Size = new Size(820, 474);
        this.grpSepet.Text = "Satış Sepeti";
        this.grpSepet.Controls.Add(this.gcSepet);

        this.gcSepet.Location = new Point(16, 36);
        this.gcSepet.MainView = this.gvSepet;
        this.gcSepet.Name = "gcSepet";
        this.gcSepet.Size = new Size(788, 422);
        this.gcSepet.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvSepet });

        this.gvSepet.Columns.AddRange(new GridColumn[] { this.colUrun, this.colAdet, this.colBirim, this.colIndirim, this.colToplam });
        this.gvSepet.GridControl = this.gcSepet;
        this.gvSepet.Name = "gvSepet";
        this.gvSepet.OptionsView.ShowGroupPanel = false;

        this.colUrun.Caption = "Ürün"; this.colUrun.FieldName = "UrunAdi"; this.colUrun.Name = "colUrun"; this.colUrun.Visible = true; this.colUrun.VisibleIndex = 0;
        this.colAdet.Caption = "Adet"; this.colAdet.FieldName = "Adet"; this.colAdet.Name = "colAdet"; this.colAdet.Visible = true; this.colAdet.VisibleIndex = 1;
        this.colBirim.Caption = "Birim Fiyat"; this.colBirim.FieldName = "BirimFiyat"; this.colBirim.Name = "colBirim"; this.colBirim.Visible = true; this.colBirim.VisibleIndex = 2;
        this.colIndirim.Caption = "İndirim %"; this.colIndirim.FieldName = "IndirimYuzdesi"; this.colIndirim.Name = "colIndirim"; this.colIndirim.Visible = true; this.colIndirim.VisibleIndex = 3;
        this.colToplam.Caption = "Satır Toplamı"; this.colToplam.FieldName = "SatirToplami"; this.colToplam.Name = "colToplam"; this.colToplam.Visible = true; this.colToplam.VisibleIndex = 4;

        this.grpKasa.Location = new Point(856, 110);
        this.grpKasa.Name = "grpKasa";
        this.grpKasa.Size = new Size(404, 670);
        this.grpKasa.Text = "Ödeme Özeti";
        this.grpKasa.Controls.Add(this.lblOdemeYontemi);
        this.grpKasa.Controls.Add(this.cmbOdemeYontemi);
        this.grpKasa.Controls.Add(this.lblAraToplamEtiket);
        this.grpKasa.Controls.Add(this.lblAraToplamDeger);
        this.grpKasa.Controls.Add(this.lblGenelToplamEtiket);
        this.grpKasa.Controls.Add(this.lblGenelToplamDeger);
        this.grpKasa.Controls.Add(this.btnSatisiTamamla);

        this.lblOdemeYontemi.Location = new Point(20, 48); this.lblOdemeYontemi.Name = "lblOdemeYontemi"; this.lblOdemeYontemi.Text = "Ödeme Yöntemi";
        this.cmbOdemeYontemi.Location = new Point(20, 70); this.cmbOdemeYontemi.Name = "cmbOdemeYontemi"; this.cmbOdemeYontemi.Size = new Size(364, 26);
        this.cmbOdemeYontemi.Properties.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Havale / EFT" });

        this.lblAraToplamEtiket.Location = new Point(20, 140); this.lblAraToplamEtiket.Name = "lblAraToplamEtiket"; this.lblAraToplamEtiket.Text = "Ara Toplam (KDV Hariç)";
        this.lblAraToplamDeger.Appearance.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        this.lblAraToplamDeger.Location = new Point(20, 166); this.lblAraToplamDeger.Name = "lblAraToplamDeger"; this.lblAraToplamDeger.Text = "₺0,00";

        this.lblGenelToplamEtiket.Location = new Point(20, 224); this.lblGenelToplamEtiket.Name = "lblGenelToplamEtiket"; this.lblGenelToplamEtiket.Text = "Genel Toplam (KDV Dahil)";
        this.lblGenelToplamDeger.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        this.lblGenelToplamDeger.Appearance.ForeColor = Color.FromArgb(13, 148, 136);
        this.lblGenelToplamDeger.Location = new Point(20, 250); this.lblGenelToplamDeger.Name = "lblGenelToplamDeger"; this.lblGenelToplamDeger.Text = "₺0,00";

        this.btnSatisiTamamla.Appearance.BackColor = Color.FromArgb(13, 148, 136);
        this.btnSatisiTamamla.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.btnSatisiTamamla.Appearance.ForeColor = Color.White;
        this.btnSatisiTamamla.Appearance.Options.UseBackColor = true;
        this.btnSatisiTamamla.Appearance.Options.UseFont = true;
        this.btnSatisiTamamla.Appearance.Options.UseForeColor = true;
        this.btnSatisiTamamla.Location = new Point(20, 588);
        this.btnSatisiTamamla.Name = "btnSatisiTamamla";
        this.btnSatisiTamamla.Size = new Size(364, 52);
        this.btnSatisiTamamla.Text = "Satışı Tamamla ve Fatura Kes";

        this.BackColor = Color.FromArgb(247, 249, 251);
        this.ClientSize = new Size(1280, 800);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.grpSatisSecim);
        this.Controls.Add(this.grpSepet);
        this.Controls.Add(this.grpKasa);
        this.Name = "SatisForm";
        this.Text = "Satış ve Kasa | OPTIKA";

        ((ISupportInitialize)(this.pnlHeader)).EndInit();
        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        ((ISupportInitialize)(this.grpSatisSecim)).EndInit();
        this.grpSatisSecim.ResumeLayout(false);
        this.grpSatisSecim.PerformLayout();
        ((ISupportInitialize)(this.lueSatisMusteri.Properties)).EndInit();
        ((ISupportInitialize)(this.lueSatisRecete.Properties)).EndInit();
        ((ISupportInitialize)(this.lueSatisUrun.Properties)).EndInit();
        ((ISupportInitialize)(this.spnAdet.Properties)).EndInit();
        ((ISupportInitialize)(this.spnIndirim.Properties)).EndInit();
        ((ISupportInitialize)(this.grpSepet)).EndInit();
        this.grpSepet.ResumeLayout(false);
        ((ISupportInitialize)(this.gcSepet)).EndInit();
        ((ISupportInitialize)(this.gvSepet)).EndInit();
        ((ISupportInitialize)(this.grpKasa)).EndInit();
        this.grpKasa.ResumeLayout(false);
        this.grpKasa.PerformLayout();
        ((ISupportInitialize)(this.cmbOdemeYontemi.Properties)).EndInit();
        this.ResumeLayout(false);
    }
}
