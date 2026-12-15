using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Göz Reçetesi yönetim ekranı. AI destekli ürün önerisi ve CRUD işlemlerini içerir.
    /// </summary>
    public class ReceteForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private readonly GeminiOptikAsistanServisi _aiServis;

        // UI Bileşenleri
        private GridControl gcReceteler;
        private GridView gvReceteler;
        private LookUpEdit lueMusteri;
        private TextEdit txtReceteNo, txtDoktorAdi;
        private DateEdit deMuayeneTarihi;
        private SpinEdit seSagSph, seSagCyl, seSagAks, seSolSph, seSolCyl, seSolAks, sePd;
        private MemoEdit meNotlar;
        private SimpleButton btnKaydet, btnSil, btnTemizle, btnAiOneri;

        public ReceteForm(OptikDbContext db, GeminiOptikAsistanServisi aiServis)
        {
            _db = db;
            _aiServis = aiServis;
            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            this.Text = "Reçete Yönetimi ve AI Optik Danışmanı";
            this.Size = new System.Drawing.Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

            // Giriş Paneli
            var pnlInput = new GroupControl { Text = "Reçete Bilgileri", Dock = DockStyle.Fill };
            int y = 35, step = 32;

            lueMusteri = CreateControl<LookUpEdit>(pnlInput, "Müşteri:", ref y, step);
            lueMusteri.Properties.DisplayMember = "AdSoyad";
            lueMusteri.Properties.ValueMember = "Id";
            lueMusteri.Properties.NullText = "Müşteri Seçiniz...";
            lueMusteri.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Müşteri Adı"));
            lueMusteri.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TcKimlikNo", "TC No"));

            txtReceteNo = CreateControl<TextEdit>(pnlInput, "Reçete No:", ref y, step);
            txtDoktorAdi = CreateControl<TextEdit>(pnlInput, "Doktor:", ref y, step);
            deMuayeneTarihi = CreateControl<DateEdit>(pnlInput, "Muayene Tarihi:", ref y, step);
            deMuayeneTarihi.DateTime = DateTime.Now;

            // Göz Değerleri
            y += 5;
            seSagSph = CreateSpinEdit(pnlInput, "Sağ SPH:", ref y, step, -20, 20, 0.25m);
            seSagCyl = CreateSpinEdit(pnlInput, "Sağ CYL:", ref y, step, -10, 10, 0.25m);
            seSagAks = CreateSpinEdit(pnlInput, "Sağ AKS:", ref y, step, 0, 180, 1m);
            
            y += 5;
            seSolSph = CreateSpinEdit(pnlInput, "Sol SPH:", ref y, step, -20, 20, 0.25m);
            seSolCyl = CreateSpinEdit(pnlInput, "Sol CYL:", ref y, step, -10, 10, 0.25m);
            seSolAks = CreateSpinEdit(pnlInput, "Sol AKS:", ref y, step, 0, 180, 1m);
            
            y += 5;
            sePd = CreateSpinEdit(pnlInput, "PD Mesafesi:", ref y, step, 40, 80, 0.5m);

            new LabelControl { Parent = pnlInput, Text = "Notlar:", Location = new System.Drawing.Point(10, y + 5) };
            meNotlar = new MemoEdit { Parent = pnlInput, Bounds = new System.Drawing.Rectangle(110, y, 250, 60) };
            y += 70;

            btnKaydet = new SimpleButton { Text = "Kaydet", Location = new System.Drawing.Point(110, y), Size = new System.Drawing.Size(120, 35), Appearance = { Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold) } };
            btnKaydet.Click += (s, e) => Kaydet();

            btnTemizle = new SimpleButton { Text = "Temizle", Location = new System.Drawing.Point(240, y), Size = new System.Drawing.Size(120, 35) };
            btnTemizle.Click += (s, e) => FormuTemizle();
            y += 45;

            btnSil = new SimpleButton { Text = "Seçili Reçeteyi Sil", Location = new System.Drawing.Point(110, y), Size = new System.Drawing.Size(120, 35), Appearance = { ForeColor = System.Drawing.Color.Maroon } };
            btnSil.Click += (s, e) => Sil();

            btnAiOneri = new SimpleButton { Text = "AI Ürün Önerisi Al", Location = new System.Drawing.Point(240, y), Size = new System.Drawing.Size(120, 35), Appearance = { BackColor = System.Drawing.Color.LightCyan, Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold) } };
            btnAiOneri.Click += BtnAiOneri_Click;
            pnlInput.Controls.AddRange(new Control[] { btnKaydet, btnTemizle, btnSil, btnAiOneri });

            // Liste Paneli
            gcReceteler = new GridControl { Dock = DockStyle.Fill };
            gvReceteler = new GridView(gcReceteler);
            gcReceteler.MainView = gvReceteler;
            gvReceteler.OptionsBehavior.Editable = false;
            gvReceteler.OptionsView.ShowAutoFilterRow = true;
            gvReceteler.FocusedRowChanged += GvReceteler_FocusedRowChanged;

            mainLayout.Controls.Add(pnlInput, 0, 0);
            mainLayout.Controls.Add(gcReceteler, 1, 0);
            this.Controls.Add(mainLayout);
        }

        private T CreateControl<T>(Control parent, string label, ref int y, int step) where T : Control, new()
        {
            new LabelControl { Parent = parent, Text = label, Location = new System.Drawing.Point(10, y + 5) };
            var ctrl = new T { Parent = parent, Bounds = new System.Drawing.Rectangle(110, y, 250, 26) };
            y += step;
            return ctrl;
        }

        private SpinEdit CreateSpinEdit(Control parent, string label, ref int y, int step, decimal min, decimal max, decimal inc)
        {
            new LabelControl { Parent = parent, Text = label, Location = new System.Drawing.Point(10, y + 5) };
            var se = new SpinEdit { Parent = parent, Bounds = new System.Drawing.Rectangle(110, y, 250, 26) };
            se.Properties.MinValue = min;
            se.Properties.MaxValue = max;
            se.Properties.Increment = inc;
            se.Properties.Mask.EditMask = "N2";
            y += step;
            return se;
        }

        private void VerileriYukle()
        {
            try
            {
                lueMusteri.Properties.DataSource = _db.Musteriler.AsNoTracking().ToList();
                gcReceteler.DataSource = _db.Receteler
                    .Include(r => r.Musteri)
                    .OrderByDescending(r => r.MuayeneTarihi)
                    .ToList();
                
                gvReceteler.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veri yükleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Kaydet()
        {
            try
            {
                if (lueMusteri.EditValue == null) throw new GecersizVeriException("Lütfen bir müşteri seçiniz.");
                if (string.IsNullOrWhiteSpace(txtReceteNo.Text)) throw new GecersizVeriException("Reçete numarası boş bırakılamaz.");

                var yeniRecete = new GozRecetesi
                {
                    MusteriId = (int)lueMusteri.EditValue,
                    ReceteNo = txtReceteNo.Text.Trim(),
                    DoktorAdi = txtDoktorAdi.Text.Trim(),
                    MuayeneTarihi = deMuayeneTarihi.DateTime,
                    SagSph = Convert.ToDouble(seSagSph.Value),
                    SagCyl = Convert.ToDouble(seSagCyl.Value),
                    SagAks = Convert.ToInt32(seSagAks.Value),
                    SolSph = Convert.ToDouble(seSolSph.Value),
                    SolCyl = Convert.ToDouble(seSolCyl.Value),
                    SolAks = Convert.ToInt32(seSolAks.Value),
                    PdMesafesi = Convert.ToDouble(sePd.Value),
                    Notlar = meNotlar.Text.Trim(),
                    OlusturmaTarihi = DateTime.Now
                };

                _db.Receteler.Add(yeniRecete);
                _db.SaveChanges();
                
                XtraMessageBox.Show("Reçete başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriYukle();
                FormuTemizle();
            }
            catch (GecersizVeriException ex) { XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { XtraMessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Sil()
        {
            if (gvReceteler.GetFocusedRow() is not GozRecetesi secili) return;

            if (XtraMessageBox.Show($"{secili.ReceteNo} numaralı reçeteyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _db.Receteler.Remove(secili);
                    _db.SaveChanges();
                    VerileriYukle();
                }
                catch (Exception ex) { XtraMessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void FormuTemizle()
        {
            lueMusteri.EditValue = null;
            txtReceteNo.Text = "";
            txtDoktorAdi.Text = "";
            deMuayeneTarihi.DateTime = DateTime.Now;
            seSagSph.Value = 0; seSagCyl.Value = 0; seSagAks.Value = 0;
            seSolSph.Value = 0; seSolCyl.Value = 0; seSolAks.Value = 0;
            sePd.Value = 60;
            meNotlar.Text = "";
        }

        private void GvReceteler_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (gvReceteler.GetFocusedRow() is GozRecetesi r)
            {
                lueMusteri.EditValue = r.MusteriId;
                txtReceteNo.Text = r.ReceteNo;
                txtDoktorAdi.Text = r.DoktorAdi;
                deMuayeneTarihi.DateTime = r.MuayeneTarihi;
                seSagSph.Value = (decimal)r.SagSph;
                seSagCyl.Value = (decimal)r.SagCyl;
                seSagAks.Value = r.SagAks;
                seSolSph.Value = (decimal)r.SolSph;
                seSolCyl.Value = (decimal)r.SolCyl;
                seSolAks.Value = r.SolAks;
                sePd.Value = (decimal)r.PdMesafesi;
                meNotlar.Text = r.Notlar;
            }
        }

        private async void BtnAiOneri_Click(object sender, EventArgs e)
        {
            try
            {
                if (lueMusteri.EditValue == null)
                {
                    XtraMessageBox.Show("Lütfen önce bir müşteri seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var musteri = _db.Musteriler.Find(lueMusteri.EditValue);
                if (musteri == null) return;

                var geciciRecete = new GozRecetesi
                {
                    SagSph = (double)seSagSph.Value,
                    SagCyl = (double)seSagCyl.Value,
                    SagAks = (int)seSagAks.Value,
                    SolSph = (double)seSolSph.Value,
                    SolCyl = (double)seSolCyl.Value,
                    SolAks = (int)seSolAks.Value,
                    PdMesafesi = (double)sePd.Value
                };

                btnAiOneri.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                string oneri = await _aiServis.ReceteyeGoreOneriAlAsync(geciciRecete, musteri.YuzSekli);

                XtraMessageBox.Show(oneri, "AI Optik Danışman Önerisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("AI Servis Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAiOneri.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }
    }
}
