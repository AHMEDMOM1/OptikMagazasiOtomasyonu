using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OptikOtomasyonu.UI
{
    /// <summary>
    /// DevExpress XtraMessageBox yerine %100 Türkçe, yuvarlatılmış, vektör ikonlu
    /// modern Google Stitch Luxury-Clinical uyarı ve onay penceresi.
    /// </summary>
    public sealed class StitchMesajKutusu : Form
    {
        private readonly MessageBoxIcon _ikon;
        private readonly DialogResult _kapatSonucu;
        private bool _surukleniyor;
        private Point _suruklemeBaslangic;

        public StitchMesajKutusu(
            string metin,
            string baslik,
            MessageBoxButtons butonlar,
            MessageBoxIcon ikon,
            MessageBoxDefaultButton varsayilan = MessageBoxDefaultButton.Button1)
        {
            _ikon = ikon;
            _kapatSonucu = butonlar switch
            {
                MessageBoxButtons.OK => DialogResult.OK,
                MessageBoxButtons.YesNo => DialogResult.No,
                _ => DialogResult.Cancel
            };

            string guvenliBaslik = string.IsNullOrWhiteSpace(baslik) ? "OPTIKA" : baslik.Trim();
            string guvenliMetin = metin ?? string.Empty;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            KeyPreview = true;
            BackColor = StitchTemaYonetici.KartBeyaz;

            // Mesaj yüksekliğini dinamik ölçerek hiçbir metnin kırpılmamasını sağla.
            const int pencereGenislik = 500;
            const int metinGenislik = pencereGenislik - 106; // Sol ikon + sağ/sol iç boşluk
            using var msgFont = new Font("Segoe UI", 9.8F, FontStyle.Regular);
            var olculen = TextRenderer.MeasureText(
                guvenliMetin,
                msgFont,
                new Size(metinGenislik, 900),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl);
            int metinYukseklik = Math.Clamp(olculen.Height + 10, 44, 340);
            int pencereYukseklik = 70 + metinYukseklik + 68;

            Size = new Size(pencereGenislik, pencereYukseklik);

            var kart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                KoseYaricapi = 16,
                YuzeyRengi = StitchTemaYonetici.KartBeyaz,
                KenarlikRengi = Color.FromArgb(203, 213, 225),
                GolgeGoster = false,
                Padding = new Padding(22, 18, 22, 16)
            };

            // Üst başlık çubuğu (sürüklenebilir) + yuvarlak kapatma (×) butonu
            var ustBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Cursor = Cursors.SizeAll
            };
            SuruklemeBagla(ustBar);

            var baslikLabel = new Label
            {
                Text = guvenliBaslik,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12.2F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false,
                Cursor = Cursors.SizeAll
            };
            SuruklemeBagla(baslikLabel);

            var kapatBtn = new KapatIkonButon
            {
                Dock = DockStyle.Right,
                Size = new Size(30, 30)
            };
            kapatBtn.Click += (_, _) => { DialogResult = _kapatSonucu; Close(); };

            ustBar.Controls.Add(baslikLabel);
            ustBar.Controls.Add(kapatBtn);

            // Orta gövde: vektör rozet ikon + sarılan Türkçe mesaj
            var govde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 14, 0, 10)
            };

            var ikonKutusu = new MesajIkonKutusu(_ikon)
            {
                Location = new Point(0, 14),
                Size = new Size(44, 44)
            };

            var mesajLabel = new Label
            {
                Text = guvenliMetin,
                Location = new Point(58, 12),
                Size = new Size(metinGenislik, metinYukseklik + 6),
                Font = new Font("Segoe UI", 9.8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(51, 65, 85),
                TextAlign = ContentAlignment.MiddleLeft,
                UseCompatibleTextRendering = true,
                UseMnemonic = false
            };

            govde.Controls.Add(ikonKutusu);
            govde.Controls.Add(mesajLabel);

            // Alt aksiyon şeridi (ince ayırıcı + yuvarlatılmış %100 Türkçe butonlar)
            var altAlan = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = StitchTemaYonetici.KartBeyaz
            };
            altAlan.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(241, 245, 249), 1f);
                e.Graphics.DrawLine(pen, 0, 0, altAlan.Width, 0);
            };

            var butonAkis = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 10, 0, 0)
            };

            bool yikiciOnay = butonlar is MessageBoxButtons.YesNo or MessageBoxButtons.YesNoCancel
                && (guvenliBaslik.Contains("sil", StringComparison.CurrentCultureIgnoreCase)
                    || guvenliMetin.Contains("silinsin", StringComparison.CurrentCultureIgnoreCase)
                    || guvenliMetin.Contains("kaldırılsın", StringComparison.CurrentCultureIgnoreCase));

            var olusturulanButonlar = ButonlariUret(butonlar, yikiciOnay);
            // FlowDirection.RightToLeft olduğu için sağdan sola eklenir.
            for (int i = olusturulanButonlar.Length - 1; i >= 0; i--)
                butonAkis.Controls.Add(olusturulanButonlar[i]);

            int varsayilanIndeks = varsayilan switch
            {
                MessageBoxDefaultButton.Button2 when olusturulanButonlar.Length >= 2 => 1,
                MessageBoxDefaultButton.Button3 when olusturulanButonlar.Length >= 3 => 2,
                _ => 0
            };
            AcceptButton = olusturulanButonlar[varsayilanIndeks];

            var iptalBtn = Array.Find(olusturulanButonlar, b => b.DialogResult is DialogResult.Cancel or DialogResult.No);
            if (iptalBtn != null) CancelButton = iptalBtn;

            altAlan.Controls.Add(butonAkis);
            kart.Controls.Add(govde);
            kart.Controls.Add(altAlan);
            kart.Controls.Add(ustBar);
            Controls.Add(kart);

            StitchTemaYonetici.YuvarlakBolgeBagla(this, 16);

            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    DialogResult = _kapatSonucu;
                    Close();
                }
            };
            Shown += (_, _) => olusturulanButonlar[varsayilanIndeks].Focus();
        }

        private StitchButon[] ButonlariUret(MessageBoxButtons butonlar, bool yikiciOnay)
        {
            StitchButon Birincil(string yazi, DialogResult dr, bool yikici = false)
            {
                var btn = new StitchButon
                {
                    Text = yazi,
                    Width = Math.Max(98, yazi.Length * 9 + 38),
                    Height = 36,
                    KoseYaricapi = 10,
                    DialogResult = dr,
                    Margin = new Padding(8, 0, 0, 0)
                };
                if (yikici)
                {
                    btn.NormalArkaPlan = Color.FromArgb(220, 38, 38);
                    btn.HoverArkaPlan = Color.FromArgb(185, 28, 28);
                    btn.BasiliArkaPlan = Color.FromArgb(153, 27, 27);
                    btn.KenarlikGoster = false;
                    btn.YaziRengi = Color.White;
                    btn.HoverYaziRengi = Color.White;
                    btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else
                {
                    StitchTemaYonetici.BirincilButonStille(btn);
                }
                btn.Click += (_, _) => { DialogResult = dr; Close(); };
                return btn;
            }

            StitchButon Ikincil(string yazi, DialogResult dr)
            {
                var btn = new StitchButon
                {
                    Text = yazi,
                    Width = Math.Max(94, yazi.Length * 9 + 36),
                    Height = 36,
                    KoseYaricapi = 10,
                    DialogResult = dr,
                    Margin = new Padding(8, 0, 0, 0)
                };
                StitchTemaYonetici.IkincilButonStille(btn);
                btn.Click += (_, _) => { DialogResult = dr; Close(); };
                return btn;
            }

            return butonlar switch
            {
                MessageBoxButtons.OKCancel => new[]
                {
                    Birincil("Tamam", DialogResult.OK),
                    Ikincil("İptal", DialogResult.Cancel)
                },
                MessageBoxButtons.YesNo => new[]
                {
                    Birincil(yikiciOnay ? "Evet, Sil" : "Evet", DialogResult.Yes, yikiciOnay),
                    Ikincil("Hayır", DialogResult.No)
                },
                MessageBoxButtons.YesNoCancel => new[]
                {
                    Birincil(yikiciOnay ? "Evet, Sil" : "Evet", DialogResult.Yes, yikiciOnay),
                    Ikincil("Hayır", DialogResult.No),
                    Ikincil("İptal", DialogResult.Cancel)
                },
                _ => new[]
                {
                    Birincil("Tamam", DialogResult.OK)
                }
            };
        }

        private void SuruklemeBagla(Control control)
        {
            control.MouseDown += (_, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                _surukleniyor = true;
                _suruklemeBaslangic = e.Location;
            };
            control.MouseMove += (_, e) =>
            {
                if (!_surukleniyor) return;
                var hedef = PointToScreen(e.Location);
                Location = new Point(hedef.X - _suruklemeBaslangic.X, hedef.Y - _suruklemeBaslangic.Y);
            };
            control.MouseUp += (_, _) => _surukleniyor = false;
        }

        public static DialogResult Show(
            string metin,
            string baslik = "OPTIKA",
            MessageBoxButtons butonlar = MessageBoxButtons.OK,
            MessageBoxIcon ikon = MessageBoxIcon.Information,
            MessageBoxDefaultButton varsayilan = MessageBoxDefaultButton.Button1)
        {
            return Show(Form.ActiveForm, metin, baslik, butonlar, ikon, varsayilan);
        }

        public static DialogResult Show(
            IWin32Window sahip,
            string metin,
            string baslik = "OPTIKA",
            MessageBoxButtons butonlar = MessageBoxButtons.OK,
            MessageBoxIcon ikon = MessageBoxIcon.Information,
            MessageBoxDefaultButton varsayilan = MessageBoxDefaultButton.Button1)
        {
            using var dlg = new StitchMesajKutusu(metin, baslik, butonlar, ikon, varsayilan);
            if (sahip == null)
                dlg.StartPosition = FormStartPosition.CenterScreen;
            return sahip != null ? dlg.ShowDialog(sahip) : dlg.ShowDialog();
        }

        private sealed class MesajIkonKutusu : Control
        {
            private readonly MessageBoxIcon _ikon;

            public MesajIkonKutusu(MessageBoxIcon ikon)
            {
                _ikon = ikon;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                BackColor = StitchTemaYonetici.KartBeyaz;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(StitchTemaYonetici.KartBeyaz);

                var (bg, fg, tur) = _ikon switch
                {
                    MessageBoxIcon.Question => (Color.FromArgb(204, 251, 241), StitchTemaYonetici.OptikTurkuaz, "q"),
                    MessageBoxIcon.Warning => (StitchTemaYonetici.AltinVipBg, Color.FromArgb(217, 119, 6), "w"),
                    MessageBoxIcon.Error => (StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, "e"),
                    MessageBoxIcon.Information => (StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, "i"),
                    _ => (Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, "n")
                };

                using (var b = new SolidBrush(bg))
                    g.FillEllipse(b, 1, 1, Width - 3, Height - 3);

                float cx = Width / 2f;
                float cy = Height / 2f;
                using var pen = new Pen(fg, 2.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

                if (tur == "i")
                {
                    g.DrawLines(pen, new[] { new PointF(cx - 7, cy + 0.5f), new PointF(cx - 1.5f, cy + 6), new PointF(cx + 8, cy - 5.5f) });
                }
                else if (tur == "e")
                {
                    g.DrawLine(pen, cx - 6.5f, cy - 6.5f, cx + 6.5f, cy + 6.5f);
                    g.DrawLine(pen, cx + 6.5f, cy - 6.5f, cx - 6.5f, cy + 6.5f);
                }
                else if (tur == "w")
                {
                    g.DrawLine(pen, cx, cy - 8.5f, cx, cy + 2f);
                    using var dot = new SolidBrush(fg);
                    g.FillEllipse(dot, cx - 1.8f, cy + 6.2f, 3.6f, 3.6f);
                }
                else if (tur == "q")
                {
                    using var qf = new Font("Segoe UI", 16.5F, FontStyle.Bold);
                    TextRenderer.DrawText(g, "?", qf, ClientRectangle, fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                else
                {
                    using var inf = new Font("Segoe UI", 15.5F, FontStyle.Bold);
                    TextRenderer.DrawText(g, "i", inf, ClientRectangle, fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }

        private sealed class KapatIkonButon : Control
        {
            private bool _hover;

            public KapatIkonButon()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                Cursor = Cursors.Hand;
                BackColor = StitchTemaYonetici.KartBeyaz;
            }

            protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; Invalidate(); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(StitchTemaYonetici.KartBeyaz);

                if (_hover)
                {
                    using var p = YuvarlakKartPanel.YuvarlakYol(new RectangleF(1, 1, Width - 2, Height - 2), 8);
                    using var b = new SolidBrush(StitchTemaYonetici.KirmiziKritikBg);
                    g.FillPath(b, p);
                }

                float cx = Width / 2f;
                float cy = Height / 2f;
                using var pen = new Pen(_hover ? StitchTemaYonetici.KirmiziKritikYazi : StitchTemaYonetici.MetinSoluk, 1.8f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };
                g.DrawLine(pen, cx - 4.5f, cy - 4.5f, cx + 4.5f, cy + 4.5f);
                g.DrawLine(pen, cx + 4.5f, cy - 4.5f, cx - 4.5f, cy + 4.5f);
            }
        }
    }
}
