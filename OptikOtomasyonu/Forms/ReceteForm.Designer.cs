using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using OptikOtomasyonu.UI;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Forms;

/// <summary>
/// Reçete Yönetim Formu Tasarım Dosyası
/// Google Stitch Luxury-Clinical Tasarım Sistemi Uygulanmıştır.
/// </summary>
public partial class ReceteForm
{
    private IContainer components = null;

    private PanelControl pnlHeader;
    private LabelControl lblBaslik;
    private LabelControl lblAltBaslik;
    private SimpleButton btnReceteKaydet;
    private SimpleButton btnReceteSil;

    private GroupControl grpReceteGiris;
    private LabelControl lblMusteri;
    private LookUpEdit lueMusteri;
    private LabelControl lblReceteNo;
    private TextEdit txtReceteNo;
    private LabelControl lblDoktor;
    private TextEdit txtDoktor;
    private LabelControl lblTarih;
    private DateEdit dtReceteTarihi;
    private LabelControl lblOd;
    private SpinEdit spnSagSph;
    private SpinEdit spnSagCyl;
    private SpinEdit spnSagAks;
    private LabelControl lblOs;
    private SpinEdit spnSolSph;
    private SpinEdit spnSolCyl;
    private SpinEdit spnSolAks;
    private LabelControl lblPd;
    private SpinEdit spnPd;
    private SimpleButton btnAiOneri;
    private MemoEdit meAiOneri;

    private GroupControl grpReceteListe;
    private GridControl gcReceteler;
    private GridView gvReceteler;
    private GridColumn colReceteNo;
    private GridColumn colMusteri;
    private GridColumn colDoktor;
    private GridColumn colTarih;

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
        this.btnReceteKaydet = new SimpleButton();
        this.btnReceteSil = new SimpleButton();
        this.grpReceteGiris = new GroupControl();
        this.lblMusteri = new LabelControl();
        this.lueMusteri = new LookUpEdit();
        this.lblReceteNo = new LabelControl();
        this.txtReceteNo = new TextEdit();
        this.lblDoktor = new LabelControl();
        this.txtDoktor = new TextEdit();
        this.lblTarih = new LabelControl();
        this.dtReceteTarihi = new DateEdit();
        this.lblOd = new LabelControl();
        this.spnSagSph = new SpinEdit();
        this.spnSagCyl = new SpinEdit();
        this.spnSagAks = new SpinEdit();
        this.lblOs = new LabelControl();
        this.spnSolSph = new SpinEdit();
        this.spnSolCyl = new SpinEdit();
        this.spnSolAks = new SpinEdit();
        this.lblPd = new LabelControl();
        this.spnPd = new SpinEdit();
        this.btnAiOneri = new SimpleButton();
        this.meAiOneri = new MemoEdit();
        this.grpReceteListe = new GroupControl();
        this.gcReceteler = new GridControl();
        this.gvReceteler = new GridView();
        this.colReceteNo = new GridColumn();
        this.colMusteri = new GridColumn();
        this.colDoktor = new GridColumn();
        this.colTarih = new GridColumn();

        ((ISupportInitialize)(this.pnlHeader)).BeginInit();
        this.pnlHeader.SuspendLayout();
        ((ISupportInitialize)(this.grpReceteGiris)).BeginInit();
        this.grpReceteGiris.SuspendLayout();
        ((ISupportInitialize)(this.lueMusteri.Properties)).BeginInit();
        ((ISupportInitialize)(this.txtReceteNo.Properties)).BeginInit();
        ((ISupportInitialize)(this.txtDoktor.Properties)).BeginInit();
        ((ISupportInitialize)(this.dtReceteTarihi.Properties.CalendarTimeProperties)).BeginInit();
        ((ISupportInitialize)(this.dtReceteTarihi.Properties)).BeginInit();
        ((ISupportInitialize)(this.spnSagSph.Properties)).BeginInit();
        ((ISupportInitialize)(this.spnSagCyl.Properties)).BeginInit();
        ((ISupportInitialize)(this.spnSagAks.Properties)).BeginInit();
        ((ISupportInitialize)(this.spnSolSph.Properties)).BeginInit();
        ((ISupportInitialize)(this.spnSolCyl.Properties)).BeginInit();
        ((ISupportInitialize)(this.spnSolAks.Properties)).BeginInit();
        ((ISupportInitialize)(this.spnPd.Properties)).BeginInit();
        ((ISupportInitialize)(this.meAiOneri.Properties)).BeginInit();
        ((ISupportInitialize)(this.grpReceteListe)).BeginInit();
        this.grpReceteListe.SuspendLayout();
        ((ISupportInitialize)(this.gcReceteler)).BeginInit();
        ((ISupportInitialize)(this.gvReceteler)).BeginInit();
        this.SuspendLayout();

        // Header Panel & Titles
        this.pnlHeader.Appearance.BackColor = Color.White;
        this.pnlHeader.Appearance.Options.UseBackColor = true;
        this.pnlHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        this.pnlHeader.Location = new Point(20, 16);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new Size(1220, 78);
        this.pnlHeader.Controls.Add(this.lblBaslik);
        this.pnlHeader.Controls.Add(this.lblAltBaslik);
        this.pnlHeader.Controls.Add(this.btnReceteKaydet);
        this.pnlHeader.Controls.Add(this.btnReceteSil);

        this.lblBaslik.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        this.lblBaslik.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
        this.lblBaslik.Location = new Point(20, 10);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Text = "Göz Reçeteleri";

        this.lblAltBaslik.Appearance.Font = new Font("Segoe UI", 9.5pt);
        this.lblAltBaslik.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
        this.lblAltBaslik.Location = new Point(22, 48);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Text = "OD / OS diyoptri ölçümleri, PD değeri ve yapay zekâ destekli cam önerileri";

        // Buttons
        StitchTemaYonetici.BirincilButonStille(this.btnReceteKaydet);
        this.btnReceteKaydet.Location = new Point(950, 20);
        this.btnReceteKaydet.Name = "btnReceteKaydet";
        this.btnReceteKaydet.Size = new Size(120, 38);
        this.btnReceteKaydet.Text = "Kaydet";

        StitchTemaYonetici.TehlikeButonStille(this.btnReceteSil);
        this.btnReceteSil.Location = new Point(1080, 20);
        this.btnReceteSil.Name = "btnReceteSil";
        this.btnReceteSil.Size = new Size(120, 38);
        this.btnReceteSil.Text = "Sil";

        // Reçete Giriş Grubu
        this.grpReceteGiris.AppearanceCaption.Font = new Font("Segoe UI", 11pt, FontStyle.SemiBold);
        this.grpReceteGiris.Location = new Point(20, 110);
        this.grpReceteGiris.Name = "grpReceteGiris";
        this.grpReceteGiris.Size = new Size(510, 650);
        this.grpReceteGiris.Text = "Klinik Reçete Formu (OD / OS)";
        this.grpReceteGiris.Controls.Add(this.lblMusteri);
        this.grpReceteGiris.Controls.Add(this.lueMusteri);
        this.grpReceteGiris.Controls.Add(this.lblReceteNo);
        this.grpReceteGiris.Controls.Add(this.txtReceteNo);
        this.grpReceteGiris.Controls.Add(this.lblDoktor);
        this.grpReceteGiris.Controls.Add(this.txtDoktor);
        this.grpReceteGiris.Controls.Add(this.lblTarih);
        this.grpReceteGiris.Controls.Add(this.dtReceteTarihi);
        this.grpReceteGiris.Controls.Add(this.lblOd);
        this.grpReceteGiris.Controls.Add(this.spnSagSph);
        this.grpReceteGiris.Controls.Add(this.spnSagCyl);
        this.grpReceteGiris.Controls.Add(this.spnSagAks);
        this.grpReceteGiris.Controls.Add(this.lblOs);
        this.grpReceteGiris.Controls.Add(this.spnSolSph);
        this.grpReceteGiris.Controls.Add(this.spnSolCyl);
        this.grpReceteGiris.Controls.Add(this.spnSolAks);
        this.grpReceteGiris.Controls.Add(this.lblPd);
        this.grpReceteGiris.Controls.Add(this.spnPd);
        this.grpReceteGiris.Controls.Add(this.btnAiOneri);
        this.grpReceteGiris.Controls.Add(this.meAiOneri);

        this.lblMusteri.Location = new Point(16, 38); this.lblMusteri.Text = "Müşteri";
        this.lueMusteri.Location = new Point(16, 56); this.lueMusteri.Size = new Size(230, 26);

        this.lblReceteNo.Location = new Point(260, 38); this.lblReceteNo.Text = "Reçete No";
        this.txtReceteNo.Location = new Point(260, 56); this.txtReceteNo.Size = new Size(230, 26);

        this.lblDoktor.Location = new Point(16, 96); this.lblDoktor.Text = "Doktor Adı";
        this.txtDoktor.Location = new Point(16, 114); this.txtDoktor.Size = new Size(230, 26);

        this.lblTarih.Location = new Point(260, 96); this.lblTarih.Text = "Reçete Tarihi";
        this.dtReceteTarihi.Location = new Point(260, 114); this.dtReceteTarihi.Size = new Size(230, 26);

        this.lblOd.Appearance.Font = new Font("Segoe UI", 9pt, FontStyle.Bold);
        this.lblOd.Location = new Point(16, 162); this.lblOd.Text = "Sağ Göz (OD) — SPH / CYL / AKS";
        this.spnSagSph.Location = new Point(16, 182); this.spnSagSph.Size = new Size(148, 26);
        this.spnSagCyl.Location = new Point(178, 182); this.spnSagCyl.Size = new Size(148, 26);
        this.spnSagAks.Location = new Point(340, 182); this.spnSagAks.Size = new Size(150, 26);

        this.lblOs.Appearance.Font = new Font("Segoe UI", 9pt, FontStyle.Bold);
        this.lblOs.Location = new Point(16, 224); this.lblOs.Text = "Sol Göz (OS) — SPH / CYL / AKS";
        this.spnSolSph.Location = new Point(16, 244); this.spnSolSph.Size = new Size(148, 26);
        this.spnSolCyl.Location = new Point(178, 244); this.spnSolCyl.Size = new Size(148, 26);
        this.spnSolAks.Location = new Point(340, 244); this.spnSolAks.Size = new Size(150, 26);

        this.lblPd.Location = new Point(16, 286); this.lblPd.Text = "PD (Pupil Mesafesi mm)";
        this.spnPd.Location = new Point(16, 306); this.spnPd.Size = new Size(148, 26);

        StitchTemaYonetici.BirincilButonStille(this.btnAiOneri);
        this.btnAiOneri.Location = new Point(16, 352);
        this.btnAiOneri.Size = new Size(474, 38);
        this.btnAiOneri.Text = "Yapay Zekâ ile Optik Öneri Al";

        this.meAiOneri.Location = new Point(16, 404);
        this.meAiOneri.Size = new Size(474, 228);
        this.meAiOneri.Properties.ReadOnly = true;

        // Reçete Liste Grubu
        this.grpReceteListe.AppearanceCaption.Font = new Font("Segoe UI", 11pt, FontStyle.SemiBold);
        this.grpReceteListe.Location = new Point(546, 110);
        this.grpReceteListe.Name = "grpReceteListe";
        this.grpReceteListe.Size = new Size(694, 650);
        this.grpReceteListe.Text = "Kayıtlı Reçeteler";
        this.grpReceteListe.Controls.Add(this.gcReceteler);

        this.gcReceteler.Location = new Point(16, 38);
        this.gcReceteler.MainView = this.gvReceteler;
        this.gcReceteler.Name = "gcReceteler";
        this.gcReceteler.Size = new Size(662, 596);
        this.gcReceteler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvReceteler });

        this.gvReceteler.Columns.AddRange(new GridColumn[] { this.colReceteNo, this.colMusteri, this.colDoktor, this.colTarih });
        this.gvReceteler.GridControl = this.gcReceteler;
        this.gvReceteler.OptionsBehavior.Editable = false;
        StitchTemaYonetici.GridStille(this.gvReceteler);

        this.colReceteNo.Caption = "Reçete No"; this.colReceteNo.FieldName = "ReceteNo"; this.colReceteNo.Visible = true; this.colReceteNo.VisibleIndex = 0;
        this.colMusteri.Caption = "Müşteri"; this.colMusteri.FieldName = "Musteri.AdSoyad"; this.colMusteri.Visible = true; this.colMusteri.VisibleIndex = 1;
        this.colDoktor.Caption = "Doktor"; this.colDoktor.FieldName = "DoktorAdi"; this.colDoktor.Visible = true; this.colDoktor.VisibleIndex = 2;
        this.colTarih.Caption = "Tarih"; this.colTarih.FieldName = "MuayeneTarihi"; this.colTarih.Visible = true; this.colTarih.VisibleIndex = 3;

        // Form Settings
        this.Appearance.BackColor = StitchTemaYonetici.TuvalArkaPlan;
        this.Appearance.Options.UseBackColor = true;
        this.ClientSize = new Size(1260, 780);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.grpReceteGiris);
        this.Controls.Add(this.grpReceteListe);
        this.FormBorderStyle = FormBorderStyle.None;
        this.Name = "ReceteForm";
        this.Text = "Reçeteler | OPTIKA";

        ((ISupportInitialize)(this.pnlHeader)).EndInit();
        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        ((ISupportInitialize)(this.grpReceteGiris)).EndInit();
        this.grpReceteGiris.ResumeLayout(false);
        this.grpReceteGiris.PerformLayout();
        ((ISupportInitialize)(this.lueMusteri.Properties)).EndInit();
        ((ISupportInitialize)(this.txtReceteNo.Properties)).EndInit();
        ((ISupportInitialize)(this.txtDoktor.Properties)).EndInit();
        ((ISupportInitialize)(this.dtReceteTarihi.Properties.CalendarTimeProperties)).EndInit();
        ((ISupportInitialize)(this.dtReceteTarihi.Properties)).EndInit();
        ((ISupportInitialize)(this.spnSagSph.Properties)).EndInit();
        ((ISupportInitialize)(this.spnSagCyl.Properties)).EndInit();
        ((ISupportInitialize)(this.spnSagAks.Properties)).EndInit();
        ((ISupportInitialize)(this.spnSolSph.Properties)).EndInit();
        ((ISupportInitialize)(this.spnSolCyl.Properties)).EndInit();
        ((ISupportInitialize)(this.spnSolAks.Properties)).EndInit();
        ((ISupportInitialize)(this.spnPd.Properties)).EndInit();
        ((ISupportInitialize)(this.meAiOneri.Properties)).EndInit();
        ((ISupportInitialize)(this.grpReceteListe)).EndInit();
        this.grpReceteListe.ResumeLayout(false);
        ((ISupportInitialize)(this.gcReceteler)).EndInit();
        ((ISupportInitialize)(this.gvReceteler)).EndInit();
        this.ResumeLayout(false);
    }
}
