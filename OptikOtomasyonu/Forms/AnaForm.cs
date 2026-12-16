using System.Drawing;
using System.Globalization;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.Forms
{
    public class AnaForm : XtraForm
    {
        private const int CriticalStockThreshold = 5;

        private readonly OptikDbContext _db;
        private readonly UrunYonetimServisi _urunServis;
        private readonly SatisServisi _satisServis;
        private readonly GeminiOptikAsistanServisi _aiServis;
        private readonly CultureInfo _kultur = CultureInfo.GetCultureInfo("tr-TR");

        private LabelControl _musteriDegeri;
        private LabelControl _receteDegeri;
        private LabelControl _urunDegeri;
        private LabelControl _kritikStokDegeri;
        private LabelControl _ciroDegeri;
        private LabelControl _durumEtiketi;
        private LabelControl _unitsValue;
        private LabelControl _averageSaleValue;
        private LabelControl _latestSaleValue;
        private LabelControl _latestSaleCustomer;
        private GridControl _recentSalesGrid;
        private GridView _recentSalesView;
        private LabelControl _stockStatus;
        private bool _veritabaniKapatildi;

        public AnaForm() : this(new OptikDbContext())
        {
        }

        // The dashboard owns the supplied context and disposes it when closed.
        public AnaForm(OptikDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));

            try
            {
                VeritabaniBaslatici.BaslatVeOrnekVeriEkle(_db);
                _urunServis = new UrunYonetimServisi(_db);
                _satisServis = new SatisServisi(_db);
                _aiServis = new GeminiOptikAsistanServisi();

                InitializeUi();
                KpiYenile();
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        private void InitializeUi()
        {
            Text = "OPTIKA | Optical Store Management";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;
            MinimumSize = new Size(1220, 780);
            WindowState = FormWindowState.Maximized;
            BackColor = OptikTema.Canvas;
            Font = new Font("Segoe UI", 9.5f);

            Controls.Add(BuildDashboard());
            Controls.Add(BuildSidebar());
        }

        private Control BuildSidebar()
        {
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 252,
                BackColor = OptikTema.Ink,
                Padding = new Padding(0),
                Name = "navigationSidebar"
            };

            var brand = new Panel { Dock = DockStyle.Top, Height = 112, BackColor = OptikTema.Ink };
            brand.Controls.Add(new OptikMarkControl
            {
                Location = new Point(22, 27),
                Size = new Size(58, 48),
                LensColor = Color.White,
                MarkColor = OptikTema.Accent
            });
            brand.Controls.Add(new Label
            {
                Text = "OPTIKA",
                Location = new Point(88, 29),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 18f, FontStyle.Bold)
            });
            brand.Controls.Add(new Label
            {
                Text = "OPTICAL STUDIO",
                Location = new Point(91, 60),
                AutoSize = true,
                ForeColor = Color.FromArgb(174, 195, 187),
                Font = new Font("Segoe UI", 8f, FontStyle.Regular)
            });
            sidebar.Controls.Add(brand);

            var navHeading = new Label
            {
                Text = "WORKSPACE",
                Location = new Point(24, 122),
                Size = new Size(200, 24),
                ForeColor = Color.FromArgb(147, 169, 160),
                Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold)
            };
            sidebar.Controls.Add(navHeading);

            int y = 154;
            AddNavigation(sidebar, "Overview", "overview", () => KpiYenile(), y, active: true); y += 49;
            AddNavigation(sidebar, "Customers", "customers", () => OpenForm(() => new MusteriForm(_db)), y); y += 49;
            AddNavigation(sidebar, "Prescriptions", "prescriptions", () => OpenForm(() => new ReceteForm(_db, _aiServis)), y); y += 49;
            AddNavigation(sidebar, "Products and inventory", "inventory", () => OpenForm(() => new UrunStokForm(_db, _urunServis)), y); y += 49;
            AddNavigation(sidebar, "Sales", "sales", () => OpenForm(() => new SatisForm(_db, _satisServis)), y); y += 49;
            AddNavigation(sidebar, "Reports", "reports", () => OpenForm(() => new RaporGrafikForm(_db, _urunServis, _satisServis)), y); y += 49;
            AddNavigation(sidebar, "AI assistant", "assistant", () => OpenForm(() => new AiAsistanForm(_db, _aiServis, _satisServis)), y);

            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 78,
                BackColor = Color.FromArgb(29, 57, 52),
                Padding = new Padding(20, 14, 12, 8)
            };
            footer.Controls.Add(new Label
            {
                Text = "●",
                Location = new Point(19, 26),
                AutoSize = true,
                ForeColor = Color.FromArgb(103, 194, 145),
                Font = new Font("Segoe UI", 9f)
            });
            footer.Controls.Add(new Label
            {
                Text = "LOCAL DATABASE CONNECTED",
                Location = new Point(38, 25),
                AutoSize = true,
                ForeColor = Color.FromArgb(205, 220, 213),
                Font = new Font("Segoe UI", 7.5f)
            });
            sidebar.Controls.Add(footer);
            return sidebar;
        }

        private static void AddNavigation(Panel sidebar, string title, string icon, Action action, int y, bool active = false)
        {
            var button = new NavigationButton(title, icon, active)
            {
                Location = new Point(12, y),
                Size = new Size(sidebar.Width - 24, 43),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            button.Click += (_, _) => action();
            sidebar.Controls.Add(button);
        }

        private Control BuildDashboard()
        {
            var page = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = OptikTema.Canvas,
                Padding = new Padding(34, 24, 34, 26),
                AutoScroll = true,
                Name = "dashboardPage"
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                MinimumSize = new Size(0, 740),
                BackColor = OptikTema.Canvas,
                Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 128));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 122));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 44));

            layout.Controls.Add(BuildPageHeader(), 0, 0);
            layout.Controls.Add(BuildWelcomePanel(), 0, 1);
            layout.Controls.Add(BuildMetricCards(), 0, 2);
            layout.Controls.Add(BuildOperationsPanel(), 0, 3);
            layout.Controls.Add(BuildInsightsPanel(), 0, 4);
            page.Controls.Add(layout);
            return page;
        }

        private Control BuildPageHeader()
        {
            var header = new Panel { Dock = DockStyle.Fill, BackColor = OptikTema.Canvas };
            header.Controls.Add(new Label
            {
                Text = "Store overview",
                Location = new Point(2, 0),
                AutoSize = true,
                ForeColor = OptikTema.Ink,
                Font = new Font("Segoe UI Semibold", 22f, FontStyle.Bold)
            });
            header.Controls.Add(new Label
            {
                Text = "A clear view of your optical business",
                Location = new Point(5, 36),
                AutoSize = true,
                ForeColor = OptikTema.Muted,
                Font = new Font("Segoe UI", 9.5f)
            });

            var date = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", CultureInfo.GetCultureInfo("en-US")),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                ForeColor = OptikTema.Muted,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(640, 6)
            };
            _durumEtiketi = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(240, 20)
            };
            _durumEtiketi.Appearance.ForeColor = OptikTema.Muted;
            _durumEtiketi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            _durumEtiketi.Appearance.Options.UseForeColor = true;
            header.Resize += (_, _) =>
            {
                date.Location = new Point(header.ClientSize.Width - date.Width - 8, 4);
                _durumEtiketi.Location = new Point(header.ClientSize.Width - _durumEtiketi.Width - 8, 28);
            };
            header.Controls.Add(date);
            header.Controls.Add(_durumEtiketi);
            return header;
        }

        private Control BuildWelcomePanel()
        {
            var hero = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = OptikTema.Primary,
                Margin = new Padding(0, 4, 0, 8),
                Padding = new Padding(24, 17, 24, 14)
            };
            var welcomeTitle = new Label
            {
                Text = "Thoughtful care. Beautiful vision.",
                Location = new Point(24, 18),
                Size = new Size(560, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 17f, FontStyle.Bold)
            };
            hero.Controls.Add(welcomeTitle);
            var welcomeDescription = new Label
            {
                Text = "Manage customers, prescriptions, inventory and sales from one place.",
                Location = new Point(27, 54),
                Size = new Size(560, 44),
                ForeColor = Color.FromArgb(211, 229, 221),
                Font = new Font("Segoe UI", 9.5f)
            };
            hero.Controls.Add(welcomeDescription);

            var revenueCaption = new Label
            {
                Text = "TOTAL REVENUE",
                AutoSize = true,
                ForeColor = Color.FromArgb(211, 229, 221),
                Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(760, 22)
            };
            var revenueValue = new LabelControl
            {
                Text = "—",
                Name = "dashboardRevenue",
                AutoSizeMode = LabelAutoSizeMode.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Bounds = new Rectangle(510, 44, 270, 42)
            };
            revenueValue.Appearance.Font = new Font("Segoe UI Semibold", 25f, FontStyle.Bold);
            revenueValue.Appearance.ForeColor = Color.White;
            revenueValue.Appearance.Options.UseFont = true;
            revenueValue.Appearance.Options.UseForeColor = true;
            revenueValue.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            _ciroDegeri = revenueValue;
            hero.Resize += (_, _) =>
            {
                revenueCaption.Location = new Point(hero.ClientSize.Width - revenueCaption.Width - 26, 22);
                revenueValue.Bounds = new Rectangle(hero.ClientSize.Width - 310, 42, 284, 48);
                welcomeTitle.Width = Math.Max(300, hero.ClientSize.Width - 350);
                welcomeDescription.Width = welcomeTitle.Width;
            };
            hero.Controls.Add(revenueCaption);
            hero.Controls.Add(revenueValue);

            return hero;
        }

        private Control BuildMetricCards()
        {
            var cards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = OptikTema.Canvas,
                Margin = new Padding(0, 4, 0, 8)
            };
            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _musteriDegeri = MetricCard(cards, "CUSTOMERS", "Active customer profiles", 0, "C");
            _receteDegeri = MetricCard(cards, "PRESCRIPTIONS", "Recorded prescriptions", 1, "P");
            _urunDegeri = MetricCard(cards, "PRODUCTS", "Product catalogue", 2, "O");
            _kritikStokDegeri = MetricCard(cards, "LOW STOCK", "At or below 5 units", 3, "!", warning: true);
            return cards;
        }

        private static LabelControl MetricCard(TableLayoutPanel parent, string title, string description, int column, string marker, bool warning = false)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(column == 0 ? 0 : 7, 4, column == 3 ? 0 : 7, 4),
                Padding = new Padding(17, 13, 14, 10)
            };
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(OptikTema.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, card.ClientSize.Width - 1, card.ClientSize.Height - 1);
            };
            var markerControl = new Label
            {
                Text = marker,
                Size = new Size(31, 31),
                Location = new Point(card.Width - 48, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = warning ? Color.FromArgb(252, 241, 224) : Color.FromArgb(233, 242, 238),
                ForeColor = warning ? Color.FromArgb(178, 119, 45) : OptikTema.Primary,
                Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold)
            };
            card.Controls.Add(markerControl);
            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(17, 14),
                AutoSize = true,
                ForeColor = OptikTema.Muted,
                Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold)
            });
            var value = new LabelControl
            {
                Text = "—",
                AccessibleName = title,
                AutoSizeMode = LabelAutoSizeMode.None,
                Bounds = new Rectangle(16, 36, 170, 42)
            };
            value.Appearance.Font = new Font("Segoe UI Semibold", 23f, FontStyle.Bold);
            value.Appearance.ForeColor = warning ? Color.FromArgb(178, 119, 45) : OptikTema.Ink;
            value.Appearance.Options.UseFont = true;
            value.Appearance.Options.UseForeColor = true;
            card.Controls.Add(value);
            card.Controls.Add(new Label
            {
                Text = description,
                Location = new Point(18, 81),
                AutoSize = true,
                ForeColor = OptikTema.Muted,
                Font = new Font("Segoe UI", 8f)
            });
            parent.Controls.Add(card, column, 0);
            return value;
        }

        private Control BuildOperationsPanel()
        {
            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = OptikTema.Canvas,
                Margin = new Padding(0, 4, 0, 0)
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var recent = CreateSurfacePanel("Recent sales", "Latest transactions recorded in your store");
            _recentSalesGrid = new GridControl { Dock = DockStyle.Fill, BackColor = Color.White };
            _recentSalesView = new GridView(_recentSalesGrid);
            _recentSalesGrid.MainView = _recentSalesView;
            _recentSalesView.OptionsView.ShowGroupPanel = false;
            _recentSalesView.OptionsView.ShowIndicator = false;
            _recentSalesView.OptionsBehavior.Editable = false;
            _recentSalesView.OptionsView.ColumnAutoWidth = true;
            OptikTema.StyleGrid(_recentSalesView);
            recent.Controls.Add(_recentSalesGrid);
            split.Controls.Add(recent, 0, 0);

            var right = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = OptikTema.Canvas,
                Margin = new Padding(14, 0, 0, 0)
            };
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            right.Controls.Add(BuildStockStatusPanel(), 0, 0);
            right.Controls.Add(BuildQuickActionsPanel(), 0, 1);
            split.Controls.Add(right, 1, 0);
            return split;
        }

        private Control BuildInsightsPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(18, 14, 18, 14),
                Margin = new Padding(0, 14, 0, 0)
            };
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(OptikTema.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.ClientSize.Width - 1, panel.ClientSize.Height - 1);
            };
            panel.Controls.Add(new Label
            {
                Text = "Store insights",
                Location = new Point(17, 10),
                AutoSize = true,
                ForeColor = OptikTema.Ink,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold)
            });
            panel.Controls.Add(new Label
            {
                Text = "A few useful indicators from your current records",
                Location = new Point(18, 33),
                AutoSize = true,
                ForeColor = OptikTema.Muted,
                Font = new Font("Segoe UI", 8f)
            });

            var indicators = new TableLayoutPanel
            {
                Location = new Point(12, 62),
                Size = new Size(Math.Max(1, panel.ClientSize.Width - 24), Math.Max(1, panel.ClientSize.Height - 72)),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.White
            };
            for (int i = 0; i < 3; i++)
                indicators.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            indicators.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _unitsValue = InsightCard(indicators, "UNITS ON HAND", 0);
            _averageSaleValue = InsightCard(indicators, "AVERAGE TRANSACTION", 1);
            var latest = InsightCard(indicators, "LATEST SALE", 2);
            _latestSaleValue = latest;
            _latestSaleCustomer = latest.Tag as LabelControl;
            panel.Controls.Add(indicators);
            panel.Resize += (_, _) => indicators.Size = new Size(Math.Max(1, panel.ClientSize.Width - 24), Math.Max(1, panel.ClientSize.Height - 72));
            return panel;
        }

        private static LabelControl InsightCard(TableLayoutPanel parent, string title, int column)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 249),
                Margin = new Padding(column == 0 ? 0 : 6, 3, column == 2 ? 0 : 6, 3),
                Padding = new Padding(14, 10, 12, 8)
            };
            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(14, 10),
                AutoSize = true,
                ForeColor = OptikTema.Muted,
                Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold)
            });
            var value = new LabelControl
            {
                Text = "—",
                AutoSizeMode = LabelAutoSizeMode.None,
                Bounds = new Rectangle(12, 34, 340, 34)
            };
            value.Appearance.Font = new Font("Segoe UI Semibold", 18f, FontStyle.Bold);
            value.Appearance.ForeColor = OptikTema.Ink;
            value.Appearance.Options.UseFont = true;
            value.Appearance.Options.UseForeColor = true;
            card.Controls.Add(value);

            var detail = new LabelControl
            {
                Text = "Updated from current store records",
                AutoSizeMode = LabelAutoSizeMode.None,
                Bounds = new Rectangle(14, 67, 360, 20)
            };
            detail.Appearance.Font = new Font("Segoe UI", 8f);
            detail.Appearance.ForeColor = OptikTema.Muted;
            detail.Appearance.Options.UseFont = true;
            detail.Appearance.Options.UseForeColor = true;
            card.Controls.Add(detail);
            card.Resize += (_, _) =>
            {
                int width = Math.Max(80, card.ClientSize.Width - 26);
                bool compact = card.ClientSize.Height < 100;
                value.Bounds = new Rectangle(12, compact ? 27 : 34, width, compact ? 30 : 34);
                detail.Bounds = new Rectangle(14, compact ? 58 : 67, width, 20);
            };
            value.Tag = detail;
            parent.Controls.Add(card, column, 0);
            return value;
        }

        private static Panel CreateSurfacePanel(string title, string subtitle)
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(0, 58, 0, 0) };
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(OptikTema.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.ClientSize.Width - 1, panel.ClientSize.Height - 1);
            };
            panel.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(18, 12),
                AutoSize = true,
                ForeColor = OptikTema.Ink,
                Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold)
            });
            panel.Controls.Add(new Label
            {
                Text = subtitle,
                Location = new Point(19, 34),
                AutoSize = true,
                ForeColor = OptikTema.Muted,
                Font = new Font("Segoe UI", 8f)
            });
            return panel;
        }

        private Control BuildStockStatusPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16, 12, 12, 8),
                Margin = new Padding(0, 0, 0, 12)
            };
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(OptikTema.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.ClientSize.Width - 1, panel.ClientSize.Height - 1);
            };
            panel.Controls.Add(new Label
            {
                Text = "Stock health",
                Location = new Point(15, 12),
                AutoSize = true,
                ForeColor = OptikTema.Ink,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold)
            });
            _stockStatus = new LabelControl
            {
                Text = "Checking inventory…",
                AutoSizeMode = LabelAutoSizeMode.None,
                Bounds = new Rectangle(16, 38, 340, 24)
            };
            _stockStatus.Appearance.ForeColor = OptikTema.Muted;
            _stockStatus.Appearance.Font = new Font("Segoe UI", 8.5f);
            _stockStatus.Appearance.Options.UseForeColor = true;
            _stockStatus.Appearance.Options.UseFont = true;
            panel.Controls.Add(_stockStatus);
            return panel;
        }

        private Control BuildQuickActionsPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16, 12, 16, 12) };
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(OptikTema.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.ClientSize.Width - 1, panel.ClientSize.Height - 1);
            };
            panel.Controls.Add(new Label
            {
                Text = "Quick actions",
                Location = new Point(15, 12),
                AutoSize = true,
                ForeColor = OptikTema.Ink,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold)
            });

            var actions = new TableLayoutPanel
            {
                Location = new Point(12, 42),
                Size = new Size(panel.ClientSize.Width - 24, 130),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.White
            };
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            AddAction(actions, "New sale", 0, 0, () => OpenForm(() => new SatisForm(_db, _satisServis)));
            AddAction(actions, "Customers", 1, 0, () => OpenForm(() => new MusteriForm(_db)));
            AddAction(actions, "Inventory", 0, 1, () => OpenForm(() => new UrunStokForm(_db, _urunServis)));
            AddAction(actions, "AI assistant", 1, 1, () => OpenForm(() => new AiAsistanForm(_db, _aiServis, _satisServis)));
            panel.Controls.Add(actions);
            panel.Resize += (_, _) => actions.Size = new Size(panel.ClientSize.Width - 24, Math.Max(58, Math.Min(130, panel.ClientSize.Height - 50)));
            return panel;
        }

        private static void AddAction(TableLayoutPanel actions, string title, int column, int row, Action action)
        {
            var button = new Button
            {
                Text = title,
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(242, 247, 244),
                ForeColor = OptikTema.Primary,
                Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = OptikTema.Border;
            button.FlatAppearance.BorderSize = 1;
            button.Click += (_, _) => action();
            actions.Controls.Add(button, column, row);
        }

        private void KpiYenile()
        {
            if (_veritabaniKapatildi || IsDisposed || Disposing || _musteriDegeri == null)
                return;

            try
            {
                int customers = _db.Musteriler.AsNoTracking().Count();
                int prescriptions = _db.Receteler.AsNoTracking().Count();
                int products = _db.Urunler.AsNoTracking().Count();
                int lowStock = _db.Urunler.AsNoTracking().Count(u => u.StokAdedi <= CriticalStockThreshold);
                int units = _db.Urunler.AsNoTracking().Select(u => u.StokAdedi).AsEnumerable().Sum();
                decimal revenue = _db.Satislar.AsNoTracking()
                    .Select(s => s.ToplamTutar)
                    .AsEnumerable()
                    .Sum();
                int salesCount = _db.Satislar.AsNoTracking().Count();
                decimal averageSale = salesCount == 0 ? 0 : revenue / salesCount;

                _musteriDegeri.Text = customers.ToString("N0", _kultur);
                _receteDegeri.Text = prescriptions.ToString("N0", _kultur);
                _urunDegeri.Text = products.ToString("N0", _kultur);
                _kritikStokDegeri.Text = lowStock.ToString("N0", _kultur);
                _ciroDegeri.Text = OptikTema.FormatMoney(revenue);
                _ciroDegeri.ToolTip = _ciroDegeri.Text;
                _unitsValue.Text = units.ToString("N0", _kultur);
                _averageSaleValue.Text = OptikTema.FormatMoney(averageSale);

                _stockStatus.Text = lowStock == 0
                    ? "All products are above the low-stock threshold."
                    : $"{lowStock} product(s) need a stock review.";
                _stockStatus.Appearance.ForeColor = lowStock == 0
                    ? OptikTema.Primary
                    : Color.FromArgb(178, 119, 45);

                var recentSales = _db.Satislar.AsNoTracking()
                    .Include(s => s.Musteri)
                    .OrderByDescending(s => s.SatisTarihi)
                    .Take(8)
                    .AsEnumerable()
                    .ToList();
                _recentSalesGrid.DataSource = recentSales
                    .Select(s => new
                    {
                        Date = s.SatisTarihi.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("en-US")),
                        Customer = s.Musteri?.AdSoyad ?? "Walk-in customer",
                        Payment = OptikTema.DisplayPayment(s.OdemeTipi),
                        Total = OptikTema.FormatMoney(s.ToplamTutar)
                    })
                    .ToList();
                if (recentSales.Count == 0)
                {
                    _latestSaleValue.Text = "No sales yet";
                    _latestSaleCustomer.Text = "Complete a sale to see recent activity here.";
                }
                else
                {
                    var latest = recentSales[0];
                    _latestSaleValue.Text = latest.SatisTarihi.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("en-US"));
                    _latestSaleCustomer.Text = latest.Musteri?.AdSoyad ?? "Walk-in customer";
                }
                _recentSalesView.BestFitColumns();

                _durumEtiketi.Text = "Last refreshed " + DateTime.Now.ToString("HH:mm", CultureInfo.GetCultureInfo("en-US"));
            }
            catch (Exception ex)
            {
                _musteriDegeri.Text = "—";
                _receteDegeri.Text = "—";
                _urunDegeri.Text = "—";
                _kritikStokDegeri.Text = "—";
                _ciroDegeri.Text = "—";
                _ciroDegeri.ToolTip = string.Empty;
                _unitsValue.Text = "—";
                _averageSaleValue.Text = "—";
                _latestSaleValue.Text = "—";
                _latestSaleCustomer.Text = "Recent activity is unavailable.";
                _recentSalesGrid.DataSource = null;
                _stockStatus.Text = "Inventory status is unavailable.";
                _durumEtiketi.Text = "Dashboard refresh failed.";

                XtraMessageBox.Show(
                    this,
                    "The store overview could not be loaded." + Environment.NewLine + ex.Message,
                    "Dashboard error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OpenForm(Func<XtraForm> formFactory)
        {
            if (_veritabaniKapatildi || IsDisposed || Disposing)
                return;

            try
            {
                ArgumentNullException.ThrowIfNull(formFactory);
                using var form = formFactory()
                    ?? throw new InvalidOperationException("The requested window could not be created.");
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    this,
                    "The requested window could not be opened." + Environment.NewLine + ex.Message,
                    "Application error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                KpiYenile();
            }
        }

        private void VeritabaniniKapat()
        {
            if (_veritabaniKapatildi || _db == null)
                return;

            _veritabaniKapatildi = true;
            _aiServis?.Dispose();
            _db.Dispose();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { base.OnFormClosed(e); }
            finally { VeritabaniniKapat(); }
        }

        protected override void Dispose(bool disposing)
        {
            try { base.Dispose(disposing); }
            finally { if (disposing) VeritabaniniKapat(); }
        }
    }

    internal sealed class NavigationButton : Button
    {
        private readonly string _icon;
        private bool _active;

        public NavigationButton(string text, string icon, bool active)
        {
            Text = text;
            _icon = icon;
            _active = active;
            UseMnemonic = false;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            TextAlign = ContentAlignment.MiddleLeft;
            Padding = new Padding(45, 0, 8, 0);
            Font = new Font("Segoe UI", 9f);
            Cursor = Cursors.Hand;
            SetColors();
            MouseEnter += (_, _) => { if (!_active) { BackColor = Color.FromArgb(36, 67, 61); Invalidate(); } };
            MouseLeave += (_, _) => { if (!_active) { BackColor = OptikTema.Ink; Invalidate(); } };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Color iconColor = _active ? OptikTema.Accent : Color.FromArgb(176, 199, 190);
            using var pen = new Pen(iconColor, 1.8f);
            using var brush = new SolidBrush(iconColor);
            float x = 20, y = (Height - 16) / 2f;
            switch (_icon)
            {
                case "overview":
                    e.Graphics.FillRectangle(brush, x, y + 1, 6, 6);
                    e.Graphics.FillRectangle(brush, x + 9, y + 1, 6, 6);
                    e.Graphics.FillRectangle(brush, x, y + 10, 6, 6);
                    e.Graphics.FillRectangle(brush, x + 9, y + 10, 6, 6);
                    break;
                case "customers":
                    e.Graphics.DrawEllipse(pen, x + 5, y, 7, 7);
                    e.Graphics.DrawArc(pen, x + 1, y + 8, 15, 10, 180, 180);
                    break;
                case "prescriptions":
                    e.Graphics.DrawRectangle(pen, x + 2, y, 12, 16);
                    e.Graphics.DrawLine(pen, x + 5, y + 5, x + 11, y + 5);
                    e.Graphics.DrawLine(pen, x + 5, y + 9, x + 11, y + 9);
                    e.Graphics.DrawLine(pen, x + 5, y + 13, x + 9, y + 13);
                    break;
                case "inventory":
                    e.Graphics.DrawPolygon(pen, new[] { new PointF(x + 2, y + 4), new PointF(x + 9, y), new PointF(x + 16, y + 4), new PointF(x + 9, y + 8) });
                    e.Graphics.DrawLine(pen, x + 2, y + 4, x + 2, y + 12);
                    e.Graphics.DrawLine(pen, x + 16, y + 4, x + 16, y + 12);
                    e.Graphics.DrawLine(pen, x + 2, y + 12, x + 9, y + 16);
                    e.Graphics.DrawLine(pen, x + 16, y + 12, x + 9, y + 16);
                    e.Graphics.DrawLine(pen, x + 9, y + 8, x + 9, y + 16);
                    break;
                case "sales":
                    e.Graphics.DrawRectangle(pen, x + 3, y, 12, 16);
                    e.Graphics.DrawLine(pen, x + 5, y + 5, x + 13, y + 5);
                    e.Graphics.DrawLine(pen, x + 5, y + 9, x + 13, y + 9);
                    e.Graphics.DrawLine(pen, x + 5, y + 13, x + 10, y + 13);
                    break;
                case "reports":
                    e.Graphics.DrawLine(pen, x + 1, y + 16, x + 17, y + 16);
                    e.Graphics.FillRectangle(brush, x + 3, y + 9, 3, 7);
                    e.Graphics.FillRectangle(brush, x + 8, y + 5, 3, 11);
                    e.Graphics.FillRectangle(brush, x + 13, y + 1, 3, 15);
                    break;
                default:
                    e.Graphics.DrawLine(pen, x + 9, y, x + 9, y + 16);
                    e.Graphics.DrawLine(pen, x + 1, y + 8, x + 17, y + 8);
                    e.Graphics.DrawLine(pen, x + 3, y + 2, x + 15, y + 14);
                    e.Graphics.DrawLine(pen, x + 15, y + 2, x + 3, y + 14);
                    break;
            }
        }

        private void SetColors()
        {
            BackColor = _active ? Color.FromArgb(42, 76, 69) : OptikTema.Ink;
            ForeColor = _active ? Color.White : Color.FromArgb(207, 220, 214);
        }
    }
}
