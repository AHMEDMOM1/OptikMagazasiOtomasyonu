using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.UI
{
    /// <summary>
    /// Eski XtraInputBox zinciri yerine Google Stitch tarzı yuvarlak tek pencereli ürün ekleme formu.
    /// Polimorfik alt sınıf özelliklerini (Çerçeve / Cam / Güneş Gözlüğü) tek kartta toplar.
    /// </summary>
    public sealed class StitchUrunDialog : Form
    {
        private readonly string _tip;
        private readonly TextEdit _barkod = new();
        private readonly TextEdit _marka = new();
        private readonly TextEdit _model = new();
        private readonly SpinEdit _fiyat = new();
        private readonly SpinEdit _stok = new();

        private readonly StitchComboBoxEdit _malzeme = new();
        private readonly StitchComboBoxEdit _yuzUyumu = new();
        private readonly SpinEdit _ekartman = new();

        private readonly StitchComboBoxEdit _camIndeksi = new();
        private readonly StitchCheckBox _maviIsik = new();
        private readonly StitchCheckBox _antirefle = new();

        private readonly StitchCheckBox _polarize = new();
        private readonly StitchComboBoxEdit _uv = new();

        public OptikUrun OlusturulanUrun { get; private set; }

        public StitchUrunDialog(string tip)
        {
            _tip = tip;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = StitchTemaYonetici.KartBeyaz;
            Size = new Size(490, tip == "Gunes" ? 430 : 498);

            var kart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                KoseYaricapi = 16,
                GolgeGoster = false,
                Padding = new Padding(24, 20, 24, 20)
            };

            string baslikMetni = tip switch
            {
                "Cerceve" => "Yeni Çerçeve Ekle",
                "Cam" => "Yeni Numaralı Cam Ekle",
                "Gunes" => "Yeni Güneş Gözlüğü Ekle",
                _ => "Yeni Ürün Ekle"
            };

            var baslik = new Label
            {
                Text = baslikMetni,
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu,
                UseMnemonic = false
            };
            var altBaslik = new Label
            {
                Text = "Ürün bilgilerini ve teknik özellikleri tek adımda kaydedin.",
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9F),
                ForeColor = StitchTemaYonetici.MetinSoluk,
                UseMnemonic = false
            };

            var govde = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = tip == "Gunes" ? 4 : 5,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 14, 0, 10)
            };
            govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            int satirSayisi = tip == "Gunes" ? 4 : 5;
            for (int r = 0; r < satirSayisi; r++)
                govde.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));

            _barkod.Properties.NullValuePrompt = "Örn: 868004";
            _barkod.Properties.NullValuePromptShowForEmptyValue = true;
            _marka.Properties.NullValuePrompt = tip == "Cam" ? "Örn: Zeiss" : (tip == "Gunes" ? "Örn: Persol" : "Örn: Prada");
            _marka.Properties.NullValuePromptShowForEmptyValue = true;
            _model.Properties.NullValuePrompt = tip == "Cam" ? "Örn: BlueGuard 1.67" : (tip == "Gunes" ? "Örn: PO0714" : "Örn: PR 17WS");
            _model.Properties.NullValuePromptShowForEmptyValue = true;

            SpinAyarla(_fiyat, 0, 500000, false, 0);
            SpinAyarla(_stok, 0, 100000, true, 1);

            govde.Controls.Add(Alan("Barkod *", _barkod), 0, 0);
            govde.Controls.Add(Alan("Marka *", _marka), 1, 0);
            var modelAlan = Alan("Model *", _model);
            govde.Controls.Add(modelAlan, 0, 1);
            govde.SetColumnSpan(modelAlan, 2);
            govde.Controls.Add(Alan("Birim Fiyat (₺) *", _fiyat), 0, 2);
            govde.Controls.Add(Alan("Başlangıç Stok *", _stok), 1, 2);

            if (tip == "Cerceve")
            {
                _malzeme.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
                _malzeme.Properties.Items.AddRange(new[] { "Asetat", "Metal", "Titanyum", "Kemik" });
                _malzeme.SelectedIndex = 0;

                _yuzUyumu.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
                _yuzUyumu.Properties.Items.AddRange(new[] { "Oval", "Yuvarlak", "Kare", "Kalp", "Uzun" });
                _yuzUyumu.SelectedIndex = 0;

                SpinAyarla(_ekartman, 40, 70, true, 54);
                govde.Controls.Add(Alan("Malzeme Tipi", _malzeme), 0, 3);
                govde.Controls.Add(Alan("Yüz Uyumu", _yuzUyumu), 1, 3);
                govde.Controls.Add(Alan("Ekartman (mm)", _ekartman), 0, 4);
            }
            else if (tip == "Cam")
            {
                _camIndeksi.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
                _camIndeksi.Properties.Items.AddRange(new[] { "1.56", "1.61", "1.67", "1.74" });
                _camIndeksi.SelectedIndex = 1;

                _maviIsik.Text = "Mavi ışık filtresi";
                _maviIsik.Checked = true;
                _maviIsik.Dock = DockStyle.Fill;
                _maviIsik.BackColor = StitchTemaYonetici.KartBeyaz;
                _maviIsik.Font = new Font("Segoe UI", 9.2F);
                _maviIsik.ForeColor = StitchTemaYonetici.MetinKoyu;

                _antirefle.Text = "Antirefle kaplama";
                _antirefle.Checked = true;
                _antirefle.Dock = DockStyle.Fill;
                _antirefle.BackColor = StitchTemaYonetici.KartBeyaz;
                _antirefle.Font = new Font("Segoe UI", 9.2F);
                _antirefle.ForeColor = StitchTemaYonetici.MetinKoyu;

                govde.Controls.Add(Alan("Cam İndeksi", _camIndeksi), 0, 3);
                govde.Controls.Add(_maviIsik, 0, 4);
                govde.Controls.Add(_antirefle, 1, 4);
            }
            else
            {
                _uv.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
                _uv.Properties.Items.AddRange(new[] { "UV400", "UV380", "Kategori 3" });
                _uv.SelectedIndex = 0;

                _polarize.Text = "Polarize cam özelliği";
                _polarize.Checked = true;
                _polarize.Dock = DockStyle.Fill;
                _polarize.BackColor = StitchTemaYonetici.KartBeyaz;
                _polarize.Font = new Font("Segoe UI", 9.2F);
                _polarize.ForeColor = StitchTemaYonetici.MetinKoyu;

                govde.Controls.Add(Alan("UV Koruma Seviyesi", _uv), 0, 3);
                govde.Controls.Add(_polarize, 1, 3);
            }

            var altButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 6, 0, 0)
            };

            var kaydet = new StitchButon { Text = "Ürünü Kaydet", Width = 136, Height = 38, KoseYaricapi = 10, Margin = new Padding(8, 0, 0, 0) };
            StitchTemaYonetici.BirincilButonStille(kaydet);
            kaydet.Click += Kaydet_Click;

            var iptal = new StitchButon { Text = "İptal", Width = 96, Height = 38, KoseYaricapi = 10, Margin = Padding.Empty };
            StitchTemaYonetici.IkincilButonStille(iptal);
            iptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

            altButonlar.Controls.AddRange(new Control[] { kaydet, iptal });
            AcceptButton = kaydet;
            CancelButton = iptal;
            kart.Controls.Add(govde);
            kart.Controls.Add(altButonlar);
            kart.Controls.Add(altBaslik);
            kart.Controls.Add(baslik);
            Controls.Add(kart);

            StitchTemaYonetici.YuvarlakBolgeBagla(this, 16);
        }

        private void Kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                string barkod = _barkod.Text?.Trim();
                string marka = _marka.Text?.Trim();
                string model = _model.Text?.Trim();
                if (string.IsNullOrWhiteSpace(barkod) || string.IsNullOrWhiteSpace(marka) || string.IsNullOrWhiteSpace(model))
                    throw new GecersizVeriException("Barkod, marka ve model alanları zorunludur.");

                decimal fiyat = _fiyat.Value;
                if (fiyat <= 0)
                    throw new GecersizVeriException("Birim fiyat sıfırdan büyük olmalıdır.");
                int stok = decimal.ToInt32(_stok.Value);

                OlusturulanUrun = _tip switch
                {
                    "Cerceve" => new CerceveUrunu
                    {
                        Barkod = barkod,
                        Marka = marka,
                        ModelAdi = model,
                        BirimFiyat = fiyat,
                        StokAdedi = stok,
                        MalzemeTipi = _malzeme.Text,
                        YuzTipiUyumu = _yuzUyumu.Text,
                        EkartmanOlcusu = decimal.ToInt32(_ekartman.Value)
                    },
                    "Cam" => new GozlukCamiUrunu
                    {
                        Barkod = barkod,
                        Marka = marka,
                        ModelAdi = model,
                        BirimFiyat = fiyat,
                        StokAdedi = stok,
                        CamIndeksi = double.Parse(_camIndeksi.Text, CultureInfo.InvariantCulture),
                        MaviIsikFiltreli = _maviIsik.Checked,
                        AntirefleKaplama = _antirefle.Checked
                    },
                    "Gunes" => new GunesGozluguUrunu
                    {
                        Barkod = barkod,
                        Marka = marka,
                        ModelAdi = model,
                        BirimFiyat = fiyat,
                        StokAdedi = stok,
                        PolarizeMi = _polarize.Checked,
                        UvKorumaSeviyesi = _uv.Text
                    },
                    _ => null
                };

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show(this, ex.Message, "Eksik veya Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void SpinAyarla(SpinEdit spin, decimal min, decimal max, bool tamSayi, decimal deger)
        {
            spin.Properties.MinValue = min;
            spin.Properties.MaxValue = max;
            spin.Properties.IsFloatValue = !tamSayi;
            spin.Properties.EditMask = tamSayi ? "n0" : "n2";
            spin.Properties.Mask.UseMaskAsDisplayFormat = true;
            spin.Properties.ButtonsStyle = BorderStyles.NoBorder;
            spin.Properties.LookAndFeel.UseDefaultLookAndFeel = true;
            spin.BorderStyle = BorderStyles.NoBorder;
            spin.Value = deger;
        }

        private static Control Alan(string etiket, Control editor)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 4), BackColor = StitchTemaYonetici.KartBeyaz };
            var cerceve = new StitchGirisCercevesi(editor) { Dock = DockStyle.Top, Height = 36, KoseYaricapi = 9 };
            panel.Controls.Add(cerceve);
            panel.Controls.Add(new Label
            {
                Text = etiket,
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinSoluk,
                UseMnemonic = false
            });
            return panel;
        }
    }

    /// <summary>
    /// Stok güncelleme işlemi için modern yuvarlatılmış Google Stitch penceresi.
    /// </summary>
    public sealed class StitchStokGuncelleDialog : Form
    {
        private readonly SpinEdit _stok = new();
        public int YeniStok => decimal.ToInt32(_stok.Value);

        public StitchStokGuncelleDialog(string urunAdi, int mevcutStok)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = StitchTemaYonetici.KartBeyaz;
            Size = new Size(380, 218);

            var kart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                KoseYaricapi = 16,
                GolgeGoster = false,
                Padding = new Padding(22, 18, 22, 18)
            };

            _stok.Properties.MinValue = 0;
            _stok.Properties.MaxValue = 100000;
            _stok.Properties.IsFloatValue = false;
            _stok.Properties.EditMask = "n0";
            _stok.Properties.ButtonsStyle = BorderStyles.NoBorder;
            _stok.Properties.LookAndFeel.UseDefaultLookAndFeel = true;
            _stok.BorderStyle = BorderStyles.NoBorder;
            _stok.Value = Math.Max(0, mevcutStok);

            var cerceve = new StitchGirisCercevesi(_stok) { Dock = DockStyle.Top, Height = 38, KoseYaricapi = 10 };
            var bosluk = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = StitchTemaYonetici.KartBeyaz };
            var baslik = new Label { Text = "Stok Güncelle", Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = StitchTemaYonetici.MetinKoyu };
            var alt = new Label { Text = urunAdi, Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.2F), ForeColor = StitchTemaYonetici.MetinSoluk, UseMnemonic = false };
            var etiket = new Label { Text = "Yeni stok adedi", Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 8.6F, FontStyle.Bold), ForeColor = StitchTemaYonetici.MetinSoluk };

            var butonlar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, BackColor = StitchTemaYonetici.KartBeyaz, Padding = new Padding(0, 6, 0, 0) };
            var kaydet = new StitchButon { Text = "Güncelle", Width = 110, Height = 36, KoseYaricapi = 10, Margin = new Padding(8, 0, 0, 0) };
            StitchTemaYonetici.BirincilButonStille(kaydet);
            kaydet.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };
            var iptal = new StitchButon { Text = "İptal", Width = 88, Height = 36, KoseYaricapi = 10, Margin = Padding.Empty };
            StitchTemaYonetici.IkincilButonStille(iptal);
            iptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            butonlar.Controls.AddRange(new Control[] { kaydet, iptal });
            AcceptButton = kaydet;
            CancelButton = iptal;

            kart.Controls.Add(cerceve);
            kart.Controls.Add(etiket);
            kart.Controls.Add(bosluk);
            kart.Controls.Add(alt);
            kart.Controls.Add(baslik);
            kart.Controls.Add(butonlar);
            Controls.Add(kart);
            StitchTemaYonetici.YuvarlakBolgeBagla(this, 16);
        }
    }

    /// <summary>
    /// Google Stitch Optical Teal paletli, yuvarlatılmış vektör işaret kutusu.
    /// </summary>
    internal sealed class StitchCheckBox : Control
    {
        private bool _checked;
        private bool _hover;

        public bool Checked
        {
            get => _checked;
            set { if (_checked == value) return; _checked = value; Invalidate(); }
        }

        public StitchCheckBox()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.Selectable,
                true);
            Cursor = Cursors.Hand;
            TabStop = true;
            BackColor = StitchTemaYonetici.KartBeyaz;
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; Invalidate(); }
        protected override void OnClick(EventArgs e) { base.OnClick(e); Focus(); Checked = !Checked; }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                Checked = !Checked;
                e.Handled = true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            float size = 18f;
            var box = new RectangleF(1f, (Height - size) / 2f, size, size);
            using var path = YuvarlakKartPanel.YuvarlakYol(box, 5f);
            if (_checked)
            {
                using var fill = new SolidBrush(_hover ? StitchTemaYonetici.TurkuazKoyu : StitchTemaYonetici.OptikTurkuaz);
                g.FillPath(fill, path);
                using var pen = new Pen(Color.White, 2f)
                {
                    StartCap = System.Drawing.Drawing2D.LineCap.Round,
                    EndCap = System.Drawing.Drawing2D.LineCap.Round,
                    LineJoin = System.Drawing.Drawing2D.LineJoin.Round
                };
                float cx = box.X + box.Width / 2f;
                float cy = box.Y + box.Height / 2f;
                g.DrawLines(pen, new[]
                {
                    new PointF(cx - 4.2f, cy + 0.2f),
                    new PointF(cx - 1.2f, cy + 3.2f),
                    new PointF(cx + 4.4f, cy - 3.2f)
                });
            }
            else
            {
                using var fill = new SolidBrush(_hover ? StitchTemaYonetici.TurkuazYumusakBg : StitchTemaYonetici.KartBeyaz);
                using var border = new Pen(_hover ? StitchTemaYonetici.OptikTurkuaz : Color.FromArgb(203, 213, 225), 1.3f);
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            var textRect = new Rectangle(26, 0, Math.Max(10, Width - 28), Height);
            TextRenderer.DrawText(g, Text ?? string.Empty, Font, textRect, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }
}
